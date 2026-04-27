using DashCamApp.Models;

namespace DashCamApp.Services;

/// <summary>
/// In-memory <see cref="ISettingsService"/> used in unit tests and design-time
/// scenarios where MAUI <c>Preferences</c> are not available.
/// </summary>
public class SettingsServiceStub : ISettingsService
{
    private RecordingSettings _current = new();

    public RecordingSettings Load() => _current;

    public void Save(RecordingSettings settings) => _current = settings;
}
