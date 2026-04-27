using Microsoft.Maui.Devices.Sensors;

namespace DashCamApp.Services;

/// <summary>
/// Distinguishes dashboard-removal motion from crash impacts by tracking
/// sustained, moderate-level acceleration rather than a brief violent spike.
///
/// Algorithm
/// ─────────
/// A crash produces a very short, very high-G spike (detected by
/// <see cref="CrashDetectionService"/>).  Picking up a phone from a mount
/// produces a lower but sustained change in acceleration.
///
/// 1. Subscribe to <see cref="Accelerometer.ReadingChanged"/>.
/// 2. Compute net acceleration (gravity removed).
/// 3. If magnitude is between the removal threshold and the crash threshold
///    for at least <c>RemovalDurationThresholdMs</c> ms, fire
///    <see cref="DeviceRemoved"/>.
/// 4. If magnitude exceeds the crash threshold the event is suppressed here
///    (the <see cref="CrashDetectionService"/> handles that case).
/// </summary>
public class MovementDetectionService : IMovementDetectionService
{
    private const double GravityMs2 = 9.81;
    // Cooldown between consecutive removal events (ms).
    private const int CooldownMs = 10_000;

    private readonly ISettingsService _settingsService;

    private bool _isRunning;
    private DateTime? _thresholdEnteredAt;
    private DateTime _lastEventAt = DateTime.MinValue;
    private bool _eventFiredForCurrentMovement;

    public event EventHandler<double>? DeviceRemoved;

    public bool IsRunning => _isRunning;

    public MovementDetectionService(ISettingsService settingsService)
    {
        _settingsService = settingsService;
    }

    public void Start()
    {
        if (_isRunning) return;

        if (Accelerometer.Default.IsSupported)
        {
            Accelerometer.Default.ReadingChanged += OnReadingChanged;
            Accelerometer.Default.Start(SensorSpeed.UI);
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
        _eventFiredForCurrentMovement = false;
    }

    private void OnReadingChanged(object? sender, AccelerometerChangedEventArgs e)
    {
        var settings = _settingsService.Load();
        var reading = e.Reading;

        double rawMagnitude = Math.Sqrt(
            reading.Acceleration.X * reading.Acceleration.X +
            reading.Acceleration.Y * reading.Acceleration.Y +
            reading.Acceleration.Z * reading.Acceleration.Z) * GravityMs2;

        double corrected = Math.Abs(rawMagnitude - GravityMs2);

        // Only flag removal if we're in the "moderate motion" band —
        // above removal threshold but below crash threshold.
        bool inRemovalBand =
            corrected >= settings.RemovalAccelerationThreshold &&
            corrected < settings.CrashAccelerationThreshold;

        if (inRemovalBand)
        {
            _thresholdEnteredAt ??= DateTime.UtcNow;

            if (!_eventFiredForCurrentMovement)
            {
                var durationAbove = (DateTime.UtcNow - _thresholdEnteredAt.Value).TotalMilliseconds;

                if (durationAbove >= settings.RemovalDurationThresholdMs)
                {
                    var timeSinceLastEvent = (DateTime.UtcNow - _lastEventAt).TotalMilliseconds;
                    if (timeSinceLastEvent >= CooldownMs)
                    {
                        _lastEventAt = DateTime.UtcNow;
                        _eventFiredForCurrentMovement = true;

                        MainThread.BeginInvokeOnMainThread(() =>
                            DeviceRemoved?.Invoke(this, corrected));
                    }
                }
            }
        }
        else
        {
            _thresholdEnteredAt = null;
            _eventFiredForCurrentMovement = false;
        }
    }
}
