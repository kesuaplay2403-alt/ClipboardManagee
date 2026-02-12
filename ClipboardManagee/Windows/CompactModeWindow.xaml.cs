using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ClipboardManagee.Windows
{
    /// <summary>
    /// Логика взаимодействия для CompactModeWindow.xaml
    /// </summary>
    public partial class CompactModeWindow : Window
    {
        public CompactModeWindow()
        {
            InitializeComponent();
            PositionWindowBottomRight();
        }

        private void PositionWindowBottomRight()
        {
            var workArea = SystemParameters.WorkArea;
            this.Left = workArea.Right - this.Width - 32;
            this.Top = workArea.Bottom - this.Height - 32;
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        private void MaximizeButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ShowAllButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
        }

        private void CurrentItem_Click(object sender, MouseButtonEventArgs e)
        {
            var viewModel = this.DataContext as ViewModels.CompactModeViewModel;
            if (viewModel?.CurrentItem != null)
            {
                try
                {
                    Clipboard.SetText(viewModel.CurrentItem.Content);
                }

                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при копировании: {ex.Message}",
                                  "Ошибка",
                                  MessageBoxButton.OK,
                                  MessageBoxImage.Error);
                }
            }
        }
    }
}