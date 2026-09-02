// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;

namespace LPDFkit.InteropServices.ErrorHandling;

/// <summary>
/// Base exception for all FPDF-related errors.
/// Represents errors from PDFium (Tier 1 baseline API).
/// </summary>
public abstract class FpdfException : Exception
{
    /// <summary>
    /// The PDFium error code associated with this exception.
    /// </summary>
    public FpdfErrorCode ErrorCode { get; }

    /// <summary>
    /// Initializes a new instance of the FpdfException class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="errorCode">The PDFium error code.</param>
    protected FpdfException(string message, FpdfErrorCode errorCode = FpdfErrorCode.Unknown)
        : base(message)
    {
        ErrorCode = errorCode;
    }

    /// <summary>
    /// Initializes a new instance of the FpdfException class with an inner exception.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    /// <param name="errorCode">The PDFium error code.</param>
    protected FpdfException(string message, Exception innerException, FpdfErrorCode errorCode = FpdfErrorCode.Unknown)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}

/// <summary>
/// Exception thrown when PDFium encounters an unknown error.
/// Corresponds to FPDF_ERR_UNKNOWN.
/// </summary>
public sealed class FpdfUnknownException : FpdfException
{
    public FpdfUnknownException(string message)
        : base(message, FpdfErrorCode.Unknown)
    {
    }

    public FpdfUnknownException(string message, Exception innerException)
        : base(message, innerException, FpdfErrorCode.Unknown)
    {
    }
}

/// <summary>
/// Exception thrown when a file operation fails.
/// Corresponds to FPDF_ERR_FILE.
/// </summary>
public sealed class FpdfFileException : FpdfException
{
    public FpdfFileException(string message)
        : base(message, FpdfErrorCode.File)
    {
    }

    public FpdfFileException(string message, Exception innerException)
        : base(message, innerException, FpdfErrorCode.File)
    {
    }
}

/// <summary>
/// Exception thrown when a PDF file is corrupted or has invalid format.
/// Corresponds to FPDF_ERR_FORMAT.
/// </summary>
public sealed class FpdfFormatException : FpdfException
{
    public FpdfFormatException(string message)
        : base(message, FpdfErrorCode.Format)
    {
    }

    public FpdfFormatException(string message, Exception innerException)
        : base(message, innerException, FpdfErrorCode.Format)
    {
    }
}

/// <summary>
/// Exception thrown when a password is required or incorrect.
/// Corresponds to FPDF_ERR_PASSWORD.
/// </summary>
public sealed class FpdfPasswordException : FpdfException
{
    /// <summary>
    /// Gets whether a password is required but was not provided.
    /// </summary>
    public bool IsPasswordRequired { get; }

    /// <summary>
    /// Gets whether the provided password was incorrect.
    /// </summary>
    public bool IsInvalidPassword { get; }

    public FpdfPasswordException(string message, bool isPasswordRequired = false, bool isInvalidPassword = false)
        : base(message, FpdfErrorCode.Password)
    {
        IsPasswordRequired = isPasswordRequired;
        IsInvalidPassword = isInvalidPassword;
    }

    public FpdfPasswordException(string message, Exception innerException)
        : base(message, innerException, FpdfErrorCode.Password)
    {
        IsInvalidPassword = true;
    }
}

/// <summary>
/// Exception thrown when a PDF security scheme is not supported.
/// Corresponds to FPDF_ERR_SECURITY.
/// </summary>
public sealed class FpdfSecurityException : FpdfException
{
    public FpdfSecurityException(string message)
        : base(message, FpdfErrorCode.Security)
    {
    }

    public FpdfSecurityException(string message, Exception innerException)
        : base(message, innerException, FpdfErrorCode.Security)
    {
    }
}

/// <summary>
/// Exception thrown when a page operation fails.
/// Corresponds to FPDF_ERR_PAGE.
/// </summary>
public sealed class FpdfPageException : FpdfException
{
    /// <summary>
    /// Gets the page index that caused the error, if available.
    /// </summary>
    public int? PageIndex { get; }

    public FpdfPageException(string message, int? pageIndex = null)
        : base(message, FpdfErrorCode.Page)
    {
        PageIndex = pageIndex;
    }

    public FpdfPageException(string message, Exception innerException, int? pageIndex = null)
        : base(message, innerException, FpdfErrorCode.Page)
    {
        PageIndex = pageIndex;
    }
}

// ========== LPDF Extension Exceptions (Tier 2) ==========

/// <summary>
/// Base exception for LPDF extension errors (Tier 2 functions).
/// These will be used when engine T1.3.x extensions are implemented.
/// Follows M0.1 error code convention (negative values).
/// </summary>
public abstract class LpdfException : Exception
{
    /// <summary>
    /// The LPDF error code associated with this exception.
    /// </summary>
    public LpdfErrorCode ErrorCode { get; }

