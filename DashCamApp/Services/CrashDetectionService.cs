using Microsoft.Maui.Devices.Sensors;

namespace DashCamApp.Services;

/// <summary>
/// Uses the device accelerometer to detect crash-level impacts.
///
/// Algorithm
/// ─────────
/// 1. Subscribe to <see cref="Accelerometer.ReadingChanged"/> at the fastest
///    available sensor speed.
/// 2. On each reading compute the total G-force magnitude
///    √(x² + y² + z²).  Subtract 1 g (9.81 m/s²) to remove gravity so that
///    a device lying still reads ~0.
/// 3. If the corrected magnitude exceeds <c>CrashAccelerationThreshold</c>
///    continuously for at least <c>CrashDurationThresholdMs</c> milliseconds,
///    fire <see cref="CrashDetected"/> and enter a brief cooldown so the same
///    impact does not trigger multiple saves.
/// </summary>
public class CrashDetectionService : ICrashDetectionService
{
    private const double GravityMs2 = 9.81;
    // Cooldown between consecutive crash events (ms).
    private const int CooldownMs = 5000;

    private readonly ISettingsService _settingsService;

    private bool _isRunning;
    private DateTime? _thresholdEnteredAt;
    private DateTime _lastEventAt = DateTime.MinValue;
    private bool _eventFiredForCurrentSpike;

    public event EventHandler<double>? CrashDetected;

    public bool IsRunning => _isRunning;

    public CrashDetectionService(ISettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    public void Start()
    {
        if (_isRunning) return;

        if (Accelerometer.Default.IsSupported)
        {
            Accelerometer.Default.ReadingChanged += OnReadingChanged;
            Accelerometer.Default.Start(SensorSpeed.Fastest);
        }

        _isRunning = true;
    }

    public void Stop()
    {
        if (!_isRunning) return;

        if (Accelerometer.Default.IsSupported)
        {
            Accelerometer.Default.Stop();
            Accelerometer.Default.ReadingChanged -= OnReadingChanged;
        }

        _isRunning = false;
        _thresholdEnteredAt = null;
        _eventFiredForCurrentSpike = false;
    }

    private void OnReadingChanged(object? sender, AccelerometerChangedEventArgs e)
    {
        var settings = _settingsService.Load();
        var reading = e.Reading;

        // Total linear acceleration magnitude in m/s².
        double rawMagnitude = Math.Sqrt(
            reading.Acceleration.X * reading.Acceleration.X +
            reading.Acceleration.Y * reading.Acceleration.Y +
            reading.Acceleration.Z * reading.Acceleration.Z) * GravityMs2;

        // Remove gravity offset so a stationary device reads ~0.
        double corrected = Math.Abs(rawMagnitude - GravityMs2);

        bool aboveThreshold = corrected >= settings.CrashAccelerationThreshold;

        if (aboveThreshold)
        {
            _thresholdEnteredAt ??= DateTime.UtcNow;

            if (!_eventFiredForCurrentSpike)
            {
                var durationAbove = (DateTime.UtcNow - _thresholdEnteredAt.Value).TotalMilliseconds;

                if (durationAbove >= settings.CrashDurationThresholdMs)
                {
                    // Enforce cooldown between events.
                    var timeSinceLastEvent = (DateTime.UtcNow - _lastEventAt).TotalMilliseconds;
                    if (timeSinceLastEvent >= CooldownMs)
                    {
                        _lastEventAt = DateTime.UtcNow;
                        _eventFiredForCurrentSpike = true;

                        MainThread.BeginInvokeOnMainThread(() =>
                            CrashDetected?.Invoke(this, corrected));
                    }
                }
            }
        }
        else
        {
            // Reset spike tracking once acceleration drops below threshold.
            _thresholdEnteredAt = null;
            _eventFiredForCurrentSpike = false;
        }
    }
}
