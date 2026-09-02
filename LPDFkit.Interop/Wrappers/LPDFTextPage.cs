// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using System.Text;
using LPDFkit.InteropServices.ErrorHandling;
using LPDFNM = LPDFkit.InteropServices.NativeMethods.NativeMethods;
using LPDFkit.InteropServices.SafeHandles;

namespace LPDFkit.InteropServices.Wrappers;

/// <summary>
/// Managed wrapper for text extraction and search operations
/// </summary>
public sealed class LPDFTextPage : IDisposable
{
    private LPDFTextPageHandle _handle;
    private readonly LPDFPage _page;
    private bool _disposed = false;

    internal LPDFTextPage(LPDFTextPageHandle handle, LPDFPage page)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
        _page = page ?? throw new ArgumentNullException(nameof(page));
    }

    /// <summary>
    /// Gets the native text page handle (for internal use)
    /// </summary>
    public LPDFTextPageHandle Handle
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
    /// Gets the total character count on the page
    /// </summary>
    public int CharacterCount
    {
        get
        {
            EnsureNotDisposed();
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_TextPage_GetCharCount(_handle.DangerousGetHandle(), out int count), "LPDF_TextPage_GetCharCount");
            return count;
        }
    }

    /// <summary>
    /// Extracts all text from the page
    /// </summary>
    /// <returns>Complete page text</returns>
    public string GetText()
    {
        EnsureNotDisposed();
        uint size = 8192; // Start with reasonable buffer size
        StringBuilder sb = new((int)size);

        int result = LPDFNM.LPDF_TextPage_GetText(_handle.DangerousGetHandle(), sb, ref size);
        if (result != 0 && size > sb.Capacity)
        {
            // Buffer too small, retry with larger buffer
            sb = new((int)size);
            ErrorMapper.CheckSuccess(LPDFNM.LPDF_TextPage_GetText(_handle.DangerousGetHandle(), sb, ref size), "LPDF_TextPage_GetText");
        }
        else
        {
            ErrorMapper.CheckSuccess(result, "LPDF_TextPage_GetText");
        }

        return sb.ToString();
    }

    /// <summary>
    /// Gets text at specified character range
    /// </summary>
    /// <param name="startIndex">Start character index (0-based)</param>
    /// <param name="charCount">Number of characters</param>
    /// <returns>Text at the specified range</returns>
    public string GetTextRange(int startIndex, int charCount)
    {
        EnsureNotDisposed();
        if (startIndex < 0)
            throw new LPDFArgumentException("Start index must be non-negative", nameof(startIndex));
        if (charCount < 0)
            throw new LPDFArgumentException("Character count must be non-negative", nameof(charCount));
        if (startIndex + charCount > CharacterCount)
            throw new LPDFArgumentException("Range exceeds page character count");

        uint size = (uint)charCount + 1; // +1 for null terminator
        StringBuilder sb = new((int)size);

        ErrorMapper.CheckSuccess(
            LPDFNM.LPDF_TextPage_GetTextRange(_handle.DangerousGetHandle(), startIndex, charCount, sb, ref size),
            "LPDF_TextPage_GetTextRange");

        return sb.ToString();
    }

    /// <summary>
    /// Gets character bounding box
    /// </summary>
    /// <param name="charIndex">Character index (0-based)</param>
    /// <returns>Bounding rectangle (left, top, right, bottom) in PDF points</returns>
    public double[] GetCharacterRect(int charIndex)
    {
        EnsureNotDisposed();
        if (charIndex < 0 || charIndex >= CharacterCount)
            throw new LPDFArgumentException("Character index out of range", nameof(charIndex));

        double[] rect = new double[4];
        ErrorMapper.CheckSuccess(LPDFNM.LPDF_TextPage_GetCharRect(_handle.DangerousGetHandle(), charIndex, rect), "LPDF_TextPage_GetCharRect");
        return rect;
    }

    /// <summary>
    /// Starts a text search
    /// </summary>
    /// <param name="searchText">Text to search for (UTF-8)</param>
    /// <param name="caseSensitive">Case-sensitive search</param>
    /// <param name="wholeWords">Match whole words only</param>
    /// <returns>LPDFSearch instance</returns>
    public LPDFSearch Search(string searchText, bool caseSensitive = false, bool wholeWords = false)
    {
        EnsureNotDisposed();
        if (string.IsNullOrEmpty(searchText))
            throw new LPDFArgumentException("Search text cannot be null or empty", nameof(searchText));

        ErrorMapper.CheckSuccess(
            LPDFNM.LPDF_TextPage_SearchStart(_handle.DangerousGetHandle(), searchText, caseSensitive ? 1 : 0, wholeWords ? 1 : 0, out IntPtr searchHandle),
            "LPDF_TextPage_SearchStart");

        return new LPDFSearch(new LPDFSearchHandle(searchHandle), this);
    }

    private void EnsureNotDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(LPDFTextPage));
    }

    public void Dispose()
    {
        if (_disposed) return;

        _handle.Dispose();
        _disposed = true;
    }
}