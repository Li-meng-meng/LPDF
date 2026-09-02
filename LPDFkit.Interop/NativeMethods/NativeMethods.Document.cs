// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using System.Runtime.InteropServices;
using System.Text;

namespace LPDFkit.InteropServices.NativeMethods;

internal static partial class NativeMethods
{
    #region Document Operations

    /// <summary>
    /// Opens a PDF document from file
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_Open", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Document_Open([MarshalAs(UnmanagedType.LPStr)] string filePath, [MarshalAs(UnmanagedType.LPStr)] string? password, out IntPtr doc_out);

    /// <summary>
    /// Opens a PDF document from memory buffer
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_OpenMemory", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Document_OpenMemory(IntPtr data, uint data_size, [MarshalAs(UnmanagedType.LPStr)] string? password, out IntPtr doc_out);

    /// <summary>
    /// Creates a new blank PDF document
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_Create", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Document_Create(out IntPtr doc_out);

    /// <summary>
    /// Closes a document handle
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_Close", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern void LPDF_Document_Close(IntPtr doc);

    /// <summary>
    /// Saves document to file
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_Save", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Document_Save(IntPtr doc, [MarshalAs(UnmanagedType.LPStr)] string filePath, uint flags);

    /// <summary>
    /// Saves document to memory buffer
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_SaveMemory", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Document_SaveMemory(IntPtr doc, out IntPtr data_out, out uint data_size_out, uint flags);

    /// <summary>
    /// Gets document metadata
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_GetMetadata", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Document_GetMetadata(IntPtr doc, [MarshalAs(UnmanagedType.LPStr)] string key, StringBuilder buffer, ref uint buffer_size);

    /// <summary>
    /// Sets document metadata
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_SetMetadata", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Document_SetMetadata(IntPtr doc, [MarshalAs(UnmanagedType.LPStr)] string key, [MarshalAs(UnmanagedType.LPStr)] string value);

    /// <summary>
    /// Gets page count
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_GetPageCount", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Document_GetPageCount(IntPtr doc, out int count_out);

    /// <summary>
    /// Loads a page by index
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_LoadPage", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Document_LoadPage(IntPtr doc, int page_index, out IntPtr page_out);

    /// <summary>
    /// Inserts a blank page
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_InsertBlankPage", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Document_InsertBlankPage(IntPtr doc, int page_index, double width, double height, out IntPtr page_out);

    /// <summary>
    /// Deletes a page
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_DeletePage", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Document_DeletePage(IntPtr doc, int page_index);

    /// <summary>
    /// Rotates a page
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_RotatePage", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Document_RotatePage(IntPtr doc, int page_index, int rotation);

    /// <summary>
    /// Merges another document into this document
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_Merge", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Document_Merge(IntPtr doc, IntPtr other_doc, int page_index);

    /// <summary>
    /// Splits a document, extracting specified pages to a new document
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_Split", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Document_Split(IntPtr doc, out IntPtr new_doc_out, int page_start, int page_end);

    /// <summary>
    /// Extracts pages to a new document
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_ExtractPages", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Document_ExtractPages(IntPtr doc, out IntPtr new_doc_out, int[] page_indices, int page_count);

    #endregion

    #region Security and Encryption Operations

    /// <summary>
    /// Sets document encryption (password and permissions)
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_SetEncryption", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Document_SetEncryption(IntPtr doc, [MarshalAs(UnmanagedType.LPStr)] string user_password, [MarshalAs(UnmanagedType.LPStr)] string owner_password, int encryption_level, uint permissions);

    /// <summary>
    /// Removes document encryption
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_RemoveEncryption", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Document_RemoveEncryption(IntPtr doc, [MarshalAs(UnmanagedType.LPStr)] string password);

    /// <summary>
    /// Checks if document is encrypted
    /// </summary>
    [DllImport(LibraryName, EntryPoint = "LPDF_Document_IsEncrypted", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
    internal static extern int LPDF_Document_IsEncrypted(IntPtr doc, out int is_encrypted_out);

    #endregion
}