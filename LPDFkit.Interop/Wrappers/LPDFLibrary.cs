// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using LPDFkit.InteropServices.ErrorHandling;
using LPDFNM = LPDFkit.InteropServices.NativeMethods.NativeMethods;

namespace LPDFkit.InteropServices.Wrappers;

/// <summary>
/// Manages LPDF library lifecycle and global configuration
/// </summary>
public sealed class LPDFLibrary : IDisposable
{
    private static readonly object _initLock = new();
    private static int _initCount = 0;
    private static bool _isInitialized = false;

    /// <summary>
    /// Initializes the LPDF library (must be called once per process)
    /// </summary>
    /// <exception cref="LPDFNativeException">If initialization fails</exception>
    public static void Initialize()
    {
        lock (_initLock)
        {
            if (_isInitialized)
                return;

            ErrorMapper.CheckSuccess(LPDFNM.LPDF_InitializeLibrary(), "LPDF_InitializeLibrary");
            _isInitialized = true;
            _initCount = 1;
        }
    }

    /// <summary>
    /// Checks if the library is initialized
    /// </summary>
    public static bool IsInitialized => _isInitialized;

    /// <summary>
    /// Creates a new LPDFLibrary instance for reference counting
    /// </summary>
    public LPDFLibrary()
    {
        lock (_initLock)
        {
            if (!_isInitialized)
            {
                Initialize();
            }
            _initCount++;
        }
    }

    /// <summary>
    /// Sets library options
    /// </summary>
    /// <param name="key">Option name (e.g., "max_memory_mb", "enable_ocr")</param>
    /// <param name="value">Option value</param>
    public static void SetOption(string key, string value)
    {
        EnsureInitialized();
        if (string.IsNullOrEmpty(key))
            throw new LPDFArgumentException("Option key cannot be null or empty", nameof(key));
        if (string.IsNullOrEmpty(value))
            throw new LPDFArgumentException("Option value cannot be null or empty", nameof(value));

        ErrorMapper.CheckSuccess(
            LPDFNM.LPDF_SetLibraryOption(key, value),
            "LPDF_SetLibraryOption");
    }

    /// <summary>
    /// Gets the last error message from native library
    /// </summary>
    /// <returns>Error message string</returns>
    public static string GetLastError()
    {
        return LPDFNM.LPDF_GetLastError();
    }

    /// <summary>
    /// Disposes the library instance and decrements reference count
    /// </summary>
    public void Dispose()
    {
        lock (_initLock)
        {
            if (_initCount > 0)
            {
                _initCount--;
                if (_initCount == 0 && _isInitialized)
                {
                    LPDFNM.LPDF_DestroyLibrary();
                    _isInitialized = false;
                }
            }
        }
    }

    private static void EnsureInitialized()
    {
        if (!_isInitialized)
        {
            throw new LPDFInvalidOperationException("LPDF library is not initialized. Call LPDFLibrary.Initialize() first.");
        }
    }
}