using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;

namespace ClipboardManagee.Services
{
    public class HotkeyService
    {
        private const int WM_HOTKEY = 0x0312;
        private HwndSource _hwndSource;
        private readonly int _showHotkeyId = 1;
        private readonly int _compactHotkeyId = 2;
        private Window _mainWindow;

        public void RegisterHotkeys(Window mainWindow)
        {
            _mainWindow = mainWindow;
            var helper = new WindowInteropHelper(mainWindow);
            _hwndSource = HwndSource.FromHwnd(helper.Handle);
            _hwndSource.AddHook(WndProc);

            // Регистрация: Win+V - показать главное окно
            RegisterHotKey(helper.Handle, _showHotkeyId, 0x0008, 0x56); // MOD_WIN + 'V'

            // Регистрация: Win+Shift+V - компактный режим
            RegisterHotKey(helper.Handle, _compactHotkeyId, 0x0008 | 0x0004, 0x56); // MOD_WIN | MOD_SHIFT + 'V'
        }

        public void UnregisterHotkeys()
        {
            if (_hwndSource != null && _hwndSource.Handle != IntPtr.Zero)
            {
                var helper = new WindowInteropHelper(_mainWindow);
                UnregisterHotKey(helper.Handle, _showHotkeyId);
                UnregisterHotKey(helper.Handle, _compactHotkeyId);
                _hwndSource.RemoveHook(WndProc);
                _hwndSource = null;
            }
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_HOTKEY)
            {
                int id = wParam.ToInt32();
                Application.Current.Dispatcher.Invoke(() =>
                {
                    switch (id)
                    {
                        case 1: // Win+V
                            ShowMainWindow();
                            break;
                        case 2: // Win+Shift+V
                            ShowCompactMode();
                            break;
                    }
                });
                handled = true;
            }
            return IntPtr.Zero;
        }

        private void ShowMainWindow()
        {
            if (_mainWindow == null || !_mainWindow.IsVisible)
            {
                _mainWindow?.Show();
                _mainWindow?.Activate();
            }
            else
            {
                _mainWindow.Hide();
            }
        }

        private void ShowCompactMode()
        {
            var compactWindow = new Windows.CompactModeWindow();
            compactWindow.Show();
            compactWindow.Activate();
        }

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    }
}