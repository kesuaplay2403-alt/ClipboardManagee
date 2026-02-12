using ClipboardManagee.Models;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace ClipboardManagee.Converters
{
    /// <summary>
    /// Преобразует ClipboardItemType в background color brush
    /// </summary>
    public class TypeToBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ClipboardItemType type)
            {
                switch (type)
                {
                    case ClipboardItemType.Text:
                        return new SolidColorBrush(Color.FromRgb(239, 246, 255));
                    case ClipboardItemType.Image:
                        return new SolidColorBrush(Color.FromRgb(240, 253, 244));
                    case ClipboardItemType.File:
                        return new SolidColorBrush(Color.FromRgb(250, 245, 255));
                }
            }
            return new SolidColorBrush(Colors.LightGray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// Преобразует ClipboardItemType в foreground color brush
    /// </summary>
    public class TypeToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ClipboardItemType type)
            {
                switch (type)
                {
                    case ClipboardItemType.Text:
                        return new SolidColorBrush(Color.FromRgb(37, 99, 235));
                    case ClipboardItemType.Image:
                        return new SolidColorBrush(Color.FromRgb(5, 150, 105));
                    case ClipboardItemType.File:
                        return new SolidColorBrush(Color.FromRgb(147, 51, 234));
                }
            }
            return new SolidColorBrush(Colors.Gray);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    ///Преобразует ClipboardItemType в to icon geometry
    /// </summary>
    public class TypeToIconConverter : IValueConverter
    {
        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ClipboardItemType type)
            {
                switch (type)
                {
                    case ClipboardItemType.Text:
                        return Geometry.Parse("M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z");
                    case ClipboardItemType.Image:
                        return Geometry.Parse("M4 16l4.586-4.586a2 2 0 012.828 0L16 16m-2-2l1.586-1.586a2 2 0 012.828 0L20 14m-6-6h.01M6 20h12a2 2 0 002-2V6a2 2 0 00-2-2H6a2 2 0 00-2 2v12a2 2 0 002 2z");
                    case ClipboardItemType.File:
                        return Geometry.Parse("M7 21h10a2 2 0 002-2V9.414a1 1 0 00-.293-.707l-5.414-5.414A1 1 0 0012.586 3H7a2 2 0 00-2 2v14a2 2 0 002 2z");
                }
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}