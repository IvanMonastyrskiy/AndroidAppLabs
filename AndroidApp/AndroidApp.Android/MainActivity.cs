
using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidApp.Services;
using Avalonia.Android;

namespace AndroidApp.Android;

[Activity(
    Label = "AndroidApp.Android",
    Theme = "@style/MyTheme.NoActionBar",
    Icon = "@drawable/icon",
    MainLauncher = true,
    ConfigurationChanges = ConfigChanges.Orientation |
                           ConfigChanges.ScreenSize |
                           ConfigChanges.UiMode)]
public class MainActivity : AvaloniaMainActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        PlatformServices.Notifications = new AndroidNotificationService(this);

        PlatformServices.Map = new AndroidMapPlatform(this);

        PlatformServices.Dialogs = new AndroidDialogService(this);

        PlatformServices.RandomNumbers = new RandomNumberServiceClient(this);

        base.OnCreate(savedInstanceState);
    }
}