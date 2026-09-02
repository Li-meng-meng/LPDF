// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using System.Runtime.InteropServices;

namespace LPDFkit.InteropServices.Marshalling;

/// <summary>
/// Provides structure marshalling utilities for native interop operations.
/// Handles conversion between managed structs and unmanaged memory with proper
/// layout and packing attributes for PDFium APIs.
/// </summary>
public static class StructHelper
{
    /// <summary>
    /// Marshals a managed struct to unmanaged memory.
    /// The caller is responsible for freeing the returned pointer using FreeStruct.
    /// </summary>
    /// <typeparam name="T">The struct type to marshal.</typeparam>
    /// <param name="structure">The struct to marshal.</param>
    /// <returns>A pointer to the unmanaged memory containing the struct data.</returns>
    /// <exception cref="OutOfMemoryException">Thrown if memory allocation fails.</exception>
    public static IntPtr AllocateStruct<T>(T structure) where T : struct
    {
        int size = Marshal.SizeOf<T>();
        IntPtr ptr = Marshal.AllocCoTaskMem(size);
        if (ptr == IntPtr.Zero)
            throw new OutOfMemoryException($"Failed to allocate {size} bytes for struct {typeof(T).Name}");

        try
        {
            Marshal.StructureToPtr(structure, ptr, false);
            return ptr;
        }
        catch
        {
            Marshal.FreeCoTaskMem(ptr);
            throw;
        }
    }

    /// <summary>
    /// Frees a struct pointer allocated by AllocateStruct.
    /// Safe to call with IntPtr.Zero.
    /// </summary>
    /// <param name="ptr">The pointer to free.</param>
    public static void FreeStruct(IntPtr ptr)
    {
        if (ptr != IntPtr.Zero)
        {
            Marshal.FreeCoTaskMem(ptr);
        }
    }

    /// <summary>
    /// Marshals a managed struct to unmanaged memory and executes a function.
    /// Automatically handles allocation, marshalling, and cleanup.
    /// </summary>
    /// <typeparam name="T">The struct type to marshal.</typeparam>
    /// <typeparam name="TResult">The return type of the function.</typeparam>
    /// <param name="structure">The struct to marshal.</param>
    /// <param name="func">The function to execute with the marshalled struct pointer.</param>
    /// <returns>The result from the function.</returns>
    public static TResult WithStruct<T, TResult>(T structure, Func<IntPtr, TResult> func) where T : struct
    {
        if (func == null)
            throw new ArgumentNullException(nameof(func));

        IntPtr ptr = AllocateStruct(structure);
        try
        {
            return func(ptr);
        }
        finally
        {
            FreeStruct(ptr);
        }
    }

    /// <summary>
    /// Marshals a managed struct to unmanaged memory and executes an action.
    /// Automatically handles allocation, marshalling, and cleanup.
    /// </summary>
    /// <typeparam name="T">The struct type to marshal.</typeparam>
    /// <param name="structure">The struct to marshal.</param>
    /// <param name="action">The action to execute with the marshalled struct pointer.</param>
    public static void WithStruct<T>(T structure, Action<IntPtr> action) where T : struct
    {
        if (action == null)
            throw new ArgumentNullException(nameof(action));

        IntPtr ptr = AllocateStruct(structure);
        try
        {
            action(ptr);
        }
        finally
        {
            FreeStruct(ptr);
        }
    }

    /// <summary>
    /// Marshals an unmanaged memory pointer to a managed struct.
    /// </summary>
    /// <typeparam name="T">The struct type to marshal to.</typeparam>
    /// <param name="ptr">The pointer to the unmanaged struct data.</param>
    /// <returns>The marshalled managed struct.</returns>
    /// <exception cref="ArgumentNullException">Thrown if ptr is IntPtr.Zero.</exception>
    public static T PtrToStruct<T>(IntPtr ptr) where T : struct
    {
        if (ptr == IntPtr.Zero)
            throw new ArgumentNullException(nameof(ptr));

        return Marshal.PtrToStructure<T>(ptr);
    }

    /// <summary>
    /// Marshals an unmanaged memory pointer to a managed struct, with optional cleanup.
    /// </summary>
    /// <typeparam name="T">The struct type to marshal to.</typeparam>
    /// <param name="ptr">The pointer to the unmanaged struct data.</param>
    /// <param name="cleanup">Optional cleanup action to execute after marshalling.</param>
    /// <returns>The marshalled managed struct.</returns>
    public static T PtrToStruct<T>(IntPtr ptr, Action<IntPtr>? cleanup) where T : struct
    {
        if (ptr == IntPtr.Zero)
            throw new ArgumentNullException(nameof(ptr));

        try
        {
            return Marshal.PtrToStructure<T>(ptr);
        }
        finally
        {
            cleanup?.Invoke(ptr);
        }
    }

