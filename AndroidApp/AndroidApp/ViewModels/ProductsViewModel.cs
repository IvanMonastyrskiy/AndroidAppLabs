using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;

namespace AndroidApp.ViewModels
{
    public partial class ProductsViewModel : ViewModelBase
    {
        private static readonly CultureInfo Ru = new("ru-RU");

        public ObservableCollection<ProductViewModel> Products { get; } = new();

        [ObservableProperty] private string cartText = "Корзина (0)";
        [ObservableProperty] private string cartContent = "Корзина пуста";
        [ObservableProperty] private bool isCartOpen;

        public ProductsViewModel()
        {
            Add("Ноутбук", 64990, "💻", "#BBDEFB", "laptop.png");
            Add("Смартфон", 32990, "📱", "#C8E6C9", "phone.png");
            Add("Наушники", 4990, "🎧", "#FFE0B2", "headphones.png");
            Add("Клавиатура", 3490, "⌨️", "#E1BEE7", "keyboard.png");
            Add("Мышь", 1790, "🖱️", "#FFCDD2", "mouse.png");
            Add("Монитор", 18990, "🖥️", "#B2EBF2", "monitor.png");
            Add("Веб-камера", 2990, "📷", "#F0F4C3", "camera.png");
            Add("Рюкзак", 3990, "🎒", "#D7CCC8", "backpack.png");
        }

        private void Add(string name, double price, string emoji, string color, string file) =>
            Products.Add(new ProductViewModel(name, price, emoji, color, file, UpdateCart));
        private void UpdateCart()
        {
            int count = 0;
            double total = 0;
            var sb = new StringBuilder();

            foreach (var p in Products)
            {
                if (!p.InCart) continue;
                count++;
                total += p.Price;
                sb.AppendLine($"• {p.Name} — {p.PriceText}");
            }

            CartText = $"Корзина ({count})";
            CartContent = count == 0
                ? "Корзина пуста"
                : sb + $"Итого: {total.ToString("N0", Ru)} ₽";
        }

        [RelayCommand]
        private void ToggleCart() => IsCartOpen = !IsCartOpen;

        [RelayCommand]
        private void ClearCart()
        {
            foreach (var p in Products) p.InCart = false;
        }
    }
}