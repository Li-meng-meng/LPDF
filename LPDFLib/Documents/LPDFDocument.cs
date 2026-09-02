using System.ComponentModel;
using System.IO;
using LPDF.Core.Events;
using LPDF.Core.Interfaces;
using LPDF.Core.Models;
using LPDF.Core.Exceptions;
using LPDF.Models;

namespace LPDFLib.Documents;

/// <summary>
/// Represents an open PDF document with metadata and page access
/// This is the main document domain class that provides high-level PDF operations
/// </summary>
public class LPDFDocument : ILPDFDocument, INotifyPropertyChanged, IDisposable
{
    private bool _disposed = false;
    private readonly INativeDocument _nativeDocument;
    private readonly List<LPDFPage> _pages;
    private DocumentMetadata _metadata;
    private bool _isModified;

    /// <summary>
    /// Event raised when the document is opened
    /// </summary>
    public event EventHandler<DocumentOpenedEventArgs>? Opened;

    /// <summary>
    /// Event raised when the document is closed
    /// </summary>
    public event EventHandler<DocumentClosedEventArgs>? Closed;

    /// <summary>
    /// Event raised when the document is saved
    /// </summary>
    public event EventHandler<DocumentSavedEventArgs>? Saved;

    /// <summary>
    /// Event raised when a document error occurs
    /// </summary>
    public event EventHandler<DocumentErrorEventArgs>? DocumentError;

    /// <summary>
    /// Event raised during long-running operations to report progress
    /// </summary>
    public event EventHandler<ProgressEventArgs>? ProgressChanged;

    /// <summary>
    /// Event raised when document properties are changed
    /// </summary>
    public event EventHandler<LPDF.Models.DocumentPropertiesChangedEventArgs>? PropertiesChanged;

    /// <summary>
    /// Event raised when the document is modified
    /// </summary>
    public event EventHandler? Modified;

    /// <summary>
    /// Event raised when INotifyPropertyChanged is triggered
    /// </summary>
    public event PropertyChangedEventHandler? PropertyChanged;

