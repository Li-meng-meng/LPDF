// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using System.Runtime.InteropServices;
using LPDFNM = LPDFkit.InteropServices.NativeMethods.NativeMethods;

namespace LPDFkit.InteropServices.ErrorHandling;

/// <summary>
/// Maps LPDF native error codes to .NET exceptions
/// </summary>
internal static class ErrorMapper
{
    /// <summary>
    /// Throws an appropriate exception based on the LPDF error code
    /// </summary>
    /// <param name="errorCode">LPDF error code from native function</param>
    /// <param name="context">Optional context about what operation failed</param>
    public static void ThrowOnError(int errorCode, string? context = null)
    {
        if (errorCode == 0) // LPDF_SUCCESS
            return;

        string errorMessage = LPDFNM.LPDF_GetLastError();
        string fullMessage = string.IsNullOrEmpty(context)
            ? errorMessage
            : $"{context}: {errorMessage}";

        throw errorCode switch
        {
            1 => new LPDFArgumentException(fullMessage), // LPDF_ERROR_INVALID_ARGUMENT
            2 => new LPDFInvalidOperationException(fullMessage), // LPDF_ERROR_INVALID_HANDLE
            3 => new LPDFIOException(fullMessage), // LPDF_ERROR_FILE_NOT_FOUND
            4 => new LPDFIOException(fullMessage), // LPDF_ERROR_FILE_ACCESS
            5 => new LPDFCorruptedException(fullMessage), // LPDF_ERROR_PASSWORD_REQUIRED
            6 => new LPDFPasswordException(fullMessage), // LPDF_ERROR_INVALID_PASSWORD
            7 => new LPDFMemoryException(fullMessage), // LPDF_ERROR_OUT_OF_MEMORY
            8 => new LPDFCorruptedException(fullMessage), // LPDF_ERROR_CORRUPTED
            9 => new LPDFNotSupportedException(fullMessage), // LPDF_ERROR_NOT_SUPPORTED
            10 => new LPDFNativeException(fullMessage), // LPDF_ERROR_INTERNAL
            11 => new LPDFNativeException(fullMessage), // LPDF_ERROR_RENDER
            12 => new LPDFNativeException(fullMessage), // LPDF_ERROR_SECURITY
            13 => new LPDFIOException(fullMessage), // LPDF_ERROR_SAVE
            14 => new LPDFNotSupportedException(fullMessage), // LPDF_ERROR_ENCRYPTION
            15 => new LPDFNotSupportedException(fullMessage), // LPDF_ERROR_VERSION
            16 => new LPDFArgumentException(fullMessage), // LPDF_ERROR_RANGE
            17 => new LPDFInvalidOperationException(fullMessage), // LPDF_ERROR_STATE
            18 => new LPDFNativeException(fullMessage), // LPDF_ERROR_UNKNOWN
            _ => new LPDFNativeException($"Unknown LPDF error code: {errorCode}. {fullMessage}")
        };
    }

    /// <summary>
    /// Checks if an error code indicates success and throws if not
    /// </summary>
    /// <param name="errorCode">LPDF error code from native function</param>
    /// <param name="context">Optional context about what operation failed</param>
    public static void CheckSuccess(int errorCode, string? context = null)
    {
        ThrowOnError(errorCode, context);
    }

    /// <summary>
    /// Checks if a handle is valid and throws if not
    /// </summary>
    /// <param name="handle">Native handle to check</param>
    /// <param name="handleName">Name of the handle type for error message</param>
    public static void ValidateHandle(IntPtr handle, string handleName)
    {
        if (handle == IntPtr.Zero)
        {
            throw new LPDFInvalidOperationException($"Invalid {handleName} handle (null)");
        }
    }

    /// <summary>
    /// Checks if a SafeHandle is valid and throws if not
    /// </summary>
    /// <param name="handle">SafeHandle to check</param>
    /// <param name="handleName">Name of the handle type for error message</param>
    public static void ValidateHandle(SafeHandles.LPDFNativeHandle? handle, string handleName)
    {
        if (handle == null || handle.IsInvalid)
        {
            throw new LPDFInvalidOperationException($"Invalid {handleName} handle");
        }
    }
}