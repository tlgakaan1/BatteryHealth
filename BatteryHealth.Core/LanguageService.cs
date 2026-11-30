using System.Globalization;

namespace BatteryHealth.Core
{
    public class LanguageService
    {
        public LanguageService() => CurrentLanguage = DetectSystemLanguage(CultureInfo.CurrentUICulture);

        public Language CurrentLanguage { get; set; }

        public CultureInfo Culture => CultureInfo.GetCultureInfo(CurrentLanguage == Language.TR ? "tr-TR" : "en-US");

        public static Language DetectSystemLanguage(CultureInfo culture) =>
            culture.TwoLetterISOLanguageName == "tr" ? Language.TR : Language.EN;

        public string FormatPercent(double value, int decimals)
        {
            string formatted = Math.Round(value, decimals).ToString($"N{decimals}", Culture);
            return CurrentLanguage == Language.TR ? $"%{formatted}" : $"{formatted}%";
        }

        public string FormatNumber(double value) => value.ToString("N0", Culture);

        public string GetText(string key)
        {
            if (CurrentLanguage == Language.TR)
            {
                return key switch
                {
                    "HealthLabel" => "Pil sağlığı",
                    "Calculating" => "Hesaplanıyor…",
                    "LevelGood" => "İyi",
                    "LevelFair" => "Orta",
                    "LevelPoor" => "Zayıf",
                    "DesignShort" => "Tasarım",
                    "FullShort" => "Tam şarj",
                    "NoBatteryShort" => "Bu cihazda pil bulunamadı",
                    "ReadErrorShort" => "Pil verileri okunamadı",
                    "Welcome" => "Windows Battery Health aracına hoş geldiniz!",
                    "HelpHint" => "Yardım için /help, dil değiştirmek için /lang tr veya /lang en yazabilirsiniz.",
                    "ExitHint" => "Çıkış yapmak için /exit yazabilirsiniz.",
                    "Prompt" => "> ",
                    "ReadingData" => "\nWindows pil verileri okunuyor...",
                    "ErrorNoBattery" => "Bu cihazda pil bulunamadı.\n",
                    "ErrorRead" => "Hata: Pil verileri okunamadı: ",
                    "DesignCapacity" => "Fabrika Tasarım Kapasitesi ",
                    "FullCapacity" => "Mevcut Tam Şarj Kapasitesi ",
                    "BatteryHealth" => "PİL SAĞLIĞI                : ",
                    "CycleCount" => "Şarj Döngüsü               : ",
                    "State" => "Durum                      : ",
                    "StateCharging" => "Şarj oluyor",
                    "StateDischarging" => "Pilde",
                    "StateIdle" => "Beklemede",
                    "StateUnknown" => "Bilinmiyor",
                    "InvalidArg" => "Geçersiz argüman: ",
                    "Usage" => "Kullanım: batteryhealth [--lang tr|en] [-i|--interactive|--json|-h|--help]\n  (argümansız)       Pil raporunu bir kez gösterir\n  -i, --interactive Etkileşimli menüyü açar\n  --lang tr|en      Çıktı dilini seçer (varsayılan: sistem dili)\n  --json            Raporu JSON olarak gösterir\n  -h, --help        Bu yardım metnini gösterir\nÇıkış kodları: 0 başarılı, 1 pil yok, 2 okuma hatası, 3 geçersiz argüman.",
                    "Exiting" => "Programdan çıkılıyor. İyi günler!",
                    "InvalidCmd" => "Geçersiz bir komut girdiniz. Komutları görmek için /help yazabilirsiniz.",
                    "HelpTitle" => "Kullanılabilir komutlar:",
                    "HelpStart" => "  /start   - Pil durumu hesaplar",
                    "HelpLang" => "  /lang    - Dili değiştirir (/lang tr veya /lang en)",
                    "HelpClear" => "  /clear   - Ekranı temizler",
                    "HelpExit" => "  /exit    - Programdan çıkar",
                    "LangSuccess" => "Dil Türkçe olarak ayarlandı.\n",
                    "null" => "lütfen bir giriş komut kullanın",
                    _ => key
                };
            }
            else
            {
                return key switch
                {
                    "HealthLabel" => "Battery health",
                    "Calculating" => "Calculating…",
                    "LevelGood" => "Good",
                    "LevelFair" => "Fair",
                    "LevelPoor" => "Poor",
                    "DesignShort" => "Design",
                    "FullShort" => "Full charge",
                    "NoBatteryShort" => "No battery found",
                    "ReadErrorShort" => "Could not read battery data",
                    "Welcome" => "Welcome to Windows Battery Health tool!",
                    "HelpHint" => "Type /help for assistance, /lang tr or /lang en to change language.",
                    "ExitHint" => "Type /exit to leave the program.",
                    "Prompt" => "> ",
                    "ReadingData" => "\nReading Windows battery data...",
                    "ErrorNoBattery" => "No battery found on this device.\n",
                    "ErrorRead" => "Error: Could not read battery data: ",
                    "DesignCapacity" => "Factory Design Capacity    ",
                    "FullCapacity" => "Current Full Charge Cap.   ",
                    "BatteryHealth" => "BATTERY HEALTH             : ",
                    "CycleCount" => "Charge Cycles              : ",
                    "State" => "State                      : ",
                    "StateCharging" => "Charging",
                    "StateDischarging" => "On battery",
                    "StateIdle" => "Idle",
                    "StateUnknown" => "Unknown",
                    "InvalidArg" => "Invalid argument: ",
                    "Usage" => "Usage: batteryhealth [--lang tr|en] [-i|--interactive|--json|-h|--help]\n  (no arguments)    Show the battery report once\n  -i, --interactive Open the interactive menu\n  --lang tr|en      Select output language (default: system language)\n  --json            Print the report as JSON\n  -h, --help        Show this help text\nExit codes: 0 success, 1 no battery, 2 read error, 3 invalid argument.",
                    "Exiting" => "Exiting application. Have a nice day!",
                    "InvalidCmd" => "Invalid command. Type /help to see available commands.",
                    "HelpTitle" => "Available commands:",
                    "HelpStart" => "  /start   - Calculates battery health",
                    "HelpLang" => "  /lang    - Changes language (/lang tr or /lang en)",
                    "HelpClear" => "  /clear   - Clears the console screen",
                    "HelpExit" => "  /exit    - Exits the application",
                    "LangSuccess" => "Language set to English.\n",
                    "null" => "please use an input command",
                    _ => key
                };
                
            }
        }
    }
}

