// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using System.Runtime.InteropServices;
using System.Text;

namespace LPDFkit.InteropServices.NativeMethods;

internal static partial class NativeMethods
{
    #region Text Extraction and Search Operations

    /// <summary>
    /// Loads text page for extraction/search
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_TextPage_Load", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_TextPage_Load(IntPtr page, out IntPtr textpage_out);

    /// <summary>
    /// Closes text page
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_TextPage_Close", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void LPDF_TextPage_Close(IntPtr textpage);

    /// <summary>
    /// Extracts all text from a page
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_TextPage_GetText", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_TextPage_GetText(IntPtr textpage, StringBuilder buffer, ref uint buffer_size);

    /// <summary>
    /// Gets text at specified character range
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_TextPage_GetTextRange", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_TextPage_GetTextRange(
        IntPtr textpage, int start_index, int char_count, StringBuilder buffer, ref uint buffer_size);

    /// <summary>
    /// Gets character count
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_TextPage_GetCharCount", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_TextPage_GetCharCount(IntPtr textpage, out int count_out);

    /// <summary>
    /// Gets character bounding box
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_TextPage_GetCharRect", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_TextPage_GetCharRect(IntPtr textpage, int char_index, [Out] double[] rect_out);

    /// <summary>
    /// Starts text search
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_TextPage_SearchStart", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_TextPage_SearchStart(
        IntPtr textpage, [MarshalAs(UnmanagedType.LPStr)] string search_text,
        int case_sensitive, int whole_words, out IntPtr search_out);

    /// <summary>
    /// Finds next match
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_TextPage_SearchFindNext", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_TextPage_SearchFindNext(
        IntPtr search, int start_index, out int found_out, out int match_start_out, out int match_count_out);

    /// <summary>
    /// Closes search handle
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_TextPage_SearchClose", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void LPDF_TextPage_SearchClose(IntPtr search);

    #endregion
}