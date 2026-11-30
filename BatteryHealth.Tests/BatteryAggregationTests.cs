using BatteryHealth.Core;

namespace BatteryHealth.Tests;

public class BatteryAggregationTests
{
    [Fact]
    public void SingleBattery_PreservesValues()
    {
        BatteryReport report = BatteryAggregator.Combine([new RawBattery(60000, 53240, 30000, 576, 0x2, false)]);
        Assert.Equal(ReadStatus.Ok, report.Status);
        Assert.Equal(60000, report.DesignCapacity);
        Assert.Equal(53240, report.FullChargeCapacity);
        Assert.Equal(30000, report.RemainingCapacity);
        Assert.Equal(ChargeState.Discharging, report.State);
    }

    [Fact]
    public void TwoBatteries_SumCapacitiesAndUseMaximumCycle()
    {
        BatteryReport report = BatteryAggregator.Combine([
            new RawBattery(30000, 25000, 12000, 100, 0x1, false),
            new RawBattery(40000, 35000, 18000, 200, 0x1, false)
        ]);
        Assert.Equal(70000, report.DesignCapacity);
        Assert.Equal(60000, report.FullChargeCapacity);
        Assert.Equal(30000, report.RemainingCapacity);
        Assert.Equal(200, report.CycleCount);
        Assert.Equal(ChargeState.Idle, report.State);
    }

    [Fact]
    public void AnyCharging_TakesPriority()
    {
        BatteryReport report = BatteryAggregator.Combine([
            new RawBattery(30000, 25000, null, null, 0x2, false),
            new RawBattery(30000, 25000, null, null, 0x4, false)
        ]);
        Assert.Equal(ChargeState.Charging, report.State);
    }

    [Fact]
    public void EmptyList_ReturnsNoBattery() =>
        Assert.Equal(ReadStatus.NoBattery, BatteryAggregator.Combine([]).Status);

    [Fact]
    public void AnyRelativeBattery_SetsRelativeFlag()
    {
        BatteryReport report = BatteryAggregator.Combine([
            new RawBattery(100, 80, 50, null, 0, false),
            new RawBattery(100, 90, 60, null, 0, true)
        ]);
        Assert.True(report.CapacityIsRelative);
    }
}
