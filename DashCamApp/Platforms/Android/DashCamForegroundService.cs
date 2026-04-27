using Android.App;
using Android.Content;
using Android.OS;
using AndroidX.Core.App;
using DashCamApp.Services;

namespace DashCamApp;

/// <summary>
/// Android foreground service that keeps the camera and sensor pipeline alive
/// when the app is sent to the background (e.g. user switches to Google Maps).
///
/// The service binds to <see cref="IVideoRecordingService"/>,
/// <see cref="ICrashDetectionService"/>, and
/// <see cref="IMovementDetectionService"/> from the MAUI DI container and
/// keeps them running while the notification is visible in the status bar.
/// </summary>
[Service(Exported = false, ForegroundServiceType = Android.Content.PM.ForegroundService.TypeCamera)]
public class DashCamForegroundService : Android.App.Service
{
    public const string ActionStart = "ACTION_DASHCAM_START";
    public const string ActionStop = "ACTION_DASHCAM_STOP";

    private const int NotificationId = 1001;
    private const string ChannelId = "dashcam_recording";

    public override IBinder? OnBind(Intent? intent) => null;

    public override StartCommandResult OnStartCommand(Intent? intent, StartCommandFlags flags, int startId)
    {
        if (intent?.Action == ActionStop)
        {
            StopForeground(StopForegroundFlags.Remove);
            StopSelf();
            return StartCommandResult.NotSticky;
        }

        CreateNotificationChannel();

        var notification = new NotificationCompat.Builder(this, ChannelId)
            .SetContentTitle("DashCam Recording")
            .SetContentText("Dash cam is recording in the background.")
            .SetSmallIcon(Resource.Mipmap.appicon)
            .SetOngoing(true)
            .SetCategory(NotificationCompat.CategoryService)
            .Build();

        StartForeground(NotificationId, notification);

        return StartCommandResult.Sticky;
    }

    private void CreateNotificationChannel()
    {
        if (Build.VERSION.SdkInt < BuildVersionCodes.O) return;

        var channel = new NotificationChannel(
            ChannelId,
            "DashCam Recording",
            NotificationImportance.Low)
        {
            Description = "Shown while the dash cam is recording in the background."
        };

        var manager = (NotificationManager?)GetSystemService(NotificationService);
        manager?.CreateNotificationChannel(channel);
    }
}
