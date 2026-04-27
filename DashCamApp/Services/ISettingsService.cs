namespace DashCamApp.Services;

/// <summary>
/// Persists and retrieves user-configurable application settings.
/// </summary>
public interface ISettingsService
{
    /// <summary>Loads settings from persistent storage.</summary>
    Models.RecordingSettings Load();

    /// <summary>Persists settings to storage.</summary>
    void Save(Models.RecordingSettings settings);
}
