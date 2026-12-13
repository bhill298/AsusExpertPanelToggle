# ToggleExpertPanel

Show or hide ASUS ExpertPanel with a Windows shortcut or hotkey.

## Build and use

You'll need Windows and the .NET Framework 4.x C# compiler. If ExpertPanel is installed somewhere other than `C:\Program Files\ASUS ExpertPanel\panel.exe`, change `PanelPath` in [ToggleExpertPanel.cs](ToggleExpertPanel.cs) before building.

Build the launcher from PowerShell in this directory.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
```

Right-click the resulting `ToggleExpertPanel.exe` and create a shortcut. In the shortcut's **Properties → Shortcut**, click **Shortcut key**, press the key combination you want and click **OK**.

## Troubleshooting

The launcher uses ExpertPanel's tray icon when available. If an ASUS update changes how the icon works, the launcher may fall back to starting `panel.exe --openPanel=true`.

To see which windows and tray icon the launcher found, run

```powershell
.\ToggleExpertPanel.exe --inspect
```

Open `windows.txt` beside the executable. An empty report means the launcher found no matching windows. Check that ExpertPanel is running and that `PanelPath` matches its location. The folder must be writable.

## Inspect the ExpertPanel assembly

To print the IL for matching types and methods, install the .NET 10 SDK and run

```powershell
dotnet run --project .\Inspect\Inspect.csproj -- NotifyIcon
```

Pass one or more case-insensitive name fragments. The utility reads `C:\Program Files\ASUS ExpertPanel\panel.dll` by default. Set `INSPECT_ASSEMBLY` to use a different file.
