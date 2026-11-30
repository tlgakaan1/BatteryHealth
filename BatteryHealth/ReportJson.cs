using System.Text.Json;
using System.Text.Json.Serialization;
using BatteryHealth.Core;

public static class ReportJson
{
    public static string Serialize(BatteryReport report) => JsonSerializer.Serialize(
        new ReportJsonPayload(
            report.Status,
            report.DesignCapacity,
            report.FullChargeCapacity,
            report.RemainingCapacity,
            Math.Round(report.HealthPercent, 1),
            report.Level,
            report.CycleCount,
            report.State,
            report.ErrorMessage,
            report.CapacityIsRelative),
        ReportJsonContext.Default.ReportJsonPayload);
}

internal sealed record ReportJsonPayload(
    ReadStatus Status,
    double DesignCapacityMWh,
    double FullChargeCapacityMWh,
    double? RemainingCapacityMWh,
    double HealthPercent,
    HealthLevel Level,
    int? CycleCount,
    ChargeState State,
    string? ErrorMessage,
    bool CapacityIsRelative);

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    WriteIndented = true, UseStringEnumConverter = true)]
[JsonSerializable(typeof(ReportJsonPayload))]
internal partial class ReportJsonContext : JsonSerializerContext;
