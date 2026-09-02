using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace LPDF.UI.Kit.Converters
{
    /// <summary>
    /// Converts a boolean value to a Visibility value
    /// </summary>
    public class BooleanToVisibilityConverter : IValueConverter
    {
        public bool IsInverted { get; set; }

        public bool UseHidden { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool boolValue)
            {
                bool result = IsInverted ? !boolValue : boolValue;

                if (result)
                {
                    return Visibility.Visible;
                }
                else
                {
                    return UseHidden ? Visibility.Hidden : Visibility.Collapsed;
                }
            }

            return UseHidden ? Visibility.Hidden : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Visibility visibility)
            {
                bool result = visibility == Visibility.Visible;
                return IsInverted ? !result : result;
            }

            return false;
        }
    }
}