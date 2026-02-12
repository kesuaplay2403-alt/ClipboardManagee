using ClipboardManagee.Models;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace ClipboardManagee.Converters
{
    public class CachedTypeToIconConverter : IValueConverter
    {
        private static readonly Dictionary<ClipboardItemType, Geometry> _cache = new()
    {
        { ClipboardItemType.Text, Geometry.Parse("M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z") },
        { ClipboardItemType.Image, Geometry.Parse("M4 16l4.586-4.586a2 2 0 012.828 0L16 16m-2-2l1.586-1.586a2 2 0 012.828 0L20 14m-6-6h.01M6 20h12a2 2 0 002-2V6a2 2 0 00-2-2H6a2 2 0 00-2 2v12a2 2 0 002 2z") },
        { ClipboardItemType.File, Geometry.Parse("M7 21h10a2 2 0 002-2V9.414a1 1 0 00-.293-.707l-5.414-5.414A1 1 0 0012.586 3H7a2 2 0 00-2 2v14a2 2 0 002 2z") }
    };

        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ClipboardItemType type && _cache.TryGetValue(type, out var geometry))
                return geometry;
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}