    /// <summary>
    /// Initializes a new instance of the LpdfException class.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="errorCode">The LPDF error code.</param>
    protected LpdfException(string message, LpdfErrorCode errorCode = LpdfErrorCode.Unknown)
        : base(message)
    {
        ErrorCode = errorCode;
    }

    /// <summary>
    /// Initializes a new instance of the LpdfException class with an inner exception.
    /// </summary>
    /// <param name="message">The error message.</param>
    /// <param name="innerException">The inner exception.</param>
    /// <param name="errorCode">The LPDF error code.</param>
    protected LpdfException(string message, Exception innerException, LpdfErrorCode errorCode = LpdfErrorCode.Unknown)
        : base(message, innerException)
    {
        ErrorCode = errorCode;
    }
}

/// <summary>
/// Exception thrown when an invalid parameter is passed to an LPDF extension function.
/// Corresponds to LPDF_ERROR_INVALID_PARAM.
/// </summary>
public sealed class LpdfArgumentException : LpdfException
{
    public LpdfArgumentException(string message)
        : base(message, LpdfErrorCode.InvalidParam)
    {
    }

    public LpdfArgumentException(string message, Exception innerException)
        : base(message, innerException, LpdfErrorCode.InvalidParam)
    {
    }

    public LpdfArgumentException(string parameterName, string message)
        : base($"{parameterName}: {message}", LpdfErrorCode.InvalidParam)
    {
    }
}

/// <summary>
/// Exception thrown when memory allocation fails in an LPDF extension.
/// Corresponds to LPDF_ERROR_OUT_OF_MEMORY.
/// </summary>
public sealed class LpdfMemoryException : LpdfException
{
    public LpdfMemoryException(string message)
        : base(message, LpdfErrorCode.OutOfMemory)
    {
    }

    public LpdfMemoryException(string message, Exception innerException)
        : base(message, innerException, LpdfErrorCode.OutOfMemory)
    {
    }
}

/// <summary>
/// Exception thrown when an operation is not supported by LPDF extensions.
/// Corresponds to LPDF_ERROR_NOT_SUPPORTED.
/// </summary>
public sealed class LpdfNotSupportedException : LpdfException
{
    public LpdfNotSupportedException(string message)
        : base(message, LpdfErrorCode.NotSupported)
    {
    }

    public LpdfNotSupportedException(string message, Exception innerException)
        : base(message, innerException, LpdfErrorCode.NotSupported)
    {
    }
}

/// <summary>
/// Exception thrown when an LPDF extension operation fails due to invalid state.
/// Corresponds to LPDF_ERROR_STATE.
/// </summary>
public sealed class LpdfInvalidOperationException : LpdfException
{
    public LpdfInvalidOperationException(string message)
        : base(message, LpdfErrorCode.State)
    {
    }

    public LpdfInvalidOperationException(string message, Exception innerException)
        : base(message, innerException, LpdfErrorCode.State)
    {
    }
}

/// <summary>
/// Exception thrown when an LPDF extension operation fails due to invalid state.
/// Corresponds to LPDF_ERROR_RANGE.
/// </summary>
public sealed class LpdfOutOfRangeException : LpdfException
{
    public LpdfOutOfRangeException(string message)
        : base(message, LpdfErrorCode.Range)
    {
    }

    public LpdfOutOfRangeException(string message, Exception innerException)
        : base(message, innerException, LpdfErrorCode.Range)
    {
    }
}

/// <summary>
/// Exception thrown when file access is denied in an LPDF extension.
/// Corresponds to LPDF_ERROR_FILE_ACCESS.
/// </summary>
public sealed class LpdfFileAccessDeniedException : LpdfException
{
    public LpdfFileAccessDeniedException(string message)
        : base(message, LpdfErrorCode.FileAccess)
    {
    }

    public LpdfFileAccessDeniedException(string message, Exception innerException)
        : base(message, innerException, LpdfErrorCode.FileAccess)
    {
    }
}

/// <summary>
/// Exception thrown when permission is denied for an operation in an LPDF extension.
/// Corresponds to LPDF_ERROR_PERMISSION_DENIED.
/// </summary>
public sealed class LpdfPermissionDeniedException : LpdfException
{
    public LpdfPermissionDeniedException(string message)
        : base(message, LpdfErrorCode.PermissionDenied)
    {
    }

    public LpdfPermissionDeniedException(string message, Exception innerException)
        : base(message, innerException, LpdfErrorCode.PermissionDenied)
    {
    }
}

/// <summary>
/// Generic LPDF extension exception for unhandled error codes.
/// </summary>
public sealed class LpdfGenericException : LpdfException
{
    public LpdfGenericException(string message, LpdfErrorCode errorCode = LpdfErrorCode.Unknown)
        : base(message, errorCode)
    {
    }

    public LpdfGenericException(string message, Exception innerException, LpdfErrorCode errorCode = LpdfErrorCode.Unknown)
        : base(message, innerException, errorCode)
    {
    }
}
