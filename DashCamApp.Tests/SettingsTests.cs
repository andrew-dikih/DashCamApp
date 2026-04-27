using Xunit;
using DashCamApp.Models;
using DashCamApp.Services;

namespace DashCamApp.Tests;

public class RecordingSettingsTests
{
    [Fact]
    public void DefaultSettings_HaveExpectedValues()
    {
        var settings = new RecordingSettings();

        Assert.Equal(30, settings.PreEventBufferSeconds);
        Assert.Equal(30, settings.PostEventRecordingSeconds);
        Assert.Equal(25.0, settings.CrashAccelerationThreshold);
        Assert.Equal(100, settings.CrashDurationThresholdMs);
        Assert.Equal(12.0, settings.RemovalAccelerationThreshold);
        Assert.Equal(500, settings.RemovalDurationThresholdMs);
        Assert.False(string.IsNullOrEmpty(settings.SaveFolder));
    }

    [Fact]
    public void CrashThreshold_MustBeGreaterThan_RemovalThreshold()
    {
        var settings = new RecordingSettings();

        // The crash threshold should always be higher than the removal
        // threshold so the two detection bands don't overlap.
        Assert.True(
            settings.CrashAccelerationThreshold > settings.RemovalAccelerationThreshold,
            "CrashAccelerationThreshold must exceed RemovalAccelerationThreshold");
    }
}

public class SettingsServiceStubTests
{
    [Fact]
    public void Load_ReturnsDefaultSettings_Initially()
    {
        var service = new SettingsServiceStub();
        var settings = service.Load();

        Assert.Equal(30, settings.PreEventBufferSeconds);
    }

    [Fact]
    public void Save_Then_Load_RoundTrips()
    {
        var service = new SettingsServiceStub();

        var modified = new RecordingSettings
        {
            PreEventBufferSeconds = 60,
            PostEventRecordingSeconds = 45,
            CrashAccelerationThreshold = 30.0,
            CrashDurationThresholdMs = 200,
            RemovalAccelerationThreshold = 15.0,
            RemovalDurationThresholdMs = 750,
            SaveFolder = "/tmp/dashcam_test",
        };

        service.Save(modified);
        var loaded = service.Load();

        Assert.Equal(60, loaded.PreEventBufferSeconds);
        Assert.Equal(45, loaded.PostEventRecordingSeconds);
        Assert.Equal(30.0, loaded.CrashAccelerationThreshold);
        Assert.Equal(200, loaded.CrashDurationThresholdMs);
        Assert.Equal(15.0, loaded.RemovalAccelerationThreshold);
        Assert.Equal(750, loaded.RemovalDurationThresholdMs);
        Assert.Equal("/tmp/dashcam_test", loaded.SaveFolder);
    }

    [Fact]
    public void MultipleConsecutiveSaves_OverwritePrevious()
    {
        var service = new SettingsServiceStub();

        service.Save(new RecordingSettings { PreEventBufferSeconds = 10 });
        service.Save(new RecordingSettings { PreEventBufferSeconds = 90 });

        Assert.Equal(90, service.Load().PreEventBufferSeconds);
    }
}
