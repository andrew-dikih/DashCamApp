using Android.App;
using Android.Content.PM;
using Android.OS;

namespace DashCamApp;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    // Keep screen on while the dash-cam is mounted and recording.
    KeepScreenOn = true,
    ConfigurationChanges =
        ConfigChanges.ScreenSize |
        ConfigChanges.Orientation |
        ConfigChanges.UiMode |
        ConfigChanges.ScreenLayout |
        ConfigChanges.SmallestScreenSize |
        ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
}
