# MonitorKey Troubleshooting

## Hotkeys Don't Work
### Possible Causes and Fixes:
1. **Another app using the same hotkey**: MonitorKey will show a conflict dialog on startup. Try assigning different hotkey modifiers or keys.
2. **Hotkey not registered**: Ensure MonitorKey is running in the tray (not just launched and exited).
3. **Focus issues**: Hotkeys work globally, but some applications may block key events.

## Monitor Switching Fails
### Possible Causes and Fixes:
1. **Incorrect VCP code**: Verify the VCP code matches your monitor. Use monitor manufacturer's OSD menu or a utility like ControlMyMonitor to find the correct code.
2. **Incorrect input values**: Input values `17` and `18` are defaults for specific Samsung monitors. Your monitor may use different values.
3. **ControlMyMonitor not found**: If you've selected a ControlMyMonitor executable, ensure the path is correct and the executable is valid.
4. **Monitor not accessible**: Some monitors restrict VCP control when another source is active, or when the monitor is in power-saving mode.

## Application Won't Start with Windows
### Possible Causes and Fixes:
1. **Insufficient permissions**: Ensure you run MonitorKey once manually before enabling startup, or right-click the shortcut "Run as administrator" first.
2. **Registry path blocked**: The startup registry key may be blocked by Group Policy. Check local GPO settings.

## Application Crashes on Launch
### Possible Causes and Fixes:
1. **Corrupt configuration file**: Delete the `user_settings.json` file in your app data folder and restart.
2. **Missing dependencies**: Ensure .NET 8.0 Runtime is installed.

## Monitor Not Detected
### Possible Causes and Fixes:
1. **Multiple monitors**: If you have more than 2 physical monitors, configure which display each computer's input maps to in the Settings form.
2. **EDID read failure**: Some monitors do not expose their EDID data reliably. This is a hardware limitation, not a software bug.

## ControlMyMonitor Integration Issues
### Possible Causes and Fixes:
1. **"File not found" error**: The selected ControlMyMonitor executable path is incorrect. Browse to the correct location.
2. "Access denied" error**: Ensure the executable has proper permissions and is not blocked by Windows Defender or other security software.
3. **"Unknown monitor" error**: Your monitor may not support VCP code 60. Try different VCP codes or consult your monitor's documentation.

## Performance and Resource Usage
- MonitorKey is designed to be lightweight - it uses minimal CPU and memory when running in the background.
- If you notice high resource usage, check for runaway hotkey polling or multiple instances.
- To completely stop MonitorKey, use the "Exit" option in the tray menu (right-click the icon).