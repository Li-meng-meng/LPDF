// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

namespace LPDFkit.InteropServices.Constants;

/// <summary>
/// FPDF error codes from PDFium (FPDF_ERR_*).
/// These are returned by PDFium API functions to indicate success or failure.
/// Part of Tier 1 baseline API - direct mapping to PDFium error codes.
/// </summary>
public enum FpdfErrorCode : int
{
    /// <summary>
    /// Success (no error).
    /// </summary>
    Success = 0,

    /// <summary>
    /// Unknown error occurred.
    /// </summary>
    Unknown = 1,

    /// <summary>
    /// File not found or cannot be opened.
    /// </summary>
    File = 2,

    /// <summary>
    /// Data format error (not a valid PDF or corrupted).
    /// </summary>
    Format = 3,

    /// <summary>
    /// Password required or incorrect password.
    /// </summary>
    Password = 4,

    /// <summary>
    /// Unsupported security scheme.
    /// </summary>
    Security = 5,

    /// <summary>
    /// Page not found or page content error.
    /// </summary>
    Page = 6
}

/// <summary>
/// FPDF rendering flags used in FPDF_RenderPageBitmap and related functions.
/// Multiple flags can be combined using bitwise OR.
/// </summary>
[Flags]
public enum FpdfRenderFlags : int
{
    /// <summary>
    /// No special rendering options.
    /// </summary>
    None = 0,

    /// <summary>
    /// Set if you want to render annotations.
    /// </summary>
    Annot = 0x00000001,

    /// <summary>
    /// Set if you don't want to use LCD text optimization.
    /// </summary>
    NoLcdText = 0x00000002,

    /// <summary>
    /// Grayscale output.
    /// </summary>
    GrayScale = 0x00000004,

    /// <summary>
    /// Use limited colors (8 bits per pixel) to reduce memory usage.
    /// </summary>
    LimitImageCache = 0x00000008,

    /// <summary>
    /// Render for high-quality printing.
    /// </summary>
    PrintRendering = 0x00000010,

    /// <summary>
    /// Set if you want to render with a halftone.
    /// </summary>
    Halftone = 0x00000020,

    /// <summary>
    /// Use LCD text optimization (default behavior).
    /// </summary>
    LcdText = 0x00000000
}

/// <summary>
/// FPDF annotation subtypes (FPDF_ANNOT_*).
/// Used to identify the type of annotation.
/// </summary>
public enum FpdfAnnotationSubtype : int
{
    /// <summary>
    /// Text annotation (sticky note).
    /// </summary>
    Text = 0,

    /// <summary>
    /// Link annotation.
    /// </summary>
    Link = 1,

    /// <summary>
    /// Free text annotation (typewriter).
    /// </summary>
    FreeText = 2,

    /// <summary>
    /// Line annotation.
    /// </summary>
    Line = 3,

    /// <summary>
    /// Square annotation.
    /// </summary>
    Square = 4,

    /// <summary>
    /// Circle annotation.
    /// </summary>
    Circle = 5,

    /// <summary>
    /// Polygon annotation.
    /// </summary>
    Polygon = 6,

    /// <summary>
    /// Polyline annotation.
    /// </summary>
    PolyLine = 7,

    /// <summary>
    /// Highlight annotation.
    /// </summary>
    Highlight = 8,

    /// <summary>
    /// Underline annotation.
    /// </summary>
    Underline = 9,

    /// <summary>
    /// Squiggly underline annotation.
    /// </summary>
    Squiggly = 10,

    /// <summary>
    /// Strikeout annotation.
    /// </summary>
    StrikeOut = 11,

    /// <summary>
    /// Stamp annotation.
    /// </summary>
    Stamp = 12,

    /// <summary>
    /// Caret annotation.
    /// </summary>
    Caret = 13,

    /// <summary>
    /// Ink annotation.
    /// </summary>
    Ink = 14,

    /// <summary>
    /// Popup annotation.
    /// </summary>
    Popup = 15,

    /// <summary>
    /// File attachment annotation.
    /// </summary>
    FileAttachment = 16,

    /// <summary>
    /// Sound annotation.
    /// </summary>
    Sound = 17,

    /// <summary>
    /// Movie annotation.
    /// </summary>
    Movie = 18,

    /// <summary>
    /// Widget annotation (form field).
    /// </summary>
    Widget = 19,

    /// <summary>
    /// Screen annotation.
    /// </summary>
    Screen = 20,

    /// <summary>
    /// Printer mark annotation.
    /// </summary>
    PrinterMark = 21,

