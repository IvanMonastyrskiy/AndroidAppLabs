using System;
using Avalonia.Controls;
using Avalonia.Platform.Storage;

#if ANDROID
using Android.Media;
#endif

namespace AndroidApp.Views;

public partial class MediaPlayerPage : UserControl
{
    private IStorageFile? _selectedFile;

#if ANDROID
    private MediaPlayer? _mediaPlayer;
    private bool _isPrepared;
#endif

    public MediaPlayerPage()
    {
        InitializeComponent();

#if !ANDROID
        StatusText.Text = "Воспроизведение доступно в Android-версии приложения.";
#endif
    }

    private async void ChooseAudio_Click(
        object? sender,
        Avalonia.Interactivity.RoutedEventArgs e)
    {
        var storage = TopLevel.GetTopLevel(this)?.StorageProvider;
        if (storage == null)
        {
            StatusText.Text = "Не удалось открыть хранилище файлов.";
            return;
        }

        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выберите аудиофайл",
            AllowMultiple = false,
            FileTypeFilter =
            [
                new FilePickerFileType("Аудиофайлы")
                {
                    Patterns = ["*.mp3", "*.wav", "*.ogg", "*.m4a", "*.aac", "*.flac"]
                }
            ]
        });

        if (files.Count == 0)
            return;

        _selectedFile = files[0];
        SelectedFileText.Text = _selectedFile.Name;
        PlayPauseButton.IsEnabled = true;

#if ANDROID
        StopAndReleasePlayer();
        StatusText.Text = "Файл выбран. Нажмите «Воспроизвести».";
#else
        StatusText.Text = "Для воспроизведения запустите Android-версию приложения.";
#endif
    }

    private void PlayPause_Click(
        object? sender,
        Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_selectedFile == null)
        {
            StatusText.Text = "Сначала выберите аудиофайл.";
            return;
        }

#if ANDROID
        try
        {
            if (_mediaPlayer == null)
            {
                _mediaPlayer = new MediaPlayer();

                // Storage Picker на Android возвращает URI выбранного документа.
                var audioUri = Android.Net.Uri.Parse(_selectedFile.Path.ToString());
                _mediaPlayer.SetDataSource(Android.App.Application.Context, audioUri);
                _mediaPlayer.Prepare();

                _isPrepared = true;
                _mediaPlayer.Start();

                PlayPauseButton.Content = "Пауза";
                StatusText.Text = "Воспроизведение";
                return;
            }

            if (!_isPrepared)
                return;

            if (_mediaPlayer.IsPlaying)
            {
                _mediaPlayer.Pause();
                PlayPauseButton.Content = "Воспроизвести";
                StatusText.Text = "Пауза";
            }
            else
            {
                _mediaPlayer.Start();
                PlayPauseButton.Content = "Пауза";
                StatusText.Text = "Воспроизведение";
            }
        }
        catch (Exception ex)
        {
            StopAndReleasePlayer();
            PlayPauseButton.Content = "Воспроизвести";
            StatusText.Text = $"Не удалось воспроизвести файл: {ex.Message}";
        }
#else
        StatusText.Text = "Воспроизведение доступно только на Android.";
#endif
    }

#if ANDROID
    private void StopAndReleasePlayer()
    {
        if (_mediaPlayer != null)
        {
            try
            {
                _mediaPlayer.Stop();
            }
            catch
            {
                // Проигрыватель мог ещё не перейти в состояние воспроизведения.
            }

            _mediaPlayer.Release();
            _mediaPlayer.Dispose();
            _mediaPlayer = null;
        }

        _isPrepared = false;
        PlayPauseButton.Content = "Воспроизвести";
    }
#endif
}