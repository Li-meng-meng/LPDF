using System.Drawing;

namespace LPDF.Core.Models;

/// <summary>
/// Defines the coordinate systems used in PDF rendering and interaction
/// </summary>
public static class CoordinateSystem
{
    /// <summary>
    /// Points per inch in PDF specification (72 DPI)
    /// </summary>
    public const double PointsPerInch = 72.0;

    /// <summary>
    /// Converts inches to points
    /// </summary>
    /// <param name="inches">Value in inches</param>
    /// <returns>Value in points</returns>
    public static double InchesToPoints(double inches) => inches * PointsPerInch;

    /// <summary>
    /// Converts points to inches
    /// </summary>
    /// <param name="points">Value in points</param>
    /// <returns>Value in inches</returns>
    public static double PointsToInches(double points) => points / PointsPerInch;

    /// <summary>
    /// Converts millimeters to points
    /// </summary>
    /// <param name="millimeters">Value in millimeters</param>
    /// <returns>Value in points</returns>
    public static double MillimetersToPoints(double millimeters) => millimeters * (PointsPerInch / 25.4);

    /// <summary>
    /// Converts points to millimeters
    /// </summary>
    /// <param name="points">Value in points</param>
    /// <returns>Value in millimeters</returns>
    public static double PointsToMillimeters(double points) => points * (25.4 / PointsPerInch);
}

/// <summary>
/// Represents a point in PDF page coordinates (points)
/// </summary>
public struct PDFPoint
{
    /// <summary>
    /// Gets the X coordinate in points
    /// </summary>
    public double X { get; }

    /// <summary>
    /// Gets the Y coordinate in points
    /// </summary>
    public double Y { get; }

    /// <summary>
    /// Initializes a new instance of the PDFPoint structure
    /// </summary>
    /// <param name="x">X coordinate in points</param>
    /// <param name="y">Y coordinate in points</param>
    public PDFPoint(double x, double y)
    {
        X = x;
        Y = y;
    }

    /// <summary>
    /// Converts screen coordinates to page coordinates
    /// </summary>
    /// <param name="screenPoint">Screen coordinates in pixels</param>
    /// <param name="zoom">Current zoom level</param>
    /// <param name="scrollOffset">Scroll offset in pixels</param>
    /// <returns>Page coordinates in points</returns>
    public static PDFPoint FromScreen(Point screenPoint, double zoom, Point scrollOffset)
    {
        double x = (screenPoint.X + scrollOffset.X) / zoom;
        double y = (screenPoint.Y + scrollOffset.Y) / zoom;
        return new PDFPoint(x, y);
    }

    /// <summary>
    /// Converts page coordinates to screen coordinates
    /// </summary>
    /// <param name="zoom">Current zoom level</param>
    /// <param name="scrollOffset">Scroll offset in pixels</param>
    /// <returns>Screen coordinates in pixels</returns>
    public Point ToScreen(double zoom, Point scrollOffset)
    {
        int x = (int)(X * zoom) - scrollOffset.X;
        int y = (int)(Y * zoom) - scrollOffset.Y;
        return new Point(x, y);
    }
}

/// <summary>
/// Represents a rectangle in PDF page coordinates (points)
/// </summary>
public struct PDFRectangle
{
    /// <summary>
    /// Gets the X coordinate of the left edge
    /// </summary>
    public double X { get; }

    /// <summary>
    /// Gets the Y coordinate of the top edge
    /// </summary>
    public double Y { get; }

    /// <summary>
    /// Gets the width of the rectangle
    /// </summary>
    public double Width { get; }

    /// <summary>
    /// Gets the height of the rectangle
    /// </summary>
    public double Height { get; }

    /// <summary>
    /// Initializes a new instance of the PDFRectangle structure
    /// </summary>
    /// <param name="x">X coordinate of left edge</param>
    /// <param name="y">Y coordinate of top edge</param>
    /// <param name="width">Width of rectangle</param>
    /// <param name="height">Height of rectangle</param>
    public PDFRectangle(double x, double y, double width, double height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    /// <summary>
    /// Gets the right edge of the rectangle
    /// </summary>
    public double Right => X + Width;

    /// <summary>
    /// Gets the bottom edge of the rectangle
    /// </summary>
    public double Bottom => Y + Height;

    /// <summary>
    /// Converts screen coordinates to page coordinates
    /// </summary>
    /// <param name="screenRect">Screen coordinates rectangle</param>
    /// <param name="zoom">Current zoom level</param>
    /// <param name="scrollOffset">Scroll offset in pixels</param>
    /// <returns>Page coordinates rectangle</returns>
    public static PDFRectangle FromScreen(Rectangle screenRect, double zoom, Point scrollOffset)
    {
        double x = (screenRect.X + scrollOffset.X) / zoom;
        double y = (screenRect.Y + scrollOffset.Y) / zoom;
        double width = screenRect.Width / zoom;
        double height = screenRect.Height / zoom;
        return new PDFRectangle(x, y, width, height);
    }

    /// <summary>
    /// Converts page coordinates to screen coordinates
    /// </summary>
    /// <param name="zoom">Current zoom level</param>
    /// <param name="scrollOffset">Scroll offset in pixels</param>
    /// <returns>Screen coordinates rectangle</returns>
    public Rectangle ToScreen(double zoom, Point scrollOffset)
    {
        int x = (int)(X * zoom) - scrollOffset.X;
        int y = (int)(Y * zoom) - scrollOffset.Y;
        int width = (int)(Width * zoom);
        int height = (int)(Height * zoom);
        return new Rectangle(x, y, width, height);
    }

    /// <summary>
    /// Tests if a point is contained within the rectangle
    /// </summary>
    /// <param name="point">The point to test</param>
    /// <returns>True if the point is contained within the rectangle</returns>
    public bool Contains(PDFPoint point)
    {
        return point.X >= X && point.X <= Right &&
               point.Y >= Y && point.Y <= Bottom;
    }
}
