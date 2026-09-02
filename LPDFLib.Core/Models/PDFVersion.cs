namespace LPDF.Core.Models;

/// <summary>
/// PDF version enumeration
/// </summary>
public enum PDFVersion
{
    /// <summary>
    /// PDF 1.0 (1992) - Initial PDF specification
    /// </summary>
    PDF_1_0,

    /// <summary>
    /// PDF 1.1 (1994) - Added device-independent color, encryption
    /// </summary>
    PDF_1_1,

    /// <summary>
    /// PDF 1.2 (1996) - Added interactivity, forms
    /// </summary>
    PDF_1_2,

    /// <summary>
    /// PDF 1.3 (2000) - Added JavaScript, transparency, annotations
    /// </summary>
    PDF_1_3,

    /// <summary>
    /// PDF 1.4 (2001) - Added embedded files, metadata, XMP
    /// </summary>
    PDF_1_4,

    /// <summary>
    /// PDF 1.5 (2003) - Added object streams, cross-reference streams
    /// </summary>
    PDF_1_5,

    /// <summary>
    /// PDF 1.6 (2004) - Added 3D artwork, optional content
    /// </summary>
    PDF_1_6,

    /// <summary>
    /// PDF 1.7 (2006) - Added Adobe Extensions, XFA forms
    /// </summary>
    PDF_1_7,

    /// <summary>
    /// PDF 2.0 (2017) - Modern PDF specification with many enhancements
    /// </summary>
    PDF_2_0
}

/// <summary>
/// Extension methods for PDF version
/// </summary>
public static class PDFVersionExtensions
{
    /// <summary>
    /// Gets the version string for a PDF version
    /// </summary>
    public static string GetVersionString(this PDFVersion version)
    {
        return version switch
        {
            PDFVersion.PDF_1_0 => "1.0",
            PDFVersion.PDF_1_1 => "1.1",
            PDFVersion.PDF_1_2 => "1.2",
            PDFVersion.PDF_1_3 => "1.3",
            PDFVersion.PDF_1_4 => "1.4",
            PDFVersion.PDF_1_5 => "1.5",
            PDFVersion.PDF_1_6 => "1.6",
            PDFVersion.PDF_1_7 => "1.7",
            PDFVersion.PDF_2_0 => "2.0",
            _ => "Unknown"
        };
    }

    /// <summary>
    /// Parses a version string to a PDF version
    /// </summary>
    public static PDFVersion ParseVersion(string versionString)
    {
        return versionString switch
        {
            "1.0" => PDFVersion.PDF_1_0,
            "1.1" => PDFVersion.PDF_1_1,
            "1.2" => PDFVersion.PDF_1_2,
            "1.3" => PDFVersion.PDF_1_3,
            "1.4" => PDFVersion.PDF_1_4,
            "1.5" => PDFVersion.PDF_1_5,
            "1.6" => PDFVersion.PDF_1_6,
            "1.7" => PDFVersion.PDF_1_7,
            "2.0" => PDFVersion.PDF_2_0,
            _ => throw new ArgumentException($"Unsupported PDF version: {versionString}")
        };
    }
}