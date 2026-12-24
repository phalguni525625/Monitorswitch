# MonitorKey Development Guide

## Project Structure
```
MonitorKey/
├── src/
│   └── MonitorKey.App/           # Windows Forms application
├── tests/
│   └── MonitorKey.Tests/         # xUnit test project
├── docs/
│   ├── USER_GUIDE.md
│   ├── DEVELOPMENT.md
│   ├── NETWORK_SECURITY.md
│   ├── TROUBLESHOOTING.md
│   └── IMPLEMENTATION_STATUS.md
├── .github/
│   └── workflows/
│       └── build.yml
├── .gitignore
├── LICENSE
├── README.md
└── MonitorKey.sln
```

## Building and Running
- **Build**: `dotnet build MonitorKey.sln`
- **Run**: `dotnet run --project MonitorKey.App\MonitorKey.App.csproj`
- **Test**: `dotnet test MonitorKey.sln`

## Technology Stack
- **.NET 8.0** - Framework version
- **C#** - Primary language
- **Windows Forms** - Desktop UI
- **xUnit** - Testing framework
- **Git** - Version control

## Key Components
1. **MonitorKey.App** - Main application with:
   - System tray (`NotifyIcon` component)
   - Global hotkey registration (Windows API)
   - Monitor input control service
   - Settings management

2. **MonitorKey.Tests** - Test project containing:
   - Unit tests for hotkey logic
   - Tests for monitor controller service
   - Integration tests (where possible)

## Adding New Features
1. Create a new class in the `MonitorKey.App` project for the feature logic.
2. Add corresponding unit tests in `MonitorKey.Tests`.
3. Update the UI (tray menu or settings form) as needed.
4. Run `dotnet build MonitorKey.sln` to verify compilation.
5. Run `dotnet test MonitorKey.sln` to verify tests pass.

## Package Creation
For creating a portable ZIP release, see the release configuration in `.github/workflows/build.yml`.