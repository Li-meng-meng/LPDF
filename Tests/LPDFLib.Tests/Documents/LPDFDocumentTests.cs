using System.IO;
using System.Threading.Tasks;
using FluentAssertions;
using LPDFLib.Documents;
using LPDF.Core.Models;
using LPDF.Core.Exceptions;
using LPDF.Core.Events;
using Xunit;

namespace LPDFLib.Tests.Documents;

/// <summary>
/// Unit tests for LPDFDocument class
/// Tests document lifecycle, properties, and basic operations
/// </summary>
public class LPDFDocumentTests : IDisposable
{
    private readonly string _testFilesPath;
    private readonly List<string> _filesToDelete;

    public LPDFDocumentTests()
    {
        // Setup test environment
        _testFilesPath = Path.Combine(Path.GetTempPath(), "lpdf_tests");
        Directory.CreateDirectory(_testFilesPath);
        _filesToDelete = new List<string>();
    }

    public void Dispose()
    {
        // Cleanup test files
        foreach (var file in _filesToDelete)
        {
            try
            {
                if (File.Exists(file))
                    File.Delete(file);
            }
            catch
            {
                // Ignore cleanup errors
            }
        }

        try
        {
            if (Directory.Exists(_testFilesPath))
                Directory.Delete(_testFilesPath, recursive: true);
        }
        catch
        {
            // Ignore cleanup errors
        }

        GC.SuppressFinalize(this);
    }

    [Fact]
    public async Task OpenAsync_WithValidFile_ReturnsSuccessResult()
    {
        // Arrange
        var testFilePath = CreateTestPdfFile("test_document.pdf");

        // Act
        var result = await LPDFDocument.OpenAsync(testFilePath);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeTrue();
        result.Document.Should().NotBeNull();
        result.Document!.IsLoaded.Should().BeTrue();
        result.Document!.PageCount.Should().BeGreaterThan(0);
        result.Document!.FilePath.Should().Be(testFilePath);
        result.ErrorMessage.Should().BeNull();
        result.Exception.Should().BeNull();
    }

    [Fact]
    public async Task OpenAsync_WithNonExistentFile_ReturnsFailureResult()
    {
        // Arrange
        var nonExistentPath = Path.Combine(_testFilesPath, "nonexistent.pdf");

        // Act
        var result = await LPDFDocument.OpenAsync(nonExistentPath);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeFalse();
        result.Document.Should().BeNull();
        result.ErrorMessage.Should().NotBeNullOrEmpty();
        result.ErrorMessage.Should().Contain("not found");
    }

    [Fact]
    public async Task OpenAsync_WithEmptyPath_ReturnsFailureResult()
    {
        // Act
        var result = await LPDFDocument.OpenAsync(string.Empty);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeFalse();
        result.Document.Should().BeNull();
        result.ErrorMessage.Should().Contain("empty");
    }

    [Fact]
    public async Task OpenAsync_WithNullPath_ReturnsFailureResult()
    {
        // Act
        var result = await LPDFDocument.OpenAsync(null!);

        // Assert
        result.Should().NotBeNull();
        result.IsSuccess.Should().BeFalse();
        result.ErrorMessage.Should().Contain("empty");
    }

    [Fact]
    public async Task OpenAsync_RaisesOpenedEvent()
    {
        // Arrange
        var testFilePath = CreateTestPdfFile("event_test.pdf");
        LPDFDocument? capturedDocument = null;
        string? capturedPath = null;

        // Act
        var result = await LPDFDocument.OpenAsync(testFilePath);
        result.Document!.Opened += (sender, args) =>
        {
            capturedDocument = args.Document as LPDFDocument;
            capturedPath = args.FilePath;
        };

        // Assert
        capturedDocument.Should().NotBeNull();
        capturedDocument.Should().BeSameAs(result.Document);
        capturedPath.Should().Be(testFilePath);
    }

