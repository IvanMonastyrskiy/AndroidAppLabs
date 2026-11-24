using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;

namespace AndroidApp.ViewModels
{
    public partial class TileViewModel : ObservableObject
    {
        private readonly Action<int> _onPressed;
        public int Index { get; }

        [ObservableProperty] private string text = "";
        [ObservableProperty] private IBrush background = Brushes.Transparent;

        public TileViewModel(int index, Action<int> onPressed)
        {
            Index = index;
            _onPressed = onPressed;
        }

        [RelayCommand]
        private void Press() => _onPressed(Index);
    }
}