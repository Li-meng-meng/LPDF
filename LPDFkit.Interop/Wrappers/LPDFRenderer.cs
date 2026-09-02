// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using LPDFkit.InteropServices.ErrorHandling;
using LPDFNM = LPDFkit.InteropServices.NativeMethods.NativeMethods;
using LPDFkit.InteropServices.SafeHandles;

namespace LPDFkit.InteropServices.Wrappers;

/// <summary>
/// Managed wrapper for PDF rendering operations
/// </summary>
public sealed class LPDFRenderer : IDisposable
{
    private LPDFRendererHandle _handle;
    private readonly LPDFPage _page;
    private bool _disposed = false;

    internal LPDFRenderer(LPDFRendererHandle handle, LPDFPage page)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
        _page = page ?? throw new ArgumentNullException(nameof(page));
    }

    /// <summary>
    /// Gets the native renderer handle (for internal use)
    /// </summary>
    public LPDFRendererHandle Handle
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
    /// Renders the entire page to a bitmap
    /// </summary>
    /// <param name="dpi">Resolution in dots per inch</param>
    /// <param name="flags">Render flags (LPDF_RENDER_* values)</param>
    /// <returns>LPDFBitmap instance</returns>
    public LPDFBitmap RenderToBitmap(double dpi = 72.0, uint flags = 0)
    {
        EnsureNotDisposed();
        if (dpi <= 0)
            throw new LPDFArgumentException("DPI must be positive", nameof(dpi));

        ErrorMapper.CheckSuccess(
            LPDFNM.LPDF_Renderer_RenderToBitmap(_handle.DangerousGetHandle(), out IntPtr bitmapHandle, dpi, flags),
            "LPDF_Renderer_RenderToBitmap");

        return new LPDFBitmap(new LPDFBitmapHandle(bitmapHandle), this);
    }

    /// <summary>
    /// Renders a page region to a bitmap (for tile rendering)
    /// </summary>
    /// <param name="dpi">Resolution in dots per inch</param>
    /// <param name="x">Start X coordinate in PDF points</param>
    /// <param name="y">Start Y coordinate in PDF points</param>
    /// <param name="width">Region width in PDF points</param>
    /// <param name="height">Region height in PDF points</param>
    /// <param name="flags">Render flags</param>
    /// <returns>LPDFBitmap instance</returns>
    public LPDFBitmap RenderRegionToBitmap(double dpi, double x, double y, double width, double height, uint flags = 0)
    {
        EnsureNotDisposed();
        if (dpi <= 0)
            throw new LPDFArgumentException("DPI must be positive", nameof(dpi));
        if (width <= 0 || height <= 0)
            throw new LPDFArgumentException("Width and height must be positive");

        ErrorMapper.CheckSuccess(
            LPDFNM.LPDF_Renderer_RenderRegionToBitmap(_handle.DangerousGetHandle(), out IntPtr bitmapHandle, dpi, x, y, width, height, flags),
            "LPDF_Renderer_RenderRegionToBitmap");

        return new LPDFBitmap(new LPDFBitmapHandle(bitmapHandle), this);
    }

    private void EnsureNotDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(LPDFRenderer));
    }

    public void Dispose()
    {
        if (_disposed) return;

        _handle.Dispose();
        _disposed = true;
    }
}