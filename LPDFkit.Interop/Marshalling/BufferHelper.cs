// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using System.Runtime.InteropServices;

namespace LPDFkit.InteropServices.Marshalling;

/// <summary>
/// Provides buffer management utilities for native interop operations.
/// Implements the two-pass pattern for buffer size negotiation and data retrieval.
/// </summary>
public static class BufferHelper
{
    /// <summary>
    /// Executes a two-pass buffer operation: size query followed by data retrieval.
    /// This pattern is commonly used in PDFium APIs where the caller must first
    /// query the required buffer size, then allocate and retrieve the actual data.
    /// </summary>
    /// <typeparam name="T">The type of elements in the buffer (must be a struct).</typeparam>
    /// <param name="sizeFunc">Function to query the required buffer size. Pass IntPtr.Zero and 0 for size query.</param>
    /// <param name="fillFunc">Function to fill the allocated buffer with data.</param>
    /// <returns>An array containing the retrieved data, or an empty array if size is 0.</returns>
    /// <exception cref="ArgumentNullException">Thrown if sizeFunc or fillFunc is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the size query fails or buffer operations fail.</exception>
    public static T[] GetBuffer<T>(Func<IntPtr, int, uint> sizeFunc, Func<IntPtr, int, uint, bool> fillFunc) where T : struct
    {
        if (sizeFunc == null)
            throw new ArgumentNullException(nameof(sizeFunc));
        if (fillFunc == null)
            throw new ArgumentNullException(nameof(fillFunc));

        // Pass 1: Query required size
        uint requiredSize = sizeFunc(IntPtr.Zero, 0);
        if (requiredSize == 0)
            return Array.Empty<T>();

        // Calculate element count (for byte arrays, size equals count)
        int elementCount = (typeof(T) == typeof(byte)) ? (int)requiredSize : (int)requiredSize;
        T[] buffer = new T[elementCount];

        // Pin the buffer and pass to native function
        GCHandle pin = GCHandle.Alloc(buffer, GCHandleType.Pinned);
        try
        {
            IntPtr bufferPtr = pin.AddrOfPinnedObject();

            // Pass 2: Fill the buffer with actual data
            bool success = fillFunc(bufferPtr, buffer.Length, requiredSize);
            if (!success)
                throw new InvalidOperationException("Failed to fill buffer with native data");

            return buffer;
        }
        finally
        {
            pin.Free();
        }
    }

    /// <summary>
    /// Executes a two-pass buffer operation returning a byte array.
    /// Optimized for byte buffer operations commonly used in PDFium APIs.
    /// </summary>
    /// <param name="sizeFunc">Function to query the required buffer size.</param>
    /// <param name="fillFunc">Function to fill the allocated buffer with data.</param>
    /// <returns>A byte array containing the retrieved data.</returns>
    public static byte[] GetByteArray(Func<IntPtr, int, uint> sizeFunc, Func<IntPtr, int, uint, bool> fillFunc)
    {
        return GetBuffer<byte>(sizeFunc, fillFunc);
    }

    /// <summary>
    /// Allocates unmanaged memory and returns a pointer. The memory must be freed using FreeCoTaskMem.
    /// </summary>
    /// <param name="size">The size of memory to allocate in bytes.</param>
    /// <returns>A pointer to the allocated memory.</returns>
    /// <exception cref="OutOfMemoryException">Thrown if allocation fails.</exception>
    public static IntPtr AllocateUnmanagedMemory(int size)
    {
        if (size <= 0)
            throw new ArgumentOutOfRangeException(nameof(size), "Size must be positive");

        IntPtr ptr = Marshal.AllocCoTaskMem(size);
        if (ptr == IntPtr.Zero)
            throw new OutOfMemoryException($"Failed to allocate {size} bytes");

        return ptr;
    }

    /// <summary>
    /// Frees unmanaged memory previously allocated with AllocateUnmanagedMemory.
    /// Safe to call with IntPtr.Zero (no-op).
    /// </summary>
    /// <param name="ptr">The pointer to the memory to free.</param>
    public static void FreeUnmanagedMemory(IntPtr ptr)
    {
        if (ptr != IntPtr.Zero)
        {
            Marshal.FreeCoTaskMem(ptr);
        }
    }

    /// <summary>
    /// Copies data from a managed array to unmanaged memory.
    /// </summary>
    /// <typeparam name="T">The type of elements in the array.</typeparam>
    /// <param name="source">The source array.</param>
    /// <param name="destination">The destination unmanaged memory pointer.</param>
    /// <param name="startIndex">The starting index in the source array.</param>
    /// <param name="length">The number of elements to copy.</param>
    public static void CopyToUnmanaged<T>(T[] source, IntPtr destination, int startIndex, int length) where T : struct
    {
        if (source == null)
            throw new ArgumentNullException(nameof(source));
        if (destination == IntPtr.Zero)
            throw new ArgumentNullException(nameof(destination));
        if (startIndex < 0 || startIndex >= source.Length)
            throw new ArgumentOutOfRangeException(nameof(startIndex));
        if (length < 0 || startIndex + length > source.Length)
            throw new ArgumentOutOfRangeException(nameof(length));

        // Pin the source array and copy to unmanaged memory
        GCHandle pin = GCHandle.Alloc(source, GCHandleType.Pinned);
        try
        {
            IntPtr sourcePtr = pin.AddrOfPinnedObject();
            int elementSize = Marshal.SizeOf<T>();

            // Calculate offset based on start index
            IntPtr offsetSource = sourcePtr + (startIndex * elementSize);

            // Copy memory
            long totalBytes = (long)length * elementSize;
            unsafe
            {
                Buffer.MemoryCopy(offsetSource.ToPointer(), destination.ToPointer(), totalBytes, totalBytes);
            }
        }
        finally
        {
            pin.Free();
        }
    }

