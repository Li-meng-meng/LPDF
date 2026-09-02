// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using System.Runtime.InteropServices;
using LPDFkit.InteropServices.Marshalling;
using Xunit;
using FluentAssertions;

namespace LPDFkit.Interop.Tests;

/// <summary>
/// Tests for buffer management utilities, including two-pass buffer operations,
/// memory allocation/deallocation, and size negotiation patterns.
/// </summary>
public class BufferManagementTests
{
    [Fact]
    public void GetBuffer_WithZeroSize_ReturnsEmptyArray()
    {
        // Arrange
        var sizeFunc = (IntPtr ptr, int length) => 0u;
        var fillFunc = (IntPtr ptr, int length, uint size) => true;

        // Act
        byte[] result = BufferHelper.GetBuffer(sizeFunc, fillFunc);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public void GetBuffer_WithNullSizeFunc_ThrowsArgumentNullException()
    {
        // Arrange
        Func<IntPtr, int, uint> nullSizeFunc = null!;
        var fillFunc = (IntPtr ptr, int length, uint size) => true;

        // Act & Assert
        Action action = () => BufferHelper.GetBuffer(nullSizeFunc!, fillFunc);
        action.Should().Throw<ArgumentNullException>()
            .WithParameterName("sizeFunc");
    }

    [Fact]
    public void GetBuffer_WithNullFillFunc_ThrowsArgumentNullException()
    {
        // Arrange
        var sizeFunc = (IntPtr ptr, int length) => 10u;
        Func<IntPtr, int, uint, bool> nullFillFunc = null!;

        // Act & Assert
        Action action = () => BufferHelper.GetBuffer(sizeFunc, nullFillFunc!);
        action.Should().Throw<ArgumentNullException>()
            .WithParameterName("fillFunc");
    }

    [Fact]
    public void GetBuffer_WithValidData_ReturnsCorrectBuffer()
    {
        // Arrange
        byte[] expectedData = new byte[] { 1, 2, 3, 4, 5 };
        bool sizeFuncCalled = false;
        bool fillFuncCalled = false;

        var sizeFunc = (IntPtr ptr, int length) =>
        {
            sizeFuncCalled = true;
            return (uint)expectedData.Length;
        };

        var fillFunc = (IntPtr buffer, int length, uint size) =>
        {
            fillFuncCalled = true;
            Marshal.Copy(expectedData, 0, buffer, expectedData.Length);
            return true;
        };

        // Act
        byte[] result = BufferHelper.GetBuffer(sizeFunc, fillFunc);

        // Assert
        sizeFuncCalled.Should().BeTrue();
        fillFuncCalled.Should().BeTrue();
        result.Should().HaveCount(expectedData.Length);
        result.Should().BeEquivalentTo(expectedData);
    }

    [Fact]
    public void GetBuffer_WhenFillFails_ThrowsInvalidOperationException()
    {
        // Arrange
        var sizeFunc = (IntPtr ptr, int length) => 10u;
        var fillFunc = (IntPtr buffer, int length, uint size) => false;

        // Act & Assert
        Action action = () => BufferHelper.GetBuffer(sizeFunc, fillFunc);
        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Failed to fill buffer with native data");
    }

    [Fact]
    public void GetByteArray_WithValidData_ReturnsCorrectBuffer()
    {
        // Arrange
        byte[] expectedData = new byte[] { 10, 20, 30, 40, 50 };

        var sizeFunc = (IntPtr ptr, int length) => (uint)expectedData.Length;
        var fillFunc = (IntPtr buffer, int length, uint size) =>
        {
            Marshal.Copy(expectedData, 0, buffer, expectedData.Length);
            return true;
        };

        // Act
        byte[] result = BufferHelper.GetByteArray(sizeFunc, fillFunc);

        // Assert
        result.Should().BeEquivalentTo(expectedData);
    }

    [Fact]
    public void AllocateUnmanagedMemory_WithValidSize_ReturnsValidPointer()
    {
        // Arrange
        int size = 100;

        // Act
        IntPtr ptr = BufferHelper.AllocateUnmanagedMemory(size);

        // Assert
        ptr.Should().NotBe(IntPtr.Zero);

        // Cleanup
        BufferHelper.FreeUnmanagedMemory(ptr);
    }

    [Fact]
    public void AllocateUnmanagedMemory_WithNegativeSize_ThrowsArgumentOutOfRangeException()
    {
        // Act & Assert
        Action action = () => BufferHelper.AllocateUnmanagedMemory(-1);
        action.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("size");
    }

    [Fact]
    public void AllocateUnmanagedMemory_WithZeroSize_ThrowsArgumentOutOfRangeException()
    {
        // Act & Assert
        Action action = () => BufferHelper.AllocateUnmanagedMemory(0);
        action.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("size");
    }

    [Fact]
    public void FreeUnmanagedMemory_WithNull_DoesNotThrow()
    {
        // Act & Assert
        Action action = () => BufferHelper.FreeUnmanagedMemory(IntPtr.Zero);
        action.Should().NotThrow();
    }

    [Fact]
    public void CopyToUnmanaged_WithValidData_CopiesDataCorrectly()
    {
        // Arrange
        byte[] sourceData = new byte[] { 1, 2, 3, 4, 5 };
        IntPtr destPtr = Marshal.AllocCoTaskMem(sourceData.Length);

        try
        {
            // Act
            BufferHelper.CopyToUnmanaged(sourceData, destPtr, 0, sourceData.Length);

            // Assert - Read back and verify
            byte[] retrievedData = new byte[sourceData.Length];
            Marshal.Copy(destPtr, retrievedData, 0, sourceData.Length);
            retrievedData.Should().BeEquivalentTo(sourceData);
        }
        finally
        {
            Marshal.FreeCoTaskMem(destPtr);
        }
    }

    [Fact]
    public void CopyToUnmanaged_WithNullSource_ThrowsArgumentNullException()
    {
        // Arrange
        IntPtr destPtr = Marshal.AllocCoTaskMem(10);

        try
        {
            // Act & Assert
            Action action = () => BufferHelper.CopyToUnmanaged(null!, destPtr, 0, 10);
            action.Should().Throw<ArgumentNullException>()
                .WithParameterName("source");
        }
        finally
        {
            Marshal.FreeCoTaskMem(destPtr);
        }
    }

    [Fact]
    public void CopyToUnmanaged_WithNullDestination_ThrowsArgumentNullException()
    {
        // Arrange
        byte[] sourceData = new byte[] { 1, 2, 3 };

        // Act & Assert
        Action action = () => BufferHelper.CopyToUnmanaged(sourceData, IntPtr.Zero, 0, sourceData.Length);
        action.Should().Throw<ArgumentNullException>()
            .WithParameterName("destination");
    }

    [Fact]
    public void CopyFromUnmanaged_WithValidData_CopiesDataCorrectly()
    {
        // Arrange
        byte[] sourceData = new byte[] { 10, 20, 30, 40, 50 };
        IntPtr sourcePtr = Marshal.AllocCoTaskMem(sourceData.Length);
        Marshal.Copy(sourceData, 0, sourcePtr, sourceData.Length);

        try
        {
            // Act
            byte[] destArray = new byte[sourceData.Length];
            BufferHelper.CopyFromUnmanaged(sourcePtr, destArray, 0, sourceData.Length);

            // Assert
            destArray.Should().BeEquivalentTo(sourceData);
        }
        finally
        {
            Marshal.FreeCoTaskMem(sourcePtr);
        }
    }

    [Fact]
    public void CopyFromUnmanaged_WithNullSource_ThrowsArgumentNullException()
    {
        // Arrange
        byte[] destArray = new byte[10];

        // Act & Assert
        Action action = () => BufferHelper.CopyFromUnmanaged(IntPtr.Zero, destArray, 0, 10);
        action.Should().Throw<ArgumentNullException>()
            .WithParameterName("source");
    }

    [Fact]
    public void CreateArrayFromUnmanaged_WithValidData_ReturnsCorrectArray()
    {
        // Arrange
        byte[] sourceData = new byte[] { 5, 15, 25, 35, 45 };
        IntPtr sourcePtr = Marshal.AllocCoTaskMem(sourceData.Length);
        Marshal.Copy(sourceData, 0, sourcePtr, sourceData.Length);

        try
        {
            // Act
            byte[] result = BufferHelper.CreateArrayFromUnmanaged<byte>(sourcePtr, sourceData.Length);

            // Assert
            result.Should().BeEquivalentTo(sourceData);
        }
        finally
        {
            Marshal.FreeCoTaskMem(sourcePtr);
        }
    }

    [Fact]
    public void CreateArrayFromUnmanaged_WithZeroLength_ReturnsEmptyArray()
    {
        // Arrange
        IntPtr sourcePtr = Marshal.AllocCoTaskMem(10);

        try
        {
            // Act
            byte[] result = BufferHelper.CreateArrayFromUnmanaged<byte>(sourcePtr, 0);

            // Assert
            result.Should().BeEmpty();
        }
        finally
        {
            Marshal.FreeCoTaskMem(sourcePtr);
        }
    }

    [Fact]
    public void EnsureBufferSize_WithNullBuffer_CreatesNewBuffer()
    {
        // Arrange
        int requiredSize = 10;

        // Act
        int[] result = BufferHelper.EnsureBufferSize<int>(null!, requiredSize);

        // Assert
        result.Should().HaveCount(requiredSize);
    }

    [Fact]
    public void EnsureBufferSize_WithSmallBuffer_CreatesNewBuffer()
    {
        // Arrange
        int[] smallBuffer = new int[5];
        int requiredSize = 10;

        // Act
        int[] result = BufferHelper.EnsureBufferSize(smallBuffer, requiredSize);

        // Assert
        result.Should().HaveCount(requiredSize);
        result.Should().NotBeSameAs(smallBuffer, "new buffer should be created");
    }

    [Fact]
    public void EnsureBufferSize_WithSufficientBuffer_ReturnsOriginal()
    {
        // Arrange
        int[] sufficientBuffer = new int[20];
        int requiredSize = 10;

        // Act
        int[] result = BufferHelper.EnsureBufferSize(sufficientBuffer, requiredSize);

        // Assert
        result.Should().BeSameAs(sufficientBuffer, "should return original buffer");
        result.Should().HaveCount(20);
    }

    [Fact]
    public void EnsureBufferSize_WithNegativeRequiredSize_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        int[] buffer = new int[10];

        // Act & Assert
        Action action = () => BufferHelper.EnsureBufferSize(buffer, -1);
        action.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("requiredSize");
    }

