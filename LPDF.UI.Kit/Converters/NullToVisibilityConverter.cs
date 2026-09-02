using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace LPDF.UI.Kit.Converters
{
    /// <summary>
    /// Converts null values to Visibility.Collapsed and non-null values to Visibility.Visible.
    /// </summary>
    public class NullToVisibilityConverter : IValueConverter
    {
        /// <summary>
        /// Gets or sets whether to invert the conversion logic.
        /// </summary>
        public bool IsInverted { get; set; }

        /// <summary>
        /// Converts a value to Visibility based on whether it is null.
        /// </summary>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isVisible = value != null;

            if (IsInverted)
                isVisible = !isVisible;

            return isVisible ? Visibility.Visible : Visibility.Collapsed;
        }

        /// <summary>
        /// Converts Visibility back to a value (not implemented).
        /// </summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException("ConvertBack is not implemented for NullToVisibilityConverter");
        }
    }

    /// <summary>
    /// Converts null values to Visibility.Hidden and non-null values to Visibility.Visible.
    /// </summary>
    public class NullToVisibilityHiddenConverter : IValueConverter
    {
        /// <summary>
        /// Gets or sets whether to invert the conversion logic.
        /// </summary>
        public bool IsInverted { get; set; }

        /// <summary>
        /// Converts a value to Visibility based on whether it is null.
        /// </summary>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isVisible = value != null;

            if (IsInverted)
                isVisible = !isVisible;

            return isVisible ? Visibility.Visible : Visibility.Hidden;
        }

        /// <summary>
        /// Converts Visibility back to a value (not implemented).
        /// </summary>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException("ConvertBack is not implemented for NullToVisibilityHiddenConverter");
        }
    }
}
