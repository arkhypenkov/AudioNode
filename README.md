# AudioNode

A lightweight Windows system tray application for controlling microphone mute state, audio loopback, 
and testing noise cancellation.

This app was created because my software noise reduction kept resetting after Windows updates,
and I needed a hotkey for global muting. Maybe it'll help you out too! :) 

## Features

- **Quick Mute/Unmute** - Toggle microphone mute with a global hotkey or tray icon click
- **Audio Feedback** - Plays confirmation sounds when muting/unmuting (sounds were made by me, so feel free to change them to something better :))
- **Audio Loopback** - Route microphone input directly to speakers for real-time monitoring
- **Noise Cancellation Test** - Verify that microphone noise cancellation is working correctly by analyzing audio samples
- **System Tray Integration** - Compact interface with dynamic icons reflecting current mute state
- **Windows Autostart** - Add or remove the application from Windows startup

## Configuration

Settings are stored in `settings.ini` in the application directory:

```ini
[Application]
Hotkey=Ctrl+Shift+M
PreventDefaultHotkeyBehavior=true
TestNoiseCancellationOnStart=false
PathToVoiceConfiguration=
```

### Configuration Options
- **Hotkey** - Global hotkey combination (format: `Modifier+Key`)
- **PreventDefaultHotkeyBehavior** - Blocks the default system behavior of the hotkey when pressed
- **TestNoiseCancellationOnStart** - Automatically runs noise cancellation test on application start
- **PathToVoiceConfiguration** - Optional path to external voice configuration utility/microsoft settings

## System Tray Menu

- **Mute/Unmute** - Toggle microphone mute state
- **Toggle loopback** - Enable/disable audio loopback
- **Start noise test** - Run noise cancellation diagnostic
- **Settings**
  - Open voice configuration (if path is configured)
  - Open settings file
  - Add/Remove from autostart

## Requirements

- Windows
- .NET 8.0 Runtime

## Building

```bash
dotnet build
```
