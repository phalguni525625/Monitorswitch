namespace MonitorKey.App;

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

public class MainForm : Form
{
    // Windows API constants for hotkey management
    private const int WM_HOTKEY = 0x0312;
    private const int MOD_ALT = 0x0001;
    private const int MOD_CONTROL = 0x0002;
    private const int MOD_SHIFT = 0x0004;
    private const int HOTKEY_ID_SWITCH_A = 1;
    private const int HOTKEY_ID_SWITCH_B = 2;

    // P/Invoke declarations for RegisterHotKey/UnregisterHotKey
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    // Services
    private readonly IMonitorController _monitorController;

    // Tray icon and menu
    private readonly NotifyIcon _trayIcon;
    private readonly ContextMenuStrip _trayMenu;
    private readonly System.Windows.Forms.Timer _doubleClickTimer;
    private bool _isExiting;

    // Hotkey configuration
    private Keys _hotkeyAModifier = Keys.Control | Keys.Alt;
    private Keys _hotkeyBModifier = Keys.Control | Keys.Alt;
    private bool _hotkeysRegistered = false;

    // Hotkey virtual key codes
    private const int VK_A = 0x41;
    private const int VK_B = 0x42;

    public MainForm()
    {
        // Initialize form properties
        this.Text = "MonitorKey";
        this.ShowInTaskbar = false;
        this.StartPosition = FormStartPosition.Manual;
        this.WindowState = FormWindowState.Minimized;

        // Initialize the monitor controller service
        _monitorController = new ControlMyMonitorController();

        // Initialize tray icon
        _trayIcon = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Text = "MonitorKey",
            Visible = true
        };

        // Initialize tray context menu
        _trayMenu = new ContextMenuStrip();

        // Add menu items explicitly
        var itemA = new ToolStripMenuItem("Switch to Computer A");
        var itemB = new ToolStripMenuItem("Switch to Computer B");
        var sep = new ToolStripSeparator();
        var itemSettings = new ToolStripMenuItem("Settings");
        var itemLogs = new ToolStripMenuItem("View Logs");
        var sep2 = new ToolStripSeparator();
        var itemAbout = new ToolStripMenuItem("About MonitorKey");
        var itemExit = new ToolStripMenuItem("Exit");

