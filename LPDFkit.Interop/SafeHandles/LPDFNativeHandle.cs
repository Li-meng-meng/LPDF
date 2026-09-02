// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using Microsoft.Win32.SafeHandles;
using static LPDFkit.InteropServices.NativeMethods.NativeMethods;

namespace LPDFkit.InteropServices.SafeHandles;

/// <summary>
/// Base class for all LPDF native handles. Provides common resource management
/// and error handling for native resources.
/// </summary>
public abstract class LPDFNativeHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    protected LPDFNativeHandle() : base(true)
    {
    }

    protected LPDFNativeHandle(IntPtr handle) : base(true)
    {
        SetHandle(handle);
    }

    /// <summary>
    /// Gets the raw handle pointer for native interop calls
    /// </summary>
    public new IntPtr DangerousGetHandle() => handle;
}

/// <summary>
/// Handle wrapper for LPDF_DOCUMENT
/// </summary>
public sealed class LPDFDocumentHandle : LPDFNativeHandle
{
    public LPDFDocumentHandle() : base()
    {
    }

    public LPDFDocumentHandle(IntPtr handle) : base(handle)
    {
    }

    protected override bool ReleaseHandle()
    {
        LPDF_Document_Close(handle);
        return true;
    }
}

/// <summary>
/// Handle wrapper for LPDF_PAGE
/// </summary>
public sealed class LPDFPageHandle : LPDFNativeHandle
{
    public LPDFPageHandle() : base()
    {
    }

    public LPDFPageHandle(IntPtr handle) : base(handle)
    {
    }

    protected override bool ReleaseHandle()
    {
        LPDF_Page_Close(handle);
        return true;
    }
}

/// <summary>
/// Handle wrapper for LPDF_ANNOTATION
/// </summary>
public sealed class LPDFAnnotationHandle : LPDFNativeHandle
{
    public LPDFAnnotationHandle() : base()
    {
    }

    public LPDFAnnotationHandle(IntPtr handle) : base(handle)
    {
    }

    protected override bool ReleaseHandle()
    {
        LPDF_Annot_Close(handle);
        return true;
    }
}

/// <summary>
/// Handle wrapper for LPDF_TEXTPAGE
/// </summary>
public sealed class LPDFTextPageHandle : LPDFNativeHandle
{
    public LPDFTextPageHandle() : base()
    {
    }

    public LPDFTextPageHandle(IntPtr handle) : base(handle)
    {
    }

    protected override bool ReleaseHandle()
    {
        LPDF_TextPage_Close(handle);
        return true;
    }
}

/// <summary>
/// Handle wrapper for LPDF_SEARCH
/// </summary>
public sealed class LPDFSearchHandle : LPDFNativeHandle
{
    public LPDFSearchHandle() : base()
    {
    }

    public LPDFSearchHandle(IntPtr handle) : base(handle)
    {
    }

    protected override bool ReleaseHandle()
    {
        LPDF_TextPage_SearchClose(handle);
        return true;
    }
}

/// <summary>
/// Handle wrapper for LPDF_RENDERER
/// </summary>
public sealed class LPDFRendererHandle : LPDFNativeHandle
{
    public LPDFRendererHandle() : base()
    {
    }

    public LPDFRendererHandle(IntPtr handle) : base(handle)
    {
    }

    protected override bool ReleaseHandle()
    {
        LPDF_Renderer_Destroy(handle);
        return true;
    }
}

/// <summary>
/// Handle wrapper for LPDF_BITMAP
/// </summary>
public sealed class LPDFBitmapHandle : LPDFNativeHandle
{
    public LPDFBitmapHandle() : base()
    {
    }

    public LPDFBitmapHandle(IntPtr handle) : base(handle)
    {
    }

    protected override bool ReleaseHandle()
    {
        LPDF_Bitmap_Destroy(handle);
        return true;
    }
}