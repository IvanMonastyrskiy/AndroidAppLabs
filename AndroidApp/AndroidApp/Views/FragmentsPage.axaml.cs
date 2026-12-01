using Avalonia.Controls;

namespace AndroidApp.Views;

public partial class FragmentsPage : UserControl
{
    public FragmentsPage()
    {
        InitializeComponent();

        // При первом открытии страницы программно создаём первый фрагмент.
        FragmentHost.Content = new FirstFragment();
    }

    private void ShowFirst_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        FragmentHost.Content = new FirstFragment();
    }

    private void ShowSecond_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        FragmentHost.Content = new SecondFragment();
    }

    private void ShowThird_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        FragmentHost.Content = new ThirdFragment();
    }

    private void Remove_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        FragmentHost.Content = null;
    }
}