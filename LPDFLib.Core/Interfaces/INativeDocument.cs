using LPDF.Core.Models;

namespace LPDF.Core.Interfaces;

/// <summary>
/// Internal interface for native document operations - used for test doubles and interop abstraction
/// </summary>
public interface INativeDocument : IDisposable
{
    /// <summary>
    /// Opens a PDF document from the specified file path
    /// </summary>
    /// <param name="path">The file path to the PDF document</param>
    /// <param name="password">Optional password for encrypted documents</param>
    /// <returns>True if the document was opened successfully</returns>
    bool Open(string path, string? password);

    /// <summary>
    /// Opens a PDF document from a stream
    /// </summary>
    /// <param name="stream">The stream containing the PDF data</param>
    /// <param name="password">Optional password for encrypted documents</param>
    /// <returns>True if the document was opened successfully</returns>
    bool OpenFromStream(System.IO.Stream stream, string? password);

    /// <summary>
    /// Saves the document to the specified path
    /// </summary>
    /// <param name="path">The file path where to save the document</param>
    /// <param name="options">Save options</param>
    /// <returns>True if the document was saved successfully</returns>
    bool Save(string path, SaveOptions options);

    /// <summary>
    /// Gets the number of pages in the document
    /// </summary>
    int PageCount { get; }

    /// <summary>
    /// Gets a native page interface for the specified page index
    /// </summary>
    /// <param name="index">Zero-based page index</param>
    /// <returns>The native page interface</returns>
    INativePage GetPage(int index);

    /// <summary>
    /// Gets document metadata
    /// </summary>
    DocumentMetadata GetMetadata();

    /// <summary>
    /// Sets document metadata
    /// </summary>
    bool SetMetadata(DocumentMetadata metadata);

    /// <summary>
    /// Gets whether the document is encrypted
    /// </summary>
    bool IsEncrypted { get; }

    /// <summary>
    /// Gets whether the document requires a password
    /// </summary>
    bool IsPasswordProtected { get; }

    /// <summary>
    /// Gets the PDF version
    /// </summary>
    PDFVersion Version { get; }

    /// <summary>
    /// Gets whether the document is linearized (fast web view)
    /// </summary>
    bool IsLinearized { get; }

    /// <summary>
    /// Gets whether the document conforms to PDF/A standard
    /// </summary>
    bool IsPDFA { get; }
}

/// <summary>
/// Internal interface for native page operations
/// </summary>
public interface INativePage : IDisposable
{
    /// <summary>
    /// Gets the zero-based page index
    /// </summary>
    int Index { get; }

    /// <summary>
    /// Gets the page width in points (1/72 inch)
    /// </summary>
    double Width { get; }

    /// <summary>
    /// Gets the page height in points (1/72 inch)
    /// </summary>
    double Height { get; }

    /// <summary>
    /// Gets the page rotation in degrees (0, 90, 180, or 270)
    /// </summary>
    int Rotation { get; }

    /// <summary>
    /// Renders the page to a bitmap with the specified parameters
    /// </summary>
    /// <param name="dpi">Rendering DPI</param>
    /// <param name="rotate">Whether to apply page rotation</param>
    /// <returns>Bitmap of the rendered page</returns>
    System.Drawing.Bitmap Render(double dpi, bool rotate = true);
}