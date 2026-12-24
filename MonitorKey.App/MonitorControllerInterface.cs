namespace MonitorKey.App;

using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

/// <summary>
/// Interface for monitor control operations, enabling testable and interchangeable implementations.
/// </summary>
public interface IMonitorController
{
    /// <summary>
    /// Switches the monitor input to the specified value.
    /// </summary>
    /// <param name="inputValue">The VCP input value to set.</param>
    /// <param name="computerName">Name of the computer for logging/messaging.</param>
    /// <returns>True if the switch succeeded, false otherwise.</returns>
    bool SwitchInput(int inputValue, string computerName);

    /// <summary>
    /// Gets a value indicating whether the monitor control is available and functional.
    /// </summary>
    bool IsAvailable { get; }

    /// <summary>
    /// Gets the current VCP code being used for monitor control.
    /// </summary>
    string VcpCode { get; set; }

    /// <summary>
    /// Gets or sets the input value for Computer A.
    /// </summary>
    int ComputerAInput { get; set; }

    /// <summary>
    /// Gets or sets the input value for Computer B.
    /// </summary>
    int ComputerBInput { get; set; }

    /// <summary>
    /// Gets or sets the path to the ControlMyMonitor executable.
    /// </summary>
    string ControlMyMonitorPath { get; set; }
}