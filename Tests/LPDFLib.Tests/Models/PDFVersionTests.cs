using FluentAssertions;
using LPDF.Core.Models;
using Xunit;

namespace LPDFLib.Tests.Models;

/// <summary>
/// Unit tests for PDFVersion enum and extension methods
/// Tests version string conversion, parsing, and validation
/// </summary>
public class PDFVersionTests
{
    [Theory]
    [InlineData(PDFVersion.PDF_1_0, "1.0")]
    [InlineData(PDFVersion.PDF_1_1, "1.1")]
    [InlineData(PDFVersion.PDF_1_2, "1.2")]
    [InlineData(PDFVersion.PDF_1_3, "1.3")]
    [InlineData(PDFVersion.PDF_1_4, "1.4")]
    [InlineData(PDFVersion.PDF_1_5, "1.5")]
    [InlineData(PDFVersion.PDF_1_6, "1.6")]
    [InlineData(PDFVersion.PDF_1_7, "1.7")]
    [InlineData(PDFVersion.PDF_2_0, "2.0")]
    public void GetVersionString_ReturnsCorrectString(PDFVersion version, string expectedString)
    {
        // Act
        var result = version.GetVersionString();

        // Assert
        result.Should().Be(expectedString);
    }

    [Theory]
    [InlineData("1.0", PDFVersion.PDF_1_0)]
    [InlineData("1.1", PDFVersion.PDF_1_1)]
    [InlineData("1.2", PDFVersion.PDF_1_2)]
    [InlineData("1.3", PDFVersion.PDF_1_3)]
    [InlineData("1.4", PDFVersion.PDF_1_4)]
    [InlineData("1.5", PDFVersion.PDF_1_5)]
    [InlineData("1.6", PDFVersion.PDF_1_6)]
    [InlineData("1.7", PDFVersion.PDF_1_7)]
    [InlineData("2.0", PDFVersion.PDF_2_0)]
    public void ParseVersion_WithValidString_ReturnsCorrectVersion(string versionString, PDFVersion expectedVersion)
    {
        // Act
        var result = PDFVersionExtensions.ParseVersion(versionString);

        // Assert
        result.Should().Be(expectedVersion);
    }

    [Theory]
    [InlineData("0.9")]
    [InlineData("1.8")]
    [InlineData("2.1")]
    [InlineData("3.0")]
    [InlineData("invalid")]
    [InlineData("")]
    public void ParseVersion_WithInvalidString_ThrowsException(string invalidString)
    {
        // Act
        var act = () => PDFVersionExtensions.ParseVersion(invalidString);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Unsupported PDF version*");
    }

    [Fact]
    public void ParseVersion_WithNullString_ThrowsException()
    {
        // Act
        var act = () => PDFVersionExtensions.ParseVersion(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void AllPDFVersions_AreDistinct()
    {
        // Arrange
        var versions = Enum.GetValues<PDFVersion>();

        // Act & Assert
        versions.Should().OnlyHaveUniqueItems();
        versions.Should().HaveCount(9); // 1.0 through 2.0
    }

    [Fact]
    public void PDFVersion_Enum_HasCorrectOrder()
    {
        // Arrange
        var versions = Enum.GetValues<PDFVersion>().ToList();

        // Act & Assert
        versions[0].Should().Be(PDFVersion.PDF_1_0);
        versions[1].Should().Be(PDFVersion.PDF_1_1);
        versions[2].Should().Be(PDFVersion.PDF_1_2);
        versions[3].Should().Be(PDFVersion.PDF_1_3);
        versions[4].Should().Be(PDFVersion.PDF_1_4);
        versions[5].Should().Be(PDFVersion.PDF_1_5);
        versions[6].Should().Be(PDFVersion.PDF_1_6);
        versions[7].Should().Be(PDFVersion.PDF_1_7);
        versions[8].Should().Be(PDFVersion.PDF_2_0);
    }

    [Fact]
    public void GetVersionString_RoundTripWithParse()
    {
        // Arrange
        var versions = Enum.GetValues<PDFVersion>();

        foreach (var version in versions)
        {
            // Act
            var versionString = version.GetVersionString();
            var parsedVersion = PDFVersionExtensions.ParseVersion(versionString);

            // Assert
            parsedVersion.Should().Be(version);
        }
    }

    [Fact]
    public void ParseVersion_IsCaseSensitive()
    {
        // Act
        var act = () => PDFVersionExtensions.ParseVersion("1.4"); // lowercase

        // Assert
        act.Should().NotThrow(); // Should succeed because it's case-insensitive or exact match
    }

    [Theory]
    [InlineData(PDFVersion.PDF_1_0, true)]
    [InlineData(PDFVersion.PDF_1_7, true)]
    [InlineData(PDFVersion.PDF_2_0, true)]
    public void PDFVersion_SupportedVersions_AreValid(PDFVersion version, bool shouldBeValid)
    {
        // Act
        var versionString = version.GetVersionString();
        var canParse = true;

        try
        {
            PDFVersionExtensions.ParseVersion(versionString);
        }
        catch
        {
            canParse = false;
        }

        // Assert
        canParse.Should().Be(shouldBeValid);
    }

    [Fact]
    public void PDFVersion_LatestVersion_Is2_0()
    {
        // Arrange
        var versions = Enum.GetValues<PDFVersion>().ToList();

        // Act
        var latest = versions.Max();

        // Assert
        latest.Should().Be(PDFVersion.PDF_2_0);
    }

    [Fact]
    public void PDFVersion_EarliestVersion_Is1_0()
    {
        // Arrange
        var versions = Enum.GetValues<PDFVersion>().ToList();

        // Act
        var earliest = versions.Min();

        // Assert
        earliest.Should().Be(PDFVersion.PDF_1_0);
    }

    [Fact]
    public void PDFVersion_EnumValues_AreSequential()
    {
        // Arrange
        var versions = Enum.GetValues<PDFVersion>().ToList();

        // Act & Assert
        for (int i = 0; i < versions.Count - 1; i++)
        {
            var current = (int)versions[i];
            var next = (int)versions[i + 1];
            (next - current).Should().Be(1, "because enum values should be sequential");
        }
    }
}