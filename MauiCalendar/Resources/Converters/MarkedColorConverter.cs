using System;
using System.Globalization;

namespace MauiCalendar.Resources.Converters
{
    public class MarkedColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type? targetType, object? parameter, CultureInfo? culture)
        {
            return (value is bool b && b) ? Color.FromArgb("#ADD8E6") : Colors.Transparent;
        }

        public object? ConvertBack(object? value, Type? targetType, object? parameter, CultureInfo? culture)
        {
            throw new NotImplementedException();
        }
    }
}

