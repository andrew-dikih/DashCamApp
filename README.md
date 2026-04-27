# DashCamApp

A mobile device dash cam app built with **.NET MAUI** targeting **Android** and **iOS**.

## Overview

DashCamApp turns your smartphone into an always-on dashboard camera.
Mount your phone on the windscreen, open the app, and it starts recording immediately.
When a crash is detected the app automatically saves the previous rolling video buffer
**plus** a configurable post-event clip, giving you full footage of the incident.

---

## Features

| Feature | Details |
|---|---|
| **Continuous recording** | Records in a rolling buffer; old footage is discarded automatically |
| **Configurable buffer** | Pre-event buffer (default 30 s) and post-event recording (default 30 s) are adjustable in Settings |
| **Crash detection** | Accelerometer-based impact detection — configurable G-force threshold and duration |
| **Auto clip save** | On crash: saves pre-event buffer + post-event footage to the device's video library |
| **Dashboard-removal detection** | Distinguishes a gentle lift (removal) from a violent impact; pauses recording when the phone is taken off the mount |
| **Background recording** | Recording continues when the user switches to another app (music, maps, etc.) via a foreground service (Android) / background audio session (iOS) |
| **Immediate start** | Recording begins as soon as the app opens — no extra taps required |
| **Settings page** | All thresholds and intervals are user-configurable with live slider previews |
| **Paused mode** | When device removal is detected the app shows a Paused screen; the user must explicitly resume |

---

## Architecture

```
DashCamApp/
├── MauiProgram.cs            — Dependency injection / app bootstrap
├── App.xaml(.cs)             — App lifecycle; starts services on launch
├── AppShell.xaml(.cs)        — Navigation shell / route registration
│
├── Models/
│   └── RecordingSettings.cs  — All configurable thresholds & intervals
│
├── Services/
│   ├── ISettingsService      — Load / save RecordingSettings
│   ├── SettingsService       — MAUI Preferences-backed implementation
│   ├── SettingsServiceStub   — In-memory stub (used in unit tests)
│   ├── IVideoRecordingService — Start/stop recording, rolling buffer, save clips
│   ├── VideoRecordingService — Circular segment buffer + file save pipeline
│   ├── ICrashDetectionService — Subscribe to crash events
│   ├── CrashDetectionService  — Accelerometer spike detection
│   ├── IMovementDetectionService — Subscribe to device-removal events
│   └── MovementDetectionService  — Sustained moderate-G detection
│
├── ViewModels/
│   ├── MainViewModel         — Recording screen state & commands
│   ├── SettingsViewModel     — Settings page bindings & save command
│   └── PausedViewModel       — Resume / exit commands
│
├── Pages/
│   ├── MainPage              — Camera preview + recording indicator
│   ├── SettingsPage          — Slider controls for all settings
│   └── PausedPage            — Shown when device is removed from mount
│
├── Converters/
│   └── StringNotEmptyConverter — Visibility helper
│
├── Platforms/
│   ├── Android/
│   │   ├── AndroidManifest.xml         — Permissions (CAMERA, MICROPHONE, …)
│   │   ├── MainActivity.cs             — KeepScreenOn activity
│   │   ├── MainApplication.cs
│   │   └── DashCamForegroundService.cs — Keeps recording alive in background
│   └── iOS/
│       ├── AppDelegate.cs
│       ├── Info.plist                  — NSCamera/Microphone/Motion usage + UIBackgroundModes
│       └── Program.cs
│
└── Resources/
    ├── AppIcon/   — SVG app icon
    ├── Splash/    — SVG splash screen
    └── Styles/    — Colors.xaml + Styles.xaml (dark theme)

DashCamApp.Tests/
└── SettingsTests.cs  — Unit tests for RecordingSettings & SettingsServiceStub
```

---

## Crash vs. Removal Detection

The accelerometer events are split into two bands:

```
0 ──────── RemovalThreshold ──────── CrashThreshold ──────── ∞
           (default 12 m/s²)          (default 25 m/s²)

   normal       removal band              crash band
  vibration   (gentle pick-up)         (violent impact)
```

* **Removal band** — sustained for ≥ 500 ms → `DeviceRemoved` event → recording paused
* **Crash band** — sustained for ≥ 100 ms → `CrashDetected` event → clip saved

Both thresholds and durations are user-configurable in the Settings page.

---

## Getting Started

### Prerequisites

* [.NET 9 SDK](https://dotnet.microsoft.com/download)
* [MAUI workload](https://learn.microsoft.com/en-us/dotnet/maui/get-started/installation): `dotnet workload install maui`
* Android SDK / Xcode (for device/emulator builds)

### Build & Run

```bash
# Android
dotnet build -f net9.0-android
dotnet run   -f net9.0-android

# iOS (macOS only)
dotnet build -f net9.0-ios
dotnet run   -f net9.0-ios
```

### Unit Tests

```bash
dotnet test DashCamApp.Tests/DashCamApp.Tests.csproj
```

---

## Required Permissions

### Android
| Permission | Reason |
|---|---|
| `CAMERA` | Video recording |
| `RECORD_AUDIO` | Audio alongside video |
| `FOREGROUND_SERVICE` / `FOREGROUND_SERVICE_CAMERA` | Background recording |
| `WAKE_LOCK` | Prevent CPU sleep during recording |
| `READ_MEDIA_VIDEO` / `WRITE_EXTERNAL_STORAGE` | Save clips to device storage |

### iOS
| Key | Reason |
|---|---|
| `NSCameraUsageDescription` | Video recording |
| `NSMicrophoneUsageDescription` | Audio recording |
| `NSMotionUsageDescription` | Crash & removal detection |
| `UIBackgroundModes: audio, processing` | Background recording |
