using DashCamApp.Models;

namespace DashCamApp.Services;

/// <summary>
/// Stores and retrieves <see cref="RecordingSettings"/> using MAUI
/// <see cref="Preferences"/> so values survive app restarts.
/// </summary>
public class SettingsService : ISettingsService
{
    private const string KeyPreBuffer = "PreEventBufferSeconds";
    private const string KeyPostBuffer = "PostEventRecordingSeconds";
    private const string KeyCrashThreshold = "CrashAccelerationThreshold";
    private const string KeyCrashDuration = "CrashDurationThresholdMs";
    private const string KeyRemovalThreshold = "RemovalAccelerationThreshold";
    private const string KeyRemovalDuration = "RemovalDurationThresholdMs";
    private const string KeySaveFolder = "SaveFolder";

    public RecordingSettings Load()
    {
        var defaults = new RecordingSettings();

        return new RecordingSettings
        {
            PreEventBufferSeconds = Preferences.Get(KeyPreBuffer, defaults.PreEventBufferSeconds),
            PostEventRecordingSeconds = Preferences.Get(KeyPostBuffer, defaults.PostEventRecordingSeconds),
            CrashAccelerationThreshold = Preferences.Get(KeyCrashThreshold, defaults.CrashAccelerationThreshold),
            CrashDurationThresholdMs = Preferences.Get(KeyCrashDuration, defaults.CrashDurationThresholdMs),
            RemovalAccelerationThreshold = Preferences.Get(KeyRemovalThreshold, defaults.RemovalAccelerationThreshold),
            RemovalDurationThresholdMs = Preferences.Get(KeyRemovalDuration, defaults.RemovalDurationThresholdMs),
            SaveFolder = Preferences.Get(KeySaveFolder, defaults.SaveFolder),
        };
    }

    public void Save(RecordingSettings settings)
    {
        Preferences.Set(KeyPreBuffer, settings.PreEventBufferSeconds);
        Preferences.Set(KeyPostBuffer, settings.PostEventRecordingSeconds);
        Preferences.Set(KeyCrashThreshold, settings.CrashAccelerationThreshold);
        Preferences.Set(KeyCrashDuration, settings.CrashDurationThresholdMs);
        Preferences.Set(KeyRemovalThreshold, settings.RemovalAccelerationThreshold);
        Preferences.Set(KeyRemovalDuration, settings.RemovalDurationThresholdMs);
        Preferences.Set(KeySaveFolder, settings.SaveFolder);
    }
}
