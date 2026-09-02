using System;

namespace LPDF.Core.Exceptions;

/// <summary>
/// Exception thrown when PDF file I/O operations fail
/// </summary>
public class LPDFIOException : LPDFException
{
    /// <summary>
    /// Gets the file path that caused the exception
    /// </summary>
    public string? FilePath { get; }

    /// <summary>
    /// Initializes a new instance of the LPDFIOException class
    /// </summary>
    public LPDFIOException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the LPDFIOException class with a specified error message
    /// </summary>
    /// <param name="message">The error message</param>
    public LPDFIOException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the LPDFIOException class with a specified error message and inner exception
    /// </summary>
    /// <param name="message">The error message</param>
    /// <param name="innerException">The inner exception</param>
    public LPDFIOException(string message, Exception innerException) : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the LPDFIOException class with a specified file path and error message
    /// </summary>
    /// <param name="filePath">The file path that caused the exception</param>
    /// <param name="message">The error message</param>
    public LPDFIOException(string filePath, string message) : base(message)
    {
        FilePath = filePath;
    }

    /// <summary>
    /// Initializes a new instance of the LPDFIOException class with a specified file path, error message, and inner exception
    /// </summary>
    /// <param name="filePath">The file path that caused the exception</param>
    /// <param name="message">The error message</param>
    /// <param name="innerException">The inner exception</param>
    public LPDFIOException(string filePath, string message, Exception innerException) : base(message, innerException)
    {
        FilePath = filePath;
    }
}