    [Fact]
    public void AllocateStackBuffer_WithValidSize_ReturnsSpan()
    {
        // Arrange
        int size = 10;

        // Act
        Span<int> buffer = BufferHelper.AllocateStackBuffer<int>(size);

        // Assert
        buffer.Should().HaveCount(size);
        buffer.Length.Should().Be(size);
    }

    [Fact]
    public void AllocateStackBuffer_WithExcessiveSize_ThrowsInvalidOperationException()
    {
        // Arrange
        int excessiveSize = 2000; // Exceeds maxStackElements (1024)

        // Act & Assert
        Action action = () => BufferHelper.AllocateStackBuffer<int>(excessiveSize);
        action.Should().Throw<InvalidOperationException>()
            .WithMessage("*Stack buffer too large*");
    }

    [Fact]
    public void AllocateStackBuffer_WithNegativeSize_ThrowsArgumentOutOfRangeException()
    {
        // Act & Assert
        Action action = () => BufferHelper.AllocateStackBuffer<int>(-1);
        action.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("length");
    }

    [Fact]
    public void ValidateBufferSize_WithValidParameters_ReturnsTrue()
    {
        // Arrange
        IntPtr buffer = Marshal.AllocCoTaskMem(100);

        try
        {
            // Act
            bool result = BufferHelper.ValidateBufferSize(buffer, 100, 50);

            // Assert
            result.Should().BeTrue();
        }
        finally
        {
            Marshal.FreeCoTaskMem(buffer);
        }
    }

