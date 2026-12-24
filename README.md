# MonitorKey

**MonitorKey** is a lightweight Windows utility that allows you to switch your monitor's input source between two computers using configurable global keyboard shortcuts.

## Purpose
Replace manual batch-file and PowerShell workflows with a clean Windows application that runs quietly in the background. MonitorKey provides system-wide hotkeys to switch monitor input without opening console windows or clicking files manually.

## Features
- **System tray application**: Runs in the background without a permanent main window
- **Global keyboard shortcuts**: Switch monitor inputs when any application is focused
- **Configurable VCP codes**: Set custom Video Control Panel codes and input values
- **ControlMyMonitor integration**: Use an existing ControlMyMonitor executable or native APIs
- **Settings screen**: Edit hotkeys, VCP codes, and input values
- **Startup support**: Optional automatic launch with Windows
- **Notifications**: Success/failure feedback when switching inputs
- **Clean shutdown**: Proper resource disposal on exit

## Quick Start
1. Extract the portable ZIP package
2. Run `MonitorKey.App.exe`
3. Right-click the tray icon and configure your settings
4. Use your configured hotkeys to switch between Computer A and Computer B

## Building from Source
```powershell
# Clone or extract this repository
cd MonitorKey
dotnet build MonitorKey.sln

# Run the application
dotnet run --project src/MonitorKey.App/MonitorKey.App.csproj

# Run tests
dotnet test MonitorKey.sln
```

## License
This project is licensed under the MIT License - see the LICENSE file for details.