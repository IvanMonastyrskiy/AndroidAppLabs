using AndroidApp.ViewModels;
using Avalonia.Controls;

namespace AndroidApp.Views
{
    public partial class DialogsPage : UserControl
    {
        public DialogsPage()
        {
            InitializeComponent();
            DataContext = new DialogsViewModel();
        }
    }
}