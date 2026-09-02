namespace LPDF.Core.Models;

/// <summary>
/// Represents the result of a document save operation
/// </summary>
public class DocumentSaveResult
{
    /// <summary>
    /// Gets a value indicating whether the document was saved successfully
    /// </summary>
    public bool Success { get; private set; }

    /// <summary>
    /// Gets the file path where the document was saved
    /// </summary>
    public string SavedPath { get; private set; } = string.Empty;

    /// <summary>
    /// Gets the file size in bytes after saving
    /// </summary>
    public long FileSize { get; private set; }

    /// <summary>
    /// Gets the error message if the operation failed
    /// </summary>
    public string? ErrorMessage { get; private set; }

    /// <summary>
    /// Gets the time taken to save the document
    /// </summary>
    public TimeSpan SaveDuration { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the save was incremental (fast append-based save)
    /// </summary>
    public bool IsIncremental { get; private set; }

    /// <summary>
    /// Creates a successful document save result
    /// </summary>
    /// <param name="savedPath">The path where the document was saved</param>
    /// <param name="fileSize">The file size in bytes</param>
    /// <param name="duration">The time taken to save</param>
    /// <param name="isIncremental">Whether the save was incremental</param>
    /// <returns>A successful result</returns>
    public static DocumentSaveResult CreateSuccess(string savedPath, long fileSize, TimeSpan duration, bool isIncremental = true)
    {
        return new DocumentSaveResult
        {
            Success = true,
            SavedPath = savedPath,
            FileSize = fileSize,
            SaveDuration = duration,
            IsIncremental = isIncremental
        };
    }

    /// <summary>
    /// Creates a failed document save result
    /// </summary>
    /// <param name="errorMessage">The error message</param>
    /// <param name="duration">The time taken before failure</param>
    /// <returns>A failed result</returns>
    public static DocumentSaveResult Failure(string errorMessage, TimeSpan duration)
    {
        return new DocumentSaveResult
        {
            Success = false,
            ErrorMessage = errorMessage,
            SaveDuration = duration
        };
    }
}