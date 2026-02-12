using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ClipboardManagee.Models
{
    public class AppSettings : INotifyPropertyChanged
    {
        private bool _autoStart = true;
        private bool _autoCleanup = false;
        private int _maxItems = 100;
        private bool _notifications = true;
        private string _cleanupInterval = "Никогда";
        private string _theme = "Светлая";
        private string _accentColor = "Blue";

        public bool AutoStart
        {
            get => _autoStart;
            set { _autoStart = value; OnPropertyChanged(); }
        }

        public bool AutoCleanup
        {
            get => _autoCleanup;
            set { _autoCleanup = value; OnPropertyChanged(); }
        }

        public int MaxItems
        {
            get => _maxItems;
            set { _maxItems = value; OnPropertyChanged(); }
        }

        public bool Notifications
        {
            get => _notifications;
            set { _notifications = value; OnPropertyChanged(); }
        }

        public string CleanupInterval
        {
            get => _cleanupInterval;
            set { _cleanupInterval = value; OnPropertyChanged(); }
        }

        public string Theme
        {
            get => _theme;
            set { _theme = value; OnPropertyChanged(); }
        }

        public string AccentColor
        {
            get => _accentColor;
            set { _accentColor = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}