// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using System.Runtime.InteropServices;
using System.Text;

namespace LPDFkit.InteropServices.NativeMethods;

internal static partial class NativeMethods
{
    #region Annotation Operations

    /// <summary>
    /// Gets annotation count on a page
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Annot_GetCount", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Annot_GetCount(IntPtr page, out int count_out);

    /// <summary>
    /// Loads annotation by index
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Annot_LoadByIndex", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Annot_LoadByIndex(IntPtr page, int annot_index, out IntPtr annot_out);

    /// <summary>
    /// Closes annotation handle
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Annot_Close", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void LPDF_Annot_Close(IntPtr annot);

    /// <summary>
    /// Gets annotation type
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Annot_GetType", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Annot_GetType(IntPtr annot, out int type_out);

    /// <summary>
    /// Gets annotation bounding rectangle
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Annot_GetRect", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Annot_GetRect(IntPtr annot, [Out] double[] rect_out);

    /// <summary>
    /// Sets annotation bounding rectangle
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Annot_SetRect", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Annot_SetRect(IntPtr annot, [In] double[] rect);

    /// <summary>
    /// Gets annotation color
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Annot_GetColor", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Annot_GetColor(IntPtr annot, int color_type, [Out] byte[] color_out);

    /// <summary>
    /// Sets annotation color
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Annot_SetColor", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Annot_SetColor(IntPtr annot, int color_type, [In] byte[] color);

    /// <summary>
    /// Gets annotation content (note text)
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Annot_GetContent", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Annot_GetContent(IntPtr annot, StringBuilder buffer, ref uint buffer_size);

    /// <summary>
    /// Sets annotation content
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Annot_SetContent", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Annot_SetContent(IntPtr annot, [MarshalAs(UnmanagedType.LPStr)] string content);

    /// <summary>
    /// Gets annotation author/creator
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Annot_GetAuthor", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Annot_GetAuthor(IntPtr annot, StringBuilder buffer, ref uint buffer_size);

    /// <summary>
    /// Sets annotation author
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Annot_SetAuthor", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Annot_SetAuthor(IntPtr annot, [MarshalAs(UnmanagedType.LPStr)] string author);

    /// <summary>
    /// Deletes annotation
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Annot_Delete", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Annot_Delete(IntPtr page, IntPtr annot);

    /// <summary>
    /// Creates highlight annotation
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Annot_CreateHighlight", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Annot_CreateHighlight(
        IntPtr page, [In] double[] rects, int rect_count, [In] byte[] color, out IntPtr annot_out);

    /// <summary>
    /// Creates underline annotation
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Annot_CreateUnderline", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Annot_CreateUnderline(
        IntPtr page, [In] double[] rects, int rect_count, [In] byte[] color, out IntPtr annot_out);

    /// <summary>
    /// Creates text annotation (sticky note)
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Annot_CreateText", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Annot_CreateText(
        IntPtr page, [In] double[] rect, [MarshalAs(UnmanagedType.LPStr)] string content,
        [MarshalAs(UnmanagedType.LPStr)] string author, [In] byte[] color, out IntPtr annot_out);

    /// <summary>
    /// Creates ink annotation (freehand drawing)
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Annot_CreateInk", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Annot_CreateInk(
        IntPtr page, [In] double[] points, int point_count, [In] byte[] color, double line_width, out IntPtr annot_out);

    #endregion

    #region Form Field Operations

    /// <summary>
    /// Gets form field count on a page
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Form_GetFieldCount", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Form_GetFieldCount(IntPtr page, out int count_out);

    /// <summary>
    /// Gets form field value
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Form_GetFieldValue", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Form_GetFieldValue(
        IntPtr doc, [MarshalAs(UnmanagedType.LPStr)] string field_name, StringBuilder buffer, ref uint buffer_size);

    /// <summary>
    /// Sets form field value
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Form_SetFieldValue", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Form_SetFieldValue(
        IntPtr doc, [MarshalAs(UnmanagedType.LPStr)] string field_name, [MarshalAs(UnmanagedType.LPStr)] string value);

    /// <summary>
    /// Resets all form fields to default values
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Form_ResetFields", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Form_ResetFields(IntPtr doc);

    /// <summary>
    /// Exports form data to FDF format
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Form_ExportFDF", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Form_ExportFDF(IntPtr doc, [MarshalAs(UnmanagedType.LPStr)] string output_path);

    /// <summary>
    /// Imports form data from FDF format
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Form_ImportFDF", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Form_ImportFDF(IntPtr doc, [MarshalAs(UnmanagedType.LPStr)] string fdf_path);

    #endregion
}