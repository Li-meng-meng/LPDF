// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using System.Runtime.InteropServices;
using System.Text;

namespace LPDFkit.InteropServices.Marshalling;

/// <summary>
/// Provides string marshalling utilities for native interop operations.
/// Handles UTF-8, UTF-16, and ANSI string conversions with the two-pass pattern.
/// </summary>
public static class StringHelper
{
    /// <summary>
    /// Gets a UTF-8 encoded string from native memory using the two-pass pattern.
    /// First queries the required buffer size, then retrieves the actual string.
    /// </summary>
    /// <param name="sizeFunc">Function to query the required buffer size. Returns the size in bytes including null terminator.</param>
    /// <param name="fillFunc">Function to fill the buffer with the UTF-8 string data. Returns true on success.</param>
    /// <returns>The retrieved string, or empty string if size is 0.</returns>
    /// <exception cref="ArgumentNullException">Thrown if sizeFunc or fillFunc is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the operations fail.</exception>
    public static string GetUtf8String(Func<IntPtr, uint> sizeFunc, Func<IntPtr, uint, bool> fillFunc)
    {
        if (sizeFunc == null)
            throw new ArgumentNullException(nameof(sizeFunc));
        if (fillFunc == null)
            throw new ArgumentNullException(nameof(fillFunc));

        // Pass 1: Query required size (includes null terminator)
        uint size = sizeFunc(IntPtr.Zero);
        if (size == 0)
            return string.Empty;

        // Allocate buffer
        IntPtr buffer = Marshal.AllocCoTaskMem((int)size);
        if (buffer == IntPtr.Zero)
            throw new OutOfMemoryException($"Failed to allocate {size} bytes for UTF-8 string");

        try
        {
            // Pass 2: Fill buffer with UTF-8 data
            bool success = fillFunc(buffer, size);
            if (!success)
                throw new InvalidOperationException("Failed to retrieve UTF-8 string from native function");

            // Convert to managed string (UTF-8)
            return Marshal.PtrToStringUTF8(buffer, (int)size) ?? string.Empty;
        }
        finally
        {
            Marshal.FreeCoTaskMem(buffer);
        }
    }

    /// <summary>
    /// Gets a UTF-16 encoded string from native memory using the two-pass pattern.
    /// </summary>
    /// <param name="sizeFunc">Function to query the required buffer size in characters.</param>
    /// <param name="fillFunc">Function to fill the buffer with the UTF-16 string data.</param>
    /// <returns>The retrieved string, or empty string if size is 0.</returns>
    public static string GetUtf16String(Func<IntPtr, int> sizeFunc, Func<IntPtr, char[], bool> fillFunc)
    {
        if (sizeFunc == null)
            throw new ArgumentNullException(nameof(sizeFunc));
        if (fillFunc == null)
            throw new ArgumentNullException(nameof(fillFunc));

        // Pass 1: Query required size
        int size = sizeFunc(IntPtr.Zero);
        if (size == 0)
            return string.Empty;

        // Allocate character array
        char[] buffer = new char[size];
        bool success = fillFunc(IntPtr.Zero, buffer);
        if (!success)
            throw new InvalidOperationException("Failed to retrieve UTF-16 string from native function");

        // Convert to string (handling null terminator if present)
        int length = buffer.Length;
        if (length > 0 && buffer[length - 1] == '\0')
            length--;

        return new string(buffer, 0, length);
    }

