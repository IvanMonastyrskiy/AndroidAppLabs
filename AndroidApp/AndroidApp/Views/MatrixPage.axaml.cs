using AndroidApp.ViewModels;
using Avalonia.Controls;

namespace AndroidApp.Views
{
    public partial class MatrixPage : UserControl
    {
        public MatrixPage()
        {
            InitializeComponent();
            DataContext = new MatrixViewModel();
            SizeChanged += OnSizeChanged;
        }

        private void OnSizeChanged(object? sender, SizeChangedEventArgs e)
            => ApplyOrientation(e.NewSize.Width > e.NewSize.Height);

        private void ApplyOrientation(bool landscape)
        {
            if (landscape)
            {
                Root.RowDefinitions = new RowDefinitions("*");
                Root.ColumnDefinitions = new ColumnDefinitions("*,*");
                Grid.SetRow(ControlsPanel, 0);
                Grid.SetColumn(ControlsPanel, 0);
                Grid.SetRow(MatrixPanel, 0);
                Grid.SetColumn(MatrixPanel, 1);
            }
            else
            {
                Root.ColumnDefinitions = new ColumnDefinitions("*");
                Root.RowDefinitions = new RowDefinitions("Auto,*");
                Grid.SetColumn(ControlsPanel, 0);
                Grid.SetRow(ControlsPanel, 0);
                Grid.SetColumn(MatrixPanel, 0);
                Grid.SetRow(MatrixPanel, 1);
            }
        }
    }
}