namespace DashCamApp.Services;

/// <summary>
/// Monitors device motion to detect when the phone has been removed from the
/// dashboard mount (as opposed to a crash impact).
/// </summary>
public interface IMovementDetectionService
{
    /// <summary>Whether the service is currently monitoring sensor data.</summary>
    bool IsRunning { get; }

    /// <summary>Starts accelerometer / gyroscope monitoring.</summary>
    void Start();

    /// <summary>Stops monitoring.</summary>
    void Stop();

    /// <summary>
    /// Raised on the UI thread when the device appears to have been lifted off
    /// the dashboard.  The argument is the sustained acceleration magnitude
    /// (m/s²) that triggered the event.
    /// </summary>
    event EventHandler<double> DeviceRemoved;
}
