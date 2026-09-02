using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace LPDF.UI.Kit.Converters
{
    /// <summary>
    /// Multi-value converter that combines multiple boolean values with AND logic.
    /// </summary>
    public class MultiBooleanAndConverter : IMultiValueConverter
    {
        /// <summary>
        /// Converts multiple boolean values to a single boolean using AND logic.
        /// </summary>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            foreach (var value in values)
            {
                if (value is bool boolValue)
                {
                    if (!boolValue)
                        return false;
                }
                else if (value == null || value == DependencyProperty.UnsetValue)
                {
                    return false;
                }
            }
            return true;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException("ConvertBack is not implemented for MultiBooleanAndConverter");
        }
    }

    /// <summary>
    /// Multi-value converter that combines multiple boolean values with OR logic.
    /// </summary>
    public class MultiBooleanOrConverter : IMultiValueConverter
    {
        /// <summary>
        /// Converts multiple boolean values to a single boolean using OR logic.
        /// </summary>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            foreach (var value in values)
            {
                if (value is bool boolValue)
                {
                    if (boolValue)
                        return true;
                }
            }
            return false;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException("ConvertBack is not implemented for MultiBooleanOrConverter");
        }
    }

    /// <summary>
    /// Multi-value converter for arithmetic operations on numeric values.
    /// </summary>
    public class ArithmeticMultiConverter : IMultiValueConverter
    {
        /// <summary>
        /// Gets or sets the arithmetic operation to perform.
        /// </summary>
        public ArithmeticOperation Operation { get; set; } = ArithmeticOperation.Add;

        /// <summary>
        /// Converts multiple numeric values using the specified arithmetic operation.
        /// </summary>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 0)
                return 0.0;

            double result = 0.0;
            bool firstValue = true;

            foreach (var value in values)
            {
                if (value == null || value == DependencyProperty.UnsetValue)
                    continue;

                double numValue = System.Convert.ToDouble(value, CultureInfo.InvariantCulture);

                switch (Operation)
                {
                    case ArithmeticOperation.Add:
                        result += numValue;
                        break;
                    case ArithmeticOperation.Subtract:
                        if (firstValue)
                        {
                            result = numValue;
                            firstValue = false;
                        }
                        else
                        {
                            result -= numValue;
                        }
                        break;
                    case ArithmeticOperation.Multiply:
                        if (firstValue)
                        {
                            result = numValue;
                            firstValue = false;
                        }
                        else
                        {
                            result *= numValue;
                        }
                        break;
                    case ArithmeticOperation.Divide:
                        if (firstValue)
                        {
                            result = numValue;
                            firstValue = false;
                        }
                        else if (numValue != 0)
                        {
                            result /= numValue;
                        }
                        break;
                    case ArithmeticOperation.Min:
                        if (firstValue)
                        {
                            result = numValue;
                            firstValue = false;
                        }
                        else
                        {
                            result = Math.Min(result, numValue);
                        }
                        break;
                    case ArithmeticOperation.Max:
                        if (firstValue)
                        {
                            result = numValue;
                            firstValue = false;
                        }
                        else
                        {
                            result = Math.Max(result, numValue);
                        }
                        break;
                }
            }

            return result;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException("ConvertBack is not implemented for ArithmeticMultiConverter");
        }
    }

    /// <summary>
    /// Defines arithmetic operations for the ArithmeticMultiConverter.
    /// </summary>
    public enum ArithmeticOperation
    {
        Add,
        Subtract,
        Multiply,
        Divide,
        Min,
        Max
    }

    /// <summary>
    /// Multi-value converter for creating size objects (Width/Height).
    /// </summary>
    public class SizeMultiConverter : IMultiValueConverter
    {
        /// <summary>
        /// Converts two numeric values to a Size object.
        /// </summary>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length >= 2)
            {
                double width = values[0] != null && values[0] != DependencyProperty.UnsetValue
                    ? System.Convert.ToDouble(values[0], CultureInfo.InvariantCulture)
                    : 0.0;

                double height = values[1] != null && values[1] != DependencyProperty.UnsetValue
                    ? System.Convert.ToDouble(values[1], CultureInfo.InvariantCulture)
                    : 0.0;

                return new Size(width, height);
            }
            return new Size(0, 0);
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            if (value is Size size)
            {
                return new object[] { size.Width, size.Height };
            }
            return new object[] { 0.0, 0.0 };
        }
    }

    /// <summary>
    /// Multi-value converter for creating Rect objects (rectangles).
    /// </summary>
    public class RectMultiConverter : IMultiValueConverter
    {
        /// <summary>
        /// Converts four numeric values (x, y, width, height) to a Rect object.
        /// </summary>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length >= 4)
            {
                double x = values[0] != null && values[0] != DependencyProperty.UnsetValue
                    ? System.Convert.ToDouble(values[0], CultureInfo.InvariantCulture)
                    : 0.0;

                double y = values[1] != null && values[1] != DependencyProperty.UnsetValue
                    ? System.Convert.ToDouble(values[1], CultureInfo.InvariantCulture)
                    : 0.0;

                double width = values[2] != null && values[2] != DependencyProperty.UnsetValue
                    ? System.Convert.ToDouble(values[2], CultureInfo.InvariantCulture)
                    : 0.0;

                double height = values[3] != null && values[3] != DependencyProperty.UnsetValue
                    ? System.Convert.ToDouble(values[3], CultureInfo.InvariantCulture)
                    : 0.0;

                return new Rect(x, y, width, height);
            }
            return Rect.Empty;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            if (value is Rect rect && !rect.IsEmpty)
            {
                return new object[] { rect.X, rect.Y, rect.Width, rect.Height };
            }
            return new object[] { 0.0, 0.0, 0.0, 0.0 };
        }
    }

    /// <summary>
    /// Multi-value converter for creating Thickness objects (margins/padding).
    /// </summary>
    public class ThicknessMultiConverter : IMultiValueConverter
    {
        /// <summary>
        /// Converts numeric values to a Thickness object.
        /// Can accept 1 value (all sides), 2 values (horizontal, vertical), or 4 values (left, top, right, bottom).
        /// </summary>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 0)
                return new Thickness(0);

            // Convert values to doubles
            var doubleValues = new double[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                if (values[i] != null && values[i] != DependencyProperty.UnsetValue)
                {
                    doubleValues[i] = System.Convert.ToDouble(values[i], CultureInfo.InvariantCulture);
                }
            }

            switch (doubleValues.Length)
            {
                case 1:
                    return new Thickness(doubleValues[0]); // All sides
                case 2:
                    return new Thickness(doubleValues[0], doubleValues[1], doubleValues[0], doubleValues[1]); // Horizontal, Vertical
                case 4:
                    return new Thickness(doubleValues[0], doubleValues[1], doubleValues[2], doubleValues[3]); // Left, Top, Right, Bottom
                default:
                    return new Thickness(0);
            }
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            if (value is Thickness thickness)
            {
                return new object[] { thickness.Left, thickness.Top, thickness.Right, thickness.Bottom };
            }
            return new object[] { 0.0 };
        }
    }

    /// <summary>
    /// Multi-value converter for creating SolidColorBrush from color components.
    /// </summary>
    public class ColorToBrushMultiConverter : IMultiValueConverter
    {
        /// <summary>
        /// Converts color components (A, R, G, B) or (R, G, B) to a SolidColorBrush.
        /// </summary>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length >= 3)
            {
                byte a = 255;
                byte r = 0;
                byte g = 0;
                byte b = 0;

                // Parse values
                if (values.Length >= 4 && values[0] != null && values[0] != DependencyProperty.UnsetValue)
                {
                    a = (byte)System.Convert.ToInt32(values[0]);
                    r = (byte)System.Convert.ToInt32(values[1]);
                    g = (byte)System.Convert.ToInt32(values[2]);
                    b = (byte)System.Convert.ToInt32(values[3]);
                }
                else
                {
                    r = (byte)System.Convert.ToInt32(values[0]);
                    g = (byte)System.Convert.ToInt32(values[1]);
                    b = (byte)System.Convert.ToInt32(values[2]);
                }

                return new SolidColorBrush(Color.FromArgb(a, r, g, b));
            }
            return Brushes.Transparent;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            if (value is SolidColorBrush brush && brush.Color != null)
            {
                return new object[] {
                    brush.Color.A,
                    brush.Color.R,
                    brush.Color.G,
                    brush.Color.B
                };
            }
            return new object[] { 0, 0, 0, 0 };
        }
    }

    /// <summary>
    /// Multi-value converter for string formatting with multiple values.
    /// </summary>
    public class StringFormatMultiConverter : IMultiValueConverter
    {
        /// <summary>
        /// Gets or sets the format string for formatting multiple values.
        /// </summary>
        public string FormatString { get; set; } = "{0}";

        /// <summary>
        /// Converts multiple values to a formatted string.
        /// </summary>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            // Allow format string to be passed as parameter
            string format = FormatString;
            if (parameter is string paramFormat)
            {
                format = paramFormat;
            }

            try
            {
                return string.Format(culture, format, values);
            }
            catch
            {
                return string.Join(", ", values);
            }
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException("ConvertBack is not implemented for StringFormatMultiConverter");
        }
    }

    /// <summary>
    /// Multi-value converter for range checking and returning boolean result.
    /// </summary>
    public class RangeCheckMultiConverter : IMultiValueConverter
    {
        /// <summary>
        /// Checks if the first value falls within the range defined by subsequent values.
        /// Expects: [value, min, max] or [value, min, max, inclusiveMin, inclusiveMax]
        /// </summary>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 3)
                return false;

            double value = System.Convert.ToDouble(values[0], CultureInfo.InvariantCulture);
            double min = System.Convert.ToDouble(values[1], CultureInfo.InvariantCulture);
            double max = System.Convert.ToDouble(values[2], CultureInfo.InvariantCulture);

            bool inclusiveMin = true;
            bool inclusiveMax = true;

            if (values.Length >= 4 && values[3] is bool boolMin)
            {
                inclusiveMin = boolMin;
            }
            if (values.Length >= 5 && values[4] is bool boolMax)
            {
                inclusiveMax = boolMax;
            }

            if (inclusiveMin && inclusiveMax)
                return value >= min && value <= max;
            if (inclusiveMin && !inclusiveMax)
                return value >= min && value < max;
            if (!inclusiveMin && inclusiveMax)
                return value > min && value <= max;
            return value > min && value < max;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException("ConvertBack is not implemented for RangeCheckMultiConverter");
        }
    }
}
