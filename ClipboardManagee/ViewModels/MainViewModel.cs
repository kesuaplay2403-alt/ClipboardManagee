using ClipboardManagee.Helpers;
using ClipboardManagee.Models;
using ClipboardManagee.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace ClipboardManagee.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public StorageService StorageService => _storageService;
        private readonly StorageService _storageService;
        private ObservableCollection<ClipboardItem> _allItems;
        private ObservableCollection<ClipboardItem> _clipboardItems;
        private string _searchQuery;
        private string _activeFilter = "all";
        private readonly AppSettings _settings;
        private readonly System.Timers.Timer _cleanupTimer;

        public MainViewModel(StorageService storageService)
        {
            _storageService = storageService;
            _settings = _storageService.LoadSettings();

            InitializeData();

            _cleanupTimer = new System.Timers.Timer(3600000);
            _cleanupTimer.Elapsed += OnCleanupTimerElapsed;
            _cleanupTimer.AutoReset = true;
            _cleanupTimer.Enabled = _settings.AutoCleanup;

            PinCommand = new RelayCommand<ClipboardItem>(PinItem);
            CopyCommand = new RelayCommand<ClipboardItem>(CopyItem);
            DeleteCommand = new RelayCommand<ClipboardItem>(DeleteItem);
            FilterCommand = new RelayCommand<string>(ApplyFilter);

            _settings.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(AppSettings.AutoCleanup))
                {
                    _cleanupTimer.Enabled = _settings.AutoCleanup;
                }
                else if (e.PropertyName == nameof(AppSettings.MaxItems))
                {
                    EnforceMaxItemsLimit();
                }
            };
        }

        public ObservableCollection<ClipboardItem> ClipboardItems
        {
            get => _clipboardItems;
            set { _clipboardItems = value; OnPropertyChanged(); }
        }

        public string SearchQuery
        {
            get => _searchQuery;
            set
            {
                _searchQuery = value;
                OnPropertyChanged();
                FilterItems();
            }
        }

        public int ItemCount => ClipboardItems?.Count ?? 0;
        public int PinnedCount => ClipboardItems?.Count(x => x.IsPinned) ?? 0;
        public AppSettings Settings => _settings;

        public ICommand PinCommand { get; }
        public ICommand CopyCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand FilterCommand { get; }

        private void InitializeData()
        {
            _allItems = new ObservableCollection<ClipboardItem>();
            ClipboardItems = new ObservableCollection<ClipboardItem>(_allItems);
        }

        public void AddClipboardItem(ClipboardItem item, bool showNotification)
        {
            if (item == null || string.IsNullOrWhiteSpace(item.Content))
                return;

            var recentItems = _allItems.Take(5);
            if (recentItems.Any(x => x.Content == item.Content && x.Type == item.Type))
            {
                return;
            }

            item.Id = _allItems.Count > 0 ? _allItems.Max(x => x.Id) + 1 : 1;

            _allItems.Insert(0, item);

            FilterItems();

            EnforceMaxItemsLimit();

            if (showNotification && Settings.Notifications)
            {
                ShowNotification(item);
            }

            OnPropertyChanged(nameof(ItemCount));
            OnPropertyChanged(nameof(PinnedCount));
        }

        private void EnforceMaxItemsLimit()
        {
            if (_allItems.Count > Settings.MaxItems)
            {
                var removableItems = _allItems
                    .Where(x => !x.IsPinned)
                    .OrderBy(x => x.Id)
                    .Take(_allItems.Count - Settings.MaxItems)
                    .ToList();

                foreach (var item in removableItems)
                {
                    _allItems.Remove(item);
                }

                FilterItems();
                OnPropertyChanged(nameof(ItemCount));
            }
        }

        private void ShowNotification(ClipboardItem item)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                var text = new System.Windows.Controls.TextBlock
                {
                    Text = $"📋 Скопировано: {(item.Preview.Length > 50 ? item.Preview.Substring(0, 50) + "..." : item.Preview)}",
                    Foreground = System.Windows.Media.Brushes.White,
                    FontSize = 14,
                    FontWeight = System.Windows.FontWeights.Medium,
                    TextWrapping = System.Windows.TextWrapping.Wrap,
                    MaxWidth = 400
                };

                var border = new System.Windows.Controls.Border
                {
                    Background = new System.Windows.Media.SolidColorBrush(
                        System.Windows.Media.Color.FromRgb(37, 99, 235)),
                    Padding = new Thickness(16, 12, 16, 12),
                    CornerRadius = new System.Windows.CornerRadius(8),
                    Child = text
                };

                var popup = new System.Windows.Controls.Primitives.Popup
                {
                    Child = border,
                    Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom,
                    HorizontalOffset = -200,
                    VerticalOffset = -100,
                    StaysOpen = false
                };

                popup.IsOpen = true;

                System.Threading.Tasks.Task.Delay(3000).ContinueWith(_ =>
                    Application.Current.Dispatcher.Invoke(() => popup.IsOpen = false));
            });
        }

        private void PinItem(ClipboardItem item)
        {
            if (item != null)
            {
                item.IsPinned = !item.IsPinned;
                FilterItems();
                OnPropertyChanged(nameof(PinnedCount));
            }
        }

        private void CopyItem(ClipboardItem item)
        {
            if (item != null)
            {
                try
                {
                    Clipboard.SetText(item.Content);

                    item.Timestamp = "Только что";
                    OnPropertyChanged(nameof(ClipboardItems));

                    MessageBox.Show("Текст скопирован в буфер обмена", "Успешно",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка копирования: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void DeleteItem(ClipboardItem item)
        {
            if (item != null)
            {
                _allItems.Remove(item);
                FilterItems();
                OnPropertyChanged(nameof(ItemCount));
                OnPropertyChanged(nameof(PinnedCount));
            }
        }

        private void ApplyFilter(string filter)
        {
            _activeFilter = filter;
            FilterItems();
        }

        private void FilterItems()
        {
            var filtered = _allItems.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchQuery))
            {
                filtered = filtered.Where(x =>
                    x.Preview?.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) == true ||
                    x.Content?.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) == true);
            }

            switch (_activeFilter)
            {
                case "pinned":
                    filtered = filtered.Where(x => x.IsPinned);
                    break;
                case "text":
                    filtered = filtered.Where(x => x.Type == ClipboardItemType.Text);
                    break;
                case "images":
                    filtered = filtered.Where(x => x.Type == ClipboardItemType.Image);
                    break;
                case "files":
                    filtered = filtered.Where(x => x.Type == ClipboardItemType.File);
                    break;
            }

            filtered = filtered.OrderByDescending(x => x.IsPinned).ThenByDescending(x => x.Id);

            ClipboardItems = new ObservableCollection<ClipboardItem>(filtered);
            OnPropertyChanged(nameof(ItemCount));
            OnPropertyChanged(nameof(PinnedCount));
        }

        private void OnCleanupTimerElapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            if (!Settings.AutoCleanup || Settings.CleanupInterval == "Никогда")
                return;

            Application.Current.Dispatcher.Invoke(() =>
            {
                try
                {
                    int daysToKeep = ParseCleanupInterval(Settings.CleanupInterval);
                    var cutoffDate = DateTime.Now.AddDays(-daysToKeep);

                    var itemsToRemove = _allItems
                        .Where(x => !x.IsPinned &&
                                   DateTime.TryParse(x.Timestamp, out var date) &&
                                   date < cutoffDate)
                        .ToList();

                    foreach (var item in itemsToRemove)
                    {
                        _allItems.Remove(item);
                    }

                    FilterItems();
                    OnPropertyChanged(nameof(ItemCount));

                    _storageService.SaveItems(_allItems);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка автоочистки: {ex.Message}");
                }
            });
        }

        private int ParseCleanupInterval(string interval)
        {
            return interval switch
            {
                "1 день" => 1,
                "7 дней" => 7,
                "30 дней" => 30,
                "90 дней" => 90,
                _ => 30
            };
        }

        public List<ClipboardItem> GetAllItems() => _allItems.ToList();

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}