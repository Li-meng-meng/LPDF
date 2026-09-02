// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using Microsoft.Win32.SafeHandles;

namespace LPDFkit.InteropServices.SafeHandles;

/// <summary>
/// Base class for all FPDF native handles. Provides common resource management
/// and error handling for PDFium native resources following M0.2 contract.
/// All handles are caller-owned and must be explicitly released.
/// </summary>
public abstract class FpdfSafeHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    /// <summary>
    /// Initializes a new instance of the FpdfSafeHandle class.
    /// The handle is initially invalid (zero) until set by native code.
    /// </summary>
    protected FpdfSafeHandle() : base(true)
    {
    }

    /// <summary>
    /// Initializes a new instance of the FpdfSafeHandle class with a specific handle value.
    /// </summary>
    /// <param name="handle">The native handle value to wrap.</param>
    protected FpdfSafeHandle(IntPtr handle) : base(true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Gets the raw handle pointer for native interop calls.
    /// Use with caution - this bypasses SafeHandle protections.
    /// </summary>
    /// <returns>The raw native handle pointer.</returns>
    public new IntPtr DangerousGetHandle() => handle;

    /// <summary>
    /// When overridden in a derived class, executes the code required to free the handle.
    /// </summary>
    /// <returns>true if the handle is released successfully; otherwise, in the event of a catastrophic failure, false.</returns>
    protected abstract override bool ReleaseHandle();
}

/// <summary>
/// Handle wrapper for FPDF_DOCUMENT type. Represents a PDF document handle.
/// Lifecycle: caller-owned, released via FPDF_CloseDocument.
/// </summary>
public sealed class FpdfDocumentHandle : FpdfSafeHandle
{
    /// <summary>
    /// Initializes a new instance of the FpdfDocumentHandle class.
    /// The handle is initially invalid (zero) until set by native code.
    /// </summary>
    public FpdfDocumentHandle() : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the FpdfDocumentHandle class with a specific handle value.
    /// </summary>
    /// <param name="handle">The native FPDF_DOCUMENT handle to wrap.</param>
    public FpdfDocumentHandle(IntPtr handle) : base(handle)
    {
    }

    /// <summary>
    /// Releases the native document handle by calling FPDF_CloseDocument.
    /// </summary>
    /// <returns>true if the handle is released successfully; false on catastrophic failure.</returns>
    protected override bool ReleaseHandle()
    {
        // FPDF_CloseDocument is safe to call with null/invalid handles
        LPDFkit.InteropServices.NativeMethods.NativeMethods.FPDF_CloseDocument(handle);
        return true;
    }
}

/// <summary>
/// Handle wrapper for FPDF_PAGE type. Represents a PDF page handle.
/// Lifecycle: caller-owned, released via FPDF_ClosePage.
/// Must be released before the parent document is closed.
/// </summary>
public sealed class FpdfPageHandle : FpdfSafeHandle
{
    private FpdfDocumentHandle? _documentHandle;

    /// <summary>
    /// Initializes a new instance of the FpdfPageHandle class.
    /// The handle is initially invalid (zero) until set by native code.
    /// </summary>
    public FpdfPageHandle() : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the FpdfPageHandle class with a specific handle value.
    /// </summary>
    /// <param name="handle">The native FPDF_PAGE handle to wrap.</param>
    public FpdfPageHandle(IntPtr handle) : base(handle)
    {
    }

    /// <summary>
    /// Initializes a new instance of the FpdfPageHandle class with document tracking.
    /// </summary>
    /// <param name="handle">The native FPDF_PAGE handle to wrap.</param>
    /// <param name="documentHandle">The parent document handle for lifecycle tracking.</param>
    public FpdfPageHandle(IntPtr handle, FpdfDocumentHandle documentHandle) : base(handle)
    {
        _documentHandle = documentHandle ?? throw new ArgumentNullException(nameof(documentHandle));
    }

    /// <summary>
    /// Releases the native page handle by calling FPDF_ClosePage.
    /// </summary>
    /// <returns>true if the handle is released successfully; false on catastrophic failure.</returns>
    protected override bool ReleaseHandle()
    {
        // FPDF_ClosePage is safe to call with null/invalid handles
        LPDFkit.InteropServices.NativeMethods.NativeMethods.FPDF_ClosePage(handle);
        return true;
    }
}

/// <summary>
/// Handle wrapper for FPDF_ANNOTATION type. Represents a PDF annotation handle.
/// Lifecycle: library-owned (valid during parent page lifetime), handle closed via FPDFPage_CloseAnnot.
/// The annotation itself persists until the page is modified or closed.
/// </summary>
public sealed class FpdfAnnotationHandle : FpdfSafeHandle
{
    private FpdfPageHandle? _pageHandle;

