using DashCamApp.Services;

namespace DashCamApp;

public partial class App : Application
{
    private readonly IVideoRecordingService _videoRecordingService;
    private readonly ICrashDetectionService _crashDetectionService;
    private readonly IMovementDetectionService _movementDetectionService;

    public App(
        IVideoRecordingService videoRecordingService,
        ICrashDetectionService crashDetectionService,
        IMovementDetectionService movementDetectionService)
    {
        InitializeComponent();

        _videoRecordingService = videoRecordingService;
        _crashDetectionService = crashDetectionService;
        _movementDetectionService = movementDetectionService;

        MainPage = new AppShell();
    }

    protected override void OnStart()
    {
        base.OnStart();
        _crashDetectionService.Start();
        _movementDetectionService.Start();
        _videoRecordingService.StartRecording();
    }

    protected override void OnSleep()
    {
        // App goes to background — keep recording (background mode).
        base.OnSleep();
    }

    protected override void OnResume()
    {
        base.OnResume();
        // Resume detection services in case they were paused.
        if (!_crashDetectionService.IsRunning)
            _crashDetectionService.Start();
        if (!_movementDetectionService.IsRunning)
            _movementDetectionService.Start();
    }
}
