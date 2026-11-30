using System.Runtime.InteropServices;
using BatteryHealth.Core.Native;

namespace BatteryHealth.Core;

public sealed unsafe class WindowsBatteryReader : IBatteryReader
{
    public BatteryReport Read()
    {
        if (!OperatingSystem.IsWindows())
            return BatteryReport.Failed("Windows battery API unavailable");

        nint devices = BatteryNative.SetupDiGetClassDevs(in BatteryNative.BatteryClass, 0, 0, 0x12);
        if (devices == -1)
            return Win32Failure("SetupDiGetClassDevsW");

        try
        {
            List<RawBattery> batteries = [];
            for (uint index = 0; ; index++)
            {
                DeviceInterfaceData interfaceData = new() { Size = (uint)Marshal.SizeOf<DeviceInterfaceData>() };
                if (!BatteryNative.SetupDiEnumDeviceInterfaces(devices, 0, in BatteryNative.BatteryClass, index, ref interfaceData))
                {
                    int error = Marshal.GetLastPInvokeError();
                    if (error == 259)
                        break;
                    return BatteryReport.Failed($"SetupDiEnumDeviceInterfaces failed: {error}");
                }

                if (TryGetPath(devices, ref interfaceData, out string? path, out BatteryReport? failure) == false)
                    return failure!;

                using var handle = BatteryNative.CreateFile(path!, 0xC0000000, 0x3, 0, 3, 0x80, 0);
                if (handle.IsInvalid)
                    return Win32Failure("CreateFileW");

                uint wait = 0;
                uint tag = 0;
                if (!BatteryNative.DeviceIoControl(handle, BatteryNative.QueryTag, &wait, sizeof(uint),
                    &tag, sizeof(uint), out uint tagBytes, 0))
                    return Win32Failure("IOCTL_BATTERY_QUERY_TAG");
                if (tagBytes != sizeof(uint))
                    return BatteryReport.Failed("IOCTL_BATTERY_QUERY_TAG failed: incomplete response");
                if (tag == 0)
                    continue;

                BatteryQueryInformation query = new() { BatteryTag = tag };
                BatteryInformation information = default;
                if (!BatteryNative.DeviceIoControl(handle, BatteryNative.QueryInformation, &query,
                    (uint)sizeof(BatteryQueryInformation), &information, (uint)sizeof(BatteryInformation),
                    out uint infoBytes, 0))
                    return Win32Failure("IOCTL_BATTERY_QUERY_INFORMATION");
                if (infoBytes != sizeof(BatteryInformation))
                    return BatteryReport.Failed("IOCTL_BATTERY_QUERY_INFORMATION failed: incomplete response");

                BatteryWaitStatus waitStatus = new() { BatteryTag = tag };
                BatteryStatus status = default;
                if (!BatteryNative.DeviceIoControl(handle, BatteryNative.QueryStatus, &waitStatus,
                    (uint)sizeof(BatteryWaitStatus), &status, (uint)sizeof(BatteryStatus),
                    out uint statusBytes, 0))
                    return Win32Failure("IOCTL_BATTERY_QUERY_STATUS");
                if (statusBytes != sizeof(BatteryStatus))
                    return BatteryReport.Failed("IOCTL_BATTERY_QUERY_STATUS failed: incomplete response");

                batteries.Add(new RawBattery(information.DesignedCapacity, information.FullChargedCapacity,
                    status.Capacity == uint.MaxValue ? null : status.Capacity,
                    information.CycleCount is > 0 and <= int.MaxValue ? (int)information.CycleCount : null,
                    status.PowerState, (information.Capabilities & 0x40000000) != 0));
            }

            return BatteryAggregator.Combine(batteries);
        }
        finally
        {
            BatteryNative.SetupDiDestroyDeviceInfoList(devices);
        }
    }

    private static bool TryGetPath(nint devices, ref DeviceInterfaceData data,
        out string? path, out BatteryReport? failure)
    {
        path = null;
        failure = null;
        BatteryNative.SetupDiGetDeviceInterfaceDetail(devices, ref data, null, 0, out uint size, 0);
        int error = Marshal.GetLastPInvokeError();
        if (error != 122 || size < 6)
        {
            failure = BatteryReport.Failed($"SetupDiGetDeviceInterfaceDetailW failed: {error}");
            return false;
        }

        nint detail = Marshal.AllocHGlobal(checked((int)size));
        try
        {
            byte* buffer = (byte*)detail;
            *(uint*)buffer = (uint)(IntPtr.Size == 8 ? 8 : 6);
            if (!BatteryNative.SetupDiGetDeviceInterfaceDetail(devices, ref data, buffer, size, out _, 0))
            {
                failure = Win32Failure("SetupDiGetDeviceInterfaceDetailW");
                return false;
            }
            path = Marshal.PtrToStringUni(detail + 4);
            if (string.IsNullOrEmpty(path))
            {
                failure = BatteryReport.Failed("SetupDiGetDeviceInterfaceDetailW failed: empty path");
                return false;
            }
            return true;
        }
        finally
        {
            Marshal.FreeHGlobal(detail);
        }
    }

    private static BatteryReport Win32Failure(string operation) =>
        BatteryReport.Failed($"{operation} failed: {Marshal.GetLastPInvokeError()}");
}

internal sealed record RawBattery(
    double Design, double Full, double? Remaining, int? Cycle,
    uint PowerState, bool Relative);

internal static class BatteryAggregator
{
    internal static BatteryReport Combine(IReadOnlyList<RawBattery> batteries)
    {
        if (batteries.Count == 0)
            return BatteryReport.NoBattery();

        double design = 0;
        double full = 0;
        double remaining = 0;
        bool allRemainingKnown = true;
        int? cycle = null;
        bool charging = false;
        bool discharging = false;
        bool allOnline = true;
        bool relative = false;

        foreach (RawBattery battery in batteries)
        {
            design += battery.Design;
            full += battery.Full;
            if (battery.Remaining is double value)
                remaining += value;
            else
                allRemainingKnown = false;
            if (battery.Cycle is > 0 && (cycle is null || battery.Cycle > cycle))
                cycle = battery.Cycle;
            charging |= (battery.PowerState & 0x4) != 0;
            discharging |= (battery.PowerState & 0x2) != 0;
            allOnline &= (battery.PowerState & 0x1) != 0;
            relative |= battery.Relative;
        }

        ChargeState state = charging ? ChargeState.Charging
            : discharging ? ChargeState.Discharging
            : allOnline ? ChargeState.Idle
            : ChargeState.Unknown;
        return BatteryReportMapper.FromRaw(design, full, allRemainingKnown ? remaining : null,
            state, true, cycle, relative);
    }
}
