// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using LPDFkit.InteropServices.ErrorHandling;
using LPDFNM = LPDFkit.InteropServices.NativeMethods.NativeMethods;
using LPDFkit.InteropServices.SafeHandles;

namespace LPDFkit.InteropServices.Wrappers;

/// <summary>
/// Managed wrapper for bitmap data from rendering operations
/// </summary>
public sealed class LPDFBitmap : IDisposable
{
    private LPDFBitmapHandle _handle;
    private readonly LPDFRenderer _renderer;
    private bool _disposed = false;

    internal LPDFBitmap(LPDFBitmapHandle handle, LPDFRenderer renderer)
    {
        _handle = handle ?? throw new ArgumentNullException(nameof(handle));
        _renderer = renderer ?? throw new ArgumentNullException(nameof(renderer));
    }

    /// <summary>
    /// Gets the native bitmap handle (for internal use)
    /// </summary>
    public LPDFBitmapHandle Handle
    {
        get
        {
            EnsureNotDisposed();
            return _handle;
        }
    }

    /// <summary>
    /// Gets bitmap width in pixels
    /// </summary>
    public int Width
    {
        get
        {
            EnsureNotDisposed();
            GetData(out _, out int width, out _, out _);
            return width;
        }
    }

    /// <summary>
    /// Gets bitmap height in pixels
    /// </summary>
    public int Height
    {
        get
        {
            EnsureNotDisposed();
            GetData(out _, out _, out int height, out _);
            return height;
        }
    }

    /// <summary>
    /// Gets bitmap stride (row width in bytes)
    /// </summary>
    public int Stride
    {
        get
        {
            EnsureNotDisposed();
            GetData(out _, out _, out _, out int stride);
            return stride;
        }
    }

    /// <summary>
    /// Gets bitmap pixel data in BGRA format
    /// </summary>
    /// <returns>Pixel data array</returns>
    public byte[] GetData()
    {
        EnsureNotDisposed();
        GetData(out IntPtr dataPtr, out int width, out int height, out int stride);

        if (dataPtr == IntPtr.Zero)
            return Array.Empty<byte>();

        int dataSize = stride * height;
        byte[] data = new byte[dataSize];

        unsafe
        {
            byte* src = (byte*)dataPtr;
            fixed (byte* dst = data)
            {
                System.Buffer.MemoryCopy(src, dst, dataSize, dataSize);
            }
        }

        return data;
    }

    /// <summary>
    /// Copies bitmap data to a pre-allocated buffer
    /// </summary>
    /// <param name="buffer">Destination buffer</param>
    /// <param name="bufferSize">Buffer size in bytes</param>
    public void CopyDataTo(byte[] buffer, int bufferSize)
    {
        EnsureNotDisposed();
        if (buffer == null) throw new ArgumentNullException(nameof(buffer));
        if (bufferSize < 0) throw new ArgumentOutOfRangeException(nameof(bufferSize));

        GetData(out IntPtr dataPtr, out int width, out int height, out int stride);

        if (dataPtr == IntPtr.Zero)
            return;

        int dataSize = stride * height;
        if (bufferSize < dataSize)
            throw new LPDFArgumentException("Buffer is too small to hold bitmap data", nameof(bufferSize));

        unsafe
        {
            byte* src = (byte*)dataPtr;
            fixed (byte* dst = buffer)
            {
                System.Buffer.MemoryCopy(src, dst, bufferSize, dataSize);
            }
        }
    }

    /// <summary>
    /// Gets a read-only span over the bitmap pixel data
    /// </summary>
    /// <returns>ReadOnlySpan of pixel data in BGRA format</returns>
    public ReadOnlySpan<byte> GetDataSpan()
    {
        EnsureNotDisposed();
        GetData(out IntPtr dataPtr, out int width, out int height, out int stride);

        if (dataPtr == IntPtr.Zero)
            return ReadOnlySpan<byte>.Empty;

        unsafe
        {
            return new ReadOnlySpan<byte>(dataPtr.ToPointer(), stride * height);
        }
    }

    private void GetData(out IntPtr dataPtr, out int width, out int height, out int stride)
    {
        ErrorMapper.CheckSuccess(
            LPDFNM.LPDF_Bitmap_GetData(_handle.DangerousGetHandle(), out dataPtr, out width, out height, out stride),
            "LPDF_Bitmap_GetData");
    }

    private void EnsureNotDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(LPDFBitmap));
    }

    public void Dispose()
    {
        if (_disposed) return;

        _handle.Dispose();
        _disposed = true;
    }
}