    [Fact]
    public async Task SaveAsync_WithDefaultOptions_ReturnsSuccessResult()
    {
        // Arrange
        var testFilePath = CreateTestPdfFile("save_test.pdf");
        var document = (await LPDFDocument.OpenAsync(testFilePath)).Document!;

        // Modify some property to make it dirty
        document.Title = "Modified Title";

        // Act
        var result = await document.SaveAsync();

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.SavedPath.Should().Be(testFilePath);
        result.FileSize.Should().BeGreaterThan(0);
        result.IsIncremental.Should().BeTrue(); // Default is incremental
        result.SaveDuration.Should().BeGreaterThan(TimeSpan.Zero);
        result.ErrorMessage.Should().BeNull();
    }

    [Fact]
    public async Task SaveAsync_WithCustomOptions_ReturnsSuccessResult()
    {
        // Arrange
        var testFilePath = CreateTestPdfFile("save_options_test.pdf");
        var document = (await LPDFDocument.OpenAsync(testFilePath)).Document!;
        var outputPath = Path.Combine(_testFilesPath, "saved_output.pdf");
        var options = new SaveOptions
        {
            SaveMode = SaveMode.Full,
            Linearize = true,
            CreateBackup = true
        };

        // Act
        var result = await document.SaveAsync(options);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.SavedPath.Should().Be(outputPath);
        result.IsIncremental.Should().BeFalse(); // Full save mode
    }

    [Fact]
    public async Task SaveAsync_RaisesSavedEvent()
    {
        // Arrange
        var testFilePath = CreateTestPdfFile("save_event_test.pdf");
        var document = (await LPDFDocument.OpenAsync(testFilePath)).Document!;
        bool eventRaised = false;
        string? savedPath = null;

        document.Saved += (sender, args) =>
        {
            eventRaised = true;
            savedPath = args.SavedPath;
        };

        // Act
        await document.SaveAsync();

        // Assert
        eventRaised.Should().BeTrue();
        savedPath.Should().Be(testFilePath);
    }

    [Fact]
    public async Task SaveAsync_UpdatesIsModifiedProperty()
    {
        // Arrange
        var testFilePath = CreateTestPdfFile("modified_test.pdf");
        var document = (await LPDFDocument.OpenAsync(testFilePath)).Document!;

        // Modify document
        document.Title = "Modified Title";
        document.IsModified.Should().BeTrue("because we changed the title");

        // Act
        await document.SaveAsync();

        // Assert
        document.IsModified.Should().BeFalse("because we just saved");
    }

    [Fact]
    public async Task Close_DisposesDocument()
    {
        // Arrange
        var testFilePath = CreateTestPdfFile("close_test.pdf");
        var document = (await LPDFDocument.OpenAsync(testFilePath)).Document!;
        bool eventRaised = false;

        document.Closed += (sender, args) => eventRaised = true;

        // Act
        document.Close();

        // Assert
        document.IsLoaded.Should().BeFalse();
        eventRaised.Should().BeTrue();
    }

    [Fact]
    public async Task Close_MultipleTimes_IsSafe()
    {
        // Arrange
        var testFilePath = CreateTestPdfFile("close_multiple_test.pdf");
        var document = (await LPDFDocument.OpenAsync(testFilePath)).Document!;

        // Act & Assert - should not throw
        document.Close();
        document.Close(); // Second close should be safe
    }

    [Fact]
    public async Task DocumentProperties_AreAccessible()
    {
        // Arrange
        var testFilePath = CreateTestPdfFile("properties_test.pdf");
        var document = (await LPDFDocument.OpenAsync(testFilePath)).Document!;

        // Act & Assert
        document.FilePath.Should().Be(testFilePath);
        document.FileName.Should().Be("properties_test.pdf");
        document.PageCount.Should().BeGreaterThan(0);
        document.IsLoaded.Should().BeTrue();
        document.IsDisposed.Should().BeFalse();
    }