    /// <summary>
    /// Initializes a new instance of the FpdfAnnotationHandle class.
    /// The handle is initially invalid (zero) until set by native code.
    /// </summary>
    public FpdfAnnotationHandle() : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the FpdfAnnotationHandle class with a specific handle value.
    /// </summary>
    /// <param name="handle">The native FPDF_ANNOTATION handle to wrap.</param>
    public FpdfAnnotationHandle(IntPtr handle) : base(handle)
    {
    }

    /// <summary>
    /// Initializes a new instance of the FpdfAnnotationHandle class with page tracking.
    /// </summary>
    /// <param name="handle">The native FPDF_ANNOTATION handle to wrap.</param>
    /// <param name="pageHandle">The parent page handle for lifecycle tracking.</param>
    public FpdfAnnotationHandle(IntPtr handle, FpdfPageHandle pageHandle) : base(handle)
    {
        _pageHandle = pageHandle ?? throw new ArgumentNullException(nameof(pageHandle));
    }

    /// <summary>
    /// Releases the annotation handle by calling FPDFPage_CloseAnnot.
    /// Note: This only closes the handle, it does not destroy the annotation itself.
    /// </summary>
    /// <returns>true if the handle is released successfully; false on catastrophic failure.</returns>
    protected override bool ReleaseHandle()
    {
        // FPDFPage_CloseAnnot closes the handle but not the annotation object
        LPDFkit.InteropServices.NativeMethods.NativeMethods.FPDFPage_CloseAnnot(handle);
        return true;
    }
}

/// <summary>
/// Handle wrapper for FPDF_TEXTPAGE type. Represents a text page handle for text extraction.
/// Lifecycle: caller-owned, released via FPDFText_ClosePage.
/// Must be released before the parent page is closed.
/// </summary>
public sealed class FpdfTextPageHandle : FpdfSafeHandle
{
    private FpdfPageHandle? _pageHandle;

    /// <summary>
    /// Initializes a new instance of the FpdfTextPageHandle class.
    /// The handle is initially invalid (zero) until set by native code.
    /// </summary>
    public FpdfTextPageHandle() : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the FpdfTextPageHandle class with a specific handle value.
    /// </summary>
    /// <param name="handle">The native FPDF_TEXTPAGE handle to wrap.</param>
    public FpdfTextPageHandle(IntPtr handle) : base(handle)
    {
    }

    /// <summary>
    /// Initializes a new instance of the FpdfTextPageHandle class with page tracking.
    /// </summary>
    /// <param name="handle">The native FPDF_TEXTPAGE handle to wrap.</param>
    /// <param name="pageHandle">The parent page handle for lifecycle tracking.</param>
    public FpdfTextPageHandle(IntPtr handle, FpdfPageHandle pageHandle) : base(handle)
    {
        _pageHandle = pageHandle ?? throw new ArgumentNullException(nameof(pageHandle));
    }

    /// <summary>
    /// Releases the native text page handle by calling FPDFText_ClosePage.
    /// </summary>
    /// <returns>true if the handle is released successfully; false on catastrophic failure.</returns>
    protected override bool ReleaseHandle()
    {
        // FPDFText_ClosePage is safe to call with null/invalid handles
        LPDFkit.InteropServices.NativeMethods.NativeMethods.FPDFText_ClosePage(handle);
        return true;
    }
}

/// <summary>
/// Handle wrapper for FPDF_BITMAP type. Represents a bitmap handle for rendering.
/// Lifecycle: caller-owned, released via FPDFBitmap_Destroy.
/// The bitmap buffer is only valid until the bitmap is destroyed.
/// </summary>
public sealed class FpdfBitmapHandle : FpdfSafeHandle
{
    /// <summary>
    /// Initializes a new instance of the FpdfBitmapHandle class.
    /// The handle is initially invalid (zero) until set by native code.
    /// </summary>
    public FpdfBitmapHandle() : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the FpdfBitmapHandle class with a specific handle value.
    /// </summary>
    /// <param name="handle">The native FPDF_BITMAP handle to wrap.</param>
    public FpdfBitmapHandle(IntPtr handle) : base(handle)
    {
    }

    /// <summary>
    /// Releases the native bitmap handle by calling FPDFBitmap_Destroy.
    /// This invalidates any buffer pointers obtained from this bitmap.
    /// </summary>
    /// <returns>true if the handle is released successfully; false on catastrophic failure.</returns>
    protected override bool ReleaseHandle()
    {
        // FPDFBitmap_Destroy is safe to call with null/invalid handles
        LPDFkit.InteropServices.NativeMethods.NativeMethods.FPDFBitmap_Destroy(handle);
        return true;
    }

    /// <summary>
    /// Gets a pointer to the bitmap buffer data.
    /// The pointer is only valid until this bitmap handle is destroyed.
    /// </summary>
    /// <returns>Pointer to the bitmap buffer, or IntPtr.Zero if invalid.</returns>
    public IntPtr GetBuffer()
    {
        return IsInvalid ? IntPtr.Zero :
            LPDFkit.InteropServices.NativeMethods.NativeMethods.FPDFBitmap_GetBuffer(handle);
    }