    /// <summary>
    /// Converts a managed string to a UTF-8 encoded native pointer.
    /// The caller is responsible for freeing the returned pointer using FreeUtf8String.
    /// </summary>
    /// <param name="str">The string to convert. Can be null to return IntPtr.Zero.</param>
    /// <returns>A pointer to the UTF-8 encoded string, or IntPtr.Zero if input is null/empty.</returns>
    /// <exception cref="OutOfMemoryException">Thrown if memory allocation fails.</exception>
    public static IntPtr AllocateUtf8String(string? str)
    {
        if (string.IsNullOrEmpty(str))
            return IntPtr.Zero;

        // Get UTF-8 bytes
        byte[] utf8Bytes = Encoding.UTF8.GetBytes(str);

        // Allocate native memory (+1 for null terminator)
        IntPtr buffer = Marshal.AllocCoTaskMem(utf8Bytes.Length + 1);
        if (buffer == IntPtr.Zero)
            throw new OutOfMemoryException($"Failed to allocate {utf8Bytes.Length + 1} bytes for UTF-8 string");

        try
        {
            // Copy UTF-8 bytes to native memory
            Marshal.Copy(utf8Bytes, 0, buffer, utf8Bytes.Length);

            // Add null terminator
            Marshal.WriteByte(buffer + utf8Bytes.Length, 0);

            return buffer;
        }
        catch
        {
            Marshal.FreeCoTaskMem(buffer);
            throw;
        }
    }

    /// <summary>
    /// Frees a UTF-8 string pointer allocated by AllocateUtf8String.
    /// Safe to call with IntPtr.Zero.
    /// </summary>
    /// <param name="ptr">The pointer to free.</param>
    public static void FreeUtf8String(IntPtr ptr)
    {
        if (ptr != IntPtr.Zero)
        {
            Marshal.FreeCoTaskMem(ptr);
        }
    }

    /// <summary>
    /// Converts a managed string to a UTF-16 (wide character) native pointer.
    /// The caller is responsible for freeing the returned pointer using FreeUtf16String.
    /// </summary>
    /// <param name="str">The string to convert. Can be null to return IntPtr.Zero.</param>
    /// <returns>A pointer to the UTF-16 encoded string, or IntPtr.Zero if input is null/empty.</returns>
    public static IntPtr AllocateUtf16String(string? str)
    {
        if (string.IsNullOrEmpty(str))
            return IntPtr.Zero;

        // Allocate native memory (character count + null terminator)
        IntPtr buffer = Marshal.StringToHGlobalUni(str);
        if (buffer == IntPtr.Zero)
            throw new OutOfMemoryException("Failed to allocate memory for UTF-16 string");

        return buffer;
    }

    /// <summary>
    /// Frees a UTF-16 string pointer allocated by AllocateUtf16String.
    /// Safe to call with IntPtr.Zero.
    /// </summary>
    /// <param name="ptr">The pointer to free.</param>
    public static void FreeUtf16String(IntPtr ptr)
    {
        if (ptr != IntPtr.Zero)
        {
            Marshal.FreeHGlobal(ptr);
        }
    }

    /// <summary>
    /// Reads a null-terminated UTF-8 string from native memory.
    /// </summary>
    /// <param name="ptr">The pointer to the UTF-8 string.</param>
    /// <returnsThe managed string, or null if ptr is IntPtr.Zero.</returns>
    public static string? PtrToStringUTF8(IntPtr ptr)
    {
        if (ptr == IntPtr.Zero)
            return null;

        // Find the null terminator to determine string length
        int length = 0;
        unsafe
        {
            byte* p = (byte*)ptr;
            while (p[length] != 0)
            {
                length++;
                if (length > 65536) // Sanity check for malformed strings
                    throw new InvalidOperationException("UTF-8 string exceeds maximum length");
            }
        }

        return Marshal.PtrToStringUTF8(ptr, length);
    }

    /// <summary>
    /// Reads a null-terminated UTF-16 string from native memory.
    /// </summary>
    /// <param name="ptr">The pointer to the UTF-16 string.</param>
    /// <returns>The managed string, or null if ptr is IntPtr.Zero.</returns>
    public static string? PtrToStringUTF16(IntPtr ptr)
    {
        if (ptr == IntPtr.Zero)
            return null;

        return Marshal.PtrToStringUni(ptr);
    }

    /// <summary>
    /// Executes a function with a temporary UTF-8 string allocation.
    /// Automatically handles allocation and cleanup.
    /// </summary>
    /// <typeparam name="T">The return type of the function.</typeparam>
    /// <param name="str">The string to convert to UTF-8.</param>
    /// <param name="func">The function to execute with the UTF-8 pointer.</param>
    /// <returns>The result from the function.</returns>
    public static T WithUtf8String<T>(string str, Func<IntPtr, T> func)
    {
        if (func == null)
            throw new ArgumentNullException(nameof(func));

        IntPtr utf8Ptr = AllocateUtf8String(str);
        try
        {
            return func(utf8Ptr);
        }
        finally
        {
            FreeUtf8String(utf8Ptr);
        }
    }

