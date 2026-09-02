using LPDF.Core.Interfaces;
using System.Drawing;

namespace LPDF.Models;

/// <summary>
/// Event arguments for document property changes
/// </summary>
public class DocumentPropertiesChangedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the old document properties
    /// </summary>
    public DocumentProperties OldProperties { get; }

    /// <summary>
    /// Gets the new document properties
    /// </summary>
    public DocumentProperties NewProperties { get; }

    /// <summary>
    /// Initializes a new instance of the DocumentPropertiesChangedEventArgs class
    /// </summary>
    /// <param name="oldProperties">The old properties</param>
    /// <param name="newProperties">The new properties</param>
    public DocumentPropertiesChangedEventArgs(DocumentProperties oldProperties, DocumentProperties newProperties)
    {
        OldProperties = oldProperties;
        NewProperties = newProperties;
    }

    /// <summary>
    /// Gets the changed property names
    /// </summary>
    public IEnumerable<string> GetChangedProperties()
    {
        if (OldProperties.Title != NewProperties.Title)
            yield return nameof(OldProperties.Title);

        if (OldProperties.Author != NewProperties.Author)
            yield return nameof(OldProperties.Author);

        if (OldProperties.Subject != NewProperties.Subject)
            yield return nameof(OldProperties.Subject);

        if (OldProperties.Keywords != NewProperties.Keywords)
            yield return nameof(OldProperties.Keywords);

        if (OldProperties.Creator != NewProperties.Creator)
            yield return nameof(OldProperties.Creator);

        if (OldProperties.Producer != NewProperties.Producer)
            yield return nameof(OldProperties.Producer);

        if (OldProperties.Version != NewProperties.Version)
            yield return nameof(OldProperties.Version);

        if (OldProperties.Language != NewProperties.Language)
            yield return nameof(OldProperties.Language);

        if (OldProperties.PageLayout != NewProperties.PageLayout)
            yield return nameof(OldProperties.PageLayout);

        if (OldProperties.PageMode != NewProperties.PageMode)
            yield return nameof(OldProperties.PageMode);

        if (OldProperties.CreationDate != NewProperties.CreationDate)
            yield return nameof(OldProperties.CreationDate);

        if (OldProperties.ModificationDate != NewProperties.ModificationDate)
            yield return nameof(OldProperties.ModificationDate);
    }
}

/// <summary>
/// Event arguments for page addition
/// </summary>
public class PageAddedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the page that was added
    /// </summary>
    public ILPDFPage Page { get; }

    /// <summary>
    /// Gets the index where the page was added
    /// </summary>
    public int PageIndex { get; }

    /// <summary>
    /// Initializes a new instance of the PageAddedEventArgs class
    /// </summary>
    /// <param name="page">The added page</param>
    /// <param name="pageIndex">The page index</param>
    public PageAddedEventArgs(ILPDFPage page, int pageIndex)
    {
        Page = page;
        PageIndex = pageIndex;
    }
}

/// <summary>
/// Event arguments for page removal
/// </summary>
public class PageRemovedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the page that was removed
    /// </summary>
    public ILPDFPage Page { get; }

    /// <summary>
    /// Gets the index where the page was removed from
    /// </summary>
    public int PageIndex { get; }

    /// <summary>
    /// Initializes a new instance of the PageRemovedEventArgs class
    /// </summary>
    /// <param name="page">The removed page</param>
    /// <param name="pageIndex">The page index</param>
    public PageRemovedEventArgs(ILPDFPage page, int pageIndex)
    {
        Page = page;
        PageIndex = pageIndex;
    }
}

/// <summary>
/// Result of opening a PDF document
/// </summary>
public class DocumentOpenResult
{
    /// <summary>
    /// Gets whether the document was opened successfully
    /// </summary>
    public bool IsSuccess { get; }

    /// <summary>
    /// Gets the opened document if successful, otherwise null
    /// </summary>
    public ILPDFDocument? Document { get; }

    /// <summary>
    /// Gets the error message if the operation failed
    /// </summary>
    public string? ErrorMessage { get; }

