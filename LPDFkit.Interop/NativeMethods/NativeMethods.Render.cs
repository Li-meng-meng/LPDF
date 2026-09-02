// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using System.Runtime.InteropServices;

namespace LPDFkit.InteropServices.NativeMethods;

internal static partial class NativeMethods
{
    #region Rendering Operations

    /// <summary>
    /// Creates a renderer for a page
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Renderer_Create", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Renderer_Create(IntPtr page, out IntPtr renderer_out);

    /// <summary>
    /// Destroys a renderer
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Renderer_Destroy", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void LPDF_Renderer_Destroy(IntPtr renderer);

    /// <summary>
    /// Renders a page to a bitmap
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Renderer_RenderToBitmap", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Renderer_RenderToBitmap(IntPtr renderer, out IntPtr bitmap_out, double dpi, uint flags);

    /// <summary>
    /// Renders a page region to a bitmap (for tile rendering)
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Renderer_RenderRegionToBitmap", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Renderer_RenderRegionToBitmap(
        IntPtr renderer, out IntPtr bitmap_out, double dpi,
        double x, double y, double width, double height, uint flags);

    /// <summary>
    /// Destroys a bitmap handle
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Bitmap_Destroy", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void LPDF_Bitmap_Destroy(IntPtr bitmap);

    /// <summary>
    /// Gets bitmap pixel data
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Bitmap_GetData", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Bitmap_GetData(
        IntPtr bitmap, out IntPtr data_out, out int width_out, out int height_out, out int stride_out);

    #endregion
}