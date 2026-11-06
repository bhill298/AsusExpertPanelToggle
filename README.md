# ToggleExpertPanel

A small Windows launcher that toggles ASUS ExpertPanel. This is the former
`ToggleExpertPanelFast` implementation, renamed to `ToggleExpertPanel`; the older
implementations have been removed.

When the panel is visible, the launcher sends its windows a deactivation message
so ExpertPanel can dismiss itself. Otherwise it invokes ExpertPanel's tray icon
callback, falling back to starting `panel.exe --openPanel=true` if no tray icon
can be invoked. A named mutex prevents overlapping launcher instances.

## Requirements

- Windows with .NET Framework 4.x (including its C# compiler for rebuilding).
- ASUS ExpertPanel installed at `C:\Program Files\ASUS ExpertPanel\panel.exe`.
  If installed elsewhere, edit `PanelPath` in `ToggleExpertPanel.cs` and rebuild.

The tray callback depends on ASUS ExpertPanel's WinForms implementation and may
need adjustment if ASUS changes it.

## Rebuild

From PowerShell in this directory:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

The script uses the Windows .NET Framework C# compiler to produce
`ToggleExpertPanel.exe` next to the source. No NuGet packages or .NET SDK are
required for the launcher. Executables and other generated outputs are ignored
by Git; rebuild after cloning.

## Use

Run `ToggleExpertPanel.exe`, or point a Windows shortcut or hotkey at it.
Run it again to toggle the panel. Errors appear in a message box.

To record matching windows and tray icon information without toggling the panel:

```powershell
.\ToggleExpertPanel.exe --inspect
```

This writes `windows.txt` beside the executable. That directory must be writable.
The report is generated diagnostic output and is ignored by Git.

## Optional inspection utility

`Inspect/Program.cs` and `Inspect/Inspect.csproj` are a development helper for
printing IL from selected methods in ExpertPanel's managed assembly. This helper
requires the .NET 10 SDK and is not needed to build or run the launcher.

```powershell
dotnet run --project .\Inspect\Inspect.csproj -- NotifyIcon
```

Arguments filter type and method names (case-insensitive substrings); supply at
least one filter to get output. The default assembly is
`C:\Program Files\ASUS ExpertPanel\panel.dll`. Set `INSPECT_ASSEMBLY` to inspect a
different assembly. Its `bin/` and `obj/` outputs are ignored by Git.
