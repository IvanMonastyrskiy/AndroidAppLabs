using AndroidApp.ViewModels;
using Avalonia.Controls;

namespace AndroidApp.Views
{
    public partial class Game : UserControl
    {
        public Game()
        {
            InitializeComponent();
            DataContext = new GameViewModel();
        }
    }
}