using AndroidApp.Services;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace AndroidApp.ViewModels
{
    public partial class V_ViewModel : NotifyViewModelBase
    {
        [ObservableProperty] private string? lengthEdge = "";
        [ObservableProperty] private string area = "—";

        [ObservableProperty] private string pageTitle = "";
        [ObservableProperty] private IBrush pageBackground = Brushes.White;
        [ObservableProperty] private IBrush pageForeground = Brushes.Black;
        [ObservableProperty] private double pageFontSize = 16;

        [ObservableProperty] private bool isSettingsOpen;
        [ObservableProperty] private string draftTitle = "";
        [ObservableProperty] private string? draftBackground;
        [ObservableProperty] private string? draftTextColor;
        [ObservableProperty] private double draftFontSize = 16;

        public IReadOnlyList<string> BackgroundNames { get; } = AppSettings.BackgroundColors.Keys.ToList();
        public IReadOnlyList<string> TextColorNames { get; } = AppSettings.TextColors.Keys.ToList();

        public V_ViewModel()
        {
            ApplyToPage(AppSettings.Current);
        }

        [RelayCommand]
        private void CalculateArea()
        {
            var text = (LengthEdge ?? "").Trim().Replace(',', '.');

            if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var a))
            {
                ShowNotification("Ошибка ввода", "Введите длину ребра числом, например 4 или 2.5");
                return;
            }
            if (a < 0)
            {
                ShowNotification("Отрицательное значение", "Длина ребра не может быть отрицательной.");
                return;
            }
            if (a == 0)
            {
                ShowNotification("Нулевое значение", "Длина ребра должна быть больше нуля.");
                return;
            }

            Area = (6 * a * a).ToString("0.##", CultureInfo.InvariantCulture);
        }

        [RelayCommand]
        private void Clear()
        {
            LengthEdge = "";
            Area = "—";
        }

        [RelayCommand]
        private void OpenSettings()
        {
            var s = AppSettings.Current;
            DraftTitle = s.Title;
            DraftBackground = s.Background;
            DraftTextColor = s.TextColor;
            DraftFontSize = s.FontSize;
            IsSettingsOpen = true;
        }

        [RelayCommand]
        private void ApplySettings()
        {
            var s = AppSettings.Current;
            s.Title = string.IsNullOrWhiteSpace(DraftTitle) ? "Площадь поверхности куба" : DraftTitle.Trim();
            s.Background = DraftBackground ?? s.Background;
            s.TextColor = DraftTextColor ?? s.TextColor;
            s.FontSize = Math.Round(DraftFontSize);
            s.Save();

            ApplyToPage(s);
            IsSettingsOpen = false;
        }

        [RelayCommand]
        private void CloseSettings() => IsSettingsOpen = false;

        private void ApplyToPage(AppSettings s)
        {
            PageTitle = s.Title;
            PageBackground = Brush.Parse(AppSettings.BackgroundColors[s.Background]);
            PageForeground = Brush.Parse(AppSettings.TextColors[s.TextColor]);
            PageFontSize = s.FontSize;
        }
    }
}