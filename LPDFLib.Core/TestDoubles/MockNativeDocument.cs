using System.Drawing;
using LPDF.Core.Models;

namespace LPDF.Core.TestDoubles;

/// <summary>
/// Test double implementation of INativeDocument for unit testing
/// This simulates a native PDF document without requiring actual PDFium library
/// </summary>
public class MockNativeDocument : Interfaces.INativeDocument
{
    private readonly List<MockNativePage> _pages = new List<MockNativePage>();
    private DocumentMetadata _metadata = new DocumentMetadata();
    private bool _isDisposed = false;
    private string? _currentPath;

    /// <summary>
    /// Gets or sets whether opening should succeed (for testing failure scenarios)
    /// </summary>
    public bool ShouldOpenSucceed { get; set; } = true;

    /// <summary>
    /// Gets or sets whether saving should succeed (for testing failure scenarios)
    /// </summary>
    public bool ShouldSaveSucceed { get; set; } = true;

    /// <summary>
    /// Gets or sets the delay to simulate for async operations
    /// </summary>
    public int SimulatedDelayMs { get; set; } = 50;

    /// <summary>
    /// Gets the number of pages in the document
    /// </summary>
    public int PageCount => _pages.Count;

    /// <summary>
    /// Gets or sets whether the document is encrypted
    /// </summary>
    public bool IsEncrypted { get; set; }

    /// <summary>
    /// Gets or sets whether the document requires a password
    /// </summary>
    public bool IsPasswordProtected { get; set; }

    /// <summary>
    /// Gets or sets the PDF version
    /// </summary>
    public PDFVersion Version { get; set; } = PDFVersion.PDF_1_4;

    /// <summary>
    /// Gets or sets whether the document is linearized (fast web view)
    /// </summary>
    public bool IsLinearized { get; set; }

    /// <summary>
    /// Gets or sets whether the document conforms to PDF/A standard
    /// </summary>
    public bool IsPDFA { get; set; }

    /// <summary>
    /// Opens a PDF document from the specified file path
    /// </summary>
    public bool Open(string path, string? password)
    {
        if (_isDisposed)
            throw new ObjectDisposedException(nameof(MockNativeDocument));

        if (!ShouldOpenSucceed)
            return false;

        SimulateDelay();
        _currentPath = path;

        // Simulate loading a document with default pages
        _pages.Clear();
        AddDefaultPages();

        return true;
    }

    /// <summary>
    /// Opens a PDF document from a stream
    /// </summary>
    public bool OpenFromStream(System.IO.Stream stream, string? password)
    {
        if (_isDisposed)
            throw new ObjectDisposedException(nameof(MockNativeDocument));

        if (!ShouldOpenSucceed)
            return false;

        SimulateDelay();

        // Simulate loading a document with default pages
        _pages.Clear();
        AddDefaultPages();

        return true;
    }

    /// <summary>
    /// Saves the document to the specified path
    /// </summary>
    public bool Save(string path, SaveOptions options)
    {
        if (_isDisposed)
            throw new ObjectDisposedException(nameof(MockNativeDocument));

        if (!ShouldSaveSucceed)
            return false;

        SimulateDelay();
        _currentPath = path;
        return true;
    }

    /// <summary>
    /// Gets a native page interface for the specified page index
    /// </summary>
    public Interfaces.INativePage GetPage(int index)
    {
        if (_isDisposed)
            throw new ObjectDisposedException(nameof(MockNativeDocument));

        if (index < 0 || index >= _pages.Count)
            throw new ArgumentOutOfRangeException(nameof(index), "Page index is out of range");

        return _pages[index];
    }

    /// <summary>
    /// Gets document metadata
    /// </summary>
    public DocumentMetadata GetMetadata()
    {
        if (_isDisposed)
            throw new ObjectDisposedException(nameof(MockNativeDocument));

        return _metadata.Clone();
    }

    /// <summary>
    /// Sets document metadata
    /// </summary>
    public bool SetMetadata(DocumentMetadata metadata)
    {
        if (_isDisposed)
            throw new ObjectDisposedException(nameof(MockNativeDocument));

        _metadata = metadata.Clone();
        return true;
    }

    /// <summary>
    /// Adds a test page to the document
    /// </summary>
    public void AddTestPage(double width = 612, double height = 792)
    {
        if (_isDisposed)
            throw new ObjectDisposedException(nameof(MockNativeDocument));

        var page = new MockNativePage(_pages.Count, width, height);
        _pages.Add(page);
    }

    /// <summary>
    /// Adds multiple default test pages (simulating a typical document)
    /// </summary>
    public void AddDefaultPages(int pageCount = 3)
    {
        for (int i = 0; i < pageCount; i++)
        {
            AddTestPage(612, 792); // Letter size
        }
    }

    /// <summary>
    /// Simulates delay for async operations
    /// </summary>
    private void SimulateDelay()
    {
        if (SimulatedDelayMs > 0)
        {
            System.Threading.Thread.Sleep(SimulatedDelayMs);
        }
    }

    /// <summary>
    /// Disposes the document
    /// </summary>
    public void Dispose()
    {
        if (_isDisposed)
            return;

        foreach (var page in _pages)
        {
            page.Dispose();
        }

        _pages.Clear();
        _isDisposed = true;
        GC.SuppressFinalize(this);
    }
}

/// <summary>
/// Test double implementation of INativePage for unit testing
/// </summary>
public class MockNativePage : Interfaces.INativePage
{
    private bool _isDisposed = false;

    public MockNativePage(int index, double width, double height)
    {
        Index = index;
        Width = width;
        Height = height;
        Rotation = 0;
    }

    /// <summary>
    /// Gets the zero-based page index
    /// </summary>
    public int Index { get; set; }

    /// <summary>
    /// Gets the page width in points (1/72 inch)
    /// </summary>
    public double Width { get; set; }

    /// <summary>
    /// Gets the page height in points (1/72 inch)
    /// </summary>
    public double Height { get; set; }

    /// <summary>
    /// Gets the page rotation in degrees (0, 90, 180, or 270)
    /// </summary>
    public int Rotation { get; set; }

    /// <summary>
    /// Renders the page to a bitmap with the specified parameters
    /// </summary>
    public Bitmap Render(double dpi, bool rotate = true)
    {
        if (_isDisposed)
            throw new ObjectDisposedException(nameof(MockNativePage));

        // Calculate bitmap size based on DPI
        double scale = dpi / 72.0;
        int pixelWidth = (int)(Width * scale);
        int pixelHeight = (int)(Height * scale);

        // Create a simple test bitmap
        var bitmap = new Bitmap(pixelWidth, pixelHeight);
        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.Clear(Color.White);
            graphics.DrawString($"Page {Index + 1}", SystemFonts.DefaultFont, Brushes.Black, 10, 10);
        }

        return bitmap;
    }

    /// <summary>
    /// Disposes the page
    /// </summary>
    public void Dispose()
    {
        _isDisposed = true;
        GC.SuppressFinalize(this);
    }
}