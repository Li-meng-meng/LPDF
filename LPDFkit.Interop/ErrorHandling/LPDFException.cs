// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;

namespace LPDFkit.InteropServices.ErrorHandling;

/// <summary>
/// Base exception class for all LPDF-related errors
/// </summary>
public abstract class LPDFException : Exception
{
    protected LPDFException(string message) : base(message)
    {
    }

    protected LPDFException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

/// <summary>
/// Exception thrown when LPDF native library operation fails
/// </summary>
public sealed class LPDFNativeException : LPDFException
{
    public LPDFNativeException(string message) : base(message)
    {
    }

    public LPDFNativeException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

/// <summary>
/// Exception thrown when invalid arguments are provided to LPDF operations
/// </summary>
public sealed class LPDFArgumentException : LPDFException
{
    public string? ParameterName { get; }

    public LPDFArgumentException(string message) : base(message)
    {
    }

    public LPDFArgumentException(string message, string? parameterName) : base(message)
    {
        ParameterName = parameterName;
    }

    public LPDFArgumentException(string message, string? parameterName, Exception innerException)
        : base(message, innerException)
    {
        ParameterName = parameterName;
    }
}

/// <summary>
/// Exception thrown when LPDF operation is invalid for the current state
/// </summary>
public sealed class LPDFInvalidOperationException : LPDFException
{
    public LPDFInvalidOperationException(string message) : base(message)
    {
    }

    public LPDFInvalidOperationException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

/// <summary>
/// Exception thrown when PDF document is corrupted or invalid
/// </summary>
public sealed class LPDFCorruptedException : LPDFException
{
    public LPDFCorruptedException(string message) : base(message)
    {
    }

    public LPDFCorruptedException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

/// <summary>
/// Exception thrown when PDF password is required or invalid
/// </summary>
public sealed class LPDFPasswordException : LPDFException
{
    public LPDFPasswordException(string message) : base(message)
    {
    }

    public LPDFPasswordException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

/// <summary>
/// Exception thrown when file operations fail
/// </summary>
public sealed class LPDFIOException : LPDFException
{
    public string? FilePath { get; }

    public LPDFIOException(string message) : base(message)
    {
    }

    public LPDFIOException(string message, string? filePath) : base(message)
    {
        FilePath = filePath;
    }

    public LPDFIOException(string message, string? filePath, Exception innerException)
        : base(message, innerException)
    {
        FilePath = filePath;
    }
}

/// <summary>
/// Exception thrown when memory allocation fails
/// </summary>
public sealed class LPDFMemoryException : LPDFException
{
    public LPDFMemoryException(string message) : base(message)
    {
    }

    public LPDFMemoryException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

/// <summary>
/// Exception thrown when requested feature is not supported
/// </summary>
public sealed class LPDFNotSupportedException : LPDFException
{
    public LPDFNotSupportedException(string message) : base(message)
    {
    }

    public LPDFNotSupportedException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}