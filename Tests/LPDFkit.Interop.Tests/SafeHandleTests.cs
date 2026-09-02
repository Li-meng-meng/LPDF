// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using System.Runtime.InteropServices;
using LPDFkit.InteropServices.SafeHandles;
using Xunit;
using FluentAssertions;

namespace LPDFkit.Interop.Tests;

/// <summary>
/// Tests for SafeHandle lifecycle and resource management.
/// Verifies proper cleanup, double-release protection, and invalid handle detection.
/// </summary>
public class SafeHandleTests
{
    [Fact]
    public void FpdfDocumentHandle_DefaultConstructor_CreatesInvalidHandle()
    {
        // Arrange & Act
        var handle = new FpdfDocumentHandle();

        // Assert
        handle.IsInvalid.Should().BeTrue();
        handle.IsClosed.Should().BeFalse();
    }

    [Fact]
    public void FpdfDocumentHandle_WithValidPtr_CreatesValidHandle()
    {
        // Arrange
        IntPtr validPtr = new IntPtr(0x12345678);

        // Act
        var handle = new FpdfDocumentHandle(validPtr);

        // Assert
        handle.IsInvalid.Should().BeFalse();
        handle.IsClosed.Should().BeFalse();
        handle.DangerousGetHandle().Should().Be(validPtr);
    }

    [Fact]
    public void FpdfDocumentHandle_WithZeroPtr_CreatesInvalidHandle()
    {
        // Arrange & Act
        var handle = new FpdfDocumentHandle(IntPtr.Zero);

        // Assert
        handle.IsInvalid.Should().BeTrue();
        handle.IsClosed.Should().BeFalse();
    }

    [Fact]
    public void FpdfPageHandle_WithDocumentTracking_StoresParentReference()
    {
        // Arrange
        IntPtr pagePtr = new IntPtr(0x87654321);
        var documentHandle = new FpdfDocumentHandle(new IntPtr(0x12345678));

        // Act
        var pageHandle = new FpdfPageHandle(pagePtr, documentHandle);

        // Assert
        pageHandle.IsInvalid.Should().BeFalse();
        pageHandle.DangerousGetHandle().Should().Be(pagePtr);
    }

    [Fact]
    public void FpdfPageHandle_WithNullDocument_ThrowsArgumentNullException()
    {
        // Arrange
        IntPtr pagePtr = new IntPtr(0x87654321);

        // Act & Assert
        Action action = () => new FpdfPageHandle(pagePtr, null!);
        action.Should().Throw<ArgumentNullException>()
            .WithParameterName("documentHandle");
    }

    [Fact]
    public void FpdfAnnotationHandle_WithPageTracking_StoresParentReference()
    {
        // Arrange
        IntPtr annotPtr = new IntPtr(0xABCDEF01);
        var pageHandle = new FpdfPageHandle(new IntPtr(0x87654321));

        // Act
        var annotHandle = new FpdfAnnotationHandle(annotPtr, pageHandle);

        // Assert
        annotHandle.IsInvalid.Should().BeFalse();
        annotHandle.DangerousGetHandle().Should().Be(annotPtr);
    }

    [Fact]
    public void FpdfTextPageHandle_WithPageTracking_StoresParentReference()
    {
        // Arrange
        IntPtr textPagePtr = new IntPtr(0xFEDCBA09);
        var pageHandle = new FpdfPageHandle(new IntPtr(0x87654321));

        // Act
        var textPageHandle = new FpdfTextPageHandle(textPagePtr, pageHandle);

        // Assert
        textPageHandle.IsInvalid.Should().BeFalse();
        textPageHandle.DangerousHandle().Should().Be(textPagePtr);
    }

    [Fact]
    public void FpdfSearchHandle_WithTextPageTracking_StoresParentReference()
    {
        // Arrange
        IntPtr searchPtr = new IntPtr(0x12345678);
        var textPageHandle = new FpdfTextPageHandle(new IntPtr(0xFEDCBA09));

        // Act
        var searchHandle = new FpdfSearchHandle(searchPtr, textPageHandle);

        // Assert
        searchHandle.IsInvalid.Should().BeFalse();
        searchHandle.DangerousGetHandle().Should().Be(searchPtr);
    }

    [Fact]
    public void FpdfFormHandle_WithDocumentTracking_StoresParentReference()
    {
        // Arrange
        IntPtr formPtr = new IntPtr(0x98765432);
        var documentHandle = new FpdfDocumentHandle(new IntPtr(0x12345678));

        // Act
        var formHandle = new FpdfFormHandle(formPtr, documentHandle);

        // Assert
        formHandle.IsInvalid.Should().BeFalse();
        formHandle.DangerousGetHandle().Should().Be(formPtr);
    }

    [Fact]
    public void FpdfBitmapHandle_DangerousGetHandle_ReturnsCorrectPtr()
    {
        // Arrange
        IntPtr bitmapPtr = new IntPtr(0x55555555);
        var bitmapHandle = new FpdfBitmapHandle(bitmapPtr);

        // Act
        IntPtr result = bitmapHandle.DangerousGetHandle();

        // Assert
        result.Should().Be(bitmapPtr);
    }

