// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using LPDFkit.InteropServices.Constants;
using LPDFkit.InteropServices.SafeHandles;

namespace LPDFkit.InteropServices.ErrorHandling;

/// <summary>
/// Maps PDFium (Tier 1) and LPDF extension (Tier 2) error codes to .NET exceptions.
/// Provides centralized error handling for all interop operations following M0.2 contract.
/// </summary>
public static class FpdfErrorMapper
{
    /// <summary>
    /// Throws an appropriate exception based on a PDFium (Tier 1) error code.
    /// </summary>
    /// <param name="errorCode">The PDFium error code (FPDF_ERR_*).</param>
    /// <param name="context">Optional context about what operation failed.</param>
    /// <exception cref="FpdfException">Thrown when error code indicates failure.</exception>
    public static void ThrowOnError(FpdfErrorCode errorCode, string? context = null)
    {
        if (errorCode == FpdfErrorCode.Success)
            return;

        string baseMessage = GetErrorMessage(errorCode);
        string fullMessage = string.IsNullOrEmpty(context)
            ? baseMessage
            : $"{context}: {baseMessage}";

        throw errorCode switch
        {
            FpdfErrorCode.Unknown => new FpdfUnknownException(fullMessage),
            FpdfErrorCode.File => new FpdfFileException(fullMessage),
            FpdfErrorCode.Format => new FpdfFormatException(fullMessage),
            FpdfErrorCode.Password => new FpdfPasswordException(fullMessage),
            FpdfErrorCode.Security => new FpdfSecurityException(fullMessage),
            FpdfErrorCode.Page => new FpdfPageException(fullMessage),
            _ => new FpdfUnknownException($"Unknown PDFium error code: {errorCode}. {fullMessage}")
        };
    }

    /// <summary>
    /// Throws an appropriate exception based on an LPDF extension (Tier 2) error code.
    /// Used when engine T1.3.x extensions are implemented.
    /// </summary>
    /// <param name="errorCode">The LPDF error code (LPDF_ERROR_*).</param>
    /// <param name="context">Optional context about what operation failed.</param>
    /// <exception cref="LpdfException">Thrown when error code indicates failure.</exception>
    public static void ThrowOnLpdfError(LpdfErrorCode errorCode, string? context = null)
    {
        if (errorCode == LpdfErrorCode.Success)
            return;

        string baseMessage = GetLpdfErrorMessage(errorCode);
        string fullMessage = string.IsNullOrEmpty(context)
            ? baseMessage
            : $"{context}: {baseMessage}";

        throw errorCode switch
        {
            LpdfErrorCode.InvalidParam => new LpdfArgumentException(fullMessage),
            LpdfErrorCode.OutOfMemory => new LpdfMemoryException(fullMessage),
            LpdfErrorCode.FileNotFound or LpdfErrorCode.FileAccess => new LpdfFileAccessDeniedException(fullMessage),
            LpdfErrorCode.PasswordRequired or LpdfErrorCode.PasswordInvalid => new FpdfPasswordException(fullMessage),
            LpdfErrorCode.CorruptedFile => new FpdfFormatException(fullMessage),
            LpdfErrorCode.NotSupported => new LpdfNotSupportedException(fullMessage),
            LpdfErrorCode.PermissionDenied => new LpdfPermissionDeniedException(fullMessage),
            LpdfErrorCode.Range => new LpdfOutOfRangeException(fullMessage),
            LpdfErrorCode.State => new LpdfInvalidOperationException(fullMessage),
            LpdfErrorCode.Encryption => new FpdfSecurityException(fullMessage),
            _ => new LpdfGenericException(fullMessage, errorCode)
        };
    }

    /// <summary>
    /// Checks if an error code indicates success and throws if not (Tier 1).
    /// </summary>
    /// <param name="errorCode">The PDFium error code.</param>
    /// <param name="context">Optional context about what operation failed.</param>
    public static void CheckSuccess(FpdfErrorCode errorCode, string? context = null)
    {
        ThrowOnError(errorCode, context);
    }

    /// <summary>
    /// Checks if an error code indicates success and throws if not (Tier 2).
    /// </summary>
    /// <param name="errorCode">The LPDF error code.</param>
    /// <param name="context">Optional context about what operation failed.</param>
    public static void CheckLpdfSuccess(LpdfErrorCode errorCode, string? context = null)
    {
        ThrowOnLpdfError(errorCode, context);
    }

