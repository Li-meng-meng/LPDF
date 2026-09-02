using System;

namespace LPDF.Core.Exceptions;

/// <summary>
/// Base exception for all LPDF-related errors
/// </summary>
public class LPDFException : Exception
{
    /// <summary>
    /// Initializes a new instance of the LPDFException class
    /// </summary>
    public LPDFException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the LPDFException class with a specified error message
    /// </summary>
    /// <param name="message">The error message</param>
    public LPDFException(string message) : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the LPDFException class with a specified error message and inner exception
    /// </summary>
    /// <param name="message">The error message</param>
    /// <param name="innerException">The inner exception</param>
    public LPDFException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
