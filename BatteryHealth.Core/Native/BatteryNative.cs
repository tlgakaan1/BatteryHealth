using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace BatteryHealth.Core.Native;

internal static unsafe partial class BatteryNative
{
    internal const uint QueryTag = 0x294040;
    internal const uint QueryInformation = 0x294044;
    internal const uint QueryStatus = 0x29404C;
    internal static readonly Guid BatteryClass = new("72631E54-78A4-11D0-BCF7-00AA00B7B32A");

    [LibraryImport("setupapi.dll", EntryPoint = "SetupDiGetClassDevsW", SetLastError = true)]
    internal static partial nint SetupDiGetClassDevs(in Guid classGuid, nint enumerator, nint parent, uint flags);

    [LibraryImport("setupapi.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool SetupDiEnumDeviceInterfaces(nint deviceInfoSet, nint deviceInfoData, in Guid interfaceClassGuid, uint memberIndex, ref DeviceInterfaceData data);

    [LibraryImport("setupapi.dll", EntryPoint = "SetupDiGetDeviceInterfaceDetailW", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool SetupDiGetDeviceInterfaceDetail(nint deviceInfoSet, ref DeviceInterfaceData data, byte* detail, uint detailSize, out uint requiredSize, nint deviceInfoData);

    [LibraryImport("setupapi.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool SetupDiDestroyDeviceInfoList(nint deviceInfoSet);

    [LibraryImport("kernel32.dll", EntryPoint = "CreateFileW", StringMarshalling = StringMarshalling.Utf16, SetLastError = true)]
    internal static partial SafeFileHandle CreateFile(string path, uint access, uint share, nint security, uint disposition, uint flags, nint template);

    [LibraryImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static partial bool DeviceIoControl(SafeFileHandle handle, uint code, void* input, uint inputSize, void* output, uint outputSize, out uint bytesReturned, nint overlapped);
}

[StructLayout(LayoutKind.Sequential)]
internal struct DeviceInterfaceData
{
    public uint Size;
    public Guid InterfaceClassGuid;
    public uint Flags;
    public nint Reserved;
}

[StructLayout(LayoutKind.Sequential)]
internal struct BatteryQueryInformation
{
    public uint BatteryTag;
    public int InformationLevel;
    public int AtRate;
}

[StructLayout(LayoutKind.Sequential)]
internal struct BatteryInformation
{
    public uint Capabilities;
    public byte Technology;
    public byte Reserved0;
    public byte Reserved1;
    public byte Reserved2;
    public uint Chemistry;
    public uint DesignedCapacity;
    public uint FullChargedCapacity;
    public uint DefaultAlert1;
    public uint DefaultAlert2;
    public uint CriticalBias;
    public uint CycleCount;
}

[StructLayout(LayoutKind.Sequential)]
internal struct BatteryWaitStatus
{
    public uint BatteryTag;
    public uint Timeout;
    public uint PowerState;
    public uint LowCapacity;
    public uint HighCapacity;
}

[StructLayout(LayoutKind.Sequential)]
internal struct BatteryStatus
{
    public uint PowerState;
    public uint Capacity;
    public uint Voltage;
    public int Rate;
}