    /// <summary>
    /// Checks if a native handle is valid and throws if not.
    /// </summary>
    /// <param name="handle">The native handle to check.</param>
    /// <param name="handleName">Name of the handle type for error messages.</param>
    /// <exception cref="FpdfPageException">Thrown when handle is invalid.</exception>
    public static void ValidateHandle(IntPtr handle, string handleName)
    {
        if (handle == IntPtr.Zero)
        {
            throw new FpdfPageException($"Invalid {handleName} handle (null)");
        }
    }

    /// <summary>
    /// Checks if a SafeHandle is valid and throws if not.
    /// </summary>
    /// <param name="handle">The SafeHandle to check.</param>
    /// <param name="handleName">Name of the handle type for error messages.</param>
    /// <exception cref="FpdfPageException">Thrown when handle is invalid.</exception>
    public static void ValidateHandle(FpdfSafeHandle? handle, string handleName)
    {
        if (handle == null || handle.IsInvalid)
        {
            throw new FpdfPageException($"Invalid {handleName} handle");
        }
    }

    /// <summary>
    /// Converts a PDFium error code to a human-readable message.
    /// </summary>
    /// <param name="errorCode">The PDFium error code.</param>
    /// <returns>A human-readable error message.</returns>
    private static string GetErrorMessage(FpdfErrorCode errorCode)
    {
        return errorCode switch
        {
            FpdfErrorCode.Success => "Success",
            FpdfErrorCode.Unknown => "Unknown error occurred in PDFium",
            FpdfErrorCode.File => "File not found or cannot be opened",
            FpdfErrorCode.Format => "File is not a valid PDF or is corrupted",
            FpdfErrorCode.Password => "Password required or incorrect password provided",
            FpdfErrorCode.Security => "Unsupported security scheme",
            FpdfErrorCode.Page => "Page not found or page content error",
            _ => $"Unknown PDFium error code: {errorCode}"
        };
    }

    /// <summary>
    /// Converts an LPDF error code to a human-readable message.
    /// </summary>
    /// <param name="errorCode">The LPDF error code.</param>
    /// <returns>A human-readable error message.</returns>
    private static string GetLpdfErrorMessage(LpdfErrorCode errorCode)
    {
        return errorCode switch
        {
            LpdfErrorCode.Success => "Success",
            LpdfErrorCode.Unknown => "Unknown error occurred",
            LpdfErrorCode.InvalidParam => "Invalid parameter",
            LpdfErrorCode.OutOfMemory => "Out of memory",
            LpdfErrorCode.FileNotFound => "File not found",
            LpdfErrorCode.FileAccess => "File access denied",
            LpdfErrorCode.PasswordRequired => "Password required",
            LpdfErrorCode.PasswordInvalid => "Invalid password",
            LpdfErrorCode.CorruptedFile => "Corrupted PDF file",
            LpdfErrorCode.NotSupported => "Operation not supported",
            LpdfErrorCode.Internal => "Internal error",
            LpdfErrorCode.Render => "Rendering error",
            LpdfErrorCode.Security => "Security error",
            LpdfErrorCode.Save => "Save operation failed",
            LpdfErrorCode.Encryption => "Encryption error",
            LpdfErrorCode.Version => "Version error",
            LpdfErrorCode.PermissionDenied => "Permission denied",
            LpdfErrorCode.Range => "Invalid range",
            LpdfErrorCode.State => "Invalid state",
            _ => $"Unknown LPDF error code: {errorCode}"
        };
    }

    /// <summary>
    /// Executes a native function and throws if it returns a failure error code.
    /// </summary>
    /// <typeparam name="T">The return type of the function.</typeparam>
    /// <param name="nativeFunc">The native function to execute.</param>
    /// <param name="context">Optional context for error messages.</param>
    /// <returns>The result from the native function.</returns>
    /// <exception cref="FpdfException">Thrown when the native function returns an error code.</exception>
    public static T ExecuteWithErrorChecking<T>(Func<FpdfErrorCode> nativeFunc, string? context = null)
    {
        if (nativeFunc == null)
            throw new ArgumentNullException(nameof(nativeFunc));

        FpdfErrorCode result = nativeFunc();
        ThrowOnError(result, context);
        return default!; // For functions returning error codes only
    }

