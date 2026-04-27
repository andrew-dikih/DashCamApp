namespace DashCamApp.Services;

/// <summary>
/// Represents the current state of the video recording pipeline.
/// </summary>
public enum RecordingState
{
    Stopped,
    Recording,
    SavingClip,
    Paused
}

/// <summary>
/// Manages continuous video recording with a configurable rolling pre-event
/// buffer, and saves clips to disk when a crash is detected.
/// </summary>
public interface IVideoRecordingService
{
    /// <summary>Current recording state.</summary>
    RecordingState State { get; }

    /// <summary>
    /// Starts (or resumes) the rolling buffer recording session.
    /// This call is idempotent — calling it while already recording is a no-op.
    /// </summary>
    void StartRecording();

    /// <summary>
    /// Stops the recording session and discards the in-memory buffer.
    /// Call this when the user removes the device from the dashboard.
    /// </summary>
    void StopRecording();

    /// <summary>
    /// Triggers the save workflow:
    /// 1. Finalises and saves the pre-event rolling buffer to a file.
    /// 2. Continues recording for <c>PostEventRecordingSeconds</c> more seconds.
    /// 3. Saves that post-event segment to the same or a companion file.
    /// </summary>
    /// <returns>Path(s) of the saved clip file(s), or an empty list on failure.</returns>
    Task<IReadOnlyList<string>> SaveCrashClipAsync();

    /// <summary>Fires whenever the recording state changes.</summary>
    event EventHandler<RecordingState> StateChanged;

    /// <summary>Fires after a crash clip has been saved successfully.</summary>
    event EventHandler<IReadOnlyList<string>> ClipSaved;
}
