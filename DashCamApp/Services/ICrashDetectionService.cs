namespace DashCamApp.Services;

/// <summary>
/// Monitors accelerometer data to detect sudden impacts that are likely
/// vehicle crashes, and raises <see cref="CrashDetected"/> accordingly.
/// </summary>
public interface ICrashDetectionService
{
    /// <summary>Whether the service is currently monitoring sensor data.</summary>
    bool IsRunning { get; }

    /// <summary>Starts accelerometer monitoring.</summary>
    void Start();

    /// <summary>Stops accelerometer monitoring.</summary>
    void Stop();

    /// <summary>
    /// Raised on the UI thread when a crash-level acceleration event is detected.
    /// The argument is the peak acceleration magnitude (m/s²) that triggered the event.
    /// </summary>
    event EventHandler<double> CrashDetected;
}