    /// <summary>
    /// Executes a native function that returns a value and an error code.
    /// </summary>
    /// <typeparam name="T">The return type of the function.</typeparam>
    /// <param name="nativeFunc">The native function that returns (value, errorCode).</param>
    /// <param name="context">Optional context for error messages.</param>
    /// <returns>The value from the native function.</returns>
    /// <exception cref="FpdfException">Thrown when the native function returns an error code.</exception>
    public static T ExecuteWithValueAndError<T>(Func<(T value, FpdfErrorCode error)> nativeFunc, string? context = null)
    {
        if (nativeFunc == null)
            throw new ArgumentNullException(nameof(nativeFunc));

        var (value, error) = nativeFunc();
        ThrowOnError(error, context);
        return value;
    }

    /// <summary>
    /// Creates a password exception with additional context.
    /// </summary>
    /// <param name="context">The context where the password error occurred.</param>
    /// <param name="isPasswordRequired">Whether a password is required but not provided.</param>
    /// <param name="isInvalidPassword">Whether the provided password was incorrect.</param>
    /// <returns>A configured FpdfPasswordException.</returns>
    public static FpdfPasswordException CreatePasswordException(
        string context,
        bool isPasswordRequired = false,
        bool isInvalidPassword = false)
    {
        string message = isPasswordRequired
            ? $"{context}: Password required to open this document"
            : isInvalidPassword
                ? $"{context}: Invalid password provided"
                : $"{context}: Password error";

        return new FpdfPasswordException(message, isPasswordRequired, isInvalidPassword);
    }

    /// <summary>
    /// Validates that a page index is within the valid range.
    /// </summary>
    /// <param name="pageIndex">The page index to validate.</param>
    /// <param name="pageCount">The total number of pages.</param>
    /// <param name="paramName">The parameter name for error messages.</param>
    /// <exception cref="FpdfPageException">Thrown when page index is out of range.</exception>
    public static void ValidatePageIndex(int pageIndex, int pageCount, string paramName = "pageIndex")
    {
        if (pageIndex < 0 || pageIndex >= pageCount)
        {
            throw new FpdfPageException(
                $"Page index {pageIndex} is out of range (0-{pageCount - 1})",
                pageIndex);
        }
    }

    /// <summary>
    /// Validates that a document handle is not closed.
    /// </summary>
    /// <param name="handle">The document handle to validate.</param>
    /// <exception cref="FpdfPageException">Thrown when the handle is closed or invalid.</exception>
    public static void ValidateDocumentNotClosed(FpdfDocumentHandle? handle)
    {
        if (handle == null || handle.IsInvalid || handle.IsClosed)
        {
            throw new FpdfPageException("Document handle is closed or invalid");
        }
    }

    /// <summary>
    /// Validates that a page handle is not closed.
    /// </summary>
    /// <param name="handle">The page handle to validate.</param>
    /// <exception cref="FpdfPageException">Thrown when the handle is closed or invalid.</exception>
    public static void ValidatePageNotClosed(FpdfPageHandle? handle)
    {
        if (handle == null || handle.IsInvalid || handle.IsClosed)
        {
            throw new FpdfPageException("Page handle is closed or invalid");
        }
    }

    /// <summary>
    /// Converts a boolean result from a native function to an error code.
    /// PDFium functions typically return true for success, false for failure.
    /// </summary>
    /// <param name="success">The boolean result from the native function.</param>
    /// <returns>FpdfErrorCode.Success if true, FpdfErrorCode.Unknown if false.</returns>
    public static FpdfErrorCode BoolToErrorCode(bool success)
    {
        return success ? FpdfErrorCode.Success : FpdfErrorCode.Unknown;
    }

    /// <summary>
    /// Throws an exception if a native boolean result indicates failure.
    /// </summary>
    /// <param name="success">The boolean result from the native function.</param>
    /// <param name="context">Optional context for error messages.</param>
    public static void CheckBoolResult(bool success, string? context = null)
    {
        if (!success)
        {
            string message = string.IsNullOrEmpty(context)
                ? "Native operation failed"
                : $"{context}: Native operation failed";

            throw new FpdfUnknownException(message);
        }
    }
}
