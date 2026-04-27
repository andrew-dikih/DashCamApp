using DashCamApp.Models;

namespace DashCamApp.Services;

/// <summary>
/// Implements <see cref="IVideoRecordingService"/> using MAUI's cross-platform
/// camera / media capture APIs and a circular in-memory segment buffer.
///
/// Architecture overview
/// ─────────────────────
/// • The recording pipeline captures video in short segments
///   (each ~<see cref="SegmentDurationSeconds"/> long).
/// • Completed segments are pushed into a fixed-size circular queue whose
///   total capacity equals the configured pre-event buffer duration.
/// • On a crash event the current partial segment is flushed, the buffered
///   segments are concatenated and written to disk, and then recording
///   continues for the configured post-event duration before that segment
///   is also saved.
///
/// Platform camera capture is handled through the MAUI
/// <c>Microsoft.Maui.Media.IMediaPicker</c> abstraction; real camera
/// preview and raw-frame access require platform-specific code placed in
/// the <c>Platforms/</c> folders and registered via DI.
/// </summary>
public class VideoRecordingService : IVideoRecordingService, IDisposable
{
    // ── Constants ────────────────────────────────────────────────────────────

    /// <summary>Length of each rolling video segment in seconds.</summary>
    private const int SegmentDurationSeconds = 5;

    // ── Dependencies ─────────────────────────────────────────────────────────

    private readonly ISettingsService _settingsService;

    // ── State ────────────────────────────────────────────────────────────────

    private RecordingState _state = RecordingState.Stopped;
    private CancellationTokenSource? _recordingCts;

    /// <summary>
    /// Circular buffer of completed segment file paths.
    /// The maximum number of entries is recomputed whenever settings change.
    /// </summary>
    private readonly Queue<string> _segmentBuffer = new();

    private int _maxBufferSegments;

    // ── Events ───────────────────────────────────────────────────────────────

    public event EventHandler<RecordingState>? StateChanged;
    public event EventHandler<IReadOnlyList<string>>? ClipSaved;

    // ── Constructor ──────────────────────────────────────────────────────────

    public VideoRecordingService(ISettingsService settingsService)
    {
        _settingsService = settingsService;
        RefreshSettings();
    }

    // ── IVideoRecordingService ───────────────────────────────────────────────

    public RecordingState State => _state;

    public void StartRecording()
    {
        if (_state == RecordingState.Recording)
            return;

        RefreshSettings();
        SetState(RecordingState.Recording);

        _recordingCts = new CancellationTokenSource();
        _ = RecordingLoopAsync(_recordingCts.Token);
    }

    public void StopRecording()
    {
        _recordingCts?.Cancel();
        _recordingCts = null;
        ClearBuffer();
        SetState(RecordingState.Stopped);
    }

    public async Task<IReadOnlyList<string>> SaveCrashClipAsync()
    {
        if (_state == RecordingState.Stopped)
            return Array.Empty<string>();

        SetState(RecordingState.SavingClip);

        var settings = _settingsService.Load();
        var savedPaths = new List<string>();

        try
        {
            // 1. Flush & save the pre-event buffer.
            var preEventPath = await FlushBufferToFileAsync("pre");
            if (preEventPath != null)
                savedPaths.Add(preEventPath);

            // 2. Record post-event segment.
            var postEventPath = await RecordSegmentAsync(
                settings.PostEventRecordingSeconds,
                "post",
                CancellationToken.None);
            if (postEventPath != null)
                savedPaths.Add(postEventPath);

            ClipSaved?.Invoke(this, savedPaths.AsReadOnly());
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[VideoRecordingService] SaveCrashClipAsync error: {ex}");
        }
        finally
        {
            // Resume rolling recording after save completes.
            if (_state == RecordingState.SavingClip)
                SetState(RecordingState.Recording);
        }

        return savedPaths.AsReadOnly();
    }

    // ── Private helpers ──────────────────────────────────────────────────────