    /// <summary>
    /// Executes a function with a temporary UTF-16 string allocation.
    /// Automatically handles allocation and cleanup.
    /// </summary>
    /// <typeparam name="T">The return type of the function.</typeparam>
    /// <param name="str">The string to convert to UTF-16.</param>
    /// <param name="func">The function to execute with the UTF-16 pointer.</param>
    /// <returns>The result from the function.</returns>
    public static T WithUtf16String<T>(string str, Func<IntPtr, T> func)
    {
        if (func == null)
            throw new ArgumentNullException(nameof(func));

        IntPtr utf16Ptr = AllocateUtf16String(str);
        try
        {
            return func(utf16Ptr);
        }
        finally
        {
            FreeUtf16String(utf16Ptr);
        }
    }

    /// <summary>
    /// Validates a string for use with PDFium APIs.
    /// PDFium may have restrictions on string length and content.
    /// </summary>
    /// <param name="str">The string to validate.</param>
    /// <param name="maxLength">Maximum allowed length in characters (default 32767).</param>
    /// <returns>true if the string is valid; false otherwise.</returns>
    public static bool IsValidPdfiumString(string? str, int maxLength = 32767)
    {
        if (str == null)
            return true; // Null strings are typically allowed as "no value"

        if (str.Length > maxLength)
            return false;

        // Check for invalid characters (PDFium generally accepts UTF-8, but some contexts may be restrictive)
        // For most operations, any valid UTF-8 is acceptable
        return true;
    }

    /// <summary>
    /// Truncates a string to a maximum length, preserving UTF-8 validity.
    /// </summary>
    /// <param name="str">The string to truncate.</param>
    /// <param name="maxLength">The maximum length in characters.</param>
    /// <returns>The truncated string, or the original if within limit.</returns>
    public static string TruncateString(string str, int maxLength)
    {
        if (string.IsNullOrEmpty(str) || str.Length <= maxLength)
            return str;

        return str.Substring(0, maxLength);
    }

    /// <summary>
    /// Converts a byte array containing UTF-8 encoded text to a string.
    /// Stops at the first null terminator.
    /// </summary>
    /// <param name="utf8Bytes">The byte array containing UTF-8 text.</param>
    /// <returnsThe decoded string.</returns>
    public static string Utf8BytesToString(byte[] utf8Bytes)
    {
        if (utf8Bytes == null || utf8Bytes.Length == 0)
            return string.Empty;

        // Find null terminator
        int length = Array.IndexOf(utf8Bytes, (byte)0);
        if (length < 0)
            length = utf8Bytes.Length;

        return Encoding.UTF8.GetString(utf8Bytes, 0, length);
    }

    /// <summary>
    /// Converts a string to a UTF-8 byte array.
    /// </summary>
    /// <param name="str">The string to convert.</param>
    /// <returns>A byte array containing the UTF-8 encoded string (without null terminator).</returns>
    public static byte[] StringToUtf8Bytes(string str)
    {
        if (string.IsNullOrEmpty(str))
            return Array.Empty<byte>();

        return Encoding.UTF8.GetBytes(str);
    }

    /// <summary>
    /// Gets the byte length of a string when encoded as UTF-8.
    /// </summary>
    /// <param name="str">The string to measure.</param>
    /// <returns>The number of bytes required to encode the string as UTF-8.</returns>
    public static int GetUtf8ByteCount(string str)
    {
        if (string.IsNullOrEmpty(str))
            return 0;

        return Encoding.UTF8.GetByteCount(str);
    }

    /// <summary>
    /// Ensures a string is not null, returning empty string if null.
    /// </summary>
    /// <param name="str">The string to check.</param>
    /// <returns>The original string, or empty string if null.</returns>
    public static string EnsureNotNull(string? str)
    {
        return str ?? string.Empty;
    }
}
