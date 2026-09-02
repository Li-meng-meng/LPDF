using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace LPDF.UI.Kit.Helpers
{
    /// <summary>
    /// Helper class for layout operations and calculations.
    /// </summary>
    public static class LayoutHelper
    {
        #region DPI Scaling

        /// <summary>
        /// Gets the current DPI scaling factor for the application.
        /// </summary>
        public static double GetDpiScale()
        {
            var dpi = PresentationSource.FromVisual(Application.Current.MainWindow);
            if (dpi != null && dpi.CompositionTarget != null)
            {
                return dpi.CompositionTarget.TransformToDevice.M11;
            }
            return 1.0;
        }

        /// <summary>
        /// Converts a device-independent unit value to physical pixels.
        /// </summary>
        public static double DipToPixels(double dip)
        {
            return dip * GetDpiScale();
        }

        /// <summary>
        /// Converts physical pixels to device-independent units.
        /// </summary>
        public static double PixelsToDip(double pixels)
        {
            return pixels / GetDpiScale();
        }

        #endregion

        #region Element Size Helpers

        /// <summary>
        /// Gets the actual rendered size of an element, accounting for transforms.
        /// </summary>
        public static Size GetTransformedSize(FrameworkElement element)
        {
            if (element == null)
                return new Size(0, 0);

            if (element.IsMeasureValid)
            {
                return new Size(element.ActualWidth, element.ActualHeight);
            }

            return new Size(element.Width, element.Height);
        }

        /// <summary>
        /// Gets the bounds of an element relative to another element.
        /// </summary>
        public static Rect GetRelativeBounds(FrameworkElement element, FrameworkElement relativeTo)
        {
            if (element == null || relativeTo == null)
                return Rect.Empty;

            try
            {
                var transform = element.TransformToVisual(relativeTo);
                var point = transform.Transform(new Point(0, 0));
                var size = GetTransformedSize(element);

                return new Rect(point.X, point.Y, size.Width, size.Height);
            }
            catch
            {
                return Rect.Empty;
            }
        }

        /// <summary>
        /// Gets the center point of an element.
        /// </summary>
        public static Point GetElementCenter(FrameworkElement element)
        {
            if (element == null)
                return new Point(0, 0);

            return new Point(
                element.ActualWidth / 2,
                element.ActualHeight / 2);
        }

        /// <summary>
        /// Gets the center point of an element relative to another element.
        /// </summary>
        public static Point GetRelativeCenter(FrameworkElement element, FrameworkElement relativeTo)
        {
            if (element == null || relativeTo == null)
                return new Point(0, 0);

            var bounds = GetRelativeBounds(element, relativeTo);
            return new Point(
                bounds.X + bounds.Width / 2,
                bounds.Y + bounds.Height / 2);
        }

        #endregion

        #region Sizing and Measurement

        /// <summary>
        /// Measures an element and returns its desired size.
        /// </summary>
        public static Size MeasureElement(FrameworkElement element, Size availableSize)
        {
            if (element == null)
                return new Size(0, 0);

            element.Measure(availableSize);
            return element.DesiredSize;
        }

        /// <summary>
        /// Measures an element with infinite available space.
        /// </summary>
        public static Size MeasureElement(FrameworkElement element)
        {
            return MeasureElement(element, new Size(double.PositiveInfinity, double.PositiveInfinity));
        }

        /// <summary>
        /// Forces an element to update its layout.
        /// </summary>
        public static void UpdateLayout(FrameworkElement element)
        {
            if (element == null)
                return;

            element.InvalidateArrange();
            element.InvalidateMeasure();
            element.UpdateLayout();
        }

        /// <summary>
        /// Gets the text size for a given text block with specified parameters.
        /// </summary>
        public static Size GetTextSize(string text, FontFamily fontFamily, FontStyle fontStyle, FontWeight fontWeight, FontStretch fontStretch, double fontSize)
        {
            if (string.IsNullOrEmpty(text))
                return new Size(0, 0);

            var formattedText = new FormattedText(
                text,
                System.Globalization.CultureInfo.CurrentCulture,
                FlowDirection.LeftToRight,
                new Typeface(fontFamily, fontStyle, fontWeight, fontStretch),
                fontSize,
                Brushes.Black,
                new NumberSubstitution(),
                VisualTreeHelper.GetDpi(new Canvas()).PixelsPerDip);

            return new Size(formattedText.Width, formattedText.Height);
        }

        #endregion

        #region ScrollViewer Helpers

        /// <summary>
        /// Scrolls a ScrollViewer to make the specified element visible.
        /// </summary>
        public static void ScrollIntoView(ScrollViewer scrollViewer, FrameworkElement element)
        {
            if (scrollViewer == null || element == null)
                return;

            var bounds = GetRelativeBounds(element, scrollViewer);

            double targetHorizontalOffset = scrollViewer.HorizontalOffset;
            double targetVerticalOffset = scrollViewer.VerticalOffset;

            // Check if element is outside the horizontal viewport
            if (bounds.Left < 0)
            {
                targetHorizontalOffset = scrollViewer.HorizontalOffset + bounds.Left;
            }
            else if (bounds.Right > scrollViewer.ViewportWidth)
            {
                targetHorizontalOffset = scrollViewer.HorizontalOffset + (bounds.Right - scrollViewer.ViewportWidth);
            }

            // Check if element is outside the vertical viewport
            if (bounds.Top < 0)
            {
                targetVerticalOffset = scrollViewer.VerticalOffset + bounds.Top;
            }
            else if (bounds.Bottom > scrollViewer.ViewportHeight)
            {
                targetVerticalOffset = scrollViewer.VerticalOffset + (bounds.Bottom - scrollViewer.ViewportHeight);
            }

            scrollViewer.ScrollToHorizontalOffset(targetHorizontalOffset);
            scrollViewer.ScrollToVerticalOffset(targetVerticalOffset);
        }

        /// <summary>
        /// Centers an element in a ScrollViewer's viewport.
        /// </summary>
        public static void CenterInView(ScrollViewer scrollViewer, FrameworkElement element)
        {
            if (scrollViewer == null || element == null)
                return;

            var center = GetRelativeCenter(element, scrollViewer);

            double targetHorizontalOffset = scrollViewer.HorizontalOffset + center.X - scrollViewer.ViewportWidth / 2;
            double targetVerticalOffset = scrollViewer.VerticalOffset + center.Y - scrollViewer.ViewportHeight / 2;

            scrollViewer.ScrollToHorizontalOffset(targetHorizontalOffset);
            scrollViewer.ScrollToVerticalOffset(targetVerticalOffset);
        }

        #endregion

        #region Canvas and Positioning

        /// <summary>
        /// Sets the position of an element in a Canvas.
        /// </summary>
        public static void SetCanvasPosition(FrameworkElement element, double x, double y)
        {
            if (element == null)
                return;

            Canvas.SetLeft(element, x);
            Canvas.SetTop(element, y);
        }

        /// <summary>
        /// Gets the position of an element in a Canvas.
        /// </summary>
        public static Point GetCanvasPosition(FrameworkElement element)
        {
            if (element == null)
                return new Point(0, 0);

            return new Point(Canvas.GetLeft(element), Canvas.GetTop(element));
        }

        /// <summary>
        /// Centers an element in a Canvas.
        /// </summary>
        public static void CenterInCanvas(FrameworkElement element, FrameworkElement canvas)
        {
            if (element == null || canvas == null)
                return;

            double x = (canvas.ActualWidth - element.ActualWidth) / 2;
            double y = (canvas.ActualHeight - element.ActualHeight) / 2;

            SetCanvasPosition(element, x, y);
        }

        #endregion

        #region Grid Helpers

        /// <summary>
        /// Gets the cell bounds for a Grid element at the specified row and column.
        /// </summary>
        public static Rect GetCellBounds(Grid grid, int row, int column)
        {
            if (grid == null || row < 0 || column < 0 ||
                row >= grid.RowDefinitions.Count || column >= grid.ColumnDefinitions.Count)
                return Rect.Empty;

            double top = 0;
            for (int i = 0; i < row; i++)
            {
                top += grid.RowDefinitions[i].ActualHeight;
            }

            double left = 0;
            for (int i = 0; i < column; i++)
            {
                left += grid.ColumnDefinitions[i].ActualWidth;
            }

            double height = grid.RowDefinitions[row].ActualHeight;
            double width = grid.ColumnDefinitions[column].ActualWidth;

            return new Rect(left, top, width, height);
        }

        /// <summary>
        /// Gets the bounds of the cell containing the specified element in a Grid.
        /// </summary>
        public static Rect GetElementCellBounds(FrameworkElement element)
        {
            if (element == null)
                return Rect.Empty;

            int row = Grid.GetRow(element);
            int column = Grid.GetColumn(element);

            var parent = VisualTreeHelper.GetParent(element) as Grid;
            if (parent == null)
                return Rect.Empty;

            return GetCellBounds(parent, row, column);
        }

        #endregion

        #region Alignment and Distribution

        /// <summary>
        /// Distributes elements evenly across a specified range.
        /// </summary>
        public static void DistributeEvenly(FrameworkElement[] elements, double startX, double endX, bool horizontal = true)
        {
            if (elements == null || elements.Length == 0)
                return;

            if (elements.Length == 1)
            {
                if (horizontal)
                {
                    Canvas.SetLeft(elements[0], (startX + endX) / 2);
                }
                else
                {
                    Canvas.SetTop(elements[0], (startX + endX) / 2);
                }
                return;
            }

            double totalRange = endX - startX;
            double step = totalRange / (elements.Length - 1);

            for (int i = 0; i < elements.Length; i++)
            {
                if (horizontal)
                {
                    Canvas.SetLeft(elements[i], startX + (step * i));
                }
                else
                {
                    Canvas.SetTop(elements[i], startX + (step * i));
                }
            }
        }

        /// <summary>
        /// Aligns elements to a specific position.
        /// </summary>
        public static void AlignElements(FrameworkElement[] elements, double position, bool horizontal = true, bool center = true)
        {
            if (elements == null || elements.Length == 0)
                return;

            foreach (var element in elements)
            {
                if (element == null)
                    continue;

                if (center)
                {
                    if (horizontal)
                    {
                        Canvas.SetLeft(element, position - element.ActualWidth / 2);
                    }
                    else
                    {
                        Canvas.SetTop(element, position - element.ActualHeight / 2);
                    }
                }
                else
                {
                    if (horizontal)
                    {
                        Canvas.SetLeft(element, position);
                    }
                    else
                    {
                        Canvas.SetTop(element, position);
                    }
                }
            }
        }

        #endregion

        #region Visibility and Layout State

        /// <summary>
        /// Sets the visibility of an element and optionally updates its layout.
        /// </summary>
        public static void SetVisible(FrameworkElement element, bool visible, bool updateLayout = true)
        {
            if (element == null)
                return;

            element.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;

            if (updateLayout)
            {
                UpdateLayout(element);
            }
        }

        /// <summary>
        /// Toggles the visibility of an element.
        /// </summary>
        public static bool ToggleVisibility(FrameworkElement element)
        {
            if (element == null)
                return false;

            bool isVisible = element.Visibility == Visibility.Visible;
            element.Visibility = isVisible ? Visibility.Collapsed : Visibility.Visible;
            return !isVisible;
        }

        #endregion

        #region Utility Methods

        /// <summary>
        /// Checks if a point is within the bounds of an element.
        /// </summary>
        public static bool IsPointInElement(Point point, FrameworkElement element)
        {
            if (element == null)
                return false;

            return point.X >= 0 && point.X <= element.ActualWidth &&
                   point.Y >= 0 && point.Y <= element.ActualHeight;
        }

        /// <summary>
        /// Gets the distance between two points.
        /// </summary>
        public static double GetDistance(Point point1, Point point2)
        {
            double dx = point2.X - point1.X;
            double dy = point2.Y - point1.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        /// <summary>
        /// Clamps a value between a minimum and maximum.
        /// </summary>
        public static double Clamp(double value, double min, double max)
        {
            return Math.Max(min, Math.Min(max, value));
        }

        /// <summary>
        /// Clamps a value between a minimum and maximum (integer version).
        /// </summary>
        public static int Clamp(int value, int min, int max)
        {
            return Math.Max(min, Math.Min(max, value));
        }

        #endregion
    }
}
