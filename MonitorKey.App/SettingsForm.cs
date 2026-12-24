namespace MonitorKey.App;

using System;
using System.Drawing;
using System.Windows.Forms;

public class SettingsForm : Form
{
    private readonly IMonitorController _monitorController;
    private readonly TextBox _vcpCodeTextBox;
    private readonly TextBox _computerAInputTextBox;
    private readonly TextBox _computerBInputTextBox;
    private readonly Button _testButton;
    private readonly Button _saveButton;
    private readonly Button _cancelButton;
    private readonly Label _vcpCodeLabel;
    private readonly Label _computerALabel;
    private readonly Label _computerBLabel;

    public SettingsForm(IMonitorController monitorController)
    {
        _monitorController = monitorController;

        // Initialize form properties
        this.Text = "MonitorKey - Settings";
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Width = 400;
        this.Height = 250;

        // Initialize controls
        _vcpCodeLabel = new Label { Text = "VCP Code:", Location = new Point(20, 20), AutoSize = true };
        _vcpCodeTextBox = new TextBox { Text = _monitorController.VcpCode, Location = new Point(100, 17), Width = 100 };

        _computerALabel = new Label { Text = "Computer A Input:", Location = new Point(20, 50), AutoSize = true };
        _computerAInputTextBox = new TextBox { Text = _monitorController.ComputerAInput.ToString(), Location = new Point(100, 47), Width = 100 };

        _computerBLabel = new Label { Text = "Computer B Input:", Location = new Point(20, 80), AutoSize = true };
        _computerBInputTextBox = new TextBox { Text = _monitorController.ComputerBInput.ToString(), Location = new Point(100, 77), Width = 100 };

        _testButton = new Button { Text = "Test Connection", Location = new Point(20, 110), Width = 100, Height = 30 };
        _saveButton = new Button { Text = "Save", Location = new Point(140, 110), Width = 100, Height = 30 };
        _cancelButton = new Button { Text = "Cancel", Location = new Point(260, 110), Width = 100, Height = 30 };

        // Add event handlers
        _testButton.Click += TestButton_Click;
        _saveButton.Click += SaveButton_Click;
        _cancelButton.Click += (s, e) => this.Close();

        // Add controls to form
        this.Controls.AddRange(new Control[] {
            _vcpCodeLabel, _vcpCodeTextBox,
            _computerALabel, _computerAInputTextBox,
            _computerBLabel, _computerBInputTextBox,
            _testButton, _saveButton, _cancelButton
        });

        // Set initial focus
        _vcpCodeTextBox.Focus();
    }

    private void TestButton_Click(object? sender, EventArgs e)
    {
        // Parse and validate the VCP code
        if (int.TryParse(_vcpCodeTextBox.Text, out int vcpCode))
        {
            _monitorController.VcpCode = vcpCode.ToString();

            // Parse input values
            if (int.TryParse(_computerAInputTextBox.Text, out int aInput) &&
                int.TryParse(_computerBInputTextBox.Text, out int bInput))
            {
                _monitorController.ComputerAInput = aInput;
                _monitorController.ComputerBInput = bInput;

                // Test the connection by attempting to switch to Computer A
                bool success = _monitorController.SwitchInput(aInput, "Computer A");
                if (success)
                {
                    MessageBox.Show("Test successful! Monitor input switched.", "Test Connection",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Test failed. The monitor control executable may not be configured correctly.", "Test Connection",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Please enter valid numeric values for both Computer A and Computer B inputs.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        else
        {
            MessageBox.Show("Please enter a valid numeric VCP code.", "Input Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        // Parse and validate the VCP code
        if (int.TryParse(_vcpCodeTextBox.Text, out int vcpCode))
        {
            _monitorController.VcpCode = vcpCode.ToString();

            // Parse input values
            if (int.TryParse(_computerAInputTextBox.Text, out int aInput) &&
                int.TryParse(_computerBInputTextBox.Text, out int bInput))
            {
                _monitorController.ComputerAInput = aInput;
                _monitorController.ComputerBInput = bInput;
            }
            else
            {
                MessageBox.Show("Please enter valid numeric values for both Computer A and Computer B inputs.", "Input Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        else
        {
            MessageBox.Show("Please enter a valid numeric VCP code.", "Input Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Try to locate ControlMyMonitor executable
        var openFileDialog = new OpenFileDialog
        {
            Title = "Select ControlMyMonitor Executable",
            Filter = "Executable files (*.exe)|*.exe|All files (*.*)|*.*",
            FileName = _monitorController.ControlMyMonitorPath
        };

        if (openFileDialog.ShowDialog() == DialogResult.OK)
        {
            _monitorController.ControlMyMonitorPath = openFileDialog.FileName;
            MessageBox.Show("ControlMyMonitor path saved successfully.", "Settings Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        this.Close();
    }
}