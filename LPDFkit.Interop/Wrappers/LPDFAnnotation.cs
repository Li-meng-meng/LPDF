// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using System.Text;
using LPDFkit.InteropServices.ErrorHandling;
using LPDFNM = LPDFkit.InteropServices.NativeMethods.NativeMethods;
using LPDFkit.InteropServices.SafeHandles;
using LPDFkit.InteropServices.Constants;

namespace LPDFkit.InteropServices.Wrappers;

/// <summary>
/// Managed wrapper for PDF annotation operations
/// </summary>
public sealed class LPDFAnnotation : IDisposable
{
    private LPDFAnnotationHandle _handle;
    private readonly LPDFPage _page;
    private bool _disposed = false;

    internal LPDFAnnotation(LPDFAnnotationHandle handle, LPDFPage page)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
        _page = page ?? throw new ArgumentNullException(nameof(page));
    }

    /// <summary>
    /// Gets the native annotation handle (for internal use)
    /// </summary>
    public LPDFAnnotationHandle Handle
    {
        get
        {
            EnsureNotDisposed();
            return _handle;
        }
    }

    /// <summary>
    /// Gets the associated page
    /// </summary>
    public LPDFPage Page
    {
        get
        {
            EnsureNotDisposed();
            return _page;
        }
    }

    /// <summary>
    /// Gets the annotation type
    /// </summary>
    public int AnnotationType
    {
        get
        {
            EnsureNotDisposed();
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Annot_GetType(_handle.DangerousGetHandle(), out int type), "LPDF_Annot_GetType");
            return type;
        }
    }

    /// <summary>
    /// Gets or sets the annotation bounding rectangle
    /// </summary>
    public double[] Rect
    {
        get
        {
            EnsureNotDisposed();
            double[] rect = new double[4];
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Annot_GetRect(_handle.DangerousGetHandle(), rect), "LPDF_Annot_GetRect");
            return rect;
        }
        set
        {
            EnsureNotDisposed();
            if (value == null) throw new ArgumentNullException(nameof(value));
            if (value.Length != 4) throw new ArgumentException("Rect array must contain exactly 4 elements (left, top, right, bottom)", nameof(value));

            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Annot_SetRect(_handle.DangerousGetHandle(), value), "LPDF_Annot_SetRect");
        }
    }

    /// <summary>
    /// Gets annotation content (note text)
    /// </summary>
    /// <returns>Annotation content text</returns>
    public string GetContent()
    {
        EnsureNotDisposed();
        uint size = 4096; // Start with reasonable buffer size
        StringBuilder sb = new((int)size);

        int result = LPDFNM.LPDF_Annot_GetContent(_handle.DangerousGetHandle(), sb, ref size);
        if (result != 0 && size > sb.Capacity)
        {
            // Buffer too small, retry with larger buffer
            sb = new((int)size);
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Annot_GetContent(_handle.DangerousGetHandle(), sb, ref size), "LPDF_Annot_GetContent");
        }
        else
        {
            ErrorMapper.CheckSuccess(result, "LPDF_Annot_GetContent");
        }

        return sb.ToString();
    }

    /// <summary>
    /// Sets annotation content
    /// </summary>
    /// <param name="content">New content text (UTF-8)</param>
    public void SetContent(string content)
    {
        EnsureNotDisposed();
        if (content == null) throw new ArgumentNullException(nameof(content));

        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Annot_SetContent(_handle.DangerousGetHandle(), content), "LPDF_Annot_SetContent");
    }

    /// <summary>
    /// Gets annotation author/creator
    /// </summary>
    /// <returns>Author name</returns>
    public string GetAuthor()
    {
        EnsureNotDisposed();
        uint size = 512; // Start with reasonable buffer size
        StringBuilder sb = new((int)size);

        int result = LPDFNM.LPDF_Annot_GetAuthor(_handle.DangerousGetHandle(), sb, ref size);
        if (result != 0 && size > sb.Capacity)
        {
            // Buffer too small, retry with larger buffer
            sb = new((int)size);
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Annot_GetAuthor(_handle.DangerousGetHandle(), sb, ref size), "LPDF_Annot_GetAuthor");
        }
        else
        {
            ErrorMapper.CheckSuccess(result, "LPDF_Annot_GetAuthor");
        }

        return sb.ToString();
    }

    /// <summary>
    /// Sets annotation author
    /// </summary>
    /// <param name="author">Author name (UTF-8)</param>
    public void SetAuthor(string author)
    {
        EnsureNotDisposed();
        if (author == null) throw new ArgumentNullException(nameof(author));

        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Annot_SetAuthor(_handle.DangerousGetHandle(), author), "LPDF_Annot_SetAuthor");
    }

    /// <summary>
    /// Gets annotation color
    /// </summary>
    /// <param name="colorType">Color type (LPDF_COLOR_STROKE or LPDF_COLOR_FILL)</param>
    /// <returns>Color as RGBA array (red, green, blue, alpha, each 0-255)</returns>
    public byte[] GetColor(int colorType)
    {
        EnsureNotDisposed();
        ValidateColorType(colorType);

        byte[] color = new byte[4];
        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Annot_GetColor(_handle.DangerousGetHandle(), colorType, color), "LPDF_Annot_GetColor");
        return color;
    }

    /// <summary>
    /// Sets annotation color
    /// </summary>
    /// <param name="colorType">Color type (LPDF_COLOR_STROKE or LPDF_COLOR_FILL)</param>
    /// <param name="color">Color as RGBA array (red, green, blue, alpha, each 0-255)</param>
    public void SetColor(int colorType, byte[] color)
    {
        EnsureNotDisposed();
        ValidateColorType(colorType);
        if (color == null) throw new ArgumentNullException(nameof(color));
        if (color.Length != 4) throw new ArgumentException("Color array must contain exactly 4 elements (RGBA)", nameof(color));

        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Annot_SetColor(_handle.DangerousGetHandle(), colorType, color), "LPDF_Annot_SetColor");
    }

    private void ValidateColorType(int colorType)
    {
        if (colorType != LPDFColorTypes.LPDF_COLOR_STROKE && colorType != LPDFColorTypes.LPDF_COLOR_FILL)
        {
            throw new LPDFArgumentException($"Invalid color type: {colorType}. Must be LPDF_COLOR_STROKE or LPDF_COLOR_FILL.", nameof(colorType));
        }
    }

    private void EnsureNotDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(LPDFAnnotation));
    }

    public void Dispose()
    {
        if (_disposed) return;

        _handle.Dispose();
        _disposed = true;
    }
}