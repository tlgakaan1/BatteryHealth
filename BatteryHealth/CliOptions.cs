using BatteryHealth.Core;

public enum CliMode { Once, Interactive, Json, Help }

public sealed record CliOptions(CliMode Mode, Language? Language, string? Error)
{
    public static CliOptions Parse(string[] args)
    {
        CliMode mode = CliMode.Once;
        Language? language = null;
        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i];
            switch (arg.ToLowerInvariant())
            {
                case "-i":
                case "--interactive":
                    if (mode != CliMode.Once) return new(mode, language, arg);
                    mode = CliMode.Interactive;
                    break;
                case "--json":
                    if (mode != CliMode.Once) return new(mode, language, arg);
                    mode = CliMode.Json;
                    break;
                case "-h":
                case "--help":
                    if (mode != CliMode.Once) return new(mode, language, arg);
                    mode = CliMode.Help;
                    break;
                case "--lang":
                    if (++i >= args.Length) return new(mode, language, arg);
                    language = args[i].ToLowerInvariant() switch
                    {
                        "tr" => BatteryHealth.Core.Language.TR,
                        "en" => BatteryHealth.Core.Language.EN,
                        _ => null
                    };
                    if (language is null) return new(mode, language, args[i]);
                    break;
                default:
                    return new(mode, language, arg);
            }
        }
        return new(mode, language, null);
    }
}