    /// <summary>
    /// Gets the exception if one occurred
    /// </summary>
    public Exception? Exception { get; }

    private DocumentOpenResult(bool isSuccess, ILPDFDocument? document, string? errorMessage, Exception? exception)
    {
        IsSuccess = isSuccess;
        Document = document;
        ErrorMessage = errorMessage;
        Exception = exception;
    }

    /// <summary>
    /// Creates a successful result
    /// </summary>
    public static DocumentOpenResult Success(ILPDFDocument document) =>
        new DocumentOpenResult(true, document, null, null);

    /// <summary>
    /// Creates a failed result
    /// </summary>
    public static DocumentOpenResult Failure(string errorMessage, Exception? exception = null) =>
        new DocumentOpenResult(false, null, errorMessage, exception);
}

/// <summary>
/// Represents a search result in a PDF document
/// </summary>
public class PDFSearchResult
{
    /// <summary>
    /// Gets or sets the page index where the match was found
    /// </summary>
    public int PageIndex { get; set; }

    /// <summary>
    /// Gets or sets the matched text
    /// </summary>
    public string? Text { get; set; }

    /// <summary>
    /// Gets or sets the context around the match
    /// </summary>
    public string? Context { get; set; }

    /// <summary>
    /// Gets or sets the number of matches on this page
    /// </summary>
    public int MatchCount { get; set; }

    /// <summary>
    /// Gets or sets the bounding rectangles of the matches (in page coordinates)
    /// </summary>
    public List<RectangleF> MatchBounds { get; set; } = new List<RectangleF>();
}

/// <summary>
/// Result of document validation
/// </summary>
public class DocumentValidationResult
{
    /// <summary>
    /// Gets or sets whether the document is valid
    /// </summary>
    public bool IsValid { get; set; }

    /// <summary>
    /// Gets or sets the validation issues found
    /// </summary>
    public List<string> Issues { get; set; } = new List<string>();

    /// <summary>
    /// Gets or sets the validation warnings
    /// </summary>
    public List<string> Warnings { get; set; } = new List<string>();

    /// <summary>
    /// Gets the severity of the most critical issue
    /// </summary>
    public ValidationSeverity MaxSeverity =>
        Issues.Any() ? ValidationSeverity.Error :
        Warnings.Any() ? ValidationSeverity.Warning :
        ValidationSeverity.None;
}

/// <summary>
/// Validation severity levels
/// </summary>
public enum ValidationSeverity
{
    /// <summary>
    /// No issues
    /// </summary>
    None,

    /// <summary>
    /// Warning level issue
    /// </summary>
    Warning,

    /// <summary>
    /// Error level issue
    /// </summary>
    Error,

    /// <summary>
    /// Critical error
    /// </summary>
    Critical
}

/// <summary>
/// Document statistics information
/// </summary>
public class DocumentStatistics
{
    /// <summary>
    /// Gets or sets the number of pages
    /// </summary>
    public int PageCount { get; set; }

    /// <summary>
    /// Gets or sets the file size in bytes
    /// </summary>
    public long FileSize { get; set; }

    /// <summary>
    /// Gets or sets the total number of annotations
    /// </summary>
    public int TotalAnnotations { get; set; }

    /// <summary>
    /// Gets or sets whether the document is encrypted
    /// </summary>
    public bool HasEncryption { get; set; }

    /// <summary>
    /// Gets or sets whether the document has digital signatures
    /// </summary>
    public bool HasSignatures { get; set; }

    /// <summary>
    /// Gets or sets the estimated number of pages for printing
    /// </summary>
    public int EstimatedPrintPages { get; set; }

    /// <summary>
    /// Gets the file size in a human-readable format
    /// </summary>
    public string FormattedFileSize
    {
        get
        {
            if (FileSize < 1024)
                return $"{FileSize} B";
            if (FileSize < 1024 * 1024)
                return $"{FileSize / 1024.0:F2} KB";
            if (FileSize < 1024 * 1024 * 1024)
                return $"{FileSize / (1024.0 * 1024.0):F2} MB";
            return $"{FileSize / (1024.0 * 1024.0 * 1024.0):F2} GB";
        }
    }
}
