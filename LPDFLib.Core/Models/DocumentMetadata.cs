namespace LPDF.Core.Models;

/// <summary>
/// Represents PDF document metadata
/// </summary>
public class DocumentMetadata
{
    /// <summary>
    /// Gets or sets the document title
    /// </summary>
    public string? Title { get; set; }

    /// <summary>
    /// Gets or sets the document author
    /// </summary>
    public string? Author { get; set; }

    /// <summary>
    /// Gets or sets the document subject
    /// </summary>
    public string? Subject { get; set; }

    /// <summary>
    /// Gets or sets the document keywords
    /// </summary>
    public string? Keywords { get; set; }

    /// <summary>
    /// Gets or sets the document creator application
    /// </summary>
    public string? Creator { get; set; }

    /// <summary>
    /// Gets or sets the document producer (PDF generator)
    /// </summary>
    public string? Producer { get; set; }

    /// <summary>
    /// Gets or sets the document creation date
    /// </summary>
    public DateTime? CreationDate { get; set; }

    /// <summary>
    /// Gets or sets the document modification date
    /// </summary>
    public DateTime? ModificationDate { get; set; }

    /// <summary>
    /// Creates a deep copy of this metadata
    /// </summary>
    public DocumentMetadata Clone()
    {
        return new DocumentMetadata
        {
            Title = Title,
            Author = Author,
            Subject = Subject,
            Keywords = Keywords,
            Creator = Creator,
            Producer = Producer,
            CreationDate = CreationDate,
            ModificationDate = ModificationDate
        };
    }

    /// <summary>
    /// Checks if the metadata has any values set
    /// </summary>
    public bool HasAnyValue()
    {
        return !string.IsNullOrEmpty(Title) ||
               !string.IsNullOrEmpty(Author) ||
               !string.IsNullOrEmpty(Subject) ||
               !string.IsNullOrEmpty(Keywords) ||
               !string.IsNullOrEmpty(Creator) ||
               !string.IsNullOrEmpty(Producer) ||
               CreationDate.HasValue ||
               ModificationDate.HasValue;
    }
}