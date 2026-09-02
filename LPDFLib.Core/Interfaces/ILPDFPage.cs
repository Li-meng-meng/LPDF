using System.Drawing;
using System.Collections.Generic;

namespace LPDF.Core.Interfaces;

/// <summary>
/// Defines the interface for a single PDF page
/// </summary>
public interface ILPDFPage
{
    /// <summary>
    /// Gets the zero-based index of this page in the document
    /// </summary>
    int Index { get; }

    /// <summary>
    /// Gets the width of the page in points (1/72 inch)
    /// </summary>
    double Width { get; }

    /// <summary>
    /// Gets the height of the page in points (1/72 inch)
    /// </summary>
    double Height { get; }

    /// <summary>
    /// Gets the rotation angle of the page (0, 90, 180, or 270)
    /// </summary>
    int Rotation { get; }

    /// <summary>
    /// Gets the collection of annotations on this page
    /// </summary>
    IReadOnlyList<ILPDFAnnotation> Annotations { get; }

    /// <summary>
    /// Renders the page to a bitmap with the specified scale factor
    /// </summary>
    /// <param name="scale">The scale factor (1.0 = 72 dpi)</param>
    /// <returns>A bitmap representation of the page</returns>
    Bitmap Render(double scale = 1.0);

    /// <summary>
    /// Gets the bounding box of the page content
    /// </summary>
    /// <returns>The bounding box rectangle in page coordinates</returns>
    RectangleF GetBoundingBox();
}
