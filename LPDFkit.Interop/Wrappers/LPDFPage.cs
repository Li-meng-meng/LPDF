// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using LPDFkit.InteropServices.ErrorHandling;
using LPDFNM = LPDFkit.InteropServices.NativeMethods.NativeMethods;
using LPDFkit.InteropServices.SafeHandles;

namespace LPDFkit.InteropServices.Wrappers;

/// <summary>
/// Managed wrapper for PDF page operations
/// </summary>
public sealed class LPDFPage : IDisposable
{
    private LPDFPageHandle _handle;
    private readonly LPDFDocument _document;
    private bool _disposed = false;

    internal LPDFPage(LPDFPageHandle handle, LPDFDocument document)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
        _document = document ?? throw new ArgumentNullException(nameof(document));
    }

    /// <summary>
    /// Gets the native page handle (for internal use)
    /// </summary>
    public LPDFPageHandle Handle
    {
        get
        {
            EnsureNotDisposed();
            return _handle;
        }
    }

    /// <summary>
    /// Gets the parent document
    /// </summary>
    public LPDFDocument Document
    {
        get
        {
            EnsureNotDisposed();
            return _document;
        }
    }

    /// <summary>
    /// Gets page width in points (72 DPI)
    /// </summary>
    public double Width
    {
        get
        {
            EnsureNotDisposed();
            GetSize(out double width, out _);
            return width;
        }
    }

    /// <summary>
    /// Gets page height in points (72 DPI)
    /// </summary>
    public double Height
    {
        get
        {
            EnsureNotDisposed();
            GetSize(out _, out double height);
            return height;
        }
    }

    /// <summary>
    /// Gets or sets page rotation angle
    /// </summary>
    public int Rotation
    {
        get
        {
            EnsureNotDisposed();
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Page_GetRotation(_handle.DangerousGetHandle(), out int rotation), "LPDF_Page_GetRotation");
            return rotation;
        }
        set
        {
            EnsureNotDisposed();
            ValidateRotation(value);
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Page_SetRotation(_handle.DangerousGetHandle(), value), "LPDF_Page_SetRotation");
        }
    }

    /// <summary>
    /// Gets page dimensions
    /// </summary>
    /// <param name="width">Output width in points</param>
    /// <param name="height">Output height in points</param>
    public void GetSize(out double width, out double height)
    {
        EnsureNotDisposed();
        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Page_GetSize(_handle.DangerousGetHandle(), out width, out height), "LPDF_Page_GetSize");
    }

    /// <summary>
    /// Sets page rotation
    /// </summary>
    /// <param name="rotation">Rotation angle (0, 90, 180, 270)</param>
    public void SetRotation(int rotation)
    {
        EnsureNotDisposed();
        ValidateRotation(rotation);
        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Page_SetRotation(_handle.DangerousGetHandle(), rotation), "LPDF_Page_SetRotation");
    }

    /// <summary>
    /// Creates a renderer for this page
    /// </summary>
    /// <returns>LPDFRenderer instance</returns>
    public LPDFRenderer CreateRenderer()
    {
        EnsureNotDisposed();
        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Renderer_Create(_handle.DangerousGetHandle(), out IntPtr rendererHandle), "LPDF_Renderer_Create");
        return new LPDFRenderer(new LPDFRendererHandle(rendererHandle), this);
    }

    /// <summary>
    /// Creates a text page for text extraction and search
    /// </summary>
    /// <returns>LPDFTextPage instance</returns>
    public LPDFTextPage CreateTextPage()
    {
        EnsureNotDisposed();
        ErrorMapper.CheckSuccess(LPDFNM.LPDF_TextPage_Load(_handle.DangerousGetHandle(), out IntPtr textPageHandle), "LPDF_TextPage_Load");
        return new LPDFTextPage(new LPDFTextPageHandle(textPageHandle), this);
    }

    /// <summary>
    /// Gets annotation count on this page
    /// </summary>
    /// <returns>Number of annotations</returns>
    public int GetAnnotationCount()
    {
        EnsureNotDisposed();
        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Annot_GetCount(_handle.DangerousGetHandle(), out int count), "LPDF_Annot_GetCount");
        return count;
    }

    /// <summary>
    /// Loads an annotation by index
    /// </summary>
    /// <param name="index">Annotation index (0-based)</param>
    /// <returns>LPDFAnnotation instance</returns>
    public LPDFAnnotation LoadAnnotation(int index)
    {
        EnsureNotDisposed();
        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Annot_LoadByIndex(_handle.DangerousGetHandle(), index, out IntPtr annotHandle), "LPDF_Annot_LoadByIndex");
        return new LPDFAnnotation(new LPDFAnnotationHandle(annotHandle), this);
    }

    /// <summary>
    /// Creates a highlight annotation
    /// </summary>
    /// <param name="rects">Array of bounding rectangles (quadpoints)</param>
    /// <param name="color">Color (RGBA)</param>
    /// <returns>New LPDFAnnotation instance</returns>
    public LPDFAnnotation CreateHighlightAnnotation(double[] rects, byte[] color)
    {
        EnsureNotDisposed();
        if (rects == null) throw new ArgumentNullException(nameof(rects));
        if (color == null) throw new ArgumentNullException(nameof(color));
        if (rects.Length % 4 != 0) throw new ArgumentException("Rects array must contain multiple of 4 elements (left, top, right, bottom)", nameof(rects));

        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Annot_CreateHighlight(_handle.DangerousGetHandle(), rects, rects.Length / 4, color, out IntPtr annotHandle), "LPDF_Annot_CreateHighlight");
        return new LPDFAnnotation(new LPDFAnnotationHandle(annotHandle), this);
    }

    /// <summary>
    /// Creates an underline annotation
    /// </summary>
    /// <param name="rects">Array of bounding rectangles</param>
    /// <param name="color">Color (RGBA)</param>
    /// <returns>New LPDFAnnotation instance</returns>
    public LPDFAnnotation CreateUnderlineAnnotation(double[] rects, byte[] color)
    {
        EnsureNotDisposed();
        if (rects == null) throw new ArgumentNullException(nameof(rects));
        if (color == null) throw new ArgumentNullException(nameof(color));
        if (rects.Length % 4 != 0) throw new ArgumentException("Rects array must contain multiple of 4 elements (left, top, right, bottom)", nameof(rects));

        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Annot_CreateUnderline(_handle.DangerousGetHandle(), rects, rects.Length / 4, color, out IntPtr annotHandle), "LPDF_Annot_CreateUnderline");
        return new LPDFAnnotation(new LPDFAnnotationHandle(annotHandle), this);
    }

    /// <summary>
    /// Creates a text annotation (sticky note)
    /// </summary>
    /// <param name="rect">Bounding rectangle</param>
    /// <param name="content">Note text</param>
    /// <param name="author">Author name</param>
    /// <param name="color">Color (RGBA)</param>
    /// <returns>New LPDFAnnotation instance</returns>
    public LPDFAnnotation CreateTextAnnotation(double[] rect, string content, string author, byte[] color)
    {
        EnsureNotDisposed();
        if (rect == null) throw new ArgumentNullException(nameof(rect));
        if (content == null) throw new ArgumentNullException(nameof(content));
        if (author == null) throw new ArgumentNullException(nameof(author));
        if (color == null) throw new ArgumentNullException(nameof(color));
        if (rect.Length != 4) throw new ArgumentException("Rect array must contain exactly 4 elements (left, top, right, bottom)", nameof(rect));

        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Annot_CreateText(_handle.DangerousGetHandle(), rect, content, author, color, out IntPtr annotHandle), "LPDF_Annot_CreateText");
        return new LPDFAnnotation(new LPDFAnnotationHandle(annotHandle), this);
    }

    /// <summary>
    /// Creates an ink annotation (freehand drawing)
    /// </summary>
    /// <param name="points">Array of point coordinates (x0,y0,x1,y1,...)</param>
    /// <param name="color">Color (RGBA)</param>
    /// <param name="lineWidth">Line width in points</param>
    /// <returns>New LPDFAnnotation instance</returns>
    public LPDFAnnotation CreateInkAnnotation(double[] points, byte[] color, double lineWidth)
    {
        EnsureNotDisposed();
        if (points == null) throw new ArgumentNullException(nameof(points));
        if (color == null) throw new ArgumentNullException(nameof(color));
        if (points.Length % 2 != 0) throw new ArgumentException("Points array must contain even number of elements (x,y pairs)", nameof(points));

        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Annot_CreateInk(_handle.DangerousGetHandle(), points, points.Length / 2, color, lineWidth, out IntPtr annotHandle), "LPDF_Annot_CreateInk");
        return new LPDFAnnotation(new LPDFAnnotationHandle(annotHandle), this);
    }

    /// <summary>
    /// Deletes an annotation from this page
    /// </summary>
    /// <param name="annotation">Annotation to delete</param>
    public void DeleteAnnotation(LPDFAnnotation annotation)
    {
        EnsureNotDisposed();
        if (annotation == null) throw new ArgumentNullException(nameof(annotation));

        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Annot_Delete(_handle.DangerousGetHandle(), annotation.Handle.DangerousGetHandle()), "LPDF_Annot_Delete");
    }

    /// <summary>
    /// Gets form field count on this page
    /// </summary>
    /// <returns>Number of form fields</returns>
    public int GetFormFieldCount()
    {
        EnsureNotDisposed();
        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Form_GetFieldCount(_handle.DangerousGetHandle(), out int count), "LPDF_Form_GetFieldCount");
        return count;
    }

    private void ValidateRotation(int rotation)
    {
        if (rotation != 0 && rotation != 90 && rotation != 180 && rotation != 270)
        {
            throw new LPDFArgumentException($"Invalid rotation angle: {rotation}. Must be 0, 90, 180, or 270.", nameof(rotation));
        }
    }

    private void EnsureNotDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(LPDFPage));
    }

    public void Dispose()
    {
        if (_disposed) return;

        _handle.Dispose();
        _disposed = true;
    }
}