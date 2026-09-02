// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using LPDFkit.InteropServices.ErrorHandling;
using LPDFNM = LPDFkit.InteropServices.NativeMethods.NativeMethods;
using LPDFkit.InteropServices.SafeHandles;

namespace LPDFkit.InteropServices.Wrappers;

/// <summary>
/// Managed wrapper for PDF document operations
/// </summary>
public sealed class LPDFDocument : IDisposable
{
    private LPDFDocumentHandle _handle;
    private readonly ReaderWriterLockSlim _lock = new();
    private bool _disposed = false;

    /// <summary>
    /// Opens a PDF document from file
    /// </summary>
    /// <param name="filePath">Path to PDF file</param>
    /// <returns>LPDFDocument instance</returns>
    /// <exception cref="LPDFIOException">If file cannot be opened</exception>
    /// <exception cref="LPDFPasswordException">If password is required or invalid</exception>
    public static LPDFDocument Open(string filePath)
    {
        return Open(filePath, null);
    }

    /// <summary>
    /// Opens a PDF document from file
    /// </summary>
    /// <param name="filePath">Path to PDF file</param>
    /// <param name="password">Optional password for encrypted PDFs</param>
    /// <returns>LPDFDocument instance</returns>
    /// <exception cref="LPDFIOException">If file cannot be opened</exception>
    /// <exception cref="LPDFPasswordException">If password is required or invalid</exception>
    public static LPDFDocument Open(string filePath, string? password)
    {
        LPDFLibrary.Initialize();

        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Document_Open(filePath, password, out IntPtr handle), "LPDF_Document_Open");

