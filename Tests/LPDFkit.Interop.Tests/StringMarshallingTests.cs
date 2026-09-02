// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using System.Text;
using LPDFkit.InteropServices.Marshalling;
using Xunit;
using FluentAssertions;

namespace LPDFkit.Interop.Tests;

/// <summary>
/// Tests for string marshalling utilities, including UTF-8, UTF-16 handling,
/// and two-pass buffer patterns. Includes tests for Chinese characters and edge cases.
/// </summary>
public class StringMarshallingTests
{
    [Fact]
    public void GetUtf8String_WithEmptyString_ReturnsEmpty()
    {
        // Arrange
        var sizeFunc = (IntPtr ptr) => 0u;
        var fillFunc = (IntPtr ptr, uint size) => true;

        // Act
        string result = StringHelper.GetUtf8String(sizeFunc, fillFunc);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public void GetUtf8String_WithNullSizeFunc_ThrowsArgumentNullException()
    {
        // Arrange
        Func<IntPtr, uint> nullSizeFunc = null!;
        var fillFunc = (IntPtr ptr, uint size) => true;

        // Act & Assert
        Action action = () => StringHelper.GetUtf8String(nullSizeFunc!, fillFunc);
        action.Should().Throw<ArgumentNullException>()
            .WithParameterName("sizeFunc");
    }

    [Fact]
    public void GetUtf8String_WithNullFillFunc_ThrowsArgumentNullException()
    {
        // Arrange
        var sizeFunc = (IntPtr ptr) => 10u;
        Func<IntPtr, uint, bool> nullFillFunc = null!;

        // Act & Assert
        Action action = () => StringHelper.GetUtf8String(sizeFunc, nullFillFunc!);
        action.Should().Throw<ArgumentNullException>()
            .WithParameterName("fillFunc");
    }

    [Fact]
    public void GetUtf8String_WithAsciiText_ReturnsCorrectString()
    {
        // Arrange
        string expectedText = "Hello, World!";
        byte[] expectedBytes = Encoding.UTF8.GetBytes(expectedText);

        var sizeFunc = (IntPtr ptr) => (uint)(expectedBytes.Length + 1); // +1 for null terminator
        var fillFunc = (IntPtr buffer, uint size) =>
        {
            System.Runtime.InteropServices.Marshal.Copy(expectedBytes, 0, buffer, expectedBytes.Length);
            System.Runtime.InteropServices.Marshal.WriteByte(buffer + expectedBytes.Length, 0); // null terminator
            return true;
        };

        // Act
        string result = StringHelper.GetUtf8String(sizeFunc, fillFunc);

        // Assert
        result.Should().Be(expectedText);
    }

    [Fact]
    public void GetUtf8String_WithChineseText_ReturnsCorrectString()
    {
        // Arrange
        string expectedText = "你好世界"; // "Hello World" in Chinese
        byte[] expectedBytes = Encoding.UTF8.GetBytes(expectedText);

        var sizeFunc = (IntPtr ptr) => (uint)(expectedBytes.Length + 1); // +1 for null terminator
        var fillFunc = (IntPtr buffer, uint size) =>
        {
            System.Runtime.InteropServices.Marshal.Copy(expectedBytes, 0, buffer, expectedBytes.Length);
            System.Runtime.InteropServices.Marshal.WriteByte(buffer + expectedBytes.Length, 0); // null terminator
            return true;
        };

        // Act
        string result = StringHelper.GetUtf8String(sizeFunc, fillFunc);

        // Assert
        result.Should().Be(expectedText);
    }

    [Fact]
    public void GetUtf8String_WithMixedText_ReturnsCorrectString()
    {
        // Arrange
        string expectedText = "Hello 世界 123"; // Mixed ASCII, Chinese, numbers
        byte[] expectedBytes = Encoding.UTF8.GetBytes(expectedText);

        var sizeFunc = (IntPtr ptr) => (uint)(expectedBytes.Length + 1);
        var fillFunc = (IntPtr buffer, uint size) =>
        {
            System.Runtime.InteropServices.Marshal.Copy(expectedBytes, 0, buffer, expectedBytes.Length);
            System.Runtime.InteropServices.Marshal.WriteByte(buffer + expectedBytes.Length, 0);
            return true;
        };

        // Act
        string result = StringHelper.GetUtf8String(sizeFunc, fillFunc);

        // Assert
        result.Should().Be(expectedText);
    }

    [Fact]
    public void GetUtf8String_WhenFillFails_ThrowsInvalidOperationException()
    {
        // Arrange
        var sizeFunc = (IntPtr ptr) => 10u;
        var fillFunc = (IntPtr buffer, uint size) => false;

        // Act & Assert
        Action action = () => StringHelper.GetUtf8String(sizeFunc, fillFunc);
        action.Should().Throw<InvalidOperationException>()
            .WithMessage("Failed to retrieve UTF-8 string from native function");
    }

    [Fact]
    public void GetUtf16String_WithEmptyString_ReturnsEmpty()
    {
        // Arrange
        var sizeFunc = (IntPtr ptr) => 0;
        var fillFunc = (IntPtr ptr, char[] buffer) => true;

        // Act
        string result = StringHelper.GetUtf16String(sizeFunc, fillFunc);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public void GetUtf16String_WithAsciiText_ReturnsCorrectString()
    {
        // Arrange
        string expectedText = "Test";
        char[] expectedChars = expectedText.ToCharArray();

        var sizeFunc = (IntPtr ptr) => expectedChars.Length + 1; // +1 for null terminator
        var fillFunc = (IntPtr ptr, char[] buffer) =>
        {
            Array.Copy(expectedChars, buffer, expectedChars.Length);
            buffer[expectedChars.Length] = '\0'; // null terminator
            return true;
        };

        // Act
        string result = StringHelper.GetUtf16String(sizeFunc, fillFunc);

        // Assert
        result.Should().Be(expectedText);
    }

    [Fact]
    public void GetUtf16String_WithChineseText_ReturnsCorrectString()
    {
        // Arrange
        string expectedText = "测试中文"; // "Test Chinese" in Chinese
        char[] expectedChars = expectedText.ToCharArray();

        var sizeFunc = (IntPtr ptr) => expectedChars.Length + 1;
        var fillFunc = (IntPtr ptr, char[] buffer) =>
        {
            Array.Copy(expectedChars, buffer, expectedChars.Length);
            buffer[expectedChars.Length] = '\0';
            return true;
        };

        // Act
        string result = StringHelper.GetUtf16String(sizeFunc, fillFunc);

        // Assert
        result.Should().Be(expectedText);
    }

    [Fact]
    public void AllocateUtf8String_WithNull_ReturnsZero()
    {
        // Act
        IntPtr result = StringHelper.AllocateUtf8String(null);

        // Assert
        result.Should().Be(IntPtr.Zero);
    }

    [Fact]
    public void AllocateUtf8String_WithEmptyString_ReturnsZero()
    {
        // Act
        IntPtr result = StringHelper.AllocateUtf8String(string.Empty);

        // Assert
        result.Should().Be(IntPtr.Zero);
    }

    [Fact]
    public void AllocateUtf8String_WithAscii_CreatesValidPointer()
    {
        // Arrange
        string testString = "Hello";

        // Act
        IntPtr ptr = StringHelper.AllocateUtf8String(testString);

        // Assert
        ptr.Should().NotBe(IntPtr.Zero);

        // Cleanup
        StringHelper.FreeUtf8String(ptr);
    }

    [Fact]
    public void AllocateUtf8String_WithChinese_CreatesValidPointer()
    {
        // Arrange
        string testString = "你好";

        // Act
        IntPtr ptr = StringHelper.AllocateUtf8String(testString);

        // Assert
        ptr.Should().NotBe(IntPtr.Zero);

        // Verify content
        string retrieved = StringHelper.PtrToStringUTF8(ptr);
        retrieved.Should().Be(testString);

        // Cleanup
        StringHelper.FreeUtf8String(ptr);
    }

    [Fact]
    public void FreeUtf8String_WithNull_DoesNotThrow()
    {
        // Act & Assert
        Action action = () => StringHelper.FreeUtf8String(IntPtr.Zero);
        action.Should().NotThrow();
    }

    [Fact]
    public void AllocateUtf16String_WithNull_ReturnsZero()
    {
        // Act
        IntPtr result = StringHelper.AllocateUtf16String(null);

        // Assert
        result.Should().Be(IntPtr.Zero);
    }

    [Fact]
    public void AllocateUtf16String_WithEmptyString_ReturnsZero()
    {
        // Act
        IntPtr result = StringHelper.AllocateUtf16String(string.Empty);

        // Assert
        result.Should().Be(IntPtr.Zero);
    }

    [Fact]
    public void AllocateUtf16String_WithChinese_CreatesValidPointer()
    {
        // Arrange
        string testString = "世界";

        // Act
        IntPtr ptr = StringHelper.AllocateUtf16String(testString);

        // Assert
        ptr.Should().NotBe(IntPtr.Zero);

        // Verify content
        string retrieved = StringHelper.PtrToStringUTF16(ptr);
        retrieved.Should().Be(testString);

        // Cleanup
        StringHelper.FreeUtf16String(ptr);
    }

    [Fact]
    public void FreeUtf16String_WithNull_DoesNotThrow()
    {
        // Act & Assert
        Action action = () => StringHelper.FreeUtf16String(IntPtr.Zero);
        action.Should().NotThrow();
    }

    [Fact]
    public void PtrToStringUTF8_WithNull_ReturnsNull()
    {
        // Act
        string? result = StringHelper.PtrToStringUTF8(IntPtr.Zero);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void PtrToStringUTF8_WithAscii_ReturnsCorrectString()
    {
        // Arrange
        string expected = "Test123";
        byte[] bytes = Encoding.UTF8.GetBytes(expected + '\0');
        IntPtr ptr = Marshal.AllocCoTaskMem(bytes.Length);
        Marshal.Copy(bytes, 0, ptr, bytes.Length);

        try
        {
            // Act
            string? result = StringHelper.PtrToStringUTF8(ptr);

            // Assert
            result.Should().Be(expected);
        }
        finally
        {
            Marshal.FreeCoTaskMem(ptr);
        }
    }

    [Fact]
    public void PtrToStringUTF8_WithChinese_ReturnsCorrectString()
    {
        // Arrange
        string expected = "测试";
        byte[] bytes = Encoding.UTF8.GetBytes(expected + '\0');
        IntPtr ptr = Marshal.AllocCoTaskMem(bytes.Length);
        Marshal.Copy(bytes, 0, ptr, bytes.Length);

        try
        {
            // Act
            string? result = StringHelper.PtrToStringUTF8(ptr);

            // Assert
            result.Should().Be(expected);
        }
        finally
        {
            Marshal.FreeCoTaskMem(ptr);
        }
    }

    [Fact]
    public void PtrToStringUTF16_WithNull_ReturnsNull()
    {
        // Act
        string? result = StringHelper.PtrToStringUTF16(IntPtr.Zero);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public void PtrToStringUTF16_WithChinese_ReturnsCorrectString()
    {
        // Arrange
        string expected = "中文测试";
        IntPtr ptr = Marshal.StringToHGlobalUni(expected);

        try
        {
            // Act
            string? result = StringHelper.PtrToStringUTF16(ptr);

            // Assert
            result.Should().Be(expected);
        }
        finally
        {
            Marshal.FreeHGlobal(ptr);
        }
    }

    [Fact]
    public void WithUtf8String_ExecutesFunctionAndCleansUp()
    {
        // Arrange
        string testString = "Test你好";
        bool functionExecuted = false;
        IntPtr receivedPtr = IntPtr.Zero;

        // Act
        StringHelper.WithUtf8String(testString, ptr =>
        {
            functionExecuted = true;
            receivedPtr = ptr;
            return 42;
        });

        // Assert
        functionExecuted.Should().BeTrue();
        receivedPtr.Should().NotBe(IntPtr.Zero);
    }

    [Fact]
    public void WithUtf16String_ExecutesFunctionAndCleansUp()
    {
        // Arrange
        string testString = "世界";
        bool functionExecuted = false;
        IntPtr receivedPtr = IntPtr.Zero;

        // Act
        StringHelper.WithUtf16String(testString, ptr =>
        {
            functionExecuted = true;
            receivedPtr = ptr;
            return "result";
        });

        // Assert
        functionExecuted.Should().BeTrue();
        receivedPtr.Should().NotBe(IntPtr.Zero);
    }

    [Fact]
    public void IsValidPdfiumString_WithNull_ReturnsTrue()
    {
        // Act
        bool result = StringHelper.IsValidPdfiumString(null);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsValidPdfiumString_WithShortString_ReturnsTrue()
    {
        // Act
        bool result = StringHelper.IsValidPdfiumString("Test");

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void IsValidPdfiumString_WithLongString_ReturnsFalse()
    {
        // Arrange
        string longString = new string('A', 40000); // Exceeds default max of 32767

        // Act
        bool result = StringHelper.IsValidPdfiumString(longString);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void TruncateString_WithShortString_ReturnsOriginal()
    {
        // Arrange
        string original = "Short";

        // Act
        string result = StringHelper.TruncateString(original, 100);

        // Assert
        result.Should().Be(original);
    }

    [Fact]
    public void TruncateString_WithLongString_ReturnsTruncated()
    {
        // Arrange
        string original = "This is a very long string";

        // Act
        string result = StringHelper.TruncateString(original, 10);

        // Assert
        result.Should().HaveLength(10);
        result.Should().Be("This is a ");
    }

    [Fact]
    public void Utf8BytesToString_WithNull_ReturnsEmpty()
    {
        // Act
        string result = StringHelper.Utf8BytesToString(null!);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public void Utf8BytesToString_WithChinese_ReturnsCorrectString()
    {
        // Arrange
        string expected = "你好";
        byte[] bytes = Encoding.UTF8.GetBytes(expected);

        // Act
        string result = StringHelper.Utf8BytesToString(bytes);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void StringToUtf8Bytes_WithChinese_ReturnsCorrectBytes()
    {
        // Arrange
        string original = "世界";

        // Act
        byte[] result = StringHelper.StringToUtf8Bytes(original);

        // Assert
        string decoded = Encoding.UTF8.GetString(result);
        decoded.Should().Be(original);
    }

    [Fact]
    public void GetUtf8ByteCount_WithChinese_ReturnsCorrectCount()
    {
        // Arrange
        string testString = "你好"; // Each Chinese character is 3 bytes in UTF-8

        // Act
        int byteCount = StringHelper.GetUtf8ByteCount(testString);

        // Assert
        byteCount.Should().Be(6); // 2 characters × 3 bytes each
    }

    [Fact]
    public void EnsureNotNull_WithString_ReturnsOriginal()
    {
        // Arrange
        string original = "Test";

        // Act
        string result = StringHelper.EnsureNotNull(original);

        // Assert
        result.Should().Be(original);
    }

    [Fact]
    public void EnsureNotNull_WithNull_ReturnsEmpty()
    {
        // Act
        string result = StringHelper.EnsureNotNull(null);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public void StringMarshalling_RoundTrip_ChineseText_Preserved()
    {
        // Arrange
        string original = "这是中文测试字符串！123";

        // Act - Convert to UTF-8 pointer
        IntPtr utf8Ptr = StringHelper.AllocateUtf8String(original);

        // Read back
        string? retrieved = StringHelper.PtrToStringUTF8(utf8Ptr);

        // Cleanup
        StringHelper.FreeUtf8String(utf8Ptr);

        // Assert
        retrieved.Should().Be(original);
    }

    [Fact]
    public void StringMarshalling_RoundTrip_EmptyString_Preserved()
    {
        // Arrange
        string original = "";

        // Act - Convert to UTF-8 pointer
        IntPtr utf8Ptr = StringHelper.AllocateUtf8String(original);

        // Should get IntPtr.Zero for empty string
        utf8Ptr.Should().Be(IntPtr.Zero);

        // Read back (should handle null gracefully)
        string? retrieved = StringHelper.PtrToStringUTF8(utf8Ptr);

        // Assert
        retrieved.Should().BeNull();
    }

    [Fact]
    public void StringMarshalling_RoundTrip_MixedScript_Preserved()
    {
        // Arrange
        string original = "Hello世界！123Привет"; // ASCII + Chinese + Numbers + Cyrillic

        // Act - Convert to UTF-8 pointer
        IntPtr utf8Ptr = StringHelper.AllocateUtf8String(original);

        // Read back
        string? retrieved = StringHelper.PtrToStringUTF8(utf8Ptr);

        // Cleanup
        StringHelper.FreeUtf8String(utf8Ptr);

        // Assert
        retrieved.Should().Be(original);
    }
}
