using System;
using System.Drawing;
using System.Threading.Tasks;

namespace LPDF.Core.Interfaces;

/// <summary>
/// Defines the interface for PDF viewer functionality
/// </summary>
public interface ILPDFViewer
{
    /// <summary>
    /// Gets the current document being viewed
    /// </summary>
    ILPDFDocument? CurrentDocument { get; }

    /// <summary>
    /// Gets or sets the current zero-based page index being displayed
    /// </summary>
    int CurrentPage { get; set; }

    /// <summary>
    /// Gets or sets the zoom level (1.0 = 100%)
    /// </summary>
    double Zoom { get; set; }

    /// <summary>
    /// Gets or sets the scroll position in the current view
    /// </summary>
    Point ScrollPosition { get; set; }

    /// <summary>
    /// Opens a PDF document from the specified file path
    /// </summary>
    /// <param name="filePath">The path to the PDF file</param>
    /// <returns>The opened document, or null if opening failed</returns>
    Task<ILPDFDocument?> OpenDocumentAsync(string filePath);

    /// <summary>
    /// Closes the current document
    /// </summary>
    void CloseDocument();

    /// <summary>
    /// Navigates to the specified page
    /// </summary>
    /// <param name="pageIndex">Zero-based page index</param>
    void GoToPage(int pageIndex);

    /// <summary>
    /// Navigates to the next page
    /// </summary>
    void GoToNextPage();

    /// <summary>
    /// Navigates to the previous page
    /// </summary>
    void GoToPreviousPage();

    /// <summary>
    /// Refreshes the current view
    /// </summary>
    void Refresh();

    /// <summary>
    /// Gets the display size of the current page at the current zoom level
    /// </summary>
    /// <returns>The size in display coordinates</returns>
    Size GetDisplaySize();
}