        return new LPDFDocument(new LPDFDocumentHandle(handle));
    }

    /// <summary>
    /// Opens a PDF document from memory buffer
    /// </summary>
    /// <param name="data">PDF data buffer</param>
    /// <returns>LPDFDocument instance</returns>
    public static LPDFDocument OpenMemory(byte[] data)
    {
        return OpenMemory(data, null);
    }

    /// <summary>
    /// Opens a PDF document from memory buffer
    /// </summary>
    /// <param name="data">PDF data buffer</param>
    /// <param name="password">Optional password for encrypted PDFs</param>
    /// <returns>LPDFDocument instance</returns>
    public static LPDFDocument OpenMemory(byte[] data, string? password)
    {
        LPDFLibrary.Initialize();

        IntPtr handle;
        GCHandle dataHandle = GCHandle.Alloc(data, GCHandleType.Pinned);
        try
        {
            ErrorMapper.CheckSuccess(
                LPDFNM.LPDF_Document_OpenMemory(dataHandle.AddrOfPinnedObject(), (uint)data.Length, password, out handle),
                "LPDF_Document_OpenMemory");

            return new LPDFDocument(new LPDFDocumentHandle(handle));
        }
        finally
        {
            dataHandle.Free();
        }
    }

    /// <summary>
    /// Creates a new blank PDF document
    /// </summary>
    /// <returns>LPDFDocument instance</returns>
    public static LPDFDocument Create()
    {
        LPDFLibrary.Initialize();

        ErrorMapper.CheckSuccess(LPDFNM.LPDF_Document_Create(out IntPtr handle), "LPDF_Document_Create");

        return new LPDFDocument(new LPDFDocumentHandle(handle));
    }

    private LPDFDocument(LPDFDocumentHandle handle)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
    }

    /// <summary>
    /// Gets the native document handle (for internal use)
    /// </summary>
    public LPDFDocumentHandle Handle
    {
        get
        {
            EnsureNotDisposed();
            return _handle;
        }
    }

    /// <summary>
    /// Gets page count
    /// </summary>
    public int PageCount
    {
        get
        {
            EnsureNotDisposed();
            _lock.EnterReadLock();
            try
            {
                ErrorMapper.CheckSuccess(LPDFNM.LPDF_Document_GetPageCount(_handle.DangerousGetHandle(), out int count), "LPDF_Document_GetPageCount");
                return count;
            }
            finally
            {
                _lock.ExitReadLock();
            }
        }
    }

    /// <summary>
    /// Loads a page by index
    /// </summary>
    /// <param name="pageIndex">Zero-based page index</param>
    /// <returns>LPDFPage instance</returns>
    public LPDFPage LoadPage(int pageIndex)
    {
        EnsureNotDisposed();
        _lock.EnterReadLock();
        try
        {
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Document_LoadPage(_handle.DangerousGetHandle(), pageIndex, out IntPtr pageHandle), "LPDF_Document_LoadPage");
            return new LPDFPage(new LPDFPageHandle(pageHandle), this);
        }
        finally
        {
            _lock.ExitReadLock();
        }
    }

    /// <summary>
    /// Saves document to file
    /// </summary>
    /// <param name="filePath">Output file path</param>
    /// <param name="flags">Save flags (LPDF_SAVE_* values)</param>
    public void Save(string filePath, uint flags = 0)
    {
        EnsureNotDisposed();
        _lock.EnterWriteLock();
        try
        {
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Document_Save(_handle.DangerousGetHandle(), filePath, flags), "LPDF_Document_Save");
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    /// <summary>
    /// Saves document to memory buffer
    /// </summary>
    /// <param name="flags">Save flags (LPDF_SAVE_* values)</param>
    /// <returns>PDF data buffer</returns>
    public byte[] SaveMemory(uint flags = 0)
    {
        EnsureNotDisposed();
        _lock.EnterWriteLock();
        try
        {
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Document_SaveMemory(_handle.DangerousGetHandle(), out IntPtr data, out uint size, flags), "LPDF_Document_SaveMemory");

            if (data == IntPtr.Zero || size == 0)
                return Array.Empty<byte>();

            byte[] buffer = new byte[size];
            System.Runtime.InteropServices.Marshal.Copy(data, buffer, 0, (int)size);
            return buffer;
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    /// <summary>
    /// Gets document metadata
    /// </summary>
    /// <param name="key">Metadata key (e.g., "Title", "Author", "Subject", "Keywords", "Creator", "Producer")</param>
    /// <returns>Metadata value</returns>
    public string GetMetadata(string key)
    {
        EnsureNotDisposed();
        if (string.IsNullOrEmpty(key))
            throw new LPDFArgumentException("Metadata key cannot be null or empty", nameof(key));

        _lock.EnterReadLock();
        try
        {
            uint size = 256;
            StringBuilder sb = new((int)size);

            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Document_GetMetadata(_handle.DangerousGetHandle(), key, sb, ref size), "LPDF_Document_GetMetadata");
            return sb.ToString();
        }
        finally
        {
            _lock.ExitReadLock();
        }
    }

    /// <summary>
    /// Sets document metadata
    /// </summary>
    /// <param name="key">Metadata key (e.g., "Title", "Author", "Subject", "Keywords", "Creator", "Producer")</param>
    /// <param name="value">Metadata value</param>
    public void SetMetadata(string key, string value)
    {
        EnsureNotDisposed();
        if (string.IsNullOrEmpty(key))
            throw new LPDFArgumentException("Metadata key cannot be null or empty", nameof(key));
        if (value == null)
            throw new ArgumentNullException(nameof(value));

        _lock.EnterWriteLock();
        try
        {
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Document_SetMetadata(_handle.DangerousGetHandle(), key, value), "LPDF_Document_SetMetadata");
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    /// <summary>
    /// Inserts a blank page
    /// </summary>
    /// <param name="pageIndex">Insertion index (-1 to append)</param>
    /// <param name="width">Page width in points</param>
    /// <param name="height">Page height in points</param>
    /// <returns>New LPDFPage instance</returns>
    public LPDFPage InsertBlankPage(int pageIndex, double width, double height)
    {
        EnsureNotDisposed();
        _lock.EnterWriteLock();
        try
        {
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Document_InsertBlankPage(_handle.DangerousGetHandle(), pageIndex, width, height, out IntPtr pageHandle), "LPDF_Document_InsertBlankPage");
            return new LPDFPage(new LPDFPageHandle(pageHandle), this);
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    /// <summary>
    /// Deletes a page
    /// </summary>
    /// <param name="pageIndex">Page index to delete</param>
    public void DeletePage(int pageIndex)
    {
        EnsureNotDisposed();
        _lock.EnterWriteLock();
        try
        {
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Document_DeletePage(_handle.DangerousGetHandle(), pageIndex), "LPDF_Document_DeletePage");
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    /// <summary>
    /// Rotates a page
    /// </summary>
    /// <param name="pageIndex">Page index</param>
    /// <param name="rotation">Rotation angle (0, 90, 180, 270)</param>
    public void RotatePage(int pageIndex, int rotation)
    {
        EnsureNotDisposed();
        _lock.EnterWriteLock();
        try
        {
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Document_RotatePage(_handle.DangerousGetHandle(), pageIndex, rotation), "LPDF_Document_RotatePage");
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    /// <summary>
    /// Merges another document into this document
    /// </summary>
    /// <param name="otherDoc">Document to merge</param>
    /// <param name="pageIndex">Insertion index</param>
    public void Merge(LPDFDocument otherDoc, int pageIndex)
    {
        EnsureNotDisposed();
        if (otherDoc == null) throw new ArgumentNullException(nameof(otherDoc));

        _lock.EnterWriteLock();
        try
        {
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Document_Merge(_handle.DangerousGetHandle(), otherDoc.Handle.DangerousGetHandle(), pageIndex), "LPDF_Document_Merge");
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    /// <summary>
    /// Splits document, extracting specified pages to a new document
    /// </summary>
    /// <param name="pageStart">Start page index (inclusive)</param>
    /// <param name="pageEnd">End page index (inclusive)</param>
    /// <returns>New LPDFDocument with extracted pages</returns>
    public LPDFDocument Split(int pageStart, int pageEnd)
    {
        EnsureNotDisposed();
        _lock.EnterWriteLock();
        try
        {
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Document_Split(_handle.DangerousGetHandle(), out IntPtr newDoc, pageStart, pageEnd), "LPDF_Document_Split");
            return new LPDFDocument(new LPDFDocumentHandle(newDoc));
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    /// <summary>
    /// Extracts specific pages to a new document
    /// </summary>
    /// <param name="pageIndices">Array of page indices to extract</param>
    /// <returns>New LPDFDocument with extracted pages</returns>
    public LPDFDocument ExtractPages(int[] pageIndices)
    {
        EnsureNotDisposed();
        if (pageIndices == null) throw new ArgumentNullException(nameof(pageIndices));

        _lock.EnterWriteLock();
        try
        {
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Document_ExtractPages(_handle.DangerousGetHandle(), out IntPtr newDoc, pageIndices, pageIndices.Length), "LPDF_Document_ExtractPages");
            return new LPDFDocument(new LPDFDocumentHandle(newDoc));
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    /// <summary>
    /// Checks if document is encrypted
    /// </summary>
    /// <returns>True if document is encrypted, false otherwise</returns>
    public bool IsEncrypted()
    {
        EnsureNotDisposed();
        _lock.EnterReadLock();
        try
        {
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_Document_IsEncrypted(_handle.DangerousGetHandle(), out int isEncrypted), "LPDF_Document_IsEncrypted");
            return isEncrypted != 0;
        }
        finally
        {
            _lock.ExitReadLock();
        }
    }

    /// <summary>
    /// Sets document encryption (password and permissions)
    /// </summary>
    /// <param name="userPassword">User password (empty string for no user password)</param>
    /// <param name="ownerPassword">Owner password (required for permissions)</param>
    /// <param name="encryptionLevel">Encryption level (LPDF_ENCRYPTION_RC4_128, LPDF_ENCRYPTION_AES_128, LPDF_ENCRYPTION_AES_256)</param>
    /// <param name="permissions">Permission flags (LPDF_PERMISSION_* values)</param>
    public void SetEncryption(string userPassword, string ownerPassword, int encryptionLevel, uint permissions)
    {
        EnsureNotDisposed();
        if (userPassword == null) throw new ArgumentNullException(nameof(userPassword));
        if (ownerPassword == null) throw new ArgumentNullException(nameof(ownerPassword));

        _lock.EnterWriteLock();
        try
        {
            ErrorMapper.CheckSuccess(
                LPDFNM.LPDF_Document_SetEncryption(_handle.DangerousGetHandle(), userPassword, ownerPassword, encryptionLevel, permissions),
                "LPDF_Document_SetEncryption");
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    /// <summary>
    /// Removes document encryption
    /// </summary>
    /// <param name="password">Current owner password</param>
    public void RemoveEncryption(string password)
    {
        EnsureNotDisposed();
        if (password == null) throw new ArgumentNullException(nameof(password));

        _lock.EnterWriteLock();
        try
        {
            ErrorMapper.CheckSuccess(
                LPDFNM.LPDF_Document_RemoveEncryption(_handle.DangerousGetHandle(), password),
                "LPDF_Document_RemoveEncryption");
        }
        finally
        {
            _lock.ExitWriteLock();
        }
    }

    private void EnsureNotDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(LPDFDocument));
    }

    public void Dispose()
    {
        if (_disposed) return;

        _lock.EnterWriteLock();
        try
        {
            if (!_disposed)
            {
                _handle.Dispose();
                _disposed = true;
            }
        }
        finally
        {
            _lock.ExitWriteLock();
            _lock.Dispose();
        }
    }
}