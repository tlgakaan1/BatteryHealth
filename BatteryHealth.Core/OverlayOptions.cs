namespace BatteryHealth.Core;

public sealed record OverlayOptions(int Duration, Language? Language)
{
    public static OverlayOptions Parse(string[] args)
    {
        int duration = 4;
        Language? language = null;
        for (int i = 0; i < args.Length; i++)
        {
            if (args[i].Equals("--duration", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            {
                if (int.TryParse(args[++i], out int value) && value is >= 2 and <= 10)
                    duration = value;
            }
            else if (args[i].Equals("--lang", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length)
            {
                string value = args[++i];
                if (value.Equals("tr", StringComparison.OrdinalIgnoreCase)) language = Core.Language.TR;
                if (value.Equals("en", StringComparison.OrdinalIgnoreCase)) language = Core.Language.EN;
            }
        }
        return new(duration, language);
    }
}
