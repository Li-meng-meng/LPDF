using System.Drawing;
using System.ComponentModel;
using LPDF.Core.Interfaces;
using LPDF.Core.Models;

namespace LPDFLib.Documents;

/// <summary>
/// Represents a single page in a PDF document with rendering and annotation capabilities
/// </summary>
public class LPDFPage : ILPDFPage, INotifyPropertyChanged, IDisposable
{
    private readonly LPDFDocument _document;
    private readonly INativePage _nativePage;
    private bool _disposed = false;
    private int _rotation;

    /// <summary>
    /// Event raised when page properties are changed
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <inheritdoc/>
    public int Index { get; private set; }

    /// <inheritdoc/>
    public double Width { get; private set; }

    /// <inheritdoc/>
    public double Height { get; private set; }

    /// <inheritdoc/>
    public int Rotation
    {
        get => _rotation;
        private set
        {
            if (_rotation != value)
            {
                _rotation = value;
                OnPropertyChanged(nameof(Rotation));
            }
        }
    }

    /// <summary>
    /// Gets the page size information
    /// </summary>
    public PageSize PageSize => new PageSize(Width, Height);

    /// <summary>
    /// Gets the page orientation
    /// </summary>
    public PageOrientation Orientation => Width > Height ? PageOrientation.Landscape : PageOrientation.Portrait;

    /// <summary>
    /// Gets the bounding box of the page content
    /// </summary>
    public RectangleF BoundingBox => new RectangleF(0, 0, (float)Width, (float)Height);

    /// <summary>
    /// Gets the collection of annotations on this page
    /// </summary>
    public IReadOnlyList<ILPDFAnnotation> Annotations { get; private set; }

    /// <summary>
    /// Initializes a new instance of the LPDFPage class
    /// </summary>
    internal LPDFPage(LPDFDocument document, INativePage nativePage)
    {
        _document = document ?? throw new ArgumentNullException(nameof(document));
        _nativePage = nativePage ?? throw new ArgumentNullException(nameof(nativePage));

        Index = nativePage.Index;
        Width = nativePage.Width;
        Height = nativePage.Height;
        Rotation = nativePage.Rotation;
        Annotations = new List<ILPDFAnnotation>().AsReadOnly();
    }

    /// <inheritdoc/>
    public Bitmap Render(double scale = 1.0)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(LPDFPage));

        try
        {
            // Convert scale to DPI (1.0 scale = 72 DPI)
            double dpi = 72.0 * scale;
            return _nativePage.Render(dpi, rotate: true);
        }
        catch (Exception ex)
        {
            throw new LPDFPageException(Index, $"Failed to render page: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Renders the page with specific DPI settings
    /// </summary>
    /// <param name="dpi">Rendering DPI (default: 150)</param>
    /// <param name="applyRotation">Whether to apply page rotation (default: true)</param>
    /// <returns>A bitmap of the rendered page</returns>
    public Bitmap RenderAtDpi(double dpi = 150.0, bool applyRotation = true)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(LPDFPage));

        try
        {
            return _nativePage.Render(dpi, applyRotation);
        }
        catch (Exception ex)
        {
            throw new LPDFPageException(Index, $"Failed to render page at {dpi} DPI: {ex.Message}", ex);
        }
    }

    /// <inheritdoc/>
    public RectangleF GetBoundingBox()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(LPDFPage));

        return BoundingBox;
    }

    /// <summary>
    /// Gets the page size in points (1/72 inch)
    /// </summary>
    public SizeF GetSizeInPoints()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(LPDFPage));

        return new SizeF((float)Width, (float)Height);
    }

    /// <summary>
    /// Gets the page size in inches
    /// </summary>
    public SizeF GetSizeInInches()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(LPDFPage));

        // Points to inches: 1 inch = 72 points
        return new SizeF((float)(Width / 72.0), (float)(Height / 72.0));
    }

    /// <summary>
    /// Gets the page size in millimeters
    /// </summary>
    public SizeF GetSizeInMillimeters()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(LPDFPage));

        // Points to millimeters: 1 inch = 25.4 mm, 1 inch = 72 points
        return new SizeF((float)(Width * 25.4 / 72.0), (float)(Height * 25.4 / 72.0));
    }

    /// <summary>
    /// Updates the page index (used when pages are inserted/deleted)
    /// </summary>
    internal void UpdateIndex(int newIndex)
    {
        if (Index != newIndex)
        {
            Index = newIndex;
            OnPropertyChanged(nameof(Index));
        }
    }

    /// <summary>
    /// Raises the PropertyChanged event
    /// </summary>
    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Disposes the page and releases resources
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
            return;

        _nativePage?.Dispose();
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}