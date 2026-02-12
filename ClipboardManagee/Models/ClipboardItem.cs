using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace ClipboardManagee.Models
{
    public class ClipboardItem : INotifyPropertyChanged
    {
        private int _id;
        private ClipboardItemType _type;
        private string _content;
        private string _preview;
        private string _timestamp;
        private bool _isPinned;

        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public ClipboardItemType Type
        {
            get => _type;
            set { _type = value; OnPropertyChanged(); }
        }

        public string Content
        {
            get => _content;
            set { _content = value; OnPropertyChanged(); }
        }

        public string Preview
        {
            get => _preview;
            set { _preview = value; OnPropertyChanged(); }
        }

        public string Timestamp
        {
            get => _timestamp;
            set { _timestamp = value; OnPropertyChanged(); }
        }

        public bool IsPinned
        {
            get => _isPinned;
            set { _isPinned = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}