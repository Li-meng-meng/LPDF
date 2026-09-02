namespace LPDF.Core.Exceptions;

/// <summary>
/// Exception thrown when a page operation fails
/// </summary>
public class LPDFPageException : LPDFException
{
    /// <summary>
    /// Gets the page index where the error occurred
    /// </summary>
    public int PageIndex { get; }

    /// <summary>
    /// Creates a new LPDFPageException instance
    /// </summary>
    public LPDFPageException(int pageIndex, string message, Exception? innerException = null)
        : base($"Page {pageIndex}: {message}", innerException)
    {
        PageIndex = pageIndex;
    }

    /// <summary>
    /// Creates a new LPDFPageException instance with a formatted message
    /// </summary>
    public LPDFPageException(int pageIndex, string message)
        : base($"Page {pageIndex}: {message}")
    {
        PageIndex = pageIndex;
    }
}