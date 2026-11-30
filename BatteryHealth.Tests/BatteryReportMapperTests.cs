using BatteryHealth.Core;

namespace BatteryHealth.Tests;

public class BatteryReportMapperTests
{
    [Fact]
    public void FromRaw_ValidValues_ReturnsOkReport()
    {
        var report = BatteryReportMapper.FromRaw(50000, 40000, 20000, ChargeState.Discharging, true, null);

        Assert.Equal(ReadStatus.Ok, report.Status);
        Assert.Equal(80, report.HealthPercent);
        Assert.Equal(20000, report.RemainingCapacity);
        Assert.Equal(ChargeState.Discharging, report.State);
    }

    [Fact]
    public void FromRaw_NullDesign_ReturnsNoBattery()
    {
        var report = BatteryReportMapper.FromRaw(null, 40000, null, ChargeState.Unknown, true, null);

        Assert.Equal(ReadStatus.NoBattery, report.Status);
    }

    [Fact]
    public void FromRaw_BatteryAbsent_ReturnsNoBattery()
    {
        var report = BatteryReportMapper.FromRaw(50000, 40000, null, ChargeState.Unknown, false, null);

        Assert.Equal(ReadStatus.NoBattery, report.Status);
    }

    [Theory]
    [InlineData(0, null)]
    [InlineData(576, 576)]
    public void FromRaw_NormalizesCycleCount(int input, int? expected)
    {
        var report = BatteryReportMapper.FromRaw(50000, 40000, null, ChargeState.Idle, true, input);

        Assert.Equal(expected, report.CycleCount);
    }

    [Fact]
    public void Reader_ReturnedReport_HasExpectedLevel()
    {
        IBatteryReader reader = new FakeBatteryReader();

        Assert.Equal(HealthLevel.Fair, reader.Read().Level);
    }

    private sealed class FakeBatteryReader : IBatteryReader
    {
        public BatteryReport Read() =>
            BatteryReportMapper.FromRaw(50000, 35000, null, ChargeState.Idle, true, null);
    }
}
