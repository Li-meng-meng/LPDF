using System;

namespace LPDF.Core.Events;

/// <summary>
/// Event arguments for document opened events
/// </summary>
public class DocumentOpenedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the document that was opened
    /// </summary>
    public Interfaces.ILPDFDocument Document { get; }

    /// <summary>
    /// Gets the file path of the opened document
    /// </summary>
    public string FilePath { get; }

    /// <summary>
    /// Initializes a new instance of the DocumentOpenedEventArgs class
    /// </summary>
    /// <param name="document">The opened document</param>
    /// <param name="filePath">The file path</param>
    public DocumentOpenedEventArgs(Interfaces.ILPDFDocument document, string filePath)
    {
        Document = document;
        FilePath = filePath;
    }
}

/// <summary>
/// Event arguments for document closed events
/// </summary>
public class DocumentClosedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the document that was closed
    /// </summary>
    public Interfaces.ILPDFDocument Document { get; }

    /// <summary>
    /// Initializes a new instance of the DocumentClosedEventArgs class
    /// </summary>
    /// <param name="document">The closed document</param>
    public DocumentClosedEventArgs(Interfaces.ILPDFDocument document)
    {
        Document = document;
    }
}

/// <summary>
/// Event arguments for document saved events
/// </summary>
public class DocumentSavedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the path where the document was saved
    /// </summary>
    public string SavedPath { get; }

    /// <summary>
    /// Gets a value indicating whether the save was incremental
    /// </summary>
    public bool IsIncremental { get; }

    /// <summary>
    /// Gets the time taken to save the document
    /// </summary>
    public TimeSpan SaveDuration { get; }

    /// <summary>
    /// Gets the file size after saving
    /// </summary>
    public long FileSize { get; }

    /// <summary>
    /// Creates a new DocumentSavedEventArgs instance
    /// </summary>
    public DocumentSavedEventArgs(string savedPath, bool isIncremental, TimeSpan duration, long fileSize)
    {
        SavedPath = savedPath;
        IsIncremental = isIncremental;
        SaveDuration = duration;
        FileSize = fileSize;
    }
}

/// <summary>
/// Event arguments for document error events
/// </summary>
public class DocumentErrorEventArgs : EventArgs
{
    /// <summary>
    /// Gets the error message
    /// </summary>
    public string ErrorMessage { get; }

    /// <summary>
    /// Gets the type of error
    /// </summary>
    public DocumentErrorType ErrorType { get; }

    /// <summary>
    /// Gets the exception that caused the error, if any
    /// </summary>
    public Exception? Exception { get; }

    /// <summary>
    /// Creates a new DocumentErrorEventArgs instance
    /// </summary>
    public DocumentErrorEventArgs(string errorMessage, DocumentErrorType errorType, Exception? exception = null)
    {
        ErrorMessage = errorMessage;
        ErrorType = errorType;
        Exception = exception;
    }
}

/// <summary>
/// Types of document errors
/// </summary>
public enum DocumentErrorType
{
    /// <summary>
    /// The specified file was not found
    /// </summary>
    FileNotFound,

    /// <summary>
    /// Access to the file was denied
    /// </summary>
    FileAccessDenied,

    /// <summary>
    /// The document requires a password to open
    /// </summary>
    PasswordRequired,

    /// <summary>
    /// The document file is corrupted or invalid
    /// </summary>
    CorruptedFile,

    /// <summary>
    /// The PDF version is not supported
    /// </summary>
    UnsupportedVersion,

    /// <summary>
    /// An unknown error occurred
    /// </summary>
    UnknownError
}

/// <summary>
/// Event arguments for progress reporting
/// </summary>
public class ProgressEventArgs : EventArgs
{
    /// <summary>
    /// Gets the current progress value
    /// </summary>
    public int Current { get; }

    /// <summary>
    /// Gets the total value for the operation
    /// </summary>
    public int Total { get; }

    /// <summary>
    /// Gets the progress message
    /// </summary>
    public string Message { get; }

    /// <summary>
    /// Gets the percentage complete
    /// </summary>
    public double Percentage => Total > 0 ? (Current * 100.0 / Total) : 0;

    /// <summary>
    /// Creates a new ProgressEventArgs instance
    /// </summary>
    public ProgressEventArgs(int current, int total, string message)
    {
        Current = current;
        Total = total;
        Message = message;
    }
}

/// <summary>
/// Event arguments for page changed events
/// </summary>
public class PageChangedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the previous page index
    /// </summary>
    public int OldPage { get; }

    /// <summary>
    /// Gets the new page index
    /// </summary>
    public int NewPage { get; }

    /// <summary>
    /// Initializes a new instance of the PageChangedEventArgs class
    /// </summary>
    /// <param name="oldPage">The previous page index</param>
    /// <param name="newPage">The new page index</param>
    public PageChangedEventArgs(int oldPage, int newPage)
    {
        OldPage = oldPage;
        NewPage = newPage;
    }
}

/// <summary>
/// Event arguments for zoom changed events
/// </summary>
public class ZoomChangedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the old zoom level
    /// </summary>
    public double OldZoom { get; }

    /// <summary>
    /// Gets the new zoom level
    /// </summary>
    public double NewZoom { get; }

    /// <summary>
    /// Initializes a new instance of the ZoomChangedEventArgs class
    /// </summary>
    /// <param name="oldZoom">The old zoom level</param>
    /// <param name="newZoom">The new zoom level</param>
    public ZoomChangedEventArgs(double oldZoom, double newZoom)
    {
        OldZoom = oldZoom;
        NewZoom = newZoom;
    }
}

/// <summary>
/// Event arguments for annotation added events
/// </summary>
public class AnnotationAddedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the annotation that was added
    /// </summary>
    public Interfaces.ILPDFAnnotation Annotation { get; }

    /// <summary>
    /// Gets the page index where the annotation was added
    /// </summary>
    public int PageIndex { get; }

    /// <summary>
    /// Initializes a new instance of the AnnotationAddedEventArgs class
    /// </summary>
    /// <param name="annotation">The added annotation</param>
    /// <param name="pageIndex">The page index</param>
    public AnnotationAddedEventArgs(Interfaces.ILPDFAnnotation annotation, int pageIndex)
    {
        Annotation = annotation;
        PageIndex = pageIndex;
    }
}

/// <summary>
/// Event arguments for annotation removed events
/// </summary>
public class AnnotationRemovedEventArgs : EventArgs
{
    /// <summary>
    /// Gets the annotation that was removed
    /// </summary>
    public Interfaces.ILPDFAnnotation Annotation { get; }

    /// <summary>
    /// Gets the page index where the annotation was removed
    /// </summary>
    public int PageIndex { get; }

    /// <summary>
    /// Initializes a new instance of the AnnotationRemovedEventArgs class
    /// </summary>
    /// <param name="annotation">The removed annotation</param>
    /// <param name="pageIndex">The page index</param>
    public AnnotationRemovedEventArgs(Interfaces.ILPDFAnnotation annotation, int pageIndex)
    {
        Annotation = annotation;
        PageIndex = pageIndex;
    }
}
