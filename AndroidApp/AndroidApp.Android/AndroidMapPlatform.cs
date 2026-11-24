using Android.App;
using Android.Content;
using Android.Locations;
using AndroidApp.Services;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace AndroidApp.Android
{
    public class AndroidMapPlatform : IMapPlatform
    {
        private readonly Activity _activity;

        public AndroidMapPlatform(Activity activity)
        {
            _activity = activity;
        }

        public void ShowAddress(string address)
        {
            string geoUriString = "geo:0,0?q=" + Uri.EscapeDataString(address);
            var geoUri = global::Android.Net.Uri.Parse(geoUriString);
            var intent = new Intent(Intent.ActionView, geoUri);
            _activity.StartActivity(intent);
        }

        public void ShowCoordinates(double lat, double lon)
        {
            string geoUriString = string.Format(
                CultureInfo.InvariantCulture,
                "geo:{0},{1}?z=15",
                lat,
                lon
            );

            var geoUri = global::Android.Net.Uri.Parse(geoUriString);

            var intent = new Intent(Intent.ActionView, geoUri);

            _activity.StartActivity(intent);
        }

        public void OpenStreetView(double lat, double lon)
        {
            string position = string.Format(
                CultureInfo.InvariantCulture,
                "{0},{1}",
                lat,
                lon
            );

            var uri = global::Android.Net.Uri.Parse(
                "google.streetview:cbll=" + position
            );

            var intent = new Intent(Intent.ActionView, uri);

            intent.SetPackage("com.google.android.apps.maps");

            try
            {
                _activity.StartActivity(intent);
            }
            catch (ActivityNotFoundException)
            {
                var webUri = global::Android.Net.Uri.Parse("https://www.google.com/maps/@?api=1&map_action=pano&viewpoint="
                    + position
                );

                _activity.StartActivity(
                    new Intent(Intent.ActionView, webUri)
                );
            }
        }
#pragma warning disable CA1422
        public Task<(double Lat, double Lon)?> GeocodeAsync(
            string address)
        {
            return Task.Run<(double Lat, double Lon)?>(() =>
            {
                try
                {
                    if (!Geocoder.IsPresent)
                        return null;

                    var geocoder = new Geocoder(
                        _activity,
                        Java.Util.Locale.Default!
                    );

                    var locations =
                        geocoder.GetFromLocationName(address, 1);

                    if (locations == null || locations.Count == 0)
                        return null;

                    return (
                        locations[0].Latitude,
                        locations[0].Longitude
                    );
                }
                catch
                {
                    return null;
                }
            });
        }
#pragma warning restore CA1422
    }
}
