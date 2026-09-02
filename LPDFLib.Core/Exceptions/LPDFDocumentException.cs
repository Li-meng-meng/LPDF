using System;

namespace LPDF.Core.Exceptions;

/// <summary>
/// Exception thrown when PDF document operations fail
/// </summary>
public class LPDFDocumentException : LPDFException
{
    /// <summary>
    /// Gets the document that caused the exception
    /// </summary>
    public string? DocumentPath { get; }

    /// <summary>
    /// Initializes a new instance of the LPDFDocumentException class
    /// </summary>
    public LPDFDocumentException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the LPDFDocumentException class with a specified error message
    /// </summary>
    /// <param name="message">The error message</param>
    public LPDFDocumentException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the LPDFDocumentException class with a specified error message and inner exception
    /// </summary>
    /// <param name="message">The error message</param>
    /// <param name="innerException">The inner exception</param>
    public LPDFDocumentException(string message, Exception innerException) : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the LPDFDocumentException class with document information
    /// </summary>
    /// <param name="documentPath">The document path</param>
    /// <param name="message">The error message</param>
    public LPDFDocumentException(string documentPath, string message) : base(message)
    {
        DocumentPath = documentPath;
    }

    /// <summary>
    /// Initializes a new instance of the LPDFDocumentException class with document information and inner exception
    /// </summary>
    /// <param name="documentPath">The document path</param>
    /// <param name="message">The error message</param>
    /// <param name="innerException">The inner exception</param>
    public LPDFDocumentException(string documentPath, string message, Exception innerException) : base(message, innerException)
    {
        DocumentPath = documentPath;
    }
}
