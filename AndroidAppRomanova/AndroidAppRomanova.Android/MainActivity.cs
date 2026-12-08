using Android.App;
using Android.Content.PM;
using Android.OS;
using AndroidAppRomanova.Services;
using Avalonia.Android;

namespace AndroidAppRomanova.Android;

[Activity(
    Label = "AndroidAppRomanova.Android",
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
        PlatformServices.Maps = new AndroidMapPlatform(this);

        base.OnCreate(savedInstanceState);
    }
}