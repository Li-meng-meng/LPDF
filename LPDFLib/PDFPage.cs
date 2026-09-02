using LPDF.Core.Interfaces;
using System.Drawing;

namespace LPDF;

/// <summary>
/// Represents a single page in a PDF document
/// </summary>
public class PDFPage : ILPDFPage
{
    private readonly List<ILPDFAnnotation> _annotations;
    private int _index;
    private readonly PDFDocument _document;

    /// <inheritdoc/>
    public int Index => _index;

    /// <inheritdoc/>
    public double Width { get; private set; }

    /// <inheritdoc/>
    public double Height { get; private set; }

    /// <inheritdoc/>
    public int Rotation { get; private set; }

    /// <inheritdoc/>
    public IReadOnlyList<ILPDFAnnotation> Annotations => _annotations.AsReadOnly();

    /// <summary>
    /// Initializes a new instance of the PDFPage class
    /// </summary>
    /// <param name="document">The parent document</param>
    /// <param name="index">The page index</param>
    /// <param name="width">Page width in points</param>
    /// <param name="height">Page height in points</param>
    /// <param name="rotation">Page rotation angle (0, 90, 180, 270)</param>
    public PDFPage(PDFDocument document, int index, double width, double height, int rotation = 0)
    {
        _document = document;
        _index = index;
        Width = width;
        Height = height;
        Rotation = rotation;
        _annotations = new List<ILPDFAnnotation>();
    }

    /// <inheritdoc/>
    public Bitmap Render(double scale = 1.0)
    {
        // TODO: Implement actual page rendering via interop layer
        // For now, return a placeholder bitmap
        int pixelWidth = (int)(Width * scale);
        int pixelHeight = (int)(Height * scale);
        return new Bitmap(pixelWidth, pixelHeight);
    }

    /// <inheritdoc/>
    public RectangleF GetBoundingBox()
    {
        // TODO: Implement actual bounding box calculation via interop layer
        // For now, return the full page rectangle
        return new RectangleF(0, 0, (float)Width, (float)Height);
    }

    /// <summary>
    /// Adds an annotation to this page
    /// </summary>
    /// <param name="annotation">The annotation to add</param>
    public void AddAnnotation(ILPDFAnnotation annotation)
    {
        _annotations.Add(annotation);
    }

    /// <summary>
    /// Removes an annotation from this page
    /// </summary>
    /// <param name="annotation">The annotation to remove</param>
    /// <returns>True if the annotation was found and removed</returns>
    public bool RemoveAnnotation(ILPDFAnnotation annotation)
    {
        return _annotations.Remove(annotation);
    }

    /// <summary>
    /// Updates the page index (called when pages are inserted or removed)
    /// </summary>
    /// <param name="newIndex">The new page index</param>
    internal void UpdateIndex(int newIndex)
    {
        _index = newIndex;
    }

    /// <summary>
    /// Rotates the page by the specified number of degrees
    /// </summary>
    /// <param name="degrees">Degrees to rotate (must be multiple of 90)</param>
    public void Rotate(int degrees)
    {
        if (degrees % 90 != 0)
            throw new ArgumentException("Rotation must be a multiple of 90 degrees", nameof(degrees));

        Rotation = (Rotation + degrees) % 360;
        if (Rotation < 0)
            Rotation += 360;
    }

    /// <summary>
    /// Gets the aspect ratio of the page
    /// </summary>
    /// <returns>The width-to-height ratio</returns>
    public double GetAspectRatio()
    {
        return Width / Height;
    }

    /// <summary>
    /// Gets the page size in a specific unit
    /// </summary>
    /// <param name="unit">The unit to convert to</param>
    /// <returns>The page size in the specified unit</returns>
    public PageSize GetSize(Unit unit)
    {
        return unit switch
        {
            Unit.Points => new PageSize(Width, Height),
            Unit.Inches => new PageSize(Width / 72.0, Height / 72.0),
            Unit.Millimeters => new PageSize(Width * 25.4 / 72.0, Height * 25.4 / 72.0),
            Unit.Centimeters => new PageSize(Width * 2.54 / 72.0, Height * 2.54 / 72.0),
            _ => throw new ArgumentException($"Unknown unit: {unit}")
        };
    }

    /// <summary>
    /// Checks if this page is landscape (width > height)
    /// </summary>
    /// <returns>True if the page is in landscape orientation</returns>
    public bool IsLandscape()
    {
        return Width > Height;
    }

    /// <summary>
    /// Checks if this page is portrait (height >= width)
    /// </summary>
    /// <returns>True if the page is in portrait orientation</returns>
    public bool IsPortrait()
    {
        return Height >= Width;
    }
}

/// <summary>
/// Represents a page size in specific units
/// </summary>
public record PageSize(double Width, double Height);

/// <summary>
/// Measurement units for page dimensions
/// </summary>
public enum Unit
{
    /// <summary>
    /// Points (1/72 inch)
    /// </summary>
    Points,

    /// <summary>
    /// Inches
    /// </summary>
    Inches,

    /// <summary>
    /// Millimeters
    /// </summary>
    Millimeters,

    /// <summary>
    /// Centimeters
    /// </summary>
    Centimeters
}
