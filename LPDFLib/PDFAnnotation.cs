using LPDF.Core.Interfaces;
using System.Drawing;

namespace LPDF;

/// <summary>
/// Represents an annotation on a PDF page
/// </summary>
public class PDFAnnotation : ILPDFAnnotation
{
    private readonly string _id;
    private readonly string _type;
    private readonly PDFPage _page;

    /// <inheritdoc/>
    public string Id => _id;

    /// <inheritdoc/>
    public string Type => _type;

    /// <inheritdoc/>
    public string? Title { get; set; }

    /// <inheritdoc/>
    public string? Content { get; set; }

    /// <inheritdoc/>
    public RectangleF Bounds { get; set; }

    /// <inheritdoc/>
    public Color Color { get; set; }

    /// <inheritdoc/>
    public double Opacity { get; set; }

    /// <inheritdoc/>
    public DateTime CreationDate { get; set; }

    /// <inheritdoc/>
    public DateTime ModificationDate { get; set; }

    /// <summary>
    /// Initializes a new instance of the PDFAnnotation class
    /// </summary>
    /// <param name="page">The page containing this annotation</param>
    /// <param name="type">The type of annotation</param>
    /// <param name="bounds">The bounding rectangle</param>
    public PDFAnnotation(PDFPage page, string type, RectangleF bounds)
    {
        _page = page;
        _type = type;
        _id = Guid.NewGuid().ToString();
        Bounds = bounds;
        Color = Color.Yellow;
        Opacity = 1.0;
        CreationDate = DateTime.Now;
        ModificationDate = DateTime.Now;
    }

    /// <inheritdoc/>
    public void Delete()
    {
        _page.RemoveAnnotation(this);
    }

    /// <summary>
    /// Creates a text annotation
    /// </summary>
    /// <param name="page">The page to add the annotation to</param>
    /// <param name="bounds">The bounding rectangle</param>
    /// <param name="content">The text content</param>
    /// <returns>A new text annotation</returns>
    public static PDFAnnotation CreateText(PDFPage page, RectangleF bounds, string content)
    {
        var annotation = new PDFAnnotation(page, "Text", bounds)
        {
            Content = content,
            Color = Color.Yellow
        };
        page.AddAnnotation(annotation);
        return annotation;
    }

    /// <summary>
    /// Creates a highlight annotation
    /// </summary>
    /// <param name="page">The page to add the annotation to</param>
    /// <param name="bounds">The bounding rectangle</param>
    /// <returns>A new highlight annotation</returns>
    public static PDFAnnotation CreateHighlight(PDFPage page, RectangleF bounds)
    {
        var annotation = new PDFAnnotation(page, "Highlight", bounds)
        {
            Color = Color.Yellow,
            Opacity = 0.5
        };
        page.AddAnnotation(annotation);
        return annotation;
    }
}
