using BatteryHealth.Core;

public sealed class ReportPrinter(LanguageService language)
{
    public void Print(BatteryReport report)
    {
        if (report.Status == ReadStatus.NoBattery)
        {
            PrintError(language.GetText("ErrorNoBattery"));
            return;
        }

        if (report.Status == ReadStatus.Error)
        {
            PrintError(language.GetText("ErrorRead") + report.ErrorMessage);
            return;
        }

        Console.WriteLine("===========================================");
        string unit = report.CapacityIsRelative ? string.Empty : " mWh";
        Console.WriteLine($"{language.GetText("DesignCapacity")}: {report.DesignCapacity.ToString("N0", language.Culture)}{unit}");
        Console.WriteLine($"{language.GetText("FullCapacity")}: {report.FullChargeCapacity.ToString("N0", language.Culture)}{unit}");
        Console.Write(language.GetText("BatteryHealth"));
        Console.ForegroundColor = report.Level switch
        {
            HealthLevel.Good => ConsoleColor.Green,
            HealthLevel.Fair => ConsoleColor.Yellow,
            _ => ConsoleColor.Red
        };
        Console.WriteLine(language.FormatPercent(report.HealthPercent, 1));
        Console.ResetColor();

        if (report.CycleCount is int cycleCount)
            Console.WriteLine($"{language.GetText("CycleCount")}{cycleCount.ToString("N0", language.Culture)}");

        string stateKey = report.State switch
        {
            ChargeState.Charging => "StateCharging",
            ChargeState.Discharging => "StateDischarging",
            ChargeState.Idle => "StateIdle",
            _ => "StateUnknown"
        };
        Console.WriteLine(language.GetText("State") + language.GetText(stateKey));
        Console.WriteLine("===========================================\n");
    }

    private static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}
