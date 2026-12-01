using AndroidApp.ViewModels;
using Avalonia.Controls;

namespace AndroidApp.Views;

public partial class AsyncTaskPage : UserControl
{
    public AsyncTaskPage()
    {
        InitializeComponent();
        DataContext = new AsyncTaskViewModel();
    }
}