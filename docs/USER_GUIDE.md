# MonitorKey User Guide

## Overview
MonitorKey is a lightweight Windows utility that allows you to switch your monitor's input source between two computers using configurable global keyboard shortcuts.

## Installation
1. Download the portable ZIP package from the releases page.
2. Extract the ZIP to any folder.
3. Run `MonitorKey.App.exe` to start the application.

## Getting Started
1. On first launch, MonitorKey will show a tray icon in your system notification area.
2. Right-click the tray icon to access the menu.
3. Go to **Settings** to configure your monitor switching preferences.

## Configuration

### Monitor Input Settings
- **VCP Code**: The Video Control Panel code to adjust (default: `60`).
- **Computer A Input**: The input value for the first computer (default: `17`).
- **Computer B Input**: The input value for the second computer (default: `18`).

### Hotkey Settings
- **Switch to Computer A**: Global keyboard shortcut to switch to Computer A's monitor input.
- **Switch to Computer B**: Global keyboard shortcut to switch to Computer B's monitor input.
- Both shortcuts are fully configurable - you can choose any combination of Ctrl, Alt, Shift, and Win modifiers with a letter key.

### Startup Behavior
- Enable "Start with Windows" to have MonitorKey launch automatically when you log in.
- This setting is disabled by default.

### Tray Menu
- **Switch to Computer A**: Immediately switch monitor input to Computer A.
- **Switch to Computer B**: Immediately switch monitor input to Computer B.
- **Settings**: Open the configuration window.
- **View Logs**: Open the application log file.
- **About MonitorKey**: Show application version and information.
- **Exit**: Close MonitorKey completely.

## Usage
1. Press your configured hotkey to switch Computer A's input.
2. Press your configured hotkey to switch Computer B's input.
3. The application will display a notification when a switch succeeds or fails.
4. MonitorKey runs in the background without opening any console windows.

## Troubleshooting
- If hotkeys don't work, ensure no other application is using the same shortcut.
- If monitor switching fails, verify the VCP code and input values are correct for your monitor.
- If the application fails to start with Windows, check that you have sufficient permissions.
- See the Troubleshooting documentation for more details.