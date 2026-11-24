
using AndroidApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Globalization;
using System.Threading.Tasks;

namespace AndroidApp.ViewModels
{
    public partial class MapsViewModel : ViewModelBase
    {
        [ObservableProperty]
        private bool useCoordinates;

        [ObservableProperty]
        private string address = "";

        [ObservableProperty]
        private string latitude = "";

        [ObservableProperty]
        private string longitude = "";

        [ObservableProperty]
        private string status =
            "Выберите способ поиска и введите данные.";

        [RelayCommand]
        private void Search()
        {
            var map = PlatformServices.Map;

            if (map == null)
            {
                Status = "Карты доступны только на Android.";
                return;
            }

            if (UseCoordinates)
            {
                if (!TryReadCoordinates(out double lat, out double lon))
                    return;

                map.ShowCoordinates(lat, lon);

                Status = $"Открыты координаты: {lat}, {lon}";
            }
            else
            {
                string text = Address.Trim();

                if (string.IsNullOrWhiteSpace(text))
                {
                    Status = "Введите адрес для поиска.";
                    return;
                }

                map.ShowAddress(text);

                Status = $"Выполняется поиск: {text}";
            }
        }

        [RelayCommand]
        private async Task StreetViewAsync()
        {
            var map = PlatformServices.Map;

            if (map == null)
            {
                Status = "Карты доступны только на Android.";
                return;
            }

            double lat;
            double lon;

            if (UseCoordinates)
            {
                if (!TryReadCoordinates(out lat, out lon))
                    return;
            }
            else
            {
                string text = Address.Trim();

                if (string.IsNullOrWhiteSpace(text))
                {
                    Status = "Введите адрес.";
                    return;
                }

                Status = "Определяю координаты адреса...";

                var result = await map.GeocodeAsync(text);

                if (result == null)
                {
                    Status = "Не удалось определить координаты адреса.";
                    return;
                }

                (lat, lon) = result.Value;
            }

            Status = $"Открываю Street View: {lat}, {lon}";

            map.OpenStreetView(lat, lon);
        }

        private bool TryReadCoordinates(
            out double lat,
            out double lon)
        {
            lat = 0;
            lon = 0;

            string latText = Latitude.Trim().Replace(',', '.');
            string lonText = Longitude.Trim().Replace(',', '.');

            if (!double.TryParse(
                    latText,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out lat)
                ||
                !double.TryParse(
                    lonText,
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out lon))
            {
                Status = "Введите корректные координаты.";
                return false;
            }

            if (lat < -90 || lat > 90)
            {
                Status = "Широта должна быть от -90 до 90.";
                return false;
            }

            if (lon < -180 || lon > 180)
            {
                Status = "Долгота должна быть от -180 до 180.";
                return false;
            }

            return true;
        }
    }
}
