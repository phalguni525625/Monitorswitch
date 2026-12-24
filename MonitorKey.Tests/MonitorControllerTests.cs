using Xunit;
using MonitorKey.App;

namespace MonitorKey.Tests
{
    /// <summary>
    /// Tests for the MonitorController service.
    /// </summary>
    public class MonitorControllerTests
    {
        private readonly ControlMyMonitorController _controller;

        public MonitorControllerTests()
        {
            _controller = new ControlMyMonitorController();
        }

        [Fact]
        public void VcpCode_DefaultValue_Is60()
        {
            // Assert
            Assert.Equal("60", _controller.VcpCode);
        }

        [Fact]
        public void VcpCode_CanBeSet()
        {
            // Act
            _controller.VcpCode = "70";

            // Assert
            Assert.Equal("70", _controller.VcpCode);
        }

        [Fact]
        public void ComputerAInput_DefaultValue_Is17()
        {
            // Assert
            Assert.Equal(17, _controller.ComputerAInput);
        }

        [Fact]
        public void ComputerAInput_CanBeSet()
        {
            // Act
            _controller.ComputerAInput = 18;

            // Assert
            Assert.Equal(18, _controller.ComputerAInput);
        }

        [Fact]
        public void ComputerBInput_DefaultValue_Is18()
        {
            // Assert
            Assert.Equal(18, _controller.ComputerBInput);
        }

        [Fact]
        public void ComputerBInput_CanBeSet()
        {
            // Act
            _controller.ComputerBInput = 19;

            // Assert
            Assert.Equal(19, _controller.ComputerBInput);
        }

        [Fact]
        public void ControlMyMonitorPath_DefaultIsEmpty()
        {
            // Assert
            Assert.Equal(string.Empty, _controller.ControlMyMonitorPath);
        }

        [Fact]
        public void ControlMyMonitorPath_CanBeSet()
        {
            // Act
            _controller.ControlMyMonitorPath = "C:\\Path\\To\\ControlMyMonitor.exe";

            // Assert
            Assert.Equal("C:\\Path\\To\\ControlMyMonitor.exe", _controller.ControlMyMonitorPath);
        }

        [Fact]
        public void IsAvailable_WhenPathIsEmpty_ReturnsFalse()
        {
            // Assert
            Assert.False(_controller.IsAvailable);
        }

        [Fact]
        public void IsAvailable_WhenPathDoesNotExist_ReturnsFalse()
        {
            // Arrange
            _controller.ControlMyMonitorPath = "C:\\NonExistent\\Path.exe";

            // Assert
            Assert.False(_controller.IsAvailable);
        }

        [Fact]
        public void IsAvailable_WhenPathExists_ReturnsTrue()
        {
            // Arrange - use a real existing file
            var tempFile = Path.Combine(Path.GetTempPath(), "MonitorKeyTestIsAvailable.txt");
            File.WriteAllText(tempFile, "test");
            _controller.ControlMyMonitorPath = tempFile;

            // Assert
            Assert.True(_controller.IsAvailable);

            // Cleanup
            File.Delete(tempFile);
        }

        [Fact]
        public void SwitchInput_WhenPathIsEmpty_ReturnsFalse()
        {
            // Act
            var result = _controller.SwitchInput(17, "Computer A");

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void SwitchInput_WhenPathIsNull_ReturnsFalse()
        {
            // Arrange
            _controller.ControlMyMonitorPath = null;

            // Act
            var result = _controller.SwitchInput(17, "Computer A");

            // Assert
            Assert.False(result);
        }
    }
}