    /// <summary>
    /// Copies data from unmanaged memory to a managed array.
    /// </summary>
    /// <typeparam name="T">The type of elements in the array.</typeparam>
    /// <param name="source">The source unmanaged memory pointer.</param>
    /// <param name="destination">The destination array.</param>
    /// <param name="startIndex">The starting index in the destination array.</param>
    /// <param name="length">The number of elements to copy.</param>
    public static void CopyFromUnmanaged<T>(IntPtr source, T[] destination, int startIndex, int length) where T : struct
    {
        if (source == IntPtr.Zero)
            throw new ArgumentNullException(nameof(source));
        if (destination == null)
            throw new ArgumentNullException(nameof(destination));
        if (startIndex < 0 || startIndex >= destination.Length)
            throw new ArgumentOutOfRangeException(nameof(startIndex));
        if (length < 0 || startIndex + length > destination.Length)
            throw new ArgumentOutOfRangeException(nameof(length));

        // Pin the destination array and copy from unmanaged memory
        GCHandle pin = GCHandle.Alloc(destination, GCHandleType.Pinned);
        try
        {
            IntPtr destPtr = pin.AddrOfPinnedObject();
            int elementSize = Marshal.SizeOf<T>();

            // Calculate offset based on start index
            IntPtr offsetDest = destPtr + (startIndex * elementSize);

            // Copy memory
            long totalBytes = (long)length * elementSize;
            unsafe
            {
                Buffer.MemoryCopy(source.ToPointer(), offsetDest.ToPointer(), totalBytes, totalBytes);
            }
        }
        finally
        {
            pin.Free();
        }
    }

    /// <summary>
    /// Creates a managed array from unmanaged memory.
    /// </summary>
    /// <typeparam name="T">The type of elements in the array.</typeparam>
    /// <param name="source">The source unmanaged memory pointer.</param>
    /// <param name="length">The number of elements to copy.</param>
    /// <returns>A new managed array containing the copied data.</returns>
    public static T[] CreateArrayFromUnmanaged<T>(IntPtr source, int length) where T : struct
    {
        if (source == IntPtr.Zero)
            throw new ArgumentNullException(nameof(source));
        if (length < 0)
            throw new ArgumentOutOfRangeException(nameof(length));

        T[] array = new T[length];
        if (length > 0)
        {
            CopyFromUnmanaged(source, array, 0, length);
        }
        return array;
    }

    /// <summary>
    /// Ensures that a buffer is large enough, resizing if necessary.
    /// Useful for incremental buffer operations.
    /// </summary>
    /// <param name="buffer">The buffer to check (may be null).</param>
    /// <param name="requiredSize">The minimum required size.</param>
    /// <returns>The original buffer if large enough, or a new resized buffer.</returns>
    public static T[] EnsureBufferSize<T>(T[]? buffer, int requiredSize) where T : struct
    {
        if (requiredSize < 0)
            throw new ArgumentOutOfRangeException(nameof(requiredSize));

        if (buffer == null || buffer.Length < requiredSize)
        {
            return new T[requiredSize];
        }
        return buffer;
    }

    /// <summary>
    /// Allocates a buffer on the stack for small, temporary operations.
    /// Use with caution - the buffer is only valid within the calling scope.
    /// </summary>
    /// <typeparam name="T">The type of elements in the buffer.</typeparam>
    /// <param name="length">The number of elements to allocate.</param>
    /// <returns>A span pointing to stack-allocated memory.</returns>
    public static Span<T> AllocateStackBuffer<T>(int length) where T : struct
    {
        if (length < 0)
            throw new ArgumentOutOfRangeException(nameof(length));

        // Limit stack allocation to prevent stack overflow
        const int maxStackElements = 1024; // ~8KB for typical structs
        if (length > maxStackElements)
            throw new InvalidOperationException($"Stack buffer too large: {length} elements (max {maxStackElements})");

        return new T[length];
    }

    /// <summary>
    /// Validates buffer parameters for common operations.
    /// </summary>
    /// <param name="buffer">The buffer pointer.</param>
    /// <param name="size">The buffer size.</param>
    /// <param name="requiredSize">The required minimum size.</param>
    /// <returns>true if the buffer is valid and large enough; false otherwise.</returns>
    public static bool ValidateBufferSize(IntPtr buffer, int size, int requiredSize)
    {
        return buffer != IntPtr.Zero && size >= requiredSize && requiredSize >= 0;
    }

    /// <summary>
    /// Executes a native function with automatic buffer management.
    /// </summary>
    /// <typeparam name="T">The return type.</typeparam>
    /// <param name="nativeFunc">The native function to execute.</param>
    /// <param name="bufferSize">The buffer size to allocate.</param>
    /// <param name="action">The action to perform with the allocated buffer.</param>
    /// <returns>The result from the native function.</returns>
    public static T WithUnmanagedBuffer<T>(Func<IntPtr, int, T> nativeFunc, int bufferSize, Action<IntPtr>? cleanup = null)
    {
        if (nativeFunc == null)
            throw new ArgumentNullException(nameof(nativeFunc));
        if (bufferSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(bufferSize));

        IntPtr buffer = AllocateUnmanagedMemory(bufferSize);
        try
        {
            return nativeFunc(buffer, bufferSize);
        }
        finally
        {
            cleanup?.Invoke(buffer);
            FreeUnmanagedMemory(buffer);
        }
    }
}