    /// <inheritdoc/>
    public string FilePath { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the file name of the document
    /// </summary>
    public string FileName => string.IsNullOrEmpty(FilePath) ? "Untitled" : Path.GetFileName(FilePath);

    /// <inheritdoc/>
    public int PageCount => _pages.Count;

    /// <inheritdoc/>
    public bool IsLoaded { get; private set; }

    /// <summary>
    /// Gets whether the document is encrypted
    /// </summary>
    public bool IsEncrypted => _nativeDocument.IsEncrypted;

    /// <summary>
    /// Gets whether the document is password protected
    /// </summary>
    public bool IsPasswordProtected => _nativeDocument.IsPasswordProtected;

    /// <inheritdoc/>
    public string? Title
    {
        get => _metadata.Title;
        set
        {
            if (_metadata.Title != value)
            {
                var oldValue = _metadata.Title;
                _metadata.Title = value;
                OnPropertyChanged(nameof(Title));
                OnPropertiesChanged(new LPDF.Models.DocumentPropertiesChangedEventArgs(oldValue, value, nameof(Title)));
                MarkAsModified();
            }
        }
    }

    /// <inheritdoc/>
    public string? Author
    {
        get => _metadata.Author;
        set
        {
            if (_metadata.Author != value)
            {
                var oldValue = _metadata.Author;
                _metadata.Author = value;
                OnPropertyChanged(nameof(Author));
                OnPropertiesChanged(new DocumentPropertiesChangedEventArgs(oldValue, value, nameof(Author)));
                MarkAsModified();
            }
        }
    }

    /// <summary>
    /// Gets or sets the document subject
    /// </summary>
    public string? Subject
    {
        get => _metadata.Subject;
        set
        {
            if (_metadata.Subject != value)
            {
                var oldValue = _metadata.Subject;
                _metadata.Subject = value;
                OnPropertyChanged(nameof(Subject));
                OnPropertiesChanged(new DocumentPropertiesChangedEventArgs(oldValue, value, nameof(Subject)));
                MarkAsModified();
            }
        }
    }

    /// <summary>
    /// Gets or sets the document keywords
    /// </summary>
    public string? Keywords
    {
        get => _metadata.Keywords;
        set
        {
            if (_metadata.Keywords != value)
            {
                var oldValue = _metadata.Keywords;
                _metadata.Keywords = value;
                OnPropertyChanged(nameof(Keywords));
                OnPropertiesChanged(new DocumentPropertiesChangedEventArgs(oldValue, value, nameof(Keywords)));
                MarkAsModified();
            }
        }
    }

    /// <summary>
    /// Gets the document creator application
    /// </summary>
    public string? Creator => _metadata.Creator;

    /// <summary>
    /// Gets the document producer (PDF generator)
    /// </summary>
    public string? Producer => _metadata.Producer;

    /// <summary>
    /// Gets the document creation date
    /// </summary>
    public DateTime? CreationDate => _metadata.CreationDate;

    /// <summary>
    /// Gets the document modification date
    /// </summary>
    public DateTime? ModificationDate => _metadata.ModificationDate;

    /// <summary>
    /// Gets the PDF version
    /// </summary>
    public PDFVersion PDFVersion => _nativeDocument.Version;

    /// <summary>
    /// Gets whether the document is linearized (fast web view)
    /// </summary>
    public bool IsLinearized => _nativeDocument.IsLinearized;

    /// <summary>
    /// Gets whether the document conforms to PDF/A standard
    /// </summary>
    public bool IsPDFA => _nativeDocument.IsPDFA;

    /// <summary>
    /// Gets whether the document has been modified since opening
    /// </summary>
    public bool IsModified => _isModified;

    /// <summary>
    /// Gets whether the document is read-only
    /// </summary>
    public bool IsReadOnly { get; private set; }

    /// <summary>
    /// Gets the document file size in megabytes
    /// </summary>
    public double FileSizeMB
    {
        get
        {
            if (string.IsNullOrEmpty(FilePath) || !File.Exists(FilePath))
                return 0;

            try
            {
                var fileInfo = new FileInfo(FilePath);
                return fileInfo.Length / (1024.0 * 1024.0);
            }
            catch
            {
                return 0;
            }
        }
    }

    /// <summary>
    /// Initializes a new instance of the LPDFDocument class
    /// Constructor for dependency injection with native document interface
    /// </summary>
    internal LPDFDocument(INativeDocument nativeDocument)
    {
        _nativeDocument = nativeDocument ?? throw new ArgumentNullException(nameof(nativeDocument));
        _pages = new List<LPDFPage>();
        _metadata = new DocumentMetadata();
        _isModified = false;
        IsLoaded = false;
        IsReadOnly = false;
    }

    /// <summary>
    /// Opens a PDF document from the specified file path asynchronously
    /// </summary>
    /// <param name="filePath">The path to the PDF file</param>
    /// <param name="password">Optional password for encrypted PDFs</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A result indicating success or failure with the document</returns>
    public static async Task<DocumentOpenResult> OpenAsync(string filePath, string? password = null, CancellationToken cancellationToken = default)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(filePath))
                return DocumentOpenResult.Failure("File path cannot be empty");

            if (!File.Exists(filePath))
                return DocumentOpenResult.Failure($"File not found: {filePath}");

