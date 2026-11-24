using AndroidApp.ViewModels;
using Avalonia.Controls;

namespace AndroidApp.Views
{
    public partial class NotificationsPage : UserControl
    {
        public NotificationsPage()
        {
            InitializeComponent();
            DataContext = new NotificationsViewModel();
        }
    }
}