        // Add click handlers
        itemA.Click += (s, e) => SwitchComputer("A");
        itemB.Click += (s, e) => SwitchComputer("B");
        itemExit.Click += (s, e) => Application.Exit();
        itemAbout.Click += (s, e) =>
        {
            MessageBox.Show("MonitorKey\nOpen-source Windows monitor input switcher\n\nSwitch between two computers using global hotkeys.",
                "About MonitorKey", MessageBoxButtons.OK, MessageBoxIcon.Information);
        };
        itemSettings.Click += (s, e) =>
        {
            using var settingsForm = new SettingsForm(_monitorController);
            settingsForm.ShowDialog();
        };
        itemLogs.Click += (s, e) =>
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            var logPath = Path.Combine(appData, "MonitorKey", "logs");
            if (Directory.Exists(logPath))
            {
                MessageBox.Show($"Log files are located at:\n{logPath}", "View Logs", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("No log files found. The application will create logs on first monitor switch operation.", "View Logs", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        };

        // Build the tray menu with hotkey info
        _trayMenu.Items.Add(itemA);
        _trayMenu.Items.Add(itemB);
        _trayMenu.Items.Add(sep);
        _trayMenu.Items.Add(itemSettings);
        _trayMenu.Items.Add(itemLogs);
        _trayMenu.Items.Add(sep2);
        _trayMenu.Items.Add(itemAbout);
        _trayMenu.Items.Add(itemExit);

        _trayMenu.Opening += TrayMenu_Opening;

        _trayIcon.ContextMenuStrip = _trayMenu;
        _trayIcon.DoubleClick += TrayIcon_DoubleClick;

        // Double-click detection timer
        _doubleClickTimer = new System.Windows.Forms.Timer { Interval = 500 };
        _doubleClickTimer.Tick += (s, e) => _isExiting = false;

        // Wire up form load to hide to tray
        this.Load += MainForm_Load;
        this.KeyPreview = true; // Capture keyboard input at form level
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        // Hide this form immediately - application runs in tray only
        this.Hide();

        // Register global hotkeys after form is fully initialized
        RegisterHotKeys();
    }

    private void TrayMenu_Opening(object? sender, CancelEventArgs e)
    {
    }

    private void TrayIcon_DoubleClick(object? sender, EventArgs e)
    {
        // Double-click exits the application
        if (!_isExiting)
        {
            _isExiting = true;
            Application.Exit();
        }
    }

    /// <summary>
    /// Registers the global hotkeys for switching monitor inputs.
    /// Uses Windows RegisterHotKey API via P/Invoke.
    /// </summary>
    private void RegisterHotKeys()
    {
        // Unregister any previously registered hotkeys
        UnregisterHotKeys();

        // Helper to compute modifier mask (Alt, Control, Shift only)
        int GetModifierMask(Keys modifiers)
        {
            int mask = 0;
            if ((modifiers & Keys.Alt) == Keys.Alt) mask |= MOD_ALT;
            if ((modifiers & Keys.Control) == Keys.Control) mask |= MOD_CONTROL;
            if ((modifiers & Keys.Shift) == Keys.Shift) mask |= MOD_SHIFT;
            return mask;
        }

        // Register hotkey for Computer A - default: Ctrl+Alt+1
        int modifierMaskA = GetModifierMask(_hotkeyAModifier);
        bool successA = RegisterHotKey(this.Handle, HOTKEY_ID_SWITCH_A,
            modifierMaskA, (int)Keys.D1); // Virtual key code for '1'

        // Register hotkey for Computer B - default: Ctrl+Alt+2
        int modifierMaskB = GetModifierMask(_hotkeyBModifier);
        bool successB = RegisterHotKey(this.Handle, HOTKEY_ID_SWITCH_B,
            modifierMaskB, (int)Keys.D2); // Virtual key code for '2'

        _hotkeysRegistered = successA && successB;
    }

    /// <summary>
    /// Unregisters all previously registered hotkeys.
    /// </summary>
    private void UnregisterHotKeys()
    {
        UnregisterHotKey(this.Handle, HOTKEY_ID_SWITCH_A);
        UnregisterHotKey(this.Handle, HOTKEY_ID_SWITCH_B);
        _hotkeysRegistered = false;
    }

    /// <summary>
    /// Windows WndProc to handle hotkey messages.
    /// Override to receive WM_HOTKEY messages when global hotkeys are active.
    /// </summary>
    protected override void WndProc(ref Message m)
    {
        base.WndProc(ref m);

        if (m.Msg == WM_HOTKEY)
        {
            int hotkeyId = m.WParam.ToInt32();

            switch (hotkeyId)
            {
                case HOTKEY_ID_SWITCH_A:
                    SwitchComputer("A");
                    break;
                case HOTKEY_ID_SWITCH_B:
                    SwitchComputer("B");
                    break;
            }
        }
    }

    /// <summary>
    /// Shows a notification balloon on the tray icon.
    /// </summary>
    /// <param name="message">The notification message.</param>
    /// <param name="title">The notification title.</param>
    /// <param name="icon">The icon type.</param>
    private void ShowNotification(string message, string title, MessageBoxIcon icon = MessageBoxIcon.Information)
    {
        _trayIcon.BalloonTipText = message;
        _trayIcon.ShowBalloonTip(3000);
        switch (icon)
        {
            case MessageBoxIcon.Error:
                _trayIcon.BalloonTipIcon = System.Windows.Forms.ToolTipIcon.Error;
                break;
            case MessageBoxIcon.Warning:
                _trayIcon.BalloonTipIcon = System.Windows.Forms.ToolTipIcon.Warning;
                break;
            case MessageBoxIcon.Information:
                _trayIcon.BalloonTipIcon = System.Windows.Forms.ToolTipIcon.Info;
                break;
            case MessageBoxIcon.None:
                _trayIcon.BalloonTipIcon = System.Windows.Forms.ToolTipIcon.Info;
                break;
        }
        _trayIcon.Text = title;
    }

    /// <summary>
    /// Switches the monitor input to the specified computer.
    /// </summary>
    /// <param name="computer">"A" or "B"</param>
    private void SwitchComputer(string computer)
    {
        try
        {
            ShowNotification($"Switching {computer}...", "MonitorKey");

            // Use the monitor controller service to switch input
            var inputValue = computer == "A" ? _monitorController.ComputerAInput : _monitorController.ComputerBInput;

            if (_monitorController.SwitchInput(inputValue, computer))
            {
                ShowNotification($"{computer} input switched successfully.", "MonitorKey");
            }
            else
            {
                ShowNotification($"Failed to switch {computer} input.", "MonitorKey", MessageBoxIcon.Error);
            }
        }
        catch (Exception ex)
        {
            ShowNotification($"Error switching {computer} input: {ex.Message}", "MonitorKey", MessageBoxIcon.Error);
        }
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        // Ensure tray icon is disposed on application exit
        _trayIcon.Visible = false;
        _trayIcon.Dispose();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);

        // Register hotkeys after the handle is created
        if (!_hotkeysRegistered)
        {
            RegisterHotKeys();
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        // Unregister hotkeys when form is closed
        UnregisterHotKeys();
        _trayIcon.Visible = false;
        _trayIcon.Dispose();
        base.OnFormClosed(e);
    }

    /// <summary>
    /// Releases all resources used by the form.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
        }
        base.Dispose(disposing);
    }
}