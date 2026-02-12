using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Windows;
using System.Windows.Interop;
using ClipboardManagee.Models;

namespace ClipboardManagee.Services
{
    public class ClipboardService
    {
        private HwndSource _hwndSource;

        public event EventHandler<ClipboardChangedEventArgs> ClipboardChanged;

        public void StartMonitoring(Window window)
        {
            var helper = new WindowInteropHelper(window);
            _hwndSource = HwndSource.FromHwnd(helper.Handle);
            _hwndSource.AddHook(WndProc);


            NativeMethods.AddClipboardFormatListener(helper.Handle);
        }

        public void StopMonitoring()
        {
            if (_hwndSource != null)
            {
                var helper = new WindowInteropHelper(Application.Current.MainWindow);
                NativeMethods.RemoveClipboardFormatListener(helper.Handle);
                _hwndSource.RemoveHook(WndProc);
            }
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            const int WM_CLIPBOARDUPDATE = 0x031D;

            if (msg == WM_CLIPBOARDUPDATE)
            {
                OnClipboardChanged();
                handled = true;
            }

            return IntPtr.Zero;
        }

        private void OnClipboardChanged()
        {
            ClipboardItem item = null;

            if (Clipboard.ContainsText())
            {
                var text = Clipboard.GetText();
                item = new ClipboardItem
                {
                    Type = ClipboardItemType.Text,
                    Content = text,
                    Preview = text.Length > 100 ? text.Substring(0, 100) + "..." : text,
                    Timestamp = "Только что"
                };
            }
            else if (Clipboard.ContainsImage())
            {
                item = new ClipboardItem
                {
                    Type = ClipboardItemType.Image,
                    Content = "clipboard_image.png",
                    Preview = "Изображение из буфера обмена",
                    Timestamp = "Только что"
                };
            }
            else if (Clipboard.ContainsFileDropList())
            {
                var files = Clipboard.GetFileDropList();
                item = new ClipboardItem
                {
                    Type = ClipboardItemType.File,
                    Content = string.Join("; ", files),
                    Preview = $"{files.Count} файл(ов)",
                    Timestamp = "Только что"
                };
            }

            ClipboardChanged?.Invoke(this, new ClipboardChangedEventArgs { Item = item });
        }
    }

    public class ClipboardChangedEventArgs : EventArgs
    {
        public ClipboardItem Item { get; set; }
    }

    internal static class NativeMethods
    {
        [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
        [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
        internal static extern bool AddClipboardFormatListener(IntPtr hwnd);

        [System.Runtime.InteropServices.DllImport("user32.dll", SetLastError = true)]
        [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
        internal static extern bool RemoveClipboardFormatListener(IntPtr hwnd);
    }
}