            // Create native document (in real implementation, this would use factory)
            INativeDocument? nativeDoc = null;
            try
            {
                // For now, we'll use the test double - in production this would use a factory
                nativeDoc = CreateNativeDocument();

                // Open the document
                await Task.Run(() => nativeDoc.Open(filePath, password), cancellationToken);

                // Create the facade document
                var document = new LPDFDocument(nativeDoc);
                await document.InitializePagesAsync(cancellationToken);

                var duration = DateTime.UtcNow - startTime;
                document.IsLoaded = true;
                document.OnOpened(new DocumentOpenedEventArgs(document, filePath));

                return DocumentOpenResult.Success(document);
            }
            catch (OperationCanceledException)
            {
                nativeDoc?.Dispose();
                return DocumentOpenResult.Failure("Operation was cancelled");
            }
            catch (Exception ex)
            {
                nativeDoc?.Dispose();
                return DocumentOpenResult.Failure($"Failed to open document: {ex.Message}", ex);
            }
        }
        catch (Exception ex)
        {
            return DocumentOpenResult.Failure($"Unexpected error: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Opens a PDF document from a stream asynchronously
    /// </summary>
    /// <param name="stream">The stream containing the PDF data</param>
    /// <param name="password">Optional password for encrypted PDFs</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A result indicating success or failure with the document</returns>
    public static async Task<DocumentOpenResult> OpenAsync(Stream stream, string? password = null, CancellationToken cancellationToken = default)
    {
        var startTime = DateTime.UtcNow;

        try
        {
            if (stream == null)
                return DocumentOpenResult.Failure("Stream cannot be null");

            INativeDocument? nativeDoc = null;
            try
            {
                nativeDoc = CreateNativeDocument();
                await Task.Run(() => nativeDoc.OpenFromStream(stream, password), cancellationToken);

                var document = new LPDFDocument(nativeDoc);
                await document.InitializePagesAsync(cancellationToken);

                var duration = DateTime.UtcNow - startTime;
                document.IsLoaded = true;
                document.OnOpened(new DocumentOpenedEventArgs(document, "Stream"));

                return DocumentOpenResult.Success(document);
            }
            catch (OperationCanceledException)
            {
                nativeDoc?.Dispose();
                return DocumentOpenResult.Failure("Operation was cancelled");
            }
            catch (Exception ex)
            {
                nativeDoc?.Dispose();
                return DocumentOpenResult.Failure($"Failed to open document from stream: {ex.Message}", ex);
            }
        }
        catch (Exception ex)
        {
            return DocumentOpenResult.Failure($"Unexpected error: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Saves the document asynchronously with options
    /// </summary>
    /// <param name="options">Save options (null for defaults)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A result indicating success or failure with details</returns>
    public async Task<DocumentSaveResult> SaveAsync(SaveOptions? options = null, CancellationToken cancellationToken = default)
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(LPDFDocument));

        if (IsReadOnly)
            throw new InvalidOperationException("Cannot save a read-only document");

        var startTime = DateTime.UtcNow;
        var saveOptions = options ?? new SaveOptions();
        var targetPath = string.IsNullOrEmpty(FilePath) ? "Untitled.pdf" : FilePath;

        try
        {
            // Create backup if requested
            if (saveOptions.CreateBackup && !string.IsNullOrEmpty(FilePath) && File.Exists(FilePath))
            {
                string backupPath = FilePath + ".bak";
                File.Copy(FilePath, backupPath, true);
            }

            // Update metadata in native document
            if (_isModified && _metadata.HasAnyValue())
            {
                _nativeDocument.SetMetadata(_metadata);
            }

            // Perform the save operation
            await Task.Run(() => _nativeDocument.Save(targetPath, saveOptions), cancellationToken);

            var duration = DateTime.UtcNow - startTime;
            var fileSize = new FileInfo(targetPath).Length;

            _isModified = false;
            _metadata.ModificationDate = DateTime.UtcNow;
            OnPropertyChanged(nameof(IsModified));

            var result = DocumentSaveResult.CreateSuccess(targetPath, fileSize, duration, saveOptions.SaveMode == SaveMode.Incremental);
            OnSaved(new DocumentSavedEventArgs(targetPath, saveOptions.SaveMode == SaveMode.Incremental, duration, fileSize));

            return result;
        }
        catch (OperationCanceledException)
        {
            var duration = DateTime.UtcNow - startTime;
            OnDocumentError(new DocumentErrorEventArgs("Save operation was cancelled", DocumentErrorType.UnknownError));
            return DocumentSaveResult.Failure("Operation was cancelled", duration);
        }
        catch (Exception ex)
        {
            var duration = DateTime.UtcNow - startTime;
            OnDocumentError(new DocumentErrorEventArgs($"Failed to save document: {ex.Message}", DocumentErrorType.UnknownError, ex));
            return DocumentSaveResult.Failure($"Failed to save document: {ex.Message}", duration);
        }
    }

    /// <summary>
    /// Closes the document and releases resources
    /// </summary>
    public void Close()
    {
        if (_disposed)
            return;

        OnClosed(new DocumentClosedEventArgs(this));
        Dispose();
    }

    /// <inheritdoc/>
    public ILPDFPage GetPage(int pageIndex)
    {
        if (pageIndex < 0 || pageIndex >= PageCount)
            throw new ArgumentOutOfRangeException(nameof(pageIndex), "Page index is out of range");

        return _pages[pageIndex];
    }

    /// <summary>
    /// Gets all pages in the document
    /// </summary>
    public IReadOnlyList<ILPDFPage> GetAllPages()
    {
        return _pages.AsReadOnly();
    }

    /// <summary>
    /// Disposes the document and releases all resources
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
            return;

        // Clean up resources
        foreach (var page in _pages)
        {
            page.Dispose();
        }

        _pages.Clear();
        _nativeDocument?.Dispose();
        IsLoaded = false;
        _disposed = true;

        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Initializes pages from the native document
    /// </summary>
    private async Task InitializePagesAsync(CancellationToken cancellationToken)
    {
        _pages.Clear();
        _metadata = _nativeDocument.GetMetadata();

        // Load page count and create page objects
        int pageCount = _nativeDocument.PageCount;

        for (int i = 0; i < pageCount; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var nativePage = _nativeDocument.GetPage(i);
            var page = new LPDFPage(this, nativePage);
            _pages.Add(page);

            // Report progress
            var progress = (int)((i + 1) * 100.0 / pageCount);
            OnProgressChanged(new ProgressEventArgs(i + 1, pageCount, $"Loading page {i + 1} of {pageCount}"));

            // Small delay to prevent UI blocking
            if (i % 5 == 0)
                await Task.Delay(1, cancellationToken);
        }

        OnPropertyChanged(nameof(PageCount));
    }

    /// <summary>
    /// Creates a native document instance (factory method)
    /// In production, this would use DI or a factory pattern
    /// </summary>
    private static INativeDocument CreateNativeDocument()
    {
        // For now, return test double - in production this would create real native wrapper
        return new TestDoubles.MockNativeDocument();
    }

    /// <summary>
    /// Marks the document as modified and raises events
    /// </summary>
    private void MarkAsModified()
    {
        if (!_isModified)
        {
            _isModified = true;
            OnPropertyChanged(nameof(IsModified));
        }
        OnModified();
    }

    /// <summary>
    /// Raises the PropertyChanged event
    /// </summary>
    protected virtual void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    /// <summary>
    /// Raises the Opened event
    /// </summary>
    protected virtual void OnOpened(DocumentOpenedEventArgs e)
    {
        Opened?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the Closed event
    /// </summary>
    protected virtual void OnClosed(DocumentClosedEventArgs e)
    {
        Closed?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the Saved event
    /// </summary>
    protected virtual void OnSaved(DocumentSavedEventArgs e)
    {
        Saved?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the DocumentError event
    /// </summary>
    protected virtual void OnDocumentError(DocumentErrorEventArgs e)
    {
        DocumentError?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the ProgressChanged event
    /// </summary>
    protected virtual void OnProgressChanged(ProgressEventArgs e)
    {
        ProgressChanged?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the PropertiesChanged event
    /// </summary>
    protected virtual void OnPropertiesChanged(LPDF.Models.DocumentPropertiesChangedEventArgs e)
    {
        PropertiesChanged?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the Modified event
    /// </summary>
    protected virtual void OnModified()
    {
        Modified?.Invoke(this, EventArgs.Empty);
    }
}