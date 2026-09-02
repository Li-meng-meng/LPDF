using System;

namespace LPDF.Core.Models;

/// <summary>
/// Represents the result of a document open operation
/// </summary>
public class DocumentOpenResult
{
    /// <summary>
    /// Gets a value indicating whether the document was opened successfully
    /// </summary>
    public bool IsSuccess { get; private set; }

    /// <summary>
    /// Gets the opened document if successful, null otherwise
    /// </summary>
    public Interfaces.ILPDFDocument? Document { get; private set; }

    /// <summary>
    /// Gets the error message if the operation failed
    /// </summary>
    public string? ErrorMessage { get; private set; }

    /// <summary>
    /// Gets the exception that caused the failure, if any
    /// </summary>
    public Exception? Exception { get; private set; }

    /// <summary>
    /// Creates a successful document open result
    /// </summary>
    /// <param name="document">The opened document</param>
    /// <returns>A successful result</returns>
    public static DocumentOpenResult Success(Interfaces.ILPDFDocument document)
    {
        return new DocumentOpenResult
        {
            IsSuccess = true,
            Document = document
        };
    }

    /// <summary>
    /// Creates a failed document open result
    /// </summary>
    /// <param name="errorMessage">The error message</param>
    /// <param name="exception">The exception that caused the failure</param>
    /// <returns>A failed result</returns>
    public static DocumentOpenResult Failure(string errorMessage, Exception? exception = null)
    {
        return new DocumentOpenResult
        {
            IsSuccess = false,
            ErrorMessage = errorMessage,
            Exception = exception
        };
    }
}