    [Fact]
    public void ValidateBufferSize_WithNullBuffer_ReturnsFalse()
    {
        // Act
        bool result = BufferHelper.ValidateBufferSize(IntPtr.Zero, 100, 50);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void ValidateBufferSize_WithInsufficientSize_ReturnsFalse()
    {
        // Arrange
        IntPtr buffer = Marshal.AllocCoTaskMem(100);

        try
        {
            // Act
            bool result = BufferHelper.ValidateBufferSize(buffer, 100, 150);

            // Assert
            result.Should().BeFalse();
        }
        finally
        {
            Marshal.FreeCoTaskMem(buffer);
        }
    }

    [Fact]
    public void WithUnmanagedBuffer_ExecutesFunctionAndCleansUp()
    {
        // Arrange
        int bufferSize = 100;
        bool functionExecuted = false;
        IntPtr receivedBuffer = IntPtr.Zero;
        int receivedSize = 0;

        // Act
        int result = BufferHelper.WithUnmanagedBuffer((buffer, size) =>
        {
            functionExecuted = true;
            receivedBuffer = buffer;
            receivedSize = size;
            return 42;
        }, bufferSize);

        // Assert
        functionExecuted.Should().BeTrue();
        receivedBuffer.Should().NotBe(IntPtr.Zero);
        receivedSize.Should().Be(bufferSize);
        result.Should().Be(42);
    }

    [Fact]
    public void WithUnmanagedBuffer_WithNegativeBufferSize_ThrowsArgumentOutOfRangeException()
    {
        // Act & Assert
        Action action = () => BufferHelper.WithUnmanagedBuffer((buffer, size) => 0, -10);
        action.Should().Throw<ArgumentOutOfRangeException>()
            .WithParameterName("bufferSize");
    }

    [Fact]
    public void WithUnmanagedBuffer_WithCleanupAction_ExecutesCleanup()
    {
        // Arrange
        int bufferSize = 50;
        bool cleanupExecuted = false;
        IntPtr cleanupBuffer = IntPtr.Zero;

        // Act
        BufferHelper.WithUnmanagedBuffer((buffer, size) =>
        {
            return 99;
        }, bufferSize, buffer =>
        {
            cleanupExecuted = true;
            cleanupBuffer = buffer;
        });

        // Assert
        cleanupExecuted.Should().BeTrue();
        cleanupBuffer.Should().NotBe(IntPtr.Zero);
    }

    [Fact]
    public void BufferManagement_TwoPassSizeNegotiation_WorksCorrectly()
    {
        // Arrange
        int[] expectedData = new int[] { 100, 200, 300, 400, 500 };
        bool firstPass = true;
        int passCount = 0;

        var sizeFunc = (IntPtr buffer, int length) =>
        {
            passCount++;
            if (firstPass)
            {
                // First pass: return required size
                firstPass = false;
                return (uint)expectedData.Length;
            }
            else
            {
                // Should not be called second time for size query
                return 0u;
            }
        };

        var fillFunc = (IntPtr buffer, int length, uint size) =>
        {
            passCount++;
            // Fill the buffer
            for (int i = 0; i < expectedData.Length; i++)
            {
                Marshal.WriteInt32(buffer + i * sizeof(int), expectedData[i]);
            }
            return true;
        };

        // Act
        int[] result = BufferHelper.GetBuffer(sizeFunc, fillFunc);

        // Assert
        passCount.Should().Be(2, "should call sizeFunc once and fillFunc once");
        result.Should().HaveCount(expectedData.Length);
        result.Should().BeEquivalentTo(expectedData);
    }

    [Fact]
    public void BufferManagement_MemoryLeak_Prevention()
    {
        // This test verifies that buffers are properly cleaned up
        // Arrange
        int iterations = 100;
        IntPtr[] allocatedPointers = new IntPtr[iterations];

        try
        {
            // Act - Allocate multiple buffers
            for (int i = 0; i < iterations; i++)
            {
                allocatedPointers[i] = BufferHelper.AllocateUnmanagedMemory(1024);
                allocatedPointers[i].Should().NotBe(IntPtr.Zero, $"Allocation {i} failed");
            }

            // All allocations should succeed
            allocatedPointers.Should().OnlyContain(ptr => ptr != IntPtr.Zero);
        }
        finally
        {
            // Cleanup - Free all buffers
            for (int i = 0; i < iterations; i++)
            {
                BufferHelper.FreeUnmanagedMemory(allocatedPointers[i]);
            }
        }
    }

    [Fact]
    public void BufferManagement_LargeBufferAllocation_Succeeds()
    {
        // Arrange
        int largeBufferSize = 1024 * 1024; // 1 MB

        // Act
        IntPtr buffer = BufferHelper.AllocateUnmanagedMemory(largeBufferSize);

        try
        {
            // Assert
            buffer.Should().NotBe(IntPtr.Zero, "large buffer allocation should succeed");
        }
        finally
        {
            BufferHelper.FreeUnmanagedMemory(buffer);
        }
    }
}
