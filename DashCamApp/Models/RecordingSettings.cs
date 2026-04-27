namespace DashCamApp.Models;

/// <summary>
/// Configurable settings that control recording behaviour and detection thresholds.
/// </summary>
public class RecordingSettings
{
    // ── Recording intervals ──────────────────────────────────────────────────

    /// <summary>
    /// Number of seconds of video kept in the rolling pre-event buffer.
    /// Default: 30 s.
    /// </summary>
    public int PreEventBufferSeconds { get; set; } = 30;

    /// <summary>
    /// Number of seconds of post-event video captured after a crash is detected.
    /// Default: 30 s.
    /// </summary>
    public int PostEventRecordingSeconds { get; set; } = 30;

    // ── Crash detection ──────────────────────────────────────────────────────

    /// <summary>
    /// Minimum total G-force (magnitude of acceleration vector) required to
    /// classify an accelerometer spike as a crash event (in m/s²).
    /// Default: 25 m/s² ≈ ~2.5 g — tuned for a significant impact.
    /// </summary>
    public double CrashAccelerationThreshold { get; set; } = 25.0;

    /// <summary>
    /// Minimum duration (milliseconds) the acceleration must exceed
    /// <see cref="CrashAccelerationThreshold"/> to be classified as a crash
    /// rather than a brief bump.
    /// Default: 100 ms.
    /// </summary>
    public int CrashDurationThresholdMs { get; set; } = 100;

    // ── Dashboard-removal detection ──────────────────────────────────────────

    /// <summary>
    /// Sustained G-force threshold used to detect that the device has been
    /// picked up from the dashboard (in m/s²).
    /// This is intentionally lower than the crash threshold so that a gentle
    /// lift is recognised without triggering crash logic.
    /// Default: 12 m/s² ≈ ~1.2 g.
    /// </summary>
    public double RemovalAccelerationThreshold { get; set; } = 12.0;

    /// <summary>
    /// Minimum duration (milliseconds) the device must sustain movement above
    /// <see cref="RemovalAccelerationThreshold"/> before a removal event fires.
    /// A longer window prevents false positives from road vibrations.
    /// Default: 500 ms.
    /// </summary>
    public int RemovalDurationThresholdMs { get; set; } = 500;

    // ── Storage ──────────────────────────────────────────────────────────────

    /// <summary>
    /// Folder path where saved crash clips are written.
    /// Defaults to a "DashCam" folder inside the device's video/movie library.
    /// </summary>
    public string SaveFolder { get; set; } =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),
            "DashCam");
}