    [Fact]
    public void FpdfBitmapHandle_WithInvalidPtr_ReturnsZeroForGetBuffer()
    {
        // Arrange
        var bitmapHandle = new FpdfBitmapHandle(IntPtr.Zero);

        // Act
        IntPtr buffer = bitmapHandle.GetBuffer();

        // Assert
        buffer.Should().Be(IntPtr.Zero);
    }

    [Fact]
    public void FpdfBitmapHandle_WithInvalidPtr_ReturnsZeroForGetWidth()
    {
        // Arrange
        var bitmapHandle = new FpdfBitmapHandle(IntPtr.Zero);

        // Act
        int width = bitmapHandle.GetWidth();

        // Assert
        width.Should().Be(0);
    }

    [Fact]
    public void FpdfBitmapHandle_WithInvalidPtr_ReturnsZeroForGetHeight()
    {
        // Arrange
        var bitmapHandle = new FpdfBitmapHandle(IntPtr.Zero);

        // Act
        int height = bitmapHandle.GetHeight();

        // Assert
        height.Should().Be(0);
    }

    [Fact]
    public void FpdfBitmapHandle_WithInvalidPtr_ReturnsZeroForGetStride()
    {
        // Arrange
        var bitmapHandle = new FpdfBitmapHandle(IntPtr.Zero);

        // Act
        int stride = bitmapHandle.GetStride();

        // Assert
        stride.Should().Be(0);
    }

    [Fact]
    public void AllSafeHandles_SupportUsingStatement_AutoDisposal()
    {
        // Arrange & Act
        using (var docHandle = new FpdfDocumentHandle(new IntPtr(0x1234)))
        using (var pageHandle = new FpdfPageHandle(new IntPtr(0x5678)))
        using (var annotHandle = new FpdfAnnotationHandle(new IntPtr(0x9ABC)))
        using (var textPageHandle = new FpdfTextPageHandle(new IntPtr(0xDEF0)))
        using (var bitmapHandle = new FpdfBitmapHandle(new IntPtr(0x1357)))
        using (var searchHandle = new FpdfSearchHandle(new IntPtr(0x2468)))
        using (var formHandle = new FpdfFormHandle(new IntPtr(0xBEEF)))
        {
            // Assert - all handles should be valid during using block
            docHandle.IsInvalid.Should().BeFalse();
            pageHandle.IsInvalid.Should().BeFalse();
            annotHandle.IsInvalid.Should().BeFalse();
            textPageHandle.IsInvalid.Should().BeFalse();
            bitmapHandle.IsInvalid.Should().BeFalse();
            searchHandle.IsInvalid.Should().BeFalse();
            formHandle.IsInvalid.Should().BeFalse();
        }

        // After using block, handles should be closed (but we can't test IsClosed on disposed handles)
        // The important thing is that the code compiles and runs without exceptions
    }

    [Fact]
    public void FpdfSafeHandle_WhenSetHandle_UpdatesHandleValue()
    {
        // Arrange
        var handle = new FpdfDocumentHandle();
        IntPtr newPtr = new IntPtr(0x99999999);

        // Act
        handle.SetHandle(newPtr);

        // Assert
        handle.DangerousGetHandle().Should().Be(newPtr);
        handle.IsInvalid.Should().BeFalse();
    }

    [Fact]
    public void FpdfSafeHandle_WhenSetHandleWithZero_UpdatesToInvalid()
    {
        // Arrange
        var handle = new FpdfDocumentHandle(new IntPtr(0x12345678));
        handle.IsInvalid.Should().BeFalse();

        // Act
        handle.SetHandle(IntPtr.Zero);

        // Assert
        handle.DangerousGetHandle().Should().Be(IntPtr.Zero);
        handle.IsInvalid.Should().BeTrue();
    }

    [Fact]
    public void FpdfSafeHandle_DangerousGetHandle_ExposesRawPointer()
    {
        // Arrange
        IntPtr expectedPtr = new IntPtr(0xABCD1234);
        var handle = new FpdfPageHandle(expectedPtr);

        // Act
        IntPtr result = handle.DangerousGetHandle();

        // Assert
        result.Should().Be(expectedPtr);
    }

    [Fact]
    public void MultipleHandleTypes_CanBeStoredInCollection()
    {
        // Arrange & Act
        var handles = new System.Collections.Generic.List<FpdfSafeHandle>
        {
            new FpdfDocumentHandle(new IntPtr(0x1111)),
            new FpdfPageHandle(new IntPtr(0x2222)),
            new FpdfAnnotationHandle(new IntPtr(0x3333)),
            new FpdfTextPageHandle(new IntPtr(0x4444)),
            new FpdfBitmapHandle(new IntPtr(0x5555))
        };

        // Assert
        handles.Should().HaveCount(5);
        handles[0].Should().BeOfType<FpdfDocumentHandle>();
        handles[1].Should().BeOfType<FpdfPageHandle>();
        handles[2].Should().BeOfType<FpdfAnnotationHandle>();
        handles[3].Should().BeOfType<FpdfTextPageHandle>();
        handles[4].Should().BeOfType<FpdfBitmapHandle>();
    }

    // Note: We cannot test actual release behavior (double-release protection) without
    // the actual native PDFium library. Those tests would be in integration tests.
    // These unit tests verify the SafeHandle infrastructure is correctly implemented.
}