    /// <summary>
    /// Gets the stride (bytes per scan line) of the bitmap.
    /// </summary>
    /// <returns>The stride in bytes, or 0 if invalid.</returns>
    public int GetStride()
    {
        return IsInvalid ? 0 :
            LPDFkit.InteropServices.NativeMethods.NativeMethods.FPDFBitmap_GetStride(handle);
    }

    /// <summary>
    /// Gets the width of the bitmap in pixels.
    /// </summary>
    /// <returns>The width in pixels, or 0 if invalid.</returns>
    public int GetWidth()
    {
        return IsInvalid ? 0 :
            LPDFkit.InteropServices.NativeMethods.NativeMethods.FPDFBitmap_GetWidth(handle);
    }

    /// <summary>
    /// Gets the height of the bitmap in pixels.
    /// </summary>
    /// <returns>The height in pixels, or 0 if invalid.</returns>
    public int GetHeight()
    {
        return IsInvalid ? 0 :
            LPDFkit.InteropServices.NativeMethods.NativeMethods.FPDFBitmap_GetHeight(handle);
    }
}

/// <summary>
/// Handle wrapper for FPDF_SCHHANDLE type. Represents a text search handle.
/// Lifecycle: caller-owned, released via FPDFText_FindClose.
/// Must be released before the parent text page is closed.
/// </summary>
public sealed class FpdfSearchHandle : FpdfSafeHandle
{
    private FpdfTextPageHandle? _textPageHandle;

    /// <summary>
    /// Initializes a new instance of the FpdfSearchHandle class.
    /// The handle is initially invalid (zero) until set by native code.
    /// </summary>
    public FpdfSearchHandle() : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the FpdfSearchHandle class with a specific handle value.
    /// </summary>
    /// <param name="handle">The native FPDF_SCHHANDLE handle to wrap.</param>
    public FpdfSearchHandle(IntPtr handle) : base(handle)
    {
    }

    /// <summary>
    /// Initializes a new instance of the FpdfSearchHandle class with text page tracking.
    /// </summary>
    /// <param name="handle">The native FPDF_SCHHANDLE handle to wrap.</param>
    /// <param name="textPageHandle">The parent text page handle for lifecycle tracking.</param>
    public FpdfSearchHandle(IntPtr handle, FpdfTextPageHandle textPageHandle) : base(handle)
    {
        _textPageHandle = textPageHandle ?? throw new ArgumentNullException(nameof(textPageHandle));
    }

    /// <summary>
    /// Releases the native search handle by calling FPDFText_FindClose.
    /// </summary>
    /// <returns>true if the handle is released successfully; false on catastrophic failure.</returns>
    protected override bool ReleaseHandle()
    {
        // FPDFText_FindClose is safe to call with null/invalid handles
        LPDFkit.InteropServices.NativeMethods.NativeMethods.FPDFText_FindClose(handle);
        return true;
    }
}

/// <summary>
/// Handle wrapper for FPDF_FORMHANDLE type. Represents a form fill environment handle.
/// Lifecycle: caller-owned, released via FPDFDOC_ExitFormFillEnvironment.
/// Must be released before the parent document is closed.
/// </summary>
public sealed class FpdfFormHandle : FpdfSafeHandle
{
    private FpdfDocumentHandle? _documentHandle;

    /// <summary>
    /// Initializes a new instance of the FpdfFormHandle class.
    /// The handle is initially invalid (zero) until set by native code.
    /// </summary>
    public FpdfFormHandle() : base()
    {
    }

    /// <summary>
    /// Initializes a new instance of the FpdfFormHandle class with a specific handle value.
    /// </summary>
    /// <param name="handle">The native FPDF_FORMHANDLE handle to wrap.</param>
    public FpdfFormHandle(IntPtr handle) : base(handle)
    {
    }

    /// <summary>
    /// Initializes a new instance of the FpdfFormHandle class with document tracking.
    /// </summary>
    /// <param name="handle">The native FPDF_FORMHANDLE handle to wrap.</param>
    /// <param name="documentHandle">The parent document handle for lifecycle tracking.</param>
    public FpdfFormHandle(IntPtr handle, FpdfDocumentHandle documentHandle) : base(handle)
    {
        _documentHandle = documentHandle ?? throw new ArgumentNullException(nameof(documentHandle));
    }

    /// <summary>
    /// Releases the native form handle by calling FPDFDOC_ExitFormFillEnvironment.
    /// </summary>
    /// <returns>true if the handle is released successfully; false on catastrophic failure.</returns>
    protected override bool ReleaseHandle()
    {
        // FPDFDOC_ExitFormFillEnvironment is safe to call with null/invalid handles
        LPDFkit.InteropServices.NativeMethods.NativeMethods.FPDFDOC_ExitFormFillEnvironment(handle);
        return true;
    }
}
