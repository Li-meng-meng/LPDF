using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace LPDF.UI.Kit.Converters
{
    /// <summary>
    /// Converts a string value to Visibility - returns Visible if string is not null or empty
    /// </summary>
    public class StringToVisibilityConverter : IValueConverter
    {
        public bool IsInverted { get; set; }

        public bool UseHidden { get; set; }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool hasContent = value != null && !string.IsNullOrEmpty(value.ToString());
            bool result = IsInverted ? !hasContent : hasContent;

            if (result)
            {
                return Visibility.Visible;
            }
            else
            {
                return UseHidden ? Visibility.Hidden : Visibility.Collapsed;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException("Converting from Visibility to string is not supported.");
        }
    }
}