using BatteryHealth.Core;

internal class Program
{
    private static int Main(string[] args)
    {
        CliOptions options = CliOptions.Parse(args);
        LanguageService language = new();
        if (options.Language is Language selectedLanguage)
            language.CurrentLanguage = selectedLanguage;

        if (options.Error is not null)
        {
            Console.Error.WriteLine(language.GetText("InvalidArg") + options.Error);
            Console.Error.WriteLine(language.GetText("Usage"));
            return 3;
        }

        if (options.Mode == CliMode.Help)
        {
            Console.WriteLine(language.GetText("Usage"));
            return 0;
        }

        if (options.Mode == CliMode.Interactive)
            return RunInteractive(language);

        IBatteryReader reader = new WindowsBatteryReader();
        if (options.Mode == CliMode.Json)
        {
            BatteryReport jsonReport = reader.Read();
            Console.WriteLine(ReportJson.Serialize(jsonReport));
            return ExitCode(jsonReport);
        }

        ReportPrinter printer = new(language);
        Console.WriteLine(language.GetText("ReadingData"));
        BatteryReport report = reader.Read();
        printer.Print(report);
        return ExitCode(report);
    }

    private static int ExitCode(BatteryReport report) => report.Status switch
    {
        ReadStatus.Ok => 0,
        ReadStatus.NoBattery => 1,
        _ => 2
    };

    private static int RunInteractive(LanguageService language)
    {
        ReportPrinter printer = new(language);
        IBatteryReader reader = new WindowsBatteryReader();

        Console.WriteLine(language.GetText("Welcome"));
        Console.WriteLine(language.GetText("HelpHint"));
        Console.WriteLine(language.GetText("ExitHint"));
        Console.WriteLine("-------------------------------------------");

        while (true)
        {
            Console.Write("> ");
            string command = (Console.ReadLine() ?? string.Empty).Trim().ToLowerInvariant();
            if (command.Length == 0)
            {
                Console.WriteLine(language.GetText("null"));
                continue;
            }

            switch (command)
            {
                case "/start":
                    Console.WriteLine(language.GetText("ReadingData"));
                    printer.Print(reader.Read());
                    break;
                case "/lang tr":
                    language.CurrentLanguage = Language.TR;
                    PrintLanguageSuccess(language);
                    break;
                case "/lang en":
                    language.CurrentLanguage = Language.EN;
                    PrintLanguageSuccess(language);
                    break;
                case "/lang":
                    Console.WriteLine(language.GetText("HelpLang"));
                    break;
                case "/help":
                    Console.WriteLine(language.GetText("HelpTitle"));
                    Console.WriteLine(language.GetText("HelpStart"));
                    Console.WriteLine(language.GetText("HelpLang"));
                    Console.WriteLine(language.GetText("HelpClear"));
                    Console.WriteLine(language.GetText("HelpExit"));
                    break;
                case "/clear":
                    Console.Clear();
                    break;
                case "/exit":
                    Console.WriteLine(language.GetText("Exiting"));
                    return 0;
                default:
                    Console.WriteLine(language.GetText("InvalidCmd"));
                    break;
            }
        }
    }

    private static void PrintLanguageSuccess(LanguageService language)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(language.GetText("LangSuccess"));
        Console.ResetColor();
    }
}
