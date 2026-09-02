// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using LPDFkit.InteropServices.ErrorHandling;
using LPDFNM = LPDFkit.InteropServices.NativeMethods.NativeMethods;
using LPDFkit.InteropServices.SafeHandles;

namespace LPDFkit.InteropServices.Wrappers;

/// <summary>
/// Managed wrapper for text search operations
/// </summary>
public sealed class LPDFSearch : IDisposable
{
    private LPDFSearchHandle _handle;
    private readonly LPDFTextPage _textPage;
    private bool _disposed = false;

    internal LPDFSearch(LPDFSearchHandle handle, LPDFTextPage textPage)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
        _textPage = textPage ?? throw new ArgumentNullException(nameof(textPage));
    }

    /// <summary>
    /// Gets the native search handle (for internal use)
    /// </summary>
    public LPDFSearchHandle Handle
    {
        get
        {
            EnsureNotDisposed();
            return _handle;
        }
    }

    /// <summary>
    /// Gets the associated text page
    /// </summary>
    public LPDFTextPage TextPage
    {
        get
        {
            EnsureNotDisposed();
            return _textPage;
        }
    }

    /// <summary>
    /// Finds the next match
    /// </summary>
    /// <param name="startIndex">Starting character index for search (-1 to continue from previous match)</param>
    /// <returns>Search result with match information, or null if not found</returns>
    public LPDFSearchResult? FindNext(int startIndex = -1)
    {
        EnsureNotDisposed();

        // If startIndex is -1, start from 0 for first search
        int actualStartIndex = startIndex;
        if (startIndex == -1)
        {
            actualStartIndex = 0;
        }

        ErrorMapper.CheckSuccess(
            LPDFNM.LPDF_TextPage_SearchFindNext(_handle.DangerousGetHandle(), actualStartIndex, out int found, out int matchStart, out int matchCount),
            "LPDF_TextPage_SearchFindNext");

        if (found == 0)
            return null;

        return new LPDFSearchResult(matchStart, matchCount);
    }

    /// <summary>
    /// Finds all matches on the page
    /// </summary>
    /// <returns>Array of all search results</returns>
    public LPDFSearchResult[] FindAll()
    {
        EnsureNotDisposed();

        var results = new System.Collections.Generic.List<LPDFSearchResult>();
        int startIndex = 0;

        while (true)
        {
            var result = FindNext(startIndex);
            if (result == null)
                break;

            results.Add(result.Value);
            startIndex = result.Value.MatchStart + result.Value.MatchCount;
        }

        return results.ToArray();
    }

    private void EnsureNotDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(LPDFSearch));
    }

    public void Dispose()
    {
        if (_disposed) return;

        _handle.Dispose();
        _disposed = true;
    }
}

/// <summary>
/// Represents a text search result
/// </summary>
public readonly struct LPDFSearchResult
{
    /// <summary>
    /// Starting character index of the match
    /// </summary>
    public int MatchStart { get; }

    /// <summary>
    /// Number of characters in the match
    /// </summary>
    public int MatchCount { get; }

    internal LPDFSearchResult(int matchStart, int matchCount)
    {
        MatchStart = matchStart;
        MatchCount = matchCount;
    }

    /// <summary>
    /// Gets the match text from the text page
    /// </summary>
    /// <returns>The matched text</returns>
    public string GetMatchText(LPDFTextPage textPage)
    {
        return textPage.GetTextRange(MatchStart, MatchCount);
    }
}