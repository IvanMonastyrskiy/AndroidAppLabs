using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Globalization;

namespace AndroidApp.ViewModels
{
    public partial class ProductViewModel : ObservableObject
    {
        private static readonly CultureInfo Ru = new("ru-RU");
        private readonly Action _changed;

        public string Name { get; }
        public double Price { get; }
        public string Emoji { get; }
        public IBrush Tint { get; }
        public Bitmap? Image { get; }
        public bool NoImage => Image == null;
        public string PriceText => Price.ToString("N0", Ru) + " ₽";

        [ObservableProperty] private bool inCart;
        public ProductViewModel(string name, double price, string emoji, string color,
                                string imageFile, Action changed)
        {
            Name = name;
            Price = price;
            Emoji = emoji;
            Tint = new SolidColorBrush(Color.Parse(color));
            _changed = changed;
            Image = TryLoad(imageFile);
        }
        partial void OnInCartChanged(bool value) => _changed();

        private static Bitmap? TryLoad(string file)
        {
            try
            {
                var uri = new Uri("avares://AndroidApp/Assets/products/" + file);
                return new Bitmap(AssetLoader.Open(uri));
            }
            catch
            {
                return null;
            }
        }
    }
}