    /// <summary>
    /// Marshals an array of managed structs to unmanaged memory.
    /// The caller is responsible for freeing the returned pointer using FreeStructArray.
    /// </summary>
    /// <typeparam name="T">The struct type to marshal.</typeparam>
    /// <param name="structures">The array of structs to marshal.</param>
    /// <returns>A pointer to the unmanaged memory containing the struct array.</returns>
    public static IntPtr AllocateStructArray<T>(T[] structures) where T : struct
    {
        if (structures == null)
            throw new ArgumentNullException(nameof(structures));
        if (structures.Length == 0)
            return IntPtr.Zero;

        int elementSize = Marshal.SizeOf<T>();
        int totalSize = elementSize * structures.Length;

        IntPtr ptr = Marshal.AllocCoTaskMem(totalSize);
        if (ptr == IntPtr.Zero)
            throw new OutOfMemoryException($"Failed to allocate {totalSize} bytes for struct array");

        try
        {
            IntPtr current = ptr;
            foreach (T structure in structures)
            {
                Marshal.StructureToPtr(structure, current, false);
                current += elementSize;
            }

            return ptr;
        }
        catch
        {
            Marshal.FreeCoTaskMem(ptr);
            throw;
        }
    }

    /// <summary>
    /// Frees a struct array pointer allocated by AllocateStructArray.
    /// Safe to call with IntPtr.Zero.
    /// </summary>
    /// <param name="ptr">The pointer to free.</param>
    public static void FreeStructArray(IntPtr ptr)
    {
        if (ptr != IntPtr.Zero)
        {
            Marshal.FreeCoTaskMem(ptr);
        }
    }

