<div align="center">
  <img src="KeyFlowStudio/Images/DSLogo.png" alt="DarkSolutions logo" width="100" />

  # KeyFlow Studio

  **Reusable text workflows. One shortcut away.**

  A lightweight Windows desktop utility for typing reusable text sheets into the active application.

  ![Windows](https://img.shields.io/badge/Windows-x64-0078D4?logo=windows)
  ![.NET](https://img.shields.io/badge/.NET-8-512BD4?logo=dotnet)
  ![License](https://img.shields.io/badge/License-MIT-green)

  **[Download latest release](../../releases/latest)** · [Report an issue](../../issues/new/choose)
</div>

## Screenshots

### Main window

Manage your sheets, configure timing and repeat options, and monitor cooldown progress in one place.

<div align="center">
  <img src="docs/screenshots/main-window.png" alt="KeyFlow Studio main window with sheet editor, timing options and cooldown progress" width="763" />
</div>

### Compact mode

Keep the essential Start / Stop controls, cooldown progress and status visible while using other applications.

<div align="center">
  <img src="docs/screenshots/compact-mode.png" alt="KeyFlow Studio compact mode with cooldown progress and Start and Stop buttons" width="322" />
</div>

## Features

- **Sheet library:** create, save, select, import and export reusable `.txt` sheets.
- **Flexible timing:** configurable start delay, character delay and cooldowns.
- **Global shortcuts:** custom start and stop hotkeys (default F6 / F7).
- **Repeat control:** run once, a fixed number of times, or until stopped.
- **Compact mode:** keep essential controls and cooldown progress visible.
- **Always on top**, automatic settings persistence and optional mouse click after Enter.
- **English and German** interface and built-in help.

## Download and run

1. Open [Releases](../../releases/latest).
2. Download `KeyFlowStudio.exe` from Assets (not the source code ZIP).
3. Run the executable on Windows 10/11 x64. No separate .NET installation is needed for the self-contained release.
4. Test with Notepad before using another application.

The executable is unsigned unless the release notes explicitly say otherwise. Windows may show a SmartScreen warning. Verify the source and SHA-256 checksum before running downloaded binaries; do not disable Windows security.

## Quick start

1. Create a sheet using **New** and enter its name and text.
2. Click **Save sheet** to add it to your library.
3. Set the timing and repeat options.
4. Focus the destination text field and press **F6** (or click Start and switch to the destination during the start delay).
5. Press **F7** or click Stop to cancel.

### Sheet syntax

```text
Hello!|
This is a sample sheet.|
Goodbye!|
```

`|` simulates Enter. Ordinary line breaks are ignored, so they can be used to organize the sheet. Without a trailing `|`, the final text is typed but Enter is not pressed. The target application determines what Enter does.

### Timing and settings

| Option | Meaning |
| --- | --- |
| Message delay (s) | Wait after Enter when further content follows |
| Sheet delay (s) | Wait before the next repeated run |
| Typing (ms/char) | Delay between typed characters; smaller means faster |
| Start delay | Time to focus the target before typing begins |
| Repeat sheet | Enables repeated execution |
| Number of runs | Total runs including the first; 0 means unlimited when repeat is enabled |
| AutoClick | Click current mouse position shortly after Enter |
| Always on top | Keep the utility above other windows |

**Import Sheet** opens a text file from disk; **Export Sheet** writes the editor content to a chosen file. Selecting a saved sheet loads it automatically. Save edits before switching sheets.

## Local data and limitations

Settings and the last editor contents are stored locally in `%APPDATA%\KeyFlowStudio\settings.json`. Saved sheets are under `%APPDATA%\KeyFlowStudio\Sheets`. This is plain text, not encrypted storage. Avoid placing secrets in sheets. No account or network service is required by the app.

KeyFlow Studio sends simulated keyboard input to the currently focused Windows application. Keep the intended field focused. Locked or disconnected Remote Desktop sessions and elevated applications can prevent input. It is not a background messaging service. Only automate applications where you have permission; respect platform rules and avoid spam.

## Build from source

Requirements: Windows, .NET 8 SDK, and Visual Studio with the .NET desktop development workload (optional for CLI builds).

```powershell
dotnet build KeyFlowStudio.sln -c Release
```

To publish a standalone Windows x64 executable:

```powershell
dotnet publish KeyFlowStudio/KeyFlowStudio.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:PublishTrimmed=false -p:DebugType=None -p:DebugSymbols=false -o publish
```

## Contributing & license

Bug reports and feature requests are welcome via GitHub Issues. Please include steps to reproduce and your Windows version, but do not attach private sheet contents.

MIT license — see [LICENSE.txt](LICENSE.txt). Built with C#, WPF and [InputSimulator](https://www.nuget.org/packages/InputSimulator/1.0.4).
