namespace MonitorKey.App;

using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

/// <summary>
/// Monitor controller implementation that uses ControlMyMonitor executable.
/// </summary>
public class ControlMyMonitorController : IMonitorController
{
    private string _vcpCode = "60";
    private int _computerAInput = 17;
    private int _computerBInput = 18;
    private string _controlMyMonitorPath = "";

    /// <summary>
    /// Gets or sets the VCP code for monitor control.
    /// </summary>
    public string VcpCode
    {
        get => _vcpCode;
        set => _vcpCode = value;
    }

    /// <summary>
    /// Gets or sets the input value for Computer A.
    /// </summary>
    public int ComputerAInput
    {
        get => _computerAInput;
        set => _computerAInput = value;
    }

    /// <summary>
    /// Gets or sets the input value for Computer B.
    /// </summary>
    public int ComputerBInput
    {
        get => _computerBInput;
        set => _computerBInput = value;
    }

    /// <summary>
    /// Gets or sets the path to the ControlMyMonitor executable.
    /// </summary>
    public string ControlMyMonitorPath
    {
        get => _controlMyMonitorPath;
        set => _controlMyMonitorPath = value;
    }

    /// <summary>
    /// Gets a value indicating whether the monitor control is available and functional.
    /// </summary>
    public bool IsAvailable
    {
        get
        {
            if (string.IsNullOrEmpty(_controlMyMonitorPath))
                return false;
            return File.Exists(_controlMyMonitorPath);
        }
    }

    /// <summary>
    /// Switches the monitor input to the specified value using ControlMyMonitor.
    /// </summary>
    /// <param name="inputValue">The VCP input value to set.</param>
    /// <param name="computerName">Name of the computer for logging/messaging.</param>
    /// <returns>True if the switch succeeded, false otherwise.</returns>
    public bool SwitchInput(int inputValue, string computerName)
    {
        if (string.IsNullOrEmpty(_controlMyMonitorPath))
        {
            return false;
        }

        if (!File.Exists(_controlMyMonitorPath))
        {
            return false;
        }

        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = _controlMyMonitorPath,
                Arguments = $"\"{_vcpCode}\" \"{inputValue}\"",
                WindowStyle = ProcessWindowStyle.Hidden,
                CreateNoWindow = true,
                UseShellExecute = false
            };

            using var process = Process.Start(psi);
            if (process != null)
            {
                process.WaitForExit(5000); // 5 second timeout
                return process.ExitCode == 0;
            }

            return false;
        }
        catch (Exception ex)
        {
            // Log the exception - in a real app, use a logger
            System.Diagnostics.Debug.WriteLine($"Monitor control error: {ex.Message}");
            return false;
        }
    }
}