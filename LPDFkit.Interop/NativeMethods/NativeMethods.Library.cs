// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using System.Runtime.InteropServices;
using System.Text;

namespace LPDFkit.InteropServices.NativeMethods;

internal static partial class NativeMethods
{
    private const string LibraryName = "lpdfkit";

    #region Library Lifecycle

    /// <summary>
    /// Initializes the LPDF library (call once per process)
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_InitializeLibrary", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_InitializeLibrary();

    /// <summary>
    /// Destroys the LPDF library (call once per process)
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_DestroyLibrary", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void LPDF_DestroyLibrary();

    /// <summary>
    /// Gets the last error message for the current thread
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_GetLastError", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr LPDF_GetLastError_Internal();

    internal static string LPDF_GetLastError()
    {
        IntPtr ptr = LPDF_GetLastError_Internal();
        if (ptr == IntPtr.Zero)
            return "Unknown error";
        return Marshal.PtrToStringAnsi(ptr) ?? "Unknown error";
    }

    /// <summary>
    /// Sets library options
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_SetLibraryOption", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_SetLibraryOption([MarshalAs(UnmanagedType.LPStr)] string key, [MarshalAs(UnmanagedType.LPStr)] string value);

    #endregion
}