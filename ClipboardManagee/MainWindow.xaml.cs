using ClipboardManagee.Services;
using ClipboardManagee.ViewModels;
using ClipboardManagee.Windows;
using System.Windows;
using System.Windows.Input;

namespace ClipboardManagee
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var storageService = new StorageService();
            DataContext = new MainViewModel(storageService);
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            var vm = DataContext as MainViewModel;

            if (vm != null)
            {
                var settingsWindow = new SettingsWindow(vm.Settings, new StorageService());
                settingsWindow.Owner = this;
                settingsWindow.ShowDialog();
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}