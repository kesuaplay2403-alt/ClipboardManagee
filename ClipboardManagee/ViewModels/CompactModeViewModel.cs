using ClipboardManagee.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using ClipboardManagee.Helpers;

namespace ClipboardManagee.ViewModels
{
    public class CompactModeViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<ClipboardItem> _allItems;
        private ObservableCollection<ClipboardItem> _filteredItems;
        private int _currentIndex;
        private string _activeFilter = "all";

        public CompactModeViewModel()
        {
            InitializeData();

            PreviousCommand = new RelayCommand(NavigatePrevious, CanNavigatePrevious);
            NextCommand = new RelayCommand(NavigateNext, CanNavigateNext);
            FilterCommand = new RelayCommand<string>(ApplyFilter);
        }

        #region Properties

        public ClipboardItem CurrentItem =>
            FilteredItems != null && FilteredItems.Count > 0 && CurrentIndex >= 0 && CurrentIndex < FilteredItems.Count
                ? FilteredItems[CurrentIndex]
                : null;

        public int CurrentIndex
        {
            get => _currentIndex;
            set
            {
                _currentIndex = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(CurrentItem));
                OnPropertyChanged(nameof(CurrentIndexDisplay));
                OnPropertyChanged(nameof(CanNavigate));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public int CurrentIndexDisplay => CurrentIndex + 1;

        public int TotalItems => FilteredItems?.Count ?? 0;

        public bool CanNavigate => TotalItems > 1;

        public ObservableCollection<ClipboardItem> FilteredItems
        {
            get => _filteredItems;
            set
            {
                _filteredItems = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(TotalItems));
                OnPropertyChanged(nameof(CurrentItem));
                OnPropertyChanged(nameof(CanNavigate));
            }
        }

        #endregion

        #region Commands

        public ICommand PreviousCommand { get; }
        public ICommand NextCommand { get; }
        public ICommand FilterCommand { get; }

        #endregion

        #region Methods

        private void InitializeData()
        {
            _allItems = new ObservableCollection<ClipboardItem>
            {
                new ClipboardItem
                {
                    Id = 1,
                    Type = ClipboardItemType.Text,
                    Content = "https://github.com/microsoft/fluent-ui-system",
                    Preview = "https://github.com/microsoft/fluent-ui-system",
                    Timestamp = "2м",
                    IsPinned = true
                },
                new ClipboardItem
                {
                    Id = 2,
                    Type = ClipboardItemType.Image,
                    Content = "Screenshot_2026-01-22.png",
                    Preview = "Screenshot_2026-01-22.png",
                    Timestamp = "15м",
                    IsPinned = false
                },
                new ClipboardItem
                {
                    Id = 3,
                    Type = ClipboardItemType.Text,
                    Content = "git commit -m \"Update clipboard manager UI\"",
                    Preview = "git commit -m \"Update clipboard manager UI\"",
                    Timestamp = "5ч",
                    IsPinned = false
                },
                new ClipboardItem
                {
                    Id = 4,
                    Type = ClipboardItemType.Text,
                    Content = "Заметки со встречи: планирование Q1 с руководителями команд",
                    Preview = "Заметки со встречи: планирование Q1 с руководителями команд",
                    Timestamp = "Вчера",
                    IsPinned = false
                },
                new ClipboardItem
                {
                    Id = 5,
                    Type = ClipboardItemType.File,
                    Content = "C:\\Documents\\Презентация_Q1_2026.pptx",
                    Preview = "Презентация_Q1_2026.pptx",
                    Timestamp = "2д",
                    IsPinned = false
                }
            };

            FilteredItems = new ObservableCollection<ClipboardItem>(_allItems);
            CurrentIndex = 0;
        }

        private bool CanNavigatePrevious()
        {
            return TotalItems > 1;
        }

        private void NavigatePrevious()
        {
            if (CurrentIndex > 0)
                CurrentIndex--;
            else
                CurrentIndex = TotalItems - 1;
        }

        private bool CanNavigateNext()
        {
            return TotalItems > 1;
        }

        private void NavigateNext()
        {
            if (CurrentIndex < TotalItems - 1)
                CurrentIndex++;
            else
                CurrentIndex = 0;
        }

        private void ApplyFilter(string filter)
        {
            _activeFilter = filter;

            var filtered = _allItems.AsEnumerable();

            switch (filter)
            {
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

            FilteredItems = new ObservableCollection<ClipboardItem>(filtered);
            CurrentIndex = 0;
        }

        #endregion

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}