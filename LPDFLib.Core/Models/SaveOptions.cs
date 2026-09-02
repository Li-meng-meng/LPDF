namespace LPDF.Core.Models;

/// <summary>
/// Options for saving PDF documents
/// </summary>
public class SaveOptions
{
    /// <summary>
    /// Gets or sets the save mode (default: Incremental)
    /// </summary>
    public SaveMode SaveMode { get; set; } = SaveMode.Incremental;

    /// <summary>
    /// Gets or sets whether to linearize the PDF for fast web view (default: false)
    /// </summary>
    public bool Linearize { get; set; } = false;

    /// <summary>
    /// Gets or sets whether to preserve document metadata (default: true)
    /// </summary>
    public bool PreserveMetadata { get; set; } = true;

    /// <summary>
    /// Gets or sets whether to preserve form fields (default: true)
    /// </summary>
    public bool PreserveForms { get; set; } = true;

    /// <summary>
    /// Gets or sets whether to preserve annotations (default: true)
    /// </summary>
    public bool PreserveAnnotations { get; set; } = true;

    /// <summary>
    /// Gets or sets whether to create a backup before saving (default: false)
    /// </summary>
    public bool CreateBackup { get; set; } = false;

    /// <summary>
    /// Creates a copy of this SaveOptions instance
    /// </summary>
    public SaveOptions Clone()
    {
        return new SaveOptions
        {
            SaveMode = SaveMode,
            Linearize = Linearize,
            PreserveMetadata = PreserveMetadata,
            PreserveForms = PreserveForms,
            PreserveAnnotations = PreserveAnnotations,
            CreateBackup = CreateBackup
        };
    }
}

/// <summary>
/// PDF save mode options
/// </summary>
public enum SaveMode
{
    /// <summary>
    /// Fast append-based save (default) - preserves changes by appending to the file
    /// </summary>
    Incremental,

    /// <summary>
    /// Rewrite entire file - produces smaller files but is slower
    /// </summary>
    Full,

    /// <summary>
    /// Web-optimized full save - linearized for fast web viewing
    /// </summary>
    Linearized
}