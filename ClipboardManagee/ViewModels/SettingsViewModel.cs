using ClipboardManagee.Helpers;
using ClipboardManagee.Models;
using ClipboardManagee.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace ClipboardManagee.ViewModels
{
    public class SettingsViewModel : INotifyPropertyChanged
    {
        private readonly AppSettings _settings;
        private readonly StorageService _storageService;

        public SettingsViewModel(AppSettings settings, StorageService storageService)
        {
            _settings = settings;
            _storageService = storageService;
            SaveCommand = new RelayCommand(SaveSettings);
            CancelCommand = new RelayCommand(CancelSettings);
        }

        public AppSettings Settings => _settings;
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public void SaveSettings()
        {
            try
            {
                _storageService.SaveSettings(_settings);

                // Настройка автозапуска
                ConfigureAutoStart(_settings.AutoStart);

                MessageBox.Show(
                    "Настройки успешно сохранены",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Ошибка сохранения настроек: {ex.Message}",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void CancelSettings()
        {
            // Перезагрузка настроек из файла
            var loaded = _storageService.LoadSettings();
            Settings.AutoStart = loaded.AutoStart;
            Settings.AutoCleanup = loaded.AutoCleanup;
            Settings.MaxItems = loaded.MaxItems;
            Settings.Notifications = loaded.Notifications;
            Settings.CleanupInterval = loaded.CleanupInterval;
            Settings.Theme = loaded.Theme;
            Settings.AccentColor = loaded.AccentColor;
        }

        private void ConfigureAutoStart(bool enable)
        {
            try
            {
                string appName = "ClipboardManager";
                string exePath = System.Reflection.Assembly.GetExecutingAssembly().Location;

                using (var key = Microsoft.Win32.Registry.CurrentUser
                    .OpenSubKey("SOFTWARE\\Microsoft\\Windows\\CurrentVersion\\Run", true))
                {
                    if (enable)
                    {
                        key.SetValue(appName, $"\"{exePath}\" --autostart");
                    }
                    else
                    {
                        key.DeleteValue(appName, false);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка настройки автозапуска: {ex.Message}");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}