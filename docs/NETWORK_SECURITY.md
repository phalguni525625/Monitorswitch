# MonitorKey Network Security

## Design Philosophy
MonitorKey is a single-user, local-only desktop application. It does not transmit any data to external servers, collect telemetry, or communicate over the network under normal operation.

## Data Handling
- **Configuration data** (hotkey assignments, VCP codes, input values) is stored locally in the application's configuration file within the user's app data directory.
- **No telemetry** is sent. The application does not "phone home."
- **No cloud synchronization** is implemented.

## Local Configuration Storage
MonitorKey stores its settings in the standard .NET user configuration path:
- Windows: `%APPDATA%\MonitorKey\user_settings.json`
- This file contains encrypted or plain-text sensitive settings depending on user preference.

## Permissions Required
- **System hotkey registration**: Uses Windows RegisterHotKey API - requires no special permissions beyond running the application.
- **Monitor control**: Invokes ControlMyMonitor executable or equivalent - the selected executable's permissions apply.
- **Windows startup registration**: Uses Registry key `HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Run` - requires appropriate user privileges.

## Threat Model
- **Local-only attack surface**: All configuration and operation is confined to the local machine.
- **No network endpoints**: MonitorKey does not open any listening ports or outbound connections.
- **Hotkey conflicts**: If another application registers the same hotkey combination, MonitorKey will detect the conflict and refuse to register, explaining the situation to the user.
- **Executable path**: If using ControlMyMonitor, the user must provide the path to the executable. MonitorKey does not bundle or redistribute any third-party software.

## Safety Recommendations
- Always verify the integrity of any external executable (like ControlMyMonitor) before using it with MonitorKey.
- Be cautious about granting "Start with Windows" permission on shared or public computers.
- MonitorKey's configuration file contains plain-text hotkey and monitor settings - protect your user account if privacy is a concern.