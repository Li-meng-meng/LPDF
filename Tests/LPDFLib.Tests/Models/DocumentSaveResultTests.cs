using FluentAssertions;
using LPDF.Core.Models;
using Xunit;

namespace LPDFLib.Tests.Models;

/// <summary>
/// Unit tests for DocumentSaveResult class
/// Tests save result creation, property access, and factory methods
/// </summary>
public class DocumentSaveResultTests
{
    [Fact]
    public void Success_CreatesSuccessfulResult()
    {
        // Arrange
        var savedPath = "/path/to/saved.pdf";
        var fileSize = 1024000L; // 1MB
        var duration = TimeSpan.FromMilliseconds(250);

        // Act
        var result = DocumentSaveResult.CreateSuccess(savedPath, fileSize, duration);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.SavedPath.Should().Be(savedPath);
        result.FileSize.Should().Be(fileSize);
        result.SaveDuration.Should().Be(duration);
        result.ErrorMessage.Should().BeNull();
    }

    [Fact]
    public void Success_WithIncrementalMode_SetsIsIncrementalTrue()
    {
        // Arrange
        var savedPath = "/path/to/saved.pdf";
        var fileSize = 1024000L;
        var duration = TimeSpan.FromMilliseconds(250);

        // Act
        var result = DocumentSaveResult.Success(savedPath, fileSize, duration, isIncremental: true);

        // Assert
        result.IsIncremental.Should().BeTrue();
    }

    [Fact]
    public void Success_WithFullMode_SetsIsIncrementalFalse()
    {
        // Arrange
        var savedPath = "/path/to/saved.pdf";
        var fileSize = 1024000L;
        var duration = TimeSpan.FromMilliseconds(250);

        // Act
        var result = DocumentSaveResult.Success(savedPath, fileSize, duration, isIncremental: false);

        // Assert
        result.IsIncremental.Should().BeFalse();
    }

    [Fact]
    public void Failure_CreatesFailedResult()
    {
        // Arrange
        var errorMessage = "Disk full";
        var duration = TimeSpan.FromMilliseconds(100);

        // Act
        var result = DocumentSaveResult.Failure(errorMessage, duration);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeFalse();
        result.ErrorMessage.Should().Be(errorMessage);
        result.SaveDuration.Should().Be(duration);
        result.SavedPath.Should().BeEmpty();
        result.FileSize.Should().Be(0);
    }

    [Fact]
    public void Failure_WithEmptyMessage_HandlesGracefully()
    {
        // Arrange
        var errorMessage = string.Empty;
        var duration = TimeSpan.Zero;

        // Act
        var result = DocumentSaveResult.Failure(errorMessage, duration);

        // Assert
        result.Success.Should().BeFalse();
        result.ErrorMessage.Should().BeEmpty();
    }

    [Fact]
    public void Success_ReturnsDifferentInstances()
    {
        // Arrange
        var path1 = "/path/to/file1.pdf";
        var path2 = "/path/to/file2.pdf";

        // Act
        var result1 = DocumentSaveResult.CreateSuccess(path1, 1000, TimeSpan.FromMilliseconds(100));
        var result2 = DocumentSaveResult.CreateSuccess(path2, 2000, TimeSpan.FromMilliseconds(200));

        // Assert
        result1.Should().NotBeSameAs(result2);
        result1.SavedPath.Should().Be(path1);
        result2.SavedPath.Should().Be(path2);
    }

    [Fact]
    public void Success_WithZeroFileSize_HandlesCorrectly()
    {
        // Arrange
        var savedPath = "/path/to/empty.pdf";
        var fileSize = 0L;
        var duration = TimeSpan.FromMilliseconds(50);

        // Act
        var result = DocumentSaveResult.CreateSuccess(savedPath, fileSize, duration);

        // Assert
        result.FileSize.Should().Be(0);
        result.Success.Should().BeTrue();
    }

    [Fact]
    public void Success_WithLargeFileSize_HandlesCorrectly()
    {
        // Arrange
        var savedPath = "/path/to/large.pdf";
        var fileSize = 500L * 1024L * 1024L; // 500MB
        var duration = TimeSpan.FromSeconds(5);

        // Act
        var result = DocumentSaveResult.CreateSuccess(savedPath, fileSize, duration);

        // Assert
        result.FileSize.Should().Be(500L * 1024L * 1024L);
        result.SaveDuration.Should().Be(TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Success_WithZeroDuration_HandlesCorrectly()
    {
        // Arrange
        var savedPath = "/path/to/fast.pdf";
        var fileSize = 1000L;
        var duration = TimeSpan.Zero;

        // Act
        var result = DocumentSaveResult.CreateSuccess(savedPath, fileSize, duration);

        // Assert
        result.SaveDuration.Should().Be(TimeSpan.Zero);
        result.Success.Should().BeTrue();
    }

    [Fact]
    public void FactoryMethods_DontReturnNull()
    {
        // Act
        var successResult = DocumentSaveResult.CreateSuccess("/path/to/file.pdf", 1000, TimeSpan.FromMilliseconds(100));
        var failureResult = DocumentSaveResult.Failure("Error message", TimeSpan.FromMilliseconds(50));

        // Assert
        successResult.Should().NotBeNull();
        failureResult.Should().NotBeNull();
    }
}