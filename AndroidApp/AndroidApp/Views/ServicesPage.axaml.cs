using AndroidApp.Services;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;

namespace AndroidApp.Views;

public partial class ServicesPage : UserControl
{
    private IRandomNumberServiceClient? _serviceClient;

    public ServicesPage()
    {
        InitializeComponent();

        AttachedToVisualTree += Page_AttachedToVisualTree;
        DetachedFromVisualTree += Page_DetachedFromVisualTree;
    }

    private void Page_AttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        _serviceClient = PlatformServices.RandomNumbers;

        if (_serviceClient == null)
        {
            StatusText.Text = "Android-сервис доступен только в Android-версии приложения.";
            GenerateButton.IsEnabled = false;
            return;
        }

        _serviceClient.ConnectionChanged += Service_ConnectionChanged;
        _serviceClient.Bind();
        UpdateConnectionStatus(_serviceClient.IsBound);
    }

    private void Page_DetachedFromVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        if (_serviceClient == null)
            return;

        _serviceClient.ConnectionChanged -= Service_ConnectionChanged;
        _serviceClient.Unbind();
        _serviceClient = null;
    }

    private void Service_ConnectionChanged(bool connected)
    {
        UpdateConnectionStatus(connected);
    }

    private void UpdateConnectionStatus(bool connected)
    {
        GenerateButton.IsEnabled = connected;
        StatusText.Text = connected
            ? "Сервис подключён. Можно генерировать числа."
            : "Подключение к сервису...";
    }

    private void GenerateButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_serviceClient == null || !_serviceClient.IsBound)
        {
            StatusText.Text = "Сервис ещё не подключён.";
            return;
        }

        int number = _serviceClient.GenerateRandomNumber();
        NumberText.Text = $"Результат: {number}";
    }
}