    /// <summary>
    /// Marshals an unmanaged memory pointer to an array of managed structs.
    /// </summary>
    /// <typeparam name="T">The struct type to marshal to.</typeparam>
    /// <param name="ptr">The pointer to the unmanaged struct array data.</param>
    /// <param name="count">The number of structs in the array.</param>
    /// <returns>An array of marshalled managed structs.</returns>
    /// <exception cref="ArgumentNullException">Thrown if ptr is IntPtr.Zero.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if count is negative.</exception>
    public static T[] PtrToStructArray<T>(IntPtr ptr, int count) where T : struct
    {
        if (ptr == IntPtr.Zero)
            throw new ArgumentNullException(nameof(ptr));
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count));

        if (count == 0)
            return Array.Empty<T>();

        T[] array = new T[count];
        int elementSize = Marshal.SizeOf<T>();
        IntPtr current = ptr;

        for (int i = 0; i < count; i++)
        {
            array[i] = Marshal.PtrToStructure<T>(current);
            current += elementSize;
        }

        return array;
    }

    /// <summary>
    /// Creates a deep copy of a struct.
    /// </summary>
    /// <typeparam name="T">The struct type to copy.</typeparam>
    /// <param name="structure">The struct to copy.</param>
    /// <returns>A deep copy of the struct.</returns>
    public static T CloneStruct<T>(T structure) where T : struct
    {
        // For structs, assignment creates a deep copy
        return structure;
    }

    /// <summary>
    /// Marshals a struct array and executes a function with the marshalled pointer.
    /// Automatically handles allocation, marshalling, and cleanup.
    /// </summary>
    /// <typeparam name="T">The struct type to marshal.</typeparam>
    /// <typeparam name="TResult">The return type of the function.</typeparam>
    /// <param name="structures">The array of structs to marshal.</param>
    /// <param name="func">The function to execute with the marshalled struct array pointer.</param>
    /// <returns>The result from the function.</returns>
    public static TResult WithStructArray<T, TResult>(T[] structures, Func<IntPtr, int, TResult> func) where T : struct
    {
        if (func == null)
            throw new ArgumentNullException(nameof(func));

        IntPtr ptr = AllocateStructArray(structures);
        try
        {
            return func(ptr, structures.Length);
        }
        finally
        {
            FreeStructArray(ptr);
        }
    }

    /// <summary>
    /// Gets the size of a struct type in bytes.
    /// </summary>
    /// <typeparam name="T">The struct type.</typeparam>
    /// <returns>The size of the struct in bytes.</returns>
    public static int GetStructSize<T>() where T : struct
    {
        return Marshal.SizeOf<T>();
    }

    /// <summary>
    /// Validates that a struct pointer is valid and can be marshalled.
    /// </summary>
    /// <param name="ptr">The struct pointer to validate.</param>
    /// <returns>true if the pointer is valid; false otherwise.</returns>
    public static bool IsValidStructPtr(IntPtr ptr)
    {
        return ptr != IntPtr.Zero;
    }

    /// <summary>
    /// Validates that an array of structs can be safely marshalled.
    /// </summary>
    /// <typeparam name="T">The struct type.</typeparam>
    /// <param name="structures">The array of structs to validate.</param>
    /// <param name="maxSize">Maximum total size in bytes (default 1MB).</param>
    /// <returns>true if the array can be safely marshalled; false otherwise.</returns>
    public static bool ValidateStructArraySize<T>(T[] structures, int maxSize = 1024 * 1024) where T : struct
    {
        if (structures == null)
            return false;

        int elementSize = Marshal.SizeOf<T>();
        long totalSize = (long)elementSize * structures.Length;

        return totalSize <= maxSize;
    }

    /// <summary>
    /// Updates a struct field in unmanaged memory without remarshalling the entire struct.
    /// Useful for callback scenarios where only specific fields need updating.
    /// </summary>
    /// <typeparam name="T">The struct type.</typeparam>
    /// <typeparam name="TField">The field type.</typeparam>
    /// <param name="ptr">The pointer to the unmanaged struct.</param>
    /// <param name="fieldOffset">The offset of the field in bytes.</param>
    /// <param name="value">The new value for the field.</param>
    public static void UpdateStructField<T, TField>(IntPtr ptr, int fieldOffset, TField value)
        where T : struct
    {
        if (ptr == IntPtr.Zero)
            throw new ArgumentNullException(nameof(ptr));
        if (fieldOffset < 0)
            throw new ArgumentOutOfRangeException(nameof(fieldOffset));

        IntPtr fieldPtr = ptr + fieldOffset;

        if (typeof(TField) == typeof(int))
        {
            Marshal.WriteInt32(fieldPtr, Convert.ToInt32(value));
        }
        else if (typeof(TField) == typeof(uint))
        {
            Marshal.WriteInt32(fieldPtr, Convert.ToUInt32(value));
        }
        else if (typeof(TField) == typeof(float))
        {
            Marshal.WriteInt32(fieldPtr, Convert.ToInt32(BitConverter.SingleToInt32Bits(Convert.ToSingle(value))));
        }
        else if (typeof(TField) == typeof(IntPtr))
        {
            Marshal.WriteIntPtr(fieldPtr, (IntPtr)(object)value);
        }
        else
        {
            // For other types, fall back to remarshalling the entire struct
            T current = Marshal.PtrToStructure<T>(ptr);
            // This would require reflection to update the specific field
            throw new NotSupportedException($"Field type {typeof(TField).Name} is not supported for direct field updates");
        }
    }

    /// <summary>
    /// Reads a struct field from unmanaged memory without remarshalling the entire struct.
    /// </summary>
    /// <typeparam name="T">The struct type.</typeparam>
    /// <typeparam name="TField">The field type.</typeparam>
    /// <param name="ptr">The pointer to the unmanaged struct.</param>
    /// <param name="fieldOffset">The offset of the field in bytes.</param>
    /// <returns>The value of the field.</returns>
    public static TField ReadStructField<T, TField>(IntPtr ptr, int fieldOffset)
        where T : struct
    {
        if (ptr == IntPtr.Zero)
            throw new ArgumentNullException(nameof(ptr));
        if (fieldOffset < 0)
            throw new ArgumentOutOfRangeException(nameof(fieldOffset));

        IntPtr fieldPtr = ptr + fieldOffset;

        if (typeof(TField) == typeof(int))
        {
            return (TField)(object)Marshal.ReadInt32(fieldPtr);
        }
        else if (typeof(TField) == typeof(uint))
        {
            return (TField)(object)(uint)Marshal.ReadInt32(fieldPtr);
        }
        else if (typeof(TField) == typeof(float))
        {
            int bits = Marshal.ReadInt32(fieldPtr);
            return (TField)(object)BitConverter.Int32BitsToSingle(bits);
        }
        else if (typeof(TField) == typeof(IntPtr))
        {
            return (TField)(object)Marshal.ReadIntPtr(fieldPtr);
        }
        else
        {
            throw new NotSupportedException($"Field type {typeof(TField).Name} is not supported for direct field reading");
        }
    }

    /// <summary>
    /// Creates a zero-initialized struct.
    /// </summary>
    /// <typeparam name="T">The struct type.</typeparam>
    /// <returns>A zero-initialized struct.</returns>
    public static T CreateZeroStruct<T>() where T : struct
    {
        return new T();
    }

    /// <summary>
    /// Checks if a struct is equal to its default (zero-initialized) value.
    /// </summary>
    /// <typeparam name="T">The struct type.</typeparam>
    /// <param name="structure">The struct to check.</param>
    /// <returns>true if the struct is equal to its default value; false otherwise.</returns>
    public static bool IsDefaultStruct<T>(T structure) where T : struct
    {
        return structure.Equals(default(T));
    }
}
