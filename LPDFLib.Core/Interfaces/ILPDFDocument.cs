using System;

namespace LPDF.Core.Interfaces;

/// <summary>
/// Defines the core document interface for PDF document handling
/// </summary>
public interface ILPDFDocument : IDisposable
{
    /// <summary>
    /// Gets the file path of the document
    /// </summary>
    string FilePath { get; }

    /// <summary>
    /// Gets the number of pages in the document
    /// </summary>
    int PageCount { get; }

    /// <summary>
    /// Gets a value indicating whether the document is loaded successfully
    /// </summary>
    bool IsLoaded { get; }

    /// <summary>
    /// Gets the document title if available
    /// </summary>
    string? Title { get; }

    /// <summary>
    /// Gets the document author if available
    /// </summary>
    string? Author { get; }

    /// <summary>
    /// Gets a specific page from the document
    /// </summary>
    /// <param name="pageIndex">Zero-based page index</param>
    /// <returns>The PDF page at the specified index</returns>
    ILPDFPage GetPage(int pageIndex);

    /// <summary>
    /// Saves the document to the specified file path
    /// </summary>
    /// <param name="filePath">The file path to save to</param>
    /// <returns>True if save was successful</returns>
    bool Save(string filePath);

    /// <summary>
    /// Closes the document and releases resources
    /// </summary>
    void Close();
}
