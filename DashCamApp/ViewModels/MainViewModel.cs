using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DashCamApp.Services;

namespace DashCamApp.ViewModels;

/// <summary>
/// View-model for the main recording screen.
/// Drives the camera preview, recording indicator, status text, and
/// handles crash / removal events.
/// </summary>
public partial class MainViewModel : ObservableObject, IDisposable
{
    private readonly IVideoRecordingService _videoService;
    private readonly ICrashDetectionService _crashService;
    private readonly IMovementDetectionService _movementService;

    // ── Observable properties ────────────────────────────────────────────────

    [ObservableProperty]
    private string _statusText = "Starting…";

    [ObservableProperty]
    private bool _isRecording;

    [ObservableProperty]
    private bool _isSavingClip;

    [ObservableProperty]
    private string _recordingIndicatorColor = "#FF0000"; // red dot

    [ObservableProperty]
    private string _lastSavedPath = string.Empty;

    // ── Constructor ──────────────────────────────────────────────────────────

    public MainViewModel(
        IVideoRecordingService videoService,
        ICrashDetectionService crashService,
        IMovementDetectionService movementService)
    {
        _videoService = videoService;
        _crashService = crashService;
        _movementService = movementService;

        _videoService.StateChanged += OnRecordingStateChanged;
        _crashService.CrashDetected += OnCrashDetected;
        _movementService.DeviceRemoved += OnDeviceRemoved;

        // Reflect current state on construction (services may already be running).
        UpdateFromState(_videoService.State);
    }

    // ── Commands ─────────────────────────────────────────────────────────────

    [RelayCommand]
    private async Task OpenSettingsAsync()
    {
        await Shell.Current.GoToAsync(nameof(Pages.SettingsPage));
    }

    [RelayCommand]
    private async Task TriggerManualSaveAsync()
    {
        if (_videoService.State == RecordingState.Recording)
            await _videoService.SaveCrashClipAsync();
    }

    // ── Event handlers ───────────────────────────────────────────────────────

    private void OnRecordingStateChanged(object? sender, RecordingState state)
    {
        UpdateFromState(state);
    }

    private async void OnCrashDetected(object? sender, double magnitude)
    {
        StatusText = $"⚠ Crash detected! ({magnitude:F1} m/s²) — saving clip…";
        var paths = await _videoService.SaveCrashClipAsync();
        if (paths.Count > 0)
        {
            LastSavedPath = paths[0];
            StatusText = $"✔ Clip saved: {Path.GetFileName(paths[0])}";
        }
        else
        {
            StatusText = "Recording…";
        }
    }

    private async void OnDeviceRemoved(object? sender, double magnitude)
    {
        _videoService.StopRecording();
        await Shell.Current.GoToAsync(nameof(Pages.PausedPage));
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private void UpdateFromState(RecordingState state)
    {
        IsRecording = state == RecordingState.Recording;
        IsSavingClip = state == RecordingState.SavingClip;

        StatusText = state switch
        {
            RecordingState.Recording => "● Recording",
            RecordingState.SavingClip => "⏺ Saving clip…",
            RecordingState.Paused => "⏸ Paused",
            RecordingState.Stopped => "Stopped",
            _ => "Unknown"
        };

        RecordingIndicatorColor = state == RecordingState.Recording ? "#FF0000" : "#888888";
    }

    public void Dispose()
    {
        _videoService.StateChanged -= OnRecordingStateChanged;
        _crashService.CrashDetected -= OnCrashDetected;
        _movementService.DeviceRemoved -= OnDeviceRemoved;
    }
}
