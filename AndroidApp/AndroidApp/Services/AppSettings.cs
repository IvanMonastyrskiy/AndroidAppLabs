using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.IO;

namespace AndroidApp.Services
{
    public class AppSettings
    {
        public static readonly Dictionary<string, string> BackgroundColors = new()
        {
            ["Белый"] = "#FFFFFF",
            ["Светло-серый"] = "#ECEFF1",
            ["Голубой"] = "#DCEBFF",
            ["Светло-зелёный"] = "#E2F3E2",
            ["Тёмный"] = "#263238"
        };

        public static readonly Dictionary<string, string> TextColors = new()
        {
            ["Чёрный"] = "#000000",
            ["Белый"] = "#FFFFFF",
            ["Синий"] = "#0D47A1",
            ["Зелёный"] = "#1B5E20"
        };

        public string Title { get; set; } = "Площадь поверхности куба";
        public string Background { get; set; } = "Белый";
        public string TextColor { get; set; } = "Чёрный";
        public double FontSize { get; set; } = 16;

        private static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "calc_settings.txt");
        public static AppSettings Current { get; } = Load();

        private static AppSettings Load()
        {
            var s = new AppSettings();
            try
            {
                if (!File.Exists(FilePath)) return s;
                foreach (var line in File.ReadAllLines(FilePath))
                {
                    int i = line.IndexOf('=');
                    if (i <= 0) continue;
                    string key = line[..i], val = line[(i + 1)..];
                    switch (key)
                    {
                        case "Title":
                            if (!string.IsNullOrWhiteSpace(val)) s.Title = val;
                            break;
                        case "Background":
                            if (BackgroundColors.ContainsKey(val)) s.Background = val;
                            break;
                        case "TextColor":
                            if (TextColors.ContainsKey(val)) s.TextColor = val;
                            break;
                        case "FontSize":
                            if (double.TryParse(val, NumberStyles.Float, CultureInfo.InvariantCulture, out var f))
                                s.FontSize = Math.Clamp(f, 12, 30);
                            break;
                    }
                }
            }
            catch {}
            return s;
        }

        public void Save()
        {
            try
            {
                File.WriteAllLines(FilePath, new[]
                {
                    $"Title={Title}",
                    $"Background={Background}",
                    $"TextColor={TextColor}",
                    $"FontSize={FontSize.ToString(CultureInfo.InvariantCulture)}"
                });
            }
            catch { }
        }
    }
}
