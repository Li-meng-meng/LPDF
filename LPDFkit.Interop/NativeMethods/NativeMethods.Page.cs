// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using System.Runtime.InteropServices;

namespace LPDFkit.InteropServices.NativeMethods;

internal static partial class NativeMethods
{
    #region Page Operations

    /// <summary>
    /// Closes a page and releases resources
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Page_Close", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void LPDF_Page_Close(IntPtr page);

    /// <summary>
    /// Gets page dimensions in points (72 DPI)
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Page_GetSize", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Page_GetSize(IntPtr page, out double width_out, out double height_out);

    /// <summary>
    /// Gets page rotation (0, 90, 180, 270)
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Page_GetRotation", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Page_GetRotation(IntPtr page, out int rotation_out);

    /// <summary>
    /// Sets page rotation
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Page_SetRotation", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Page_SetRotation(IntPtr page, int rotation);

    #endregion
}