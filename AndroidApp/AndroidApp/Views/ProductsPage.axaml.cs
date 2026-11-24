using AndroidApp.ViewModels;
using Avalonia.Controls;

namespace AndroidApp.Views
{
    public partial class ProductsPage : UserControl
    {
        public ProductsPage()
        {
            InitializeComponent();
            DataContext = new ProductsViewModel();
        }
    }
}