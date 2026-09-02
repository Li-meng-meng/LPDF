using System.Drawing;

namespace LPDF.Core.Models;

/// <summary>
/// Represents the size of a PDF page
/// </summary>
public class PageSize
{
    /// <summary>
    /// Gets the page width in points (1/72 inch)
    /// </summary>
    public double Width { get; }

    /// <summary>
    /// Gets the page height in points (1/72 inch)
    /// </summary>
    public double Height { get; }

    /// <summary>
    /// Gets the page orientation
    /// </summary>
    public PageOrientation Orientation => Width > Height ? PageOrientation.Landscape : PageOrientation.Portrait;

    /// <summary>
    /// Initializes a new instance of the PageSize class
    /// </summary>
    public PageSize(double width, double height)
    {
        if (width <= 0)
            throw new ArgumentOutOfRangeException(nameof(width), "Width must be positive");
        if (height <= 0)
            throw new ArgumentOutOfRangeException(nameof(height), "Height must be positive");

        Width = width;
        Height = height;
    }

    /// <summary>
    /// Gets the size in inches
    /// </summary>
    public SizeF GetSizeInInches()
    {
        // Points to inches: 1 inch = 72 points
        return new SizeF((float)(Width / 72.0), (float)(Height / 72.0));
    }

    /// <summary>
    /// Gets the size in millimeters
    /// </summary>
    public SizeF GetSizeInMillimeters()
    {
        // Points to millimeters: 1 inch = 25.4 mm, 1 inch = 72 points
        return new SizeF((float)(Width * 25.4 / 72.0), (float)(Height * 25.4 / 72.0));
    }

    /// <summary>
    /// Creates a copy of this page size
    /// </summary>
    public PageSize Clone()
    {
        return new PageSize(Width, Height);
    }

    /// <summary>
    /// Determines whether the specified page size is equal to the current page size
    /// </summary>
    public override bool Equals(object? obj)
    {
        if (obj is PageSize other)
        {
            return Width == other.Width && Height == other.Height;
        }
        return false;
    }

    /// <summary>
    /// Returns a hash code for the current page size
    /// </summary>
    public override int GetHashCode()
    {
        return HashCode.Combine(Width, Height);
    }

    /// <summary>
    /// Returns a string representation of the page size
    /// </summary>
    public override string ToString()
    {
        return $"Width: {Width:F2} pt, Height: {Height:F2} pt ({Orientation})";
    }

    // Predefined page sizes
    /// <summary>
    /// Letter size (8.5 × 11 inches = 612 × 792 points)
    /// </summary>
    public static PageSize Letter => new PageSize(612, 792);

    /// <summary>
    /// A4 size (210 × 297 mm ≈ 595 × 842 points)
    /// </summary>
    public static PageSize A4 => new PageSize(595, 842);

    /// <summary>
    /// Legal size (8.5 × 14 inches = 612 × 1008 points)
    /// </summary>
    public static PageSize Legal => new PageSize(612, 1008);

    /// <summary>
    /// A3 size (297 × 420 mm ≈ 842 × 1191 points)
    /// </summary>
    public static PageSize A3 => new PageSize(842, 1191);

    /// <summary>
    /// Tabloid size (11 × 17 inches = 792 × 1224 points)
    /// </summary>
    public static PageSize Tabloid => new PageSize(792, 1224);
}

/// <summary>
/// Page orientation enumeration
/// </summary>
public enum PageOrientation
{
    /// <summary>
    /// Portrait orientation (height > width)
    /// </summary>
    Portrait,

    /// <summary>
    /// Landscape orientation (width > height)
    /// </summary>
    Landscape
}