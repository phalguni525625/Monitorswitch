namespace MonitorKey.App;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();
        
        // Create the main form which will initialize the tray icon and then hide
        using var mainForm = new MainForm();
        Application.Run(mainForm);
    }
}