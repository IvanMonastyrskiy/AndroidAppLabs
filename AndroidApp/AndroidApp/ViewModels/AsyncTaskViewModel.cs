using AndroidApp.ViewModels;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace AndroidApp.ViewModels;

public partial class AsyncTaskViewModel : NotifyViewModelBase
{
    [ObservableProperty] private bool isRunning;
    [ObservableProperty] private int progress;
    [ObservableProperty] private string status = "Нажмите кнопку, чтобы запустить фоновую задачу.";
    [ObservableProperty] private string result = "Результат отсутствует.";

    private CancellationTokenSource? _cancellationTokenSource;

    [RelayCommand]
    private async Task StartTaskAsync()
    {
        if (IsRunning)
            return;

        _cancellationTokenSource = new CancellationTokenSource();
        var token = _cancellationTokenSource.Token;

        IsRunning = true;
        Progress = 0;
        Result = "Задача выполняется...";
        int executionTime = Random.Shared.Next(2000, 8001);

        try
        {
            Status = $"Фоновая задача запущена. Случайное время выполнения: {executionTime / 1000.0:0.0} сек.";

            // Имитируем несколько этапов фоновой работы.
            // Task.Delay не блокирует UI-поток, поэтому интерфейс остаётся отзывчивым.
            const int steps = 100;
            int delay = Math.Max(1, executionTime / steps);

            for (int i = 1; i <= steps; i++)
            {
                await Task.Delay(delay, token);
                Progress = i;
                Status = $"Выполнение задачи: {Progress}%";
            }

            Result = $"Задача успешно завершена. Время выполнения: {executionTime / 1000.0:0.0} сек.";
            Status = "Работа завершена.";
        }
        catch (OperationCanceledException)
        {
            Status = "Выполнение задачи отменено.";
            Result = "Задача не была завершена.";
        }
        finally
        {
            IsRunning = false;
            _cancellationTokenSource.Dispose();
            _cancellationTokenSource = null;
        }
    }

    [RelayCommand]
    private void CancelTask()
    {
        _cancellationTokenSource?.Cancel();
    }

    [RelayCommand]
    private void Reset()
    {
        if (IsRunning)
            return;

        Progress = 0;
        Status = "Нажмите кнопку, чтобы запустить фоновую задачу.";
        Result = "Результат отсутствует.";
    }
}