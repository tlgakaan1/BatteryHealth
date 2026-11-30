namespace BatteryHealth.Core;

public sealed record BatteryReport(
    ReadStatus Status,
    double DesignCapacity,
    double FullChargeCapacity,
    double? RemainingCapacity,
    int? CycleCount,
    ChargeState State,
    string? ErrorMessage = null,
    bool CapacityIsRelative = false)
{
    public double HealthPercent => HealthCalculator.Calculate(DesignCapacity, FullChargeCapacity);
    public HealthLevel Level => HealthCalculator.GetLevel(HealthPercent);

    public static BatteryReport NoBattery() => new(ReadStatus.NoBattery, 0, 0, null, null, ChargeState.Unknown);

    public static BatteryReport Failed(string message) => new(ReadStatus.Error, 0, 0, null, null, ChargeState.Unknown, message);
}