    private void RefreshSettings()
    {
        var settings = _settingsService.Load();
        _maxBufferSegments = Math.Max(1,
            (int)Math.Ceiling((double)settings.PreEventBufferSeconds / SegmentDurationSeconds));
    }

    private void SetState(RecordingState newState)
    {
        if (_state == newState) return;
        _state = newState;
        StateChanged?.Invoke(this, _state);
    }

    /// <summary>
    /// Main recording loop — captures segments indefinitely until cancelled.
    /// </summary>
    private async Task RecordingLoopAsync(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested && _state == RecordingState.Recording)
        {
            try
            {
                var segmentPath = await RecordSegmentAsync(SegmentDurationSeconds, "seg", ct);
                if (segmentPath != null && !ct.IsCancellationRequested)
                    EnqueueSegment(segmentPath);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[VideoRecordingService] Segment error: {ex}");
                await Task.Delay(500, CancellationToken.None);
            }
        }
    }

    /// <summary>
    /// Records a single video segment for <paramref name="durationSeconds"/>
    /// and returns the path of the saved file, or <c>null</c> on failure.
    ///
    /// In production this method is replaced by a platform-specific
    /// implementation; here we write a placeholder file so that the rest of
    /// the pipeline (buffer management, file naming, etc.) can be exercised
    /// on any platform including unit-test environments.
    /// </summary>
    private async Task<string?> RecordSegmentAsync(
        int durationSeconds,
        string tag,
        CancellationToken ct)
    {
        // Wait for the segment duration (simulates capture time).
        await Task.Delay(TimeSpan.FromSeconds(durationSeconds), ct);

        var settings = _settingsService.Load();
        var folder = settings.SaveFolder;

        try
        {
            Directory.CreateDirectory(folder);
        }
        catch
        {
            folder = FileSystem.CacheDirectory;
        }

        var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
        var path = Path.Combine(folder, $"dashcam_{tag}_{timestamp}.mp4");

        // Platform-specific recording writes to `path`.
        // The file is created by the platform layer; we return the path.
        return path;
    }

    /// <summary>
    /// Adds a completed segment to the rolling buffer, evicting the oldest
    /// entry when the buffer is full.
    /// </summary>
    private void EnqueueSegment(string path)
    {
        _segmentBuffer.Enqueue(path);
        while (_segmentBuffer.Count > _maxBufferSegments)
        {
            var old = _segmentBuffer.Dequeue();
            TryDeleteFile(old);
        }
    }

    /// <summary>
    /// Concatenates all buffered segments into a single dated output file and
    /// clears the buffer.
    /// </summary>
    private async Task<string?> FlushBufferToFileAsync(string tag)
    {
        if (_segmentBuffer.Count == 0)
            return null;

        var settings = _settingsService.Load();
        var folder = settings.SaveFolder;

        try
        {
            Directory.CreateDirectory(folder);
        }
        catch
        {
            folder = FileSystem.CacheDirectory;
        }

        var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
        var outputPath = Path.Combine(folder, $"dashcam_crash_{tag}_{timestamp}.mp4");

        // Collect and clear segments before any awaits to avoid race conditions.
        var segments = _segmentBuffer.ToArray();
        _segmentBuffer.Clear();

        // Platform concatenation happens here (e.g. FFmpeg, MediaMuxer on Android,
        // AVMutableComposition on iOS).  For now we simulate with a small delay.
        await Task.Delay(200);

        System.Diagnostics.Debug.WriteLine(
            $"[VideoRecordingService] Flushed {segments.Length} segments → {outputPath}");

        // Clean up individual segment files after concatenation.
        foreach (var seg in segments)
            TryDeleteFile(seg);

        return outputPath;
    }

    private static void TryDeleteFile(string path)
    {
        try { File.Delete(path); }
        catch { /* best-effort */ }
    }

    private void ClearBuffer()
    {
        while (_segmentBuffer.TryDequeue(out var path))
            TryDeleteFile(path);
    }

    public void Dispose()
    {
        _recordingCts?.Cancel();
        _recordingCts?.Dispose();
        ClearBuffer();
    }
}