    /// <summary>
    /// Trap network annotation.
    /// </summary>
    TrapNetwork = 22,

    /// <summary>
    /// Watermark annotation.
    /// </summary>
    Watermark = 23,

    /// <summary>
    /// 3D annotation.
    /// </summary>
    ThreeD = 24,

    /// <summary>
    /// Redact annotation.
    /// </summary>
    Redact = 25,

    /// <summary>
    /// Unknown annotation type.
    /// </summary>
    Unknown = 26
}

/// <summary>
/// FPDF bitmap format constants.
/// </summary>
public enum FpdfBitmapFormat : int
{
    /// <summary>
    /// Gray scale bitmap.
    /// Each pixel is one byte, gray value 0-255.
    /// </summary>
    GrayScale = 0,

    /// <summary>
    /// RGB bitmap.
    /// Each pixel is 3 bytes (R, G, B).
    /// </summary>
    BGR = 1,

    /// <summary>
    /// RGB bitmap with alpha channel.
    /// Each pixel is 4 bytes (B, G, R, A).
    /// </summary>
    BGRx = 2,

    /// <summary>
    /// Bitmap format not specified.
    /// </summary>
    Unknown = 3
}

/// <summary>
/// FPDF page rotation constants.
/// </summary>
public enum FpdfPageRotation : int
{
    /// <summary>
    /// No rotation (0 degrees).
    /// </summary>
    Degrees0 = 0,

    /// <summary>
    /// 90 degrees clockwise.
    /// </summary>
    Degrees90 = 1,

    /// <summary>
    /// 180 degrees.
    /// </summary>
    Degrees180 = 2,

    /// <summary>
    /// 270 degrees clockwise (90 degrees counter-clockwise).
    /// </summary>
    Degrees270 = 3
}

/// <summary>
/// FPDF text search flags.
/// </summary>
[Flags]
public enum FpdfTextSearchFlags : int
{
    /// <summary>
    /// No special search options.
    /// </summary>
    None = 0,

    /// <summary>
    /// Case-sensitive search.
    /// </summary>
    CaseSensitive = 0x00000001,

    /// <summary>
    /// Match whole word only.
    /// </summary>
    WholeWord = 0x00000002,

    /// <summary>
    /// Search forward (default).
    /// </summary>
    SearchForward = 0x00000000,

    /// <summary>
    /// Search backward.
    /// </summary>
    SearchBackward = 0x00000004,

    /// <summary>
    /// Match diacritical characters.
    /// </summary>
    MatchDiacritics = 0x00000008
}

/// <summary>
/// LPDF extension error codes (for Tier 2 functions).
/// These follow the M0.1 error code convention (negative values).
/// Kept for future Tier 2 extensions when engine T1.3.x is complete.
/// </summary>
public enum LpdfErrorCode : int
{
    /// <summary>
    /// Success (no error).
    /// </summary>
    Success = 0,

    /// <summary>
    /// Unknown error occurred.
    /// </summary>
    Unknown = -1,

    /// <summary>
    /// Invalid parameter passed to function.
    /// </summary>
    InvalidParam = -2,

    /// <summary>
    /// Out of memory.
    /// </summary>
    OutOfMemory = -3,

    /// <summary>
    /// File not found.
    /// </summary>
    FileNotFound = -4,

    /// <summary>
    /// File access denied.
    /// </summary>
    FileAccess = -5,

    /// <summary>
    /// Password required.
    /// </summary>
    PasswordRequired = -6,

    /// <summary>
    /// Invalid password.
    /// </summary>
    PasswordInvalid = -7,

    /// <summary>
    /// Corrupted PDF file.
    /// </summary>
    CorruptedFile = -8,

    /// <summary>
    /// Unsupported feature.
    /// </summary>
    NotSupported = -9,

    /// <summary>
    /// Internal error.
    /// </summary>
    Internal = -10,

    /// <summary>
    /// Rendering error.
    /// </summary>
    Render = -11,

    /// <summary>
    /// Security error.
    /// </summary>
    Security = -12,

    /// <summary>
    /// Save operation failed.
    /// </summary>
    Save = -13,

    /// <summary>
    /// Encryption error.
    /// </summary>
    Encryption = -14,

    /// <summary>
    /// Version error.
    /// </summary>
    Version = -15,

    /// <summary>
    /// Permission denied.
    /// </summary>
    PermissionDenied = -16,

    /// <summary>
    /// Invalid range.
    /// </summary>
    Range = -17,

    /// <summary>
    /// Invalid state.
    /// </summary>
    State = -18
}
