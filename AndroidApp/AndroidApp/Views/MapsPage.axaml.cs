
using AndroidApp.ViewModels;
using Avalonia.Controls;

namespace AndroidApp.Views
{
    public partial class MapsPage : UserControl
    {
        public MapsPage()
        {
            InitializeComponent();

            DataContext = new MapsViewModel();
        }
    }
}
