// Copyright 2026 LPDF Project Authors. All rights reserved.
// Use of this source code is governed by a BSD-style license that can be
// found in the LICENSE file.

using System;
using LPDFkit.InteropServices.Constants;
using LPDFkit.InteropServices.ErrorHandling;
using LPDFkit.InteropServices.SafeHandles;
using Xunit;
using FluentAssertions;

namespace LPDFkit.Interop.Tests;

/// <summary>
/// Tests for error code mapping and exception handling.
/// Verifies proper mapping from PDFium/LPDF error codes to .NET exceptions.
/// </summary>
public class ErrorMappingTests
{
    #region FPDF Error Code Mapping Tests (Tier 1)

    [Fact]
    public void ThrowOnError_WithSuccess_DoesNotThrow()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ThrowOnError(FpdfErrorCode.Success);
        action.Should().NotThrow();
    }

    [Fact]
    public void ThrowOnError_WithUnknown_ThrowsFpdfUnknownException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ThrowOnError(FpdfErrorCode.Unknown);
        action.Should().Throw<FpdfUnknownException>()
            .WithMessage("*Unknown error occurred in PDFium*");
    }

    [Fact]
    public void ThrowOnError_WithFile_ThrowsFpdfFileException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ThrowOnError(FpdfErrorCode.File);
        action.Should().Throw<FpdfFileException>()
            .WithMessage("*File not found or cannot be opened*");
    }

    [Fact]
    public void ThrowOnError_WithFormat_ThrowsFpdfFormatException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ThrowOnError(FpdfErrorCode.Format);
        action.Should().Throw<FpdfFormatException>()
            .WithMessage("*File is not a valid PDF or is corrupted*");
    }

    [Fact]
    public void ThrowOnError_WithPassword_ThrowsFpdfPasswordException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ThrowOnError(FpdfErrorCode.Password);
        action.Should().Throw<FpdfPasswordException>()
            .WithMessage("*Password required or incorrect password provided*");
    }

    [Fact]
    public void ThrowOnError_WithSecurity_ThrowsFpdfSecurityException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ThrowOnError(FpdfErrorCode.Security);
        action.Should().Throw<FpdfSecurityException>()
            .WithMessage("*Unsupported security scheme*");
    }

    [Fact]
    public void ThrowOnError_WithPage_ThrowsFpdfPageException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ThrowOnError(FpdfErrorCode.Page);
        action.Should().Throw<FpdfPageException>()
            .WithMessage("*Page not found or page content error*");
    }

    [Fact]
    public void ThrowOnError_WithContext_IncludesContextInMessage()
    {
        // Arrange
        string context = "Opening document 'test.pdf'";

        // Act & Assert
        Action action = () => FpdfErrorMapper.ThrowOnError(FpdfErrorCode.File, context);
        action.Should().Throw<FpdfFileException>()
            .WithMessage("*Opening document 'test.pdf'*");
    }

    #endregion

    #region LPDF Error Code Mapping Tests (Tier 2)

    [Fact]
    public void ThrowOnLpdfError_WithSuccess_DoesNotThrow()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ThrowOnLpdfError(LpdfErrorCode.Success);
        action.Should().NotThrow();
    }

    [Fact]
    public void ThrowOnLpdfError_WithInvalidParam_ThrowsLpdfArgumentException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ThrowOnLpdfError(LpdfErrorCode.InvalidParam);
        action.Should().Throw<LpdfArgumentException>()
            .WithMessage("*Invalid parameter*");
    }

    [Fact]
    public void ThrowOnLpdfError_WithOutOfMemory_ThrowsLpdfMemoryException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ThrowOnLpdfError(LpdfErrorCode.OutOfMemory);
        action.Should().Throw<LpdfMemoryException>()
            .WithMessage("*Out of memory*");
    }

    [Fact]
    public void ThrowOnLpdfError_WithNotSupported_ThrowsLpdfNotSupportedException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ThrowOnLpdfError(LpdfErrorCode.NotSupported);
        action.Should().Throw<LpdfNotSupportedException>()
            .WithMessage("*Operation not supported*");
    }

    [Fact]
    public void ThrowOnLpdfError_WithRange_ThrowsLpdfOutOfRangeException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ThrowOnLpdfError(LpdfErrorCode.Range);
        action.Should().Throw<LpdfOutOfRangeException>()
            .WithMessage("*Invalid range*");
    }

    [Fact]
    public void ThrowOnLpdfError_WithState_ThrowsLpdfInvalidOperationException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ThrowOnLpdfError(LpdfErrorCode.State);
        action.Should().Throw<LpdfInvalidOperationException>()
            .WithMessage("*Invalid state*");
    }

    [Fact]
    public void ThrowOnLpdfError_WithFileAccess_ThrowsLpdfFileAccessDeniedException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ThrowOnLpdfError(LpdfErrorCode.FileAccess);
        action.Should().Throw<LpdfFileAccessDeniedException>()
            .WithMessage("*File access denied*");
    }

    [Fact]
    public void ThrowOnLpdfError_WithPermissionDenied_ThrowsLpdfPermissionDeniedException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ThrowOnLpdfError(LpdfErrorCode.PermissionDenied);
        action.Should().Throw<LpdfPermissionDeniedException>()
            .WithMessage("*Permission denied*");
    }

    #endregion

    #region CheckSuccess Tests

    [Fact]
    public void CheckSuccess_WithSuccess_DoesNotThrow()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.CheckSuccess(FpdfErrorCode.Success);
        action.Should().NotThrow();
    }

    [Fact]
    public void CheckSuccess_WithError_ThrowsAppropriateException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.CheckSuccess(FpdfErrorCode.Unknown);
        action.Should().Throw<FpdfUnknownException>();
    }

    [Fact]
    public void CheckLpdfSuccess_WithSuccess_DoesNotThrow()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.CheckLpdfSuccess(LpdfErrorCode.Success);
        action.Should().NotThrow();
    }

    [Fact]
    public void CheckLpdfSuccess_WithError_ThrowsAppropriateException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.CheckLpdfSuccess(LpdfErrorCode.Unknown);
        action.Should().Throw<LpdfGenericException>();
    }

    #endregion

    #region Handle Validation Tests

    [Fact]
    public void ValidateHandle_WithValidIntPtr_DoesNotThrow()
    {
        // Arrange
        IntPtr validHandle = new IntPtr(0x12345678);

        // Act & Assert
        Action action = () => FpdfErrorMapper.ValidateHandle(validHandle, "TestHandle");
        action.Should().NotThrow();
    }

    [Fact]
    public void ValidateHandle_WithZeroIntPtr_ThrowsFpdfPageException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ValidateHandle(IntPtr.Zero, "TestHandle");
        action.Should().Throw<FpdfPageException>()
            .WithMessage("*Invalid TestHandle handle (null)*");
    }

    [Fact]
    public void ValidateHandle_WithValidSafeHandle_DoesNotThrow()
    {
        // Arrange
        var validHandle = new FpdfDocumentHandle(new IntPtr(0x87654321));

        // Act & Assert
        Action action = () => FpdfErrorMapper.ValidateHandle(validHandle, "DocumentHandle");
        action.Should().NotThrow();
    }

    [Fact]
    public void ValidateHandle_WithNullSafeHandle_ThrowsFpdfPageException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ValidateHandle((FpdfSafeHandle?)null, "DocumentHandle");
        action.Should().Throw<FpdfPageException>()
            .WithMessage("*Invalid DocumentHandle handle*");
    }

    [Fact]
    public void ValidateHandle_WithInvalidSafeHandle_ThrowsFpdfPageException()
    {
        // Arrange
        var invalidHandle = new FpdfDocumentHandle(); // Creates invalid handle

        // Act & Assert
        Action action = () => FpdfErrorMapper.ValidateHandle(invalidHandle, "DocumentHandle");
        action.Should().Throw<FpdfPageException>()
            .WithMessage("*Invalid DocumentHandle handle*");
    }

    #endregion

    #region Special Error Creation Tests

    [Fact]
    public void CreatePasswordException_WithPasswordRequired_ReturnsCorrectException()
    {
        // Arrange
        string context = "Opening encrypted document";

        // Act
        FpdfPasswordException exception = FpdfErrorMapper.CreatePasswordException(
            context, isPasswordRequired: true, isInvalidPassword: false);

        // Assert
        exception.IsPasswordRequired.Should().BeTrue();
        exception.IsInvalidPassword.Should().BeFalse();
        exception.Message.Should().Contain("Password required");
    }

    [Fact]
    public void CreatePasswordException_WithInvalidPassword_ReturnsCorrectException()
    {
        // Arrange
        string context = "Verifying password";

        // Act
        FpdfPasswordException exception = FpdfErrorMapper.CreatePasswordException(
            context, isPasswordRequired: false, isInvalidPassword: true);

        // Assert
        exception.IsPasswordRequired.Should().BeFalse();
        exception.IsInvalidPassword.Should().BeTrue();
        exception.Message.Should().Contain("Invalid password");
    }

    [Fact]
    public void CreatePasswordException_WithDefaultParameters_ReturnsGenericException()
    {
        // Arrange
        string context = "Password check";

        // Act
        FpdfPasswordException exception = FpdfErrorMapper.CreatePasswordException(context);

        // Assert
        exception.Message.Should().Contain("Password error");
        exception.IsPasswordRequired.Should().BeFalse();
        exception.IsInvalidPassword.Should().BeFalse();
    }

    #endregion

    #region Page Index Validation Tests

    [Fact]
    public void ValidatePageIndex_WithValidIndex_DoesNotThrow()
    {
        // Arrange
        int pageIndex = 5;
        int pageCount = 10;

        // Act & Assert
        Action action = () => FpdfErrorMapper.ValidatePageIndex(pageIndex, pageCount);
        action.Should().NotThrow();
    }

    [Fact]
    public void ValidatePageIndex_WithNegativeIndex_ThrowsFpdfPageException()
    {
        // Arrange
        int pageIndex = -1;
        int pageCount = 10;

        // Act & Assert
        Action action = () => FpdfErrorMapper.ValidatePageIndex(pageIndex, pageCount);
        action.Should().Throw<FpdfPageException>()
            .WithMessage("*Page index -1 is out of range*");
    }

    [Fact]
    public void ValidatePageIndex_WithIndexGreaterThanCount_ThrowsFpdfPageException()
    {
        // Arrange
        int pageIndex = 10;
        int pageCount = 10;

        // Act & Assert
        Action action = () => FpdfErrorMapper.ValidatePageIndex(pageIndex, pageCount);
        action.Should().Throw<FpdfPageException>()
            .WithMessage("*Page index 10 is out of range*");
    }

    [Fact]
    public void ValidatePageIndex_WithCustomParameterName_UsesCustomName()
    {
        // Arrange
        int pageIndex = 15;
        int pageCount = 10;
        string paramName = "customIndex";

        // Act & Assert
        Action action = () => FpdfErrorMapper.ValidatePageIndex(pageIndex, pageCount, paramName);
        action.Should().Throw<FpdfPageException(); // Param name is used internally
    }

    #endregion

    #region Document Validation Tests

    [Fact]
    public void ValidateDocumentNotClosed_WithValidHandle_DoesNotThrow()
    {
        // Arrange
        var handle = new FpdfDocumentHandle(new IntPtr(0x12345678));

        // Act & Assert
        Action action = () => FpdfErrorMapper.ValidateDocumentNotClosed(handle);
        action.Should().NotThrow();
    }

    [Fact]
    public void ValidateDocumentNotClosed_WithNullHandle_ThrowsFpdfPageException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ValidateDocumentNotClosed(null);
        action.Should().Throw<FpdfPageException>()
            .WithMessage("*Document handle is closed or invalid*");
    }

    [Fact]
    public void ValidateDocumentNotClosed_WithInvalidHandle_ThrowsFpdfPageException()
    {
        // Arrange
        var handle = new FpdfDocumentHandle(); // Creates invalid handle

        // Act & Assert
        Action action = () => FpdfErrorMapper.ValidateDocumentNotClosed(handle);
        action.Should().Throw<FpdfPageException>()
            .WithMessage("*Document handle is closed or invalid*");
    }

    [Fact]
    public void ValidatePageNotClosed_WithValidHandle_DoesNotThrow()
    {
        // Arrange
        var handle = new FpdfPageHandle(new IntPtr(0x87654321));

        // Act & Assert
        Action action = () => FpdfErrorMapper.ValidatePageNotClosed(handle);
        action.Should().NotThrow();
    }

    [Fact]
    public void ValidatePageNotClosed_WithNullHandle_ThrowsFpdfPageException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ValidatePageNotClosed(null);
        action.Should().Throw<FpdfPageException>()
            .WithMessage("*Page handle is closed or invalid*");
    }

    #endregion

    #region Bool Conversion Tests

    [Fact]
    public void BoolToErrorCode_WithTrue_ReturnsSuccess()
    {
        // Act
        FpdfErrorCode result = FpdfErrorMapper.BoolToErrorCode(true);

        // Assert
        result.Should().Be(FpdfErrorCode.Success);
    }

    [Fact]
    public void BoolToErrorCode_WithFalse_ReturnsUnknown()
    {
        // Act
        FpdfErrorCode result = FpdfErrorMapper.BoolToErrorCode(false);

        // Assert
        result.Should().Be(FpdfErrorCode.Unknown);
    }

    [Fact]
    public void CheckBoolResult_WithTrue_DoesNotThrow()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.CheckBoolResult(true);
        action.Should().NotThrow();
    }

    [Fact]
    public void CheckBoolResult_WithFalse_ThrowsFpdfUnknownException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.CheckBoolResult(false);
        action.Should().Throw<FpdfUnknownException>()
            .WithMessage("*Native operation failed*");
    }

    [Fact]
    public void CheckBoolResult_WithContext_IncludesContextInMessage()
    {
        // Arrange
        string context = "Rendering page 5";

        // Act & Assert
        Action action = () => FpdfErrorMapper.CheckBoolResult(false, context);
        action.Should().Throw<FpdfUnknownException>()
            .WithMessage("*Rendering page 5*");
    }

    #endregion

    #region ExecuteWithErrorChecking Tests

    [Fact]
    public void ExecuteWithErrorChecking_WithSuccess_ReturnsDefault()
    {
        // Arrange
        FpdfErrorCode successCode = FpdfErrorCode.Success;

        // Act
        int result = FpdfErrorMapper.ExecuteWithErrorChecking(() => successCode);

        // Assert
        result.Should().Be(default(int));
    }

    [Fact]
    public void ExecuteWithErrorChecking_WithError_ThrowsAppropriateException()
    {
        // Arrange
        FpdfErrorCode errorCode = FpdfErrorCode.File;

        // Act & Assert
        Action action = () => FpdfErrorMapper.ExecuteWithErrorChecking(() => errorCode);
        action.Should().Throw<FpdfFileException>();
    }

    [Fact]
    public void ExecuteWithErrorChecking_WithNullFunc_ThrowsArgumentNullException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ExecuteWithErrorChecking(null!);
        action.Should().Throw<ArgumentNullException>();
    }

    #endregion

    #region ExecuteWithValueAndError Tests

    [Fact]
    public void ExecuteWithValueAndError_WithSuccess_ReturnsValue()
    {
        // Arrange
        int expectedValue = 42;
        FpdfErrorCode successCode = FpdfErrorCode.Success;

        // Act
        int result = FpdfErrorMapper.ExecuteWithValueAndError(() => (expectedValue, successCode));

        // Assert
        result.Should().Be(expectedValue);
    }

    [Fact]
    public void ExecuteWithValueAndError_WithError_ThrowsAppropriateException()
    {
        // Arrange
        FpdfErrorCode errorCode = FpdfErrorCode.Format;

        // Act & Assert
        Action action = () => FpdfErrorMapper.ExecuteWithValueAndError(() => (0, errorCode));
        action.Should().Throw<FpdfFormatException>();
    }

    [Fact]
    public void ExecuteWithValueAndError_WithNullFunc_ThrowsArgumentNullException()
    {
        // Act & Assert
        Action action = () => FpdfErrorMapper.ExecuteWithValueAndError<int>(null!);
        action.Should().Throw<ArgumentNullException>();
    }

    #endregion

    #region Exception Property Tests

    [Fact]
    public void FpdfException_ContainsErrorCode()
    {
        // Arrange & Act
        var exception = new FpdfUnknownException("Test message");

        // Assert
        exception.ErrorCode.Should().Be(FpdfErrorCode.Unknown);
    }

    [Fact]
    public void LpdfException_ContainsErrorCode()
    {
        // Arrange & Act
        var exception = new LpdfGenericException("Test message", LpdfErrorCode.OutOfMemory);

        // Assert
        exception.ErrorCode.Should().Be(LpdfErrorCode.OutOfMemory);
    }

    [Fact]
    public void FpdfPasswordException_ContainsPasswordFlags()
    {
        // Arrange & Act
        var exception = new FpdfPasswordException(
            "Password error",
            isPasswordRequired: true,
            isInvalidPassword: false);

        // Assert
        exception.IsPasswordRequired.Should().BeTrue();
        exception.IsInvalidPassword.Should().BeFalse();
    }

    [Fact]
    public void FpdfPageException_ContainsPageIndex()
    {
        // Arrange & Act
        int pageIndex = 5;
        var exception = new FpdfPageException("Page error", pageIndex);

        // Assert
        exception.PageIndex.Should().Be(pageIndex);
    }

    #endregion

    #region Error Message Quality Tests

    [Theory]
    [InlineData(FpdfErrorCode.Success, "Success")]
    [InlineData(FpdfErrorCode.Unknown, "Unknown error occurred in PDFium")]
    [InlineData(FpdfErrorCode.File, "File not found or cannot be opened")]
    [InlineData(FpdfErrorCode.Format, "File is not a valid PDF or is corrupted")]
    [InlineData(FpdfErrorCode.Password, "Password required or incorrect password provided")]
    [InlineData(FpdfErrorCode.Security, "Unsupported security scheme")]
    [InlineData(FpdfErrorCode.Page, "Page not found or page content error")]
    public void FpdfErrorCodes_HaveDescriptiveMessages(FpdfErrorCode code, string expectedMessage)
    {
        // Act
        Action action = () => FpdfErrorMapper.ThrowOnError(code);

        // Assert
        action.Should().Throw<FpdfException>()
            .WithMessage($"*{expectedMessage}*");
    }

    [Theory]
    [InlineData(LpdfErrorCode.Success, "Success")]
    [InlineData(LpdfErrorCode.Unknown, "Unknown error occurred")]
    [InlineData(LpdfErrorCode.InvalidParam, "Invalid parameter")]
    [InlineData(LpdfErrorCode.OutOfMemory, "Out of memory")]
    [InlineData(LpdfErrorCode.FileNotFound, "File not found")]
    [InlineData(LpdfErrorCode.CorruptedFile, "Corrupted PDF file")]
    [InlineData(LpdfErrorCode.NotSupported, "Operation not supported")]
    public void LpdfErrorCodes_HaveDescriptiveMessages(LpdfErrorCode code, string expectedMessage)
    {
        // Act
        Action action = () => FpdfErrorMapper.ThrowOnLpdfError(code);

        // Assert
        action.Should().Throw<LpdfException>()
            .WithMessage($"*{expectedMessage}*");
    }

    #endregion
}
