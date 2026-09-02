namespace LPDF.Models;

/// <summary>
/// Represents PDF document metadata and properties
/// </summary>
public class DocumentProperties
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
    /// Gets or sets the document trapped status
    /// </summary>
    public bool? Trapped { get; set; }

    /// <summary>
    /// Gets or sets the document version
    /// </summary>
    public string? Version { get; set; }

    /// <summary>
    /// Gets or sets the page layout mode
    /// </summary>
    public PageLayoutMode PageLayout { get; set; } = PageLayoutMode.SinglePage;

    /// <summary>
    /// Gets or sets the page mode
    /// </summary>
    public PageMode PageMode { get; set; } = PageMode.UseNone;

    /// <summary>
    /// Gets or sets the document language
    /// </summary>
    public string? Language { get; set; }

    /// <summary>
    /// Creates a copy of these properties
    /// </summary>
    /// <returns>A new DocumentProperties instance with copied values</returns>
    public DocumentProperties Clone()
    {
        return new DocumentProperties
        {
            Title = Title,
            Author = Author,
            Subject = Subject,
            Keywords = Keywords,
            Creator = Creator,
            Producer = Producer,
            CreationDate = CreationDate,
            ModificationDate = ModificationDate,
            Trapped = Trapped,
            Version = Version,
            PageLayout = PageLayout,
            PageMode = PageMode,
            Language = Language
        };
    }

    /// <summary>
    /// Checks if any properties have been set
    /// </summary>
    /// <returns>True if at least one property has a value</returns>
    public bool HasAnyProperties()
    {
        return !string.IsNullOrEmpty(Title) ||
               !string.IsNullOrEmpty(Author) ||
               !string.IsNullOrEmpty(Subject) ||
               !string.IsNullOrEmpty(Keywords) ||
               !string.IsNullOrEmpty(Creator) ||
               !string.IsNullOrEmpty(Producer) ||
               CreationDate.HasValue ||
               ModificationDate.HasValue ||
               Trapped.HasValue ||
               !string.IsNullOrEmpty(Version) ||
               !string.IsNullOrEmpty(Language);
    }
}

/// <summary>
/// Page layout modes for PDF documents
/// </summary>
public enum PageLayoutMode
{
    /// <summary>
    /// Display one page at a time
    /// </summary>
    SinglePage,

    /// <summary>
    /// Display pages in a continuous column
    /// </summary>
    OneColumn,

    /// <summary>
    /// Display pages in two columns with odd-numbered pages on the left
    /// </summary>
    TwoColumnLeft,

    /// <summary>
    /// Display pages in two columns with odd-numbered pages on the right
    /// </summary>
    TwoColumnRight,

    /// <summary>
    /// Display pages two at a time, with odd-numbered pages on the left
    /// </summary>
    TwoPageLeft,

    /// <summary>
    /// Display pages two at a time, with odd-numbered pages on the right
    /// </summary>
    TwoPageRight
}

/// <summary>
/// Page modes for PDF documents
/// </summary>
public enum PageMode
{
    /// <summary>
    /// Neither document outline nor thumbnail images visible
    /// </summary>
    UseNone,

    /// <summary>
    /// Document outline visible
    /// </summary>
    UseOutlines,

    /// <summary>
    /// Thumbnail images visible
    /// </summary>
    UseThumbs,

    /// <summary>
    /// Full-screen mode, with no menu bar, window controls, or other decorations
    /// </summary>
    FullScreen,

    /// <summary>
    /// Optional content group panel visible
    /// </summary>
    UseOC,

    /// <summary>
    /// Attachments panel visible
    /// </summary>
    UseAttachments
}
