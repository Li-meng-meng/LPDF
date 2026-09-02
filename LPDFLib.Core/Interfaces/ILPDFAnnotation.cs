using System.Drawing;

namespace LPDF.Core.Interfaces;

/// <summary>
/// Defines the interface for PDF annotations
/// </summary>
public interface ILPDFAnnotation
{
    /// <summary>
    /// Gets the unique identifier for this annotation
    /// </summary>
    string Id { get; }

    /// <summary>
    /// Gets the type of annotation (e.g., "Text", "Highlight", "Stamp")
    /// </summary>
    string Type { get; }

    /// <summary>
    /// Gets or sets the annotation title/author
    /// </summary>
    string? Title { get; set; }

    /// <summary>
    /// Gets or sets the annotation content text
    /// </summary>
    string? Content { get; set; }

    /// <summary>
    /// Gets the bounding rectangle of the annotation in page coordinates
    /// </summary>
    RectangleF Bounds { get; }

    /// <summary>
    /// Gets or sets the color of the annotation
    /// </summary>
    Color Color { get; set; }

    /// <summary>
    /// Gets or sets the opacity of the annotation (0.0 to 1.0)
    /// </summary>
    double Opacity { get; set; }

    /// <summary>
    /// Gets or sets the creation date of the annotation
    /// </summary>
    DateTime CreationDate { get; set; }

    /// <summary>
    /// Gets or sets the modification date of the annotation
    /// </summary>
    DateTime ModificationDate { get; set; }

    /// <summary>
    /// Deletes this annotation from the page
    /// </summary>
    void Delete();
}