    [Fact]
    public async Task TitleProperty_RaisePropertyChanged()
    {
        // Arrange
        var testFilePath = CreateTestPdfFile("property_changed_test.pdf");
        var document = (await LPDFDocument.OpenAsync(testFilePath)).Document!;
        bool eventRaised = false;
        string? propertyName = null;

        document.PropertyChanged += (sender, args) =>
        {
            eventRaised = true;
            propertyName = args.PropertyName;
        };

        // Act
        document.Title = "New Title";

        // Assert
        eventRaised.Should().BeTrue();
        propertyName.Should().Be(nameof(LPDFDocument.Title));
        document.Title.Should().Be("New Title");
    }

    [Fact]
    public async Task PropertyChange_MarksDocumentAsModified()
    {
        // Arrange
        var testFilePath = CreateTestPdfFile("property_modified_test.pdf");
        var document = (await LPDFDocument.OpenAsync(testFilePath)).Document!;

        document.IsModified.Should().BeFalse("because document was just opened");

        // Act
        document.Author = "Test Author";

        // Assert
        document.IsModified.Should().BeTrue("because we changed a property");
    }

    [Fact]
    public async Task GetPage_WithValidIndex_ReturnsPage()
    {
        // Arrange
        var testFilePath = CreateTestPdfFile("get_page_test.pdf");
        var document = (await LPDFDocument.OpenAsync(testFilePath)).Document!;

        // Act
        var page = document.GetPage(0);

        // Assert
        page.Should().NotBeNull();
        page.Index.Should().Be(0);
        page.Width.Should().BeGreaterThan(0);
        page.Height.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetPage_WithInvalidIndex_ThrowsException()
    {
        // Arrange
        var testFilePath = CreateTestPdfFile("invalid_page_test.pdf");
        var document = (await LPDFDocument.OpenAsync(testFilePath)).Document!;
        var pageCount = document.PageCount;

        // Act
        var act = () => document.GetPage(pageCount);

        // Assert
        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithMessage("*out of range*");
    }

    [Fact]
    public async Task GetAllPages_ReturnsAllPages()
    {
        // Arrange
        var testFilePath = CreateTestPdfFile("all_pages_test.pdf");
        var document = (await LPDFDocument.OpenAsync(testFilePath)).Document!;

        // Act
        var allPages = document.GetAllPages();

        // Assert
        allPages.Should().NotBeNull();
        allPages.Count.Should().Be(document.PageCount);
        allPages.Should().BeInAscendingOrder(p => p.Index);
    }

    [Fact]
    public async Task DocumentMetadata_AreInitiallyLoaded()
    {
        // Arrange
        var testFilePath = CreateTestPdfFile("metadata_test.pdf");
        var document = (await LPDFDocument.OpenAsync(testFilePath)).Document!;

        // Act & Assert
        document.Title.Should().NotBeNull();
        document.CreationDate.Should().HaveValue();
        document.ModificationDate.Should().HaveValue();
    }

    [Fact]
    public async Task PDFVersion_IsDetected()
    {
        // Arrange
        var testFilePath = CreateTestPdfFile("version_test.pdf");
        var document = (await LPDFDocument.OpenAsync(testFilePath)).Document!;

        // Act & Assert
        document.PDFVersion.Should().BeOneOf(
            PDFVersion.PDF_1_0,
            PDFVersion.PDF_1_1,
            PDFVersion.PDF_1_2,
            PDFVersion.PDF_1_3,
            PDFVersion.PDF_1_4,
            PDFVersion.PDF_1_5,
            PDFVersion.PDF_1_6,
            PDFVersion.PDF_1_7,
            PDFVersion.PDF_2_0
        );
    }

    // Helper methods

    private string CreateTestPdfFile(string filename)
    {
        var filePath = Path.Combine(_testFilesPath, filename);
        // Create a minimal test file (in real implementation, this would create a valid PDF)
        File.WriteAllText(filePath, "%PDF-1.4\n%Test PDF file\n%%EOF");
        _filesToDelete.Add(filePath);
        return filePath;
    }
}