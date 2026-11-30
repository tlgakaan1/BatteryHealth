using System.Text.Json;
using BatteryHealth.Core;

namespace BatteryHealth.Tests;

public class ReportJsonTests
{
    [Fact]
    public void OkReport_HasExpectedFields()
    {
        var report = new BatteryReport(ReadStatus.Ok, 60000, 53240, 30830, 576, ChargeState.Discharging);
        using JsonDocument json = JsonDocument.Parse(ReportJson.Serialize(report));
        JsonElement root = json.RootElement;

        Assert.Equal("Ok", root.GetProperty("status").GetString());
        Assert.Equal(88.7, root.GetProperty("healthPercent").GetDouble());
        Assert.Equal("Good", root.GetProperty("level").GetString());
        Assert.Equal(576, root.GetProperty("cycleCount").GetInt32());
        Assert.False(root.GetProperty("capacityIsRelative").GetBoolean());
    }

    [Fact]
    public void RelativeReport_HasRelativeFlag()
    {
        var report = new BatteryReport(ReadStatus.Ok, 100, 80, 50, null, ChargeState.Idle, CapacityIsRelative: true);
        using JsonDocument json = JsonDocument.Parse(ReportJson.Serialize(report));
        Assert.True(json.RootElement.GetProperty("capacityIsRelative").GetBoolean());
    }

    [Fact]
    public void NoBatteryReport_HasNoBatteryStatus()
    {
        using JsonDocument json = JsonDocument.Parse(ReportJson.Serialize(BatteryReport.NoBattery()));
        Assert.Equal("NoBattery", json.RootElement.GetProperty("status").GetString());
    }
}
