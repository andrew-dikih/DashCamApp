using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DashCamApp.Services;

namespace DashCamApp.ViewModels;

/// <summary>
/// View-model for the Paused screen shown when the device is removed from
/// the dashboard mount.
/// </summary>
public partial class PausedViewModel : ObservableObject
{
    private readonly IVideoRecordingService _videoService;
    private readonly ICrashDetectionService _crashService;
    private readonly IMovementDetectionService _movementService;

    [ObservableProperty]
    private string _pauseMessage =
        "Recording paused — device removed from dashboard.";

    public PausedViewModel(
        IVideoRecordingService videoService,
        ICrashDetectionService crashService,
        IMovementDetectionService movementService)
    {
        _videoService = videoService;
        _crashService = crashService;
        _movementService = movementService;
    }

    [RelayCommand]
    private async Task ResumeRecordingAsync()
    {
        _crashService.Start();
        _movementService.Start();
        _videoService.StartRecording();
        await Shell.Current.GoToAsync("//MainPage");
    }

    [RelayCommand]
    private void ExitApp()
    {
        Application.Current?.Quit();
    }
}
