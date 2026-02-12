using ClipboardManagee.Models;
using ClipboardManagee.Services;
using ClipboardManagee.ViewModels;
using System.Windows;

namespace ClipboardManagee.Windows
{
    /// <summary>
    /// Логика взаимодействия для SettingsWindow.xaml
    /// </summary>
    public partial class SettingsWindow : Window
    {
        private readonly SettingsViewModel _viewModel;
        private readonly StorageService _storageService;
        private readonly AppSettings _originalSettings;

        public SettingsWindow(AppSettings settings, StorageService storageService)
        {
            InitializeComponent();
            _storageService = storageService;

            _originalSettings = new AppSettings
            {
                AutoStart = settings.AutoStart,
                AutoCleanup = settings.AutoCleanup,
                MaxItems = settings.MaxItems,
                Notifications = settings.Notifications,
                CleanupInterval = settings.CleanupInterval,
                Theme = settings.Theme,
                AccentColor = settings.AccentColor
            };

            _viewModel = new SettingsViewModel(settings, storageService);
            DataContext = _viewModel;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.Settings.AutoStart = _originalSettings.AutoStart;
            _viewModel.Settings.AutoCleanup = _originalSettings.AutoCleanup;
            _viewModel.Settings.MaxItems = _originalSettings.MaxItems;
            _viewModel.Settings.Notifications = _originalSettings.Notifications;
            _viewModel.Settings.CleanupInterval = _originalSettings.CleanupInterval;
            _viewModel.Settings.Theme = _originalSettings.Theme;
            _viewModel.Settings.AccentColor = _originalSettings.AccentColor;

            Close();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.SaveSettings();
            Close();
        }
    }
}
