using System;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using AndroidApp.Services;

namespace AndroidApp.Views;

public partial class FilesPage : UserControl
{
    private static readonly FilePickerFileType TextFileType = new("Текстовые файлы")
    {
        Patterns = ["*.txt"]
    };

    public FilesPage()
    {
        InitializeComponent();
    }

    private async void SaveButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var storage = TopLevel.GetTopLevel(this)?.StorageProvider;
        if (storage == null)
            return;

        try
        {
            var file = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Сохранить текстовый файл",
                SuggestedFileName = "example.txt",
                DefaultExtension = "txt",
                FileTypeChoices = [TextFileType]
            });

            if (file == null)
                return;

            await FileHelper.WriteToFileAsync(file, InputTextBox.Text ?? string.Empty);
            InputTextBox.Text = string.Empty;
            StatusText.Text = $"Файл сохранён: {file.Name}";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Ошибка сохранения: {ex.Message}";
        }
    }

    private async void LoadButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var storage = TopLevel.GetTopLevel(this)?.StorageProvider;
        if (storage == null)
            return;

        try
        {
            var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
            {
                Title = "Выберите текстовый файл",
                AllowMultiple = false,
                FileTypeFilter = [TextFileType]
            });

            if (files.Count == 0)
                return;

            LoadedTextBox.Text = await FileHelper.ReadFromFileAsync(files[0]);
            StatusText.Text = $"Файл загружен: {files[0].Name}";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Ошибка чтения: {ex.Message}";
        }
    }
}
