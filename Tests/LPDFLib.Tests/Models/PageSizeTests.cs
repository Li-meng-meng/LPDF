using FluentAssertions;
using LPDF.Core.Models;
using Xunit;

namespace LPDFLib.Tests.Models;

/// <summary>
/// Unit tests for PageSize class
/// Tests page size creation, predefined sizes, conversion, and comparison
/// </summary>
public class PageSizeTests
{
    [Fact]
    public void Constructor_WithValidDimensions_CreatesPageSize()
    {
        // Arrange
        var width = 612.0; // Letter width in points
        var height = 792.0; // Letter height in points

        // Act
        var pageSize = new PageSize(width, height);

        // Assert
        pageSize.Should().NotBeNull();
        pageSize.Width.Should().Be(width);
        pageSize.Height.Should().Be(height);
    }

    [Fact]
    public void Constructor_WithZeroWidth_ThrowsException()
    {
        // Act
        var act = () => new PageSize(0, 792);

        // Assert
        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithMessage("*Width must be positive*");
    }

    [Fact]
    public void Constructor_WithNegativeHeight_ThrowsException()
    {
        // Act
        var act = () => new PageSize(612, -100);

        // Assert
        act.Should().Throw<ArgumentOutOfRangeException>()
            .WithMessage("*Height must be positive*");
    }

    [Fact]
    public void Orientation_Portrait_WhenHeightGreaterThanWidth()
    {
        // Arrange
        var pageSize = new PageSize(612, 792); // Letter portrait

        // Act & Assert
        pageSize.Orientation.Should().Be(PageOrientation.Portrait);
    }

    [Fact]
    public void Orientation_Landscape_WhenWidthGreaterThanHeight()
    {
        // Arrange
        var pageSize = new PageSize(792, 612); // Letter landscape

        // Act & Assert
        pageSize.Orientation.Should().Be(PageOrientation.Landscape);
    }

    [Theory]
    [InlineData(612, 792)]   // Letter
    [InlineData(595, 842)]   // A4
    [InlineData(612, 1008)]  // Legal
    [InlineData(842, 1191)]  // A3
    [InlineData(792, 1224)]  // Tabloid
    public void PredefinedSizes_HaveCorrectDimensions(double width, double height)
    {
        // Act & Assert
        PageSize pageSize = (width, height) switch
        {
            (612, 792) => PageSize.Letter,
            (595, 842) => PageSize.A4,
            (612, 1008) => PageSize.Legal,
            (842, 1191) => PageSize.A3,
            (792, 1224) => PageSize.Tabloid,
            _ => throw new ArgumentException("Unknown predefined size")
        };

        pageSize.Width.Should().Be(width);
        pageSize.Height.Should().Be(height);
    }

    [Fact]
    public void GetSizeInInches_ConvertsPointsToInches()
    {
        // Arrange
        var pageSize = new PageSize(72, 72); // 1 inch square

        // Act
        var sizeInInches = pageSize.GetSizeInInches();

        // Assert
        sizeInInches.Width.Should().BeApproximately(1.0, 0.01);
        sizeInInches.Height.Should().BeApproximately(1.0, 0.01);
    }

    [Fact]
    public void GetSizeInMillimeters_ConvertsPointsToMillimeters()
    {
        // Arrange
        var pageSize = new PageSize(72, 72); // 1 inch square = 25.4mm

        // Act
        var sizeInMm = pageSize.GetSizeInMillimeters();

        // Assert
        sizeInMm.Width.Should().BeApproximately(25.4, 0.1);
        sizeInMm.Height.Should().BeApproximately(25.4, 0.1);
    }

    [Fact]
    public void LetterSize_HasCorrectDimensions()
    {
        // Act
        var letter = PageSize.Letter;

        // Assert
        letter.Width.Should().Be(612);
        letter.Height.Should().Be(792);
        letter.Orientation.Should().Be(PageOrientation.Portrait);
    }

    [Fact]
    public void A4Size_HasCorrectDimensions()
    {
        // Act
        var a4 = PageSize.A4;

        // Assert
        a4.Width.Should().Be(595);
        a4.Height.Should().Be(842);
        a4.Orientation.Should().Be(PageOrientation.Portrait);
    }

    [Fact]
    public void Clone_CreatesIndependentCopy()
    {
        // Arrange
        var original = new PageSize(100, 200);

        // Act
        var clone = original.Clone();

        // Assert
        clone.Should().NotBeSameAs(original);
        clone.Width.Should().Be(original.Width);
        clone.Height.Should().Be(original.Height);
    }

    [Fact]
    public void Equals_WithSameDimensions_ReturnsTrue()
    {
        // Arrange
        var size1 = new PageSize(612, 792);
        var size2 = new PageSize(612, 792);

        // Act
        var result = size1.Equals(size2);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void Equals_WithDifferentDimensions_ReturnsFalse()
    {
        // Arrange
        var size1 = new PageSize(612, 792);
        var size2 = new PageSize(595, 842);

        // Act
        var result = size1.Equals(size2);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void GetHashCode_WithSameDimensions_ReturnsSameHashCode()
    {
        // Arrange
        var size1 = new PageSize(612, 792);
        var size2 = new PageSize(612, 792);

        // Act
        var hash1 = size1.GetHashCode();
        var hash2 = size2.GetHashCode();

        // Assert
        hash1.Should().Be(hash2);
    }

    [Fact]
    public void ToString_ReturnsFormattedString()
    {
        // Arrange
        var pageSize = new PageSize(612, 792);

        // Act
        var result = pageSize.ToString();

        // Assert
        result.Should().Contain("612");
        result.Should().Contain("792");
        result.Should().Contain("pt");
        result.Should().Contain("Portrait");
    }

    [Fact]
    public void PredefinedSizes_AreDistinct()
    {
        // Arrange
        var predefinedSizes = new[]
        {
            PageSize.Letter,
            PageSize.A4,
            PageSize.Legal,
            PageSize.A3,
            PageSize.Tabloid
        };

        // Act & Assert
        predefinedSizes.Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void PageSize_CanRepresentSquarePage()
    {
        // Arrange
        var square = new PageSize(100, 100);

        // Act & Assert
        square.Orientation.Should().Be(PageOrientation.Portrait); // Equal dimensions default to portrait
    }

    [Fact]
    public void PageSize_CanHandleLargeDimensions()
    {
        // Arrange
        var large = new PageSize(10000, 15000);

        // Act & Assert
        large.Width.Should().Be(10000);
        large.Height.Should().Be(15000);
    }

    [Fact]
    public void PageSize_CanHandleSmallDimensions()
    {
        // Arrange
        var small = new PageSize(10, 20);

        // Act & Assert
        small.Width.Should().Be(10);
        small.Height.Should().Be(20);
    }

    [Fact]
    public void Clone_DoesNotAffectOriginal()
    {
        // Arrange
        var original = new PageSize(100, 200);

        // Act
        var clone = original.Clone();
        // Note: PageSize is immutable, so we can't modify it anyway
        // This test ensures the clone is a different instance

        // Assert
        clone.Should().NotBeSameAs(original);
    }
}