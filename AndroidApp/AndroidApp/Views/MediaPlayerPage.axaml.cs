using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using LibVLCSharp.Shared;

namespace AndroidApp.Views;

public sealed class AudioTrack
{
    public string Name { get; }
    public string Path { get; }

    public AudioTrack(string name, string path)
    {
        Name = name;
        Path = path;
    }

    public override string ToString() => Name;
}

public partial class MediaPlayerPage : UserControl
{
    private readonly ObservableCollection<AudioTrack> _tracks = new();
    private readonly LibVLC? _libVLC;
    private readonly MediaPlayer? _mediaPlayer;
    private readonly DispatcherTimer? _timer;
    private Media? _currentMedia;
    private int _currentTrackIndex = -1;
    private bool _isSeeking;

    public ObservableCollection<AudioTrack> Tracks => _tracks;

    public MediaPlayerPage()
    {
        InitializeComponent();
        DataContext = this;
        TrackList.ItemsSource = _tracks;
        // Нативный VLC-пакет подключён только для Windows Desktop.
        // На Android его инициализация приводила к аварийному завершению приложения.
        if (OperatingSystem.IsWindows())
        {
            Core.Initialize();
            _libVLC = new LibVLC();
            _mediaPlayer = new MediaPlayer(_libVLC);
            _mediaPlayer.EndReached += MediaPlayer_EndReached;
            _mediaPlayer.EncounteredError += MediaPlayer_EncounteredError;
            _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
            _timer.Tick += UpdatePlaybackPosition;
            _timer.Start();
        }
        else
        {
            StatusText.Text = "Медиаплеер VLC пока доступен только в Windows-версии приложения.";
            PlayPauseButton.IsEnabled = false;
        }
    }

    private async void AddTracks_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var storage = TopLevel.GetTopLevel(this)?.StorageProvider;
        if (storage == null) return;

        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выберите аудиофайлы",
            AllowMultiple = true,
            FileTypeFilter =
            [
                new FilePickerFileType("Аудиофайлы")
                {
                    Patterns = ["*.mp3", "*.wav", "*.flac", "*.ogg", "*.m4a", "*.aac"]
                }
            ]
        });

        if (_mediaPlayer == null || _libVLC == null)
        {
            StatusText.Text = "Воспроизведение доступно только в Windows-версии приложения.";
            return;
        }

        foreach (var file in files)
        {
            var path = file.Path.LocalPath;
            if (!string.IsNullOrWhiteSpace(path) &&
                !_tracks.Any(track => string.Equals(track.Path, path, StringComparison.OrdinalIgnoreCase)))
                _tracks.Add(new AudioTrack(Path.GetFileNameWithoutExtension(path), path));
        }

        if (_currentTrackIndex < 0 && _tracks.Count > 0)
            TrackList.SelectedIndex = 0;

        StatusText.Text = $"В списке треков: {_tracks.Count}";
    }

    private void TrackList_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (TrackList.SelectedItem is AudioTrack track)
            PlayTrack(_tracks.IndexOf(track));
    }

    private void PlayTrack(int index)
    {
        if (_mediaPlayer == null || _libVLC == null) return;
        if (index < 0 || index >= _tracks.Count) return;

        try
        {
            _mediaPlayer.Stop();
            _currentMedia?.Dispose();
            _currentTrackIndex = index;
            var track = _tracks[index];
            _currentMedia = new Media(_libVLC, track.Path, FromType.FromPath);

            if (!_mediaPlayer.Play(_currentMedia))
            {
                StatusText.Text = "Не удалось запустить воспроизведение.";
                return;
            }

            CurrentTrackText.Text = track.Name;
            PlayPauseButton.Content = "Пауза";
            StatusText.Text = "Воспроизведение";
            SeekSlider.Value = 0;
            CurrentTimeText.Text = "00:00";
            DurationText.Text = "00:00";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Ошибка воспроизведения: {ex.Message}";
        }
    }

    private void PlayPause_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_mediaPlayer == null)
        {
            StatusText.Text = "Медиаплеер VLC пока доступен только в Windows-версии приложения.";
            return;
        }

        if (_currentMedia == null)
        {
            if (_tracks.Count > 0) PlayTrack(Math.Max(0, _currentTrackIndex));
            else StatusText.Text = "Сначала добавьте аудиофайлы.";
            return;
        }

        if (_mediaPlayer.IsPlaying)
        {
            _mediaPlayer.Pause();
            PlayPauseButton.Content = "Продолжить";
            StatusText.Text = "Пауза";
        }
        else
        {
            _mediaPlayer.Play();
            PlayPauseButton.Content = "Пауза";
            StatusText.Text = "Воспроизведение";
        }
    }

    private void Next_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_mediaPlayer == null) return;
        if (_currentTrackIndex < _tracks.Count - 1)
            TrackList.SelectedIndex = _currentTrackIndex + 1;
    }

    private void Previous_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (_mediaPlayer == null) return;
        if (_currentTrackIndex > 0)
            TrackList.SelectedIndex = _currentTrackIndex - 1;
    }

    private void SeekSlider_PointerPressed(object? sender, PointerPressedEventArgs e) => _isSeeking = true;

    private void SeekSlider_PointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        _isSeeking = false;
        if (_currentMedia != null && _mediaPlayer != null && _mediaPlayer.Length > 0)
            _mediaPlayer.Time = (long)SeekSlider.Value;
    }

    private void UpdatePlaybackPosition(object? sender, EventArgs e)
    {
        if (_currentMedia == null || _mediaPlayer == null || _isSeeking) return;
        var duration = _mediaPlayer.Length;
        if (duration <= 0) return;

        SeekSlider.Maximum = duration;
        SeekSlider.Value = Math.Clamp(_mediaPlayer.Time, 0, duration);
        CurrentTimeText.Text = FormatTime(_mediaPlayer.Time);
        DurationText.Text = FormatTime(duration);
    }

    private void MediaPlayer_EndReached(object? sender, EventArgs e)
    {
        Dispatcher.UIThread.Post(() =>
        {
            if (_mediaPlayer == null) return;
            if (_currentTrackIndex < _tracks.Count - 1)
                TrackList.SelectedIndex = _currentTrackIndex + 1;
            else
            {
                PlayPauseButton.Content = "Воспроизвести";
                StatusText.Text = "Воспроизведение завершено.";
            }
        });
    }

    private void MediaPlayer_EncounteredError(object? sender, EventArgs e)
    {
        Dispatcher.UIThread.Post(() => StatusText.Text = "Не удалось прочитать аудиофайл.");
    }

    private static string FormatTime(long milliseconds)
    {
        var time = TimeSpan.FromMilliseconds(Math.Max(0, milliseconds));
        return time.TotalHours >= 1 ? time.ToString(@"h\:mm\:ss") : time.ToString(@"mm\:ss");
    }
}
