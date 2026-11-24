using System.Threading.Tasks;

namespace AndroidApp.Services
{
    public interface IMapPlatform
    {
        void ShowAddress(string address);

        void ShowCoordinates(double lat, double lon);

        void OpenStreetView(double lat, double lon);

        Task<(double Lat, double Lon)?> GeocodeAsync(string address);
    }
}