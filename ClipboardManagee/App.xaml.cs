using System.Windows;

namespace ClipboardManagee
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            if (e.Args.Length > 0 && e.Args[0] == "--autostart")
            {
                StartupUri = null;
                MainWindow = new MainWindow();
                MainWindow.Hide();
            }

            base.OnStartup(e);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                var mainWindow = MainWindow as MainWindow;
                mainWindow?.Close();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка при выходе: {ex.Message}");
            }

            base.OnExit(e);
        }
    }
}
