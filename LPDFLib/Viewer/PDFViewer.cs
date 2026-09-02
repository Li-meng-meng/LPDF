using LPDF.Core.Interfaces;
using LPDF.Core.Events;
using System.Drawing;

namespace LPDF.Viewer;

/// <summary>
/// High-level facade for PDF viewing operations
/// </summary>
public class PDFViewer : ILPDFViewer
{
    private ILPDFDocument? _currentDocument;
    private int _currentPage = 0;
    private double _zoom = 1.0;
    private Point _scrollPosition = Point.Empty;

    /// <inheritdoc/>
    public ILPDFDocument? CurrentDocument => _currentDocument;

    /// <inheritdoc/>
    public int CurrentPage
    {
        get => _currentPage;
        set
        {
            if (value != _currentPage)
            {
                var oldPage = _currentPage;
                _currentPage = value;
                OnPageChanged(new PageChangedEventArgs(oldPage, _currentPage));
            }
        }
    }

    /// <inheritdoc/>
    public double Zoom
    {
        get => _zoom;
        set
        {
            if (Math.Abs(value - _zoom) > 0.001)
            {
                var oldZoom = _zoom;
                _zoom = Math.Max(0.1, Math.Min(10.0, value)); // Clamp between 0.1x and 10x
                OnZoomChanged(new ZoomChangedEventArgs(oldZoom, _zoom));
            }
        }
    }

    /// <inheritdoc/>
    public Point ScrollPosition
    {
        get => _scrollPosition;
        set => _scrollPosition = value;
    }

    /// <summary>
    /// Event raised when a document is opened
    /// </summary>
    public event EventHandler<DocumentOpenedEventArgs>? DocumentOpened;

    /// <summary>
    /// Event raised when a document is closed
    /// </summary>
    public event EventHandler<DocumentClosedEventArgs>? DocumentClosed;

    /// <summary>
    /// Event raised when the current page changes
    /// </summary>
    public event EventHandler<PageChangedEventArgs>? PageChanged;

    /// <summary>
    /// Event raised when the zoom level changes
    /// </summary>
    public event EventHandler<ZoomChangedEventArgs>? ZoomChanged;

    /// <summary>
    /// Event raised when the view needs to be refreshed
    /// </summary>
    public event EventHandler? RefreshRequired;

    /// <summary>
    /// Initializes a new instance of the PDFViewer class
    /// </summary>
    public PDFViewer()
    {
    }

    /// <inheritdoc/>
    public async Task<ILPDFDocument?> OpenDocumentAsync(string filePath)
    {
        try
        {
            CloseDocument();

            var result = await PDFDocument.OpenAsync(filePath);
            if (result.IsSuccess && result.Document != null)
            {
                _currentDocument = result.Document;
                _currentPage = 0;
                _zoom = 1.0;

                OnDocumentOpened(new DocumentOpenedEventArgs(_currentDocument, filePath));
                return _currentDocument;
            }

            return null;
        }
        catch
        {
            return null;
        }
    }

    /// <inheritdoc/>
    public void CloseDocument()
    {
        if (_currentDocument != null)
        {
            var document = _currentDocument;
            _currentDocument = null;
            _currentPage = 0;

            OnDocumentClosed(new DocumentClosedEventArgs(document));
            document.Dispose();
        }
    }

    /// <inheritdoc/>
    public void GoToPage(int pageIndex)
    {
        if (_currentDocument == null)
            return;

        if (pageIndex < 0 || pageIndex >= _currentDocument.PageCount)
            return;

        CurrentPage = pageIndex;
    }

    /// <inheritdoc/>
    public void GoToNextPage()
    {
        if (_currentDocument == null)
            return;

        if (CurrentPage < _currentDocument.PageCount - 1)
            CurrentPage++;
    }

    /// <inheritdoc/>
    public void GoToPreviousPage()
    {
        if (CurrentPage > 0)
            CurrentPage--;
    }

    /// <inheritdoc/>
    public void Refresh()
    {
        OnRefreshRequired(EventArgs.Empty);
    }

    /// <inheritdoc/>
    public Size GetDisplaySize()
    {
        if (_currentDocument == null)
            return Size.Empty;

        var page = _currentDocument.GetPage(CurrentPage);
        int pixelWidth = (int)(page.Width * _zoom);
        int pixelHeight = (int)(page.Height * _zoom);

        return new Size(pixelWidth, pixelHeight);
    }

    /// <summary>
    /// Raises the DocumentOpened event
    /// </summary>
    protected virtual void OnDocumentOpened(DocumentOpenedEventArgs e)
    {
        DocumentOpened?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the DocumentClosed event
    /// </summary>
    protected virtual void OnDocumentClosed(DocumentClosedEventArgs e)
    {
        DocumentClosed?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the PageChanged event
    /// </summary>
    protected virtual void OnPageChanged(PageChangedEventArgs e)
    {
        PageChanged?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the ZoomChanged event
    /// </summary>
    protected virtual void OnZoomChanged(ZoomChangedEventArgs e)
    {
        ZoomChanged?.Invoke(this, e);
    }

    /// <summary>
    /// Raises the RefreshRequired event
    /// </summary>
    protected virtual void OnRefreshRequired(EventArgs e)
    {
        RefreshRequired?.Invoke(this, e);
    }
}
