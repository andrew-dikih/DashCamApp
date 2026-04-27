using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DashCamApp.Models;
using DashCamApp.Services;

namespace DashCamApp.ViewModels;

/// <summary>
/// View-model for the Settings page.
/// Exposes each <see cref="RecordingSettings"/> field as a bindable property
/// and provides a Save command.
/// </summary>
public partial class SettingsViewModel : ObservableObject
{
    private readonly ISettingsService _settingsService;

    // ── Observable properties ────────────────────────────────────────────────

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PreEventBufferLabel))]
    private int _preEventBufferSeconds;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PostEventRecordingLabel))]
    private int _postEventRecordingSeconds;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CrashThresholdLabel))]
    private double _crashAccelerationThreshold;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CrashDurationLabel))]
    private int _crashDurationThresholdMs;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RemovalThresholdLabel))]
    private double _removalAccelerationThreshold;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(RemovalDurationLabel))]
    private int _removalDurationThresholdMs;

    [ObservableProperty]
    private string _saveFolder = string.Empty;

    [ObservableProperty]
    private string _saveStatusMessage = string.Empty;

    // ── Display labels ───────────────────────────────────────────────────────

    public string PreEventBufferLabel => $"{PreEventBufferSeconds} s";
    public string PostEventRecordingLabel => $"{PostEventRecordingSeconds} s";
    public string CrashThresholdLabel => $"{CrashAccelerationThreshold:F1} m/s²";
    public string CrashDurationLabel => $"{CrashDurationThresholdMs} ms";
    public string RemovalThresholdLabel => $"{RemovalAccelerationThreshold:F1} m/s²";
    public string RemovalDurationLabel => $"{RemovalDurationThresholdMs} ms";

    // ── Slider range limits ───────────────────────────────────────────────────

    public static double PreBufferMin => 5;
    public static double PreBufferMax => 120;
    public static double PostBufferMin => 5;
    public static double PostBufferMax => 120;
    public static double CrashThresholdMin => 10;
    public static double CrashThresholdMax => 100;
    public static double CrashDurationMin => 50;
    public static double CrashDurationMax => 1000;
    public static double RemovalThresholdMin => 5;
    public static double RemovalThresholdMax => 50;
    public static double RemovalDurationMin => 100;
    public static double RemovalDurationMax => 2000;

    // ── Constructor ──────────────────────────────────────────────────────────

    public SettingsViewModel(ISettingsService settingsService)
    {
        _settingsService = settingsService;
        LoadSettings();
    }

    // ── Commands ─────────────────────────────────────────────────────────────

    [RelayCommand]
    private void SaveSettings()
    {
        var settings = new RecordingSettings
        {
            PreEventBufferSeconds = PreEventBufferSeconds,
            PostEventRecordingSeconds = PostEventRecordingSeconds,
            CrashAccelerationThreshold = CrashAccelerationThreshold,
            CrashDurationThresholdMs = CrashDurationThresholdMs,
            RemovalAccelerationThreshold = RemovalAccelerationThreshold,
            RemovalDurationThresholdMs = RemovalDurationThresholdMs,
            SaveFolder = SaveFolder,
        };

        _settingsService.Save(settings);
        SaveStatusMessage = "✔ Settings saved";

        // Clear status message after a short delay.
        _ = ClearSaveStatusAfterDelayAsync();
    }

    [RelayCommand]
    private void ResetDefaults()
    {
        var defaults = new RecordingSettings();
        ApplySettings(defaults);
        SaveStatusMessage = "Defaults restored — tap Save to apply.";
    }

    [RelayCommand]
    private async Task GoBackAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private void LoadSettings() => ApplySettings(_settingsService.Load());

    private void ApplySettings(RecordingSettings s)
    {
        PreEventBufferSeconds = s.PreEventBufferSeconds;
        PostEventRecordingSeconds = s.PostEventRecordingSeconds;
        CrashAccelerationThreshold = s.CrashAccelerationThreshold;
        CrashDurationThresholdMs = s.CrashDurationThresholdMs;
        RemovalAccelerationThreshold = s.RemovalAccelerationThreshold;
        RemovalDurationThresholdMs = s.RemovalDurationThresholdMs;
        SaveFolder = s.SaveFolder;
    }

    private async Task ClearSaveStatusAfterDelayAsync()
    {
        await Task.Delay(2000);
        SaveStatusMessage = string.Empty;
    }
}
