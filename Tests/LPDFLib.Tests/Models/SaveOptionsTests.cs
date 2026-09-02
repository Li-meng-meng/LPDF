using FluentAssertions;
using LPDF.Core.Models;
using Xunit;

namespace LPDFLib.Tests.Models;

/// <summary>
/// Unit tests for SaveOptions class
/// Tests save options configuration, defaults, and cloning
/// </summary>
public class SaveOptionsTests
{
    [Fact]
    public void DefaultConstructor_CreatesValidOptions()
    {
        // Act
        var options = new SaveOptions();

        // Assert
        options.Should().NotBeNull();
        options.SaveMode.Should().Be(SaveMode.Incremental);
        options.Linearize.Should().BeFalse();
        options.PreserveMetadata.Should().BeTrue();
        options.PreserveForms.Should().BeTrue();
        options.PreserveAnnotations.Should().BeTrue();
        options.CreateBackup.Should().BeFalse();
    }

    [Fact]
    public void SaveMode_CanBeSet()
    {
        // Arrange
        var options = new SaveOptions();

        // Act
        options.SaveMode = SaveMode.Full;

        // Assert
        options.SaveMode.Should().Be(SaveMode.Full);
    }

    [Fact]
    public void Linearize_CanBeSet()
    {
        // Arrange
        var options = new SaveOptions();

        // Act
        options.Linearize = true;

        // Assert
        options.Linearize.Should().BeTrue();
    }

    [Fact]
    public void PreserveMetadata_CanBeSet()
    {
        // Arrange
        var options = new SaveOptions();

        // Act
        options.PreserveMetadata = false;

        // Assert
        options.PreserveMetadata.Should().BeFalse();
    }

    [Fact]
    public void PreserveForms_CanBeSet()
    {
        // Arrange
        var options = new SaveOptions();

        // Act
        options.PreserveForms = false;

        // Assert
        options.PreserveForms.Should().BeFalse();
    }

    [Fact]
    public void PreserveAnnotations_CanBeSet()
    {
        // Arrange
        var options = new SaveOptions();

        // Act
        options.PreserveAnnotations = false;

        // Assert
        options.PreserveAnnotations.Should().BeFalse();
    }

    [Fact]
    public void CreateBackup_CanBeSet()
    {
        // Arrange
        var options = new SaveOptions();

        // Act
        options.CreateBackup = true;

        // Assert
        options.CreateBackup.Should().BeTrue();
    }

    [Fact]
    public void Clone_CreatesIndependentCopy()
    {
        // Arrange
        var original = new SaveOptions
        {
            SaveMode = SaveMode.Linearized,
            Linearize = true,
            PreserveMetadata = false,
            PreserveForms = false,
            PreserveAnnotations = false,
            CreateBackup = true
        };

        // Act
        var clone = original.Clone();

        // Assert
        clone.Should().NotBeSameAs(original);
        clone.SaveMode.Should().Be(original.SaveMode);
        clone.Linearize.Should().Be(original.Linearize);
        clone.PreserveMetadata.Should().Be(original.PreserveMetadata);
        clone.PreserveForms.Should().Be(original.PreserveForms);
        clone.PreserveAnnotations.Should().Be(original.PreserveAnnotations);
        clone.CreateBackup.Should().Be(original.CreateBackup);
    }

    [Fact]
    public void Clone_DoesNotAffectOriginal()
    {
        // Arrange
        var original = new SaveOptions();
        var clone = original.Clone();

        // Act
        clone.SaveMode = SaveMode.Full;
        clone.Linearize = true;
        clone.PreserveMetadata = false;

        // Assert
        original.SaveMode.Should().Be(SaveMode.Incremental);
        original.Linearize.Should().BeFalse();
        original.PreserveMetadata.Should().BeTrue();
    }

    [Fact]
    public void AllSaveModes_AreDistinct()
    {
        // Arrange
        var modes = new[]
        {
            SaveMode.Incremental,
            SaveMode.Full,
            SaveMode.Linearized
        };

        // Act & Assert
        modes.Should().OnlyHaveUniqueItems();
    }

    [Fact]
    public void SaveOptions_WithAllPreserveFlagsTrue()
    {
        // Arrange
        var options = new SaveOptions
        {
            PreserveMetadata = true,
            PreserveForms = true,
            PreserveAnnotations = true
        };

        // Act & Assert
        options.PreserveMetadata.Should().BeTrue();
        options.PreserveForms.Should().BeTrue();
        options.PreserveAnnotations.Should().BeTrue();
    }

    [Fact]
    public void SaveOptions_WithAllPreserveFlagsFalse()
    {
        // Arrange
        var options = new SaveOptions
        {
            PreserveMetadata = false,
            PreserveForms = false,
            PreserveAnnotations = false
        };

        // Act & Assert
        options.PreserveMetadata.Should().BeFalse();
        options.PreserveForms.Should().BeFalse();
        options.PreserveAnnotations.Should().BeFalse();
    }

    [Fact]
    public void SaveOptions_CanCreateFullSave()
    {
        // Arrange
        var options = new SaveOptions
        {
            SaveMode = SaveMode.Full,
            Linearize = false,
            PreserveMetadata = true,
            PreserveForms = true,
            PreserveAnnotations = true
        };

        // Act & Assert
        options.SaveMode.Should().Be(SaveMode.Full);
        options.Linearize.Should().BeFalse();
    }

    [Fact]
    public void SaveOptions_CanCreateLinearizedSave()
    {
        // Arrange
        var options = new SaveOptions
        {
            SaveMode = SaveMode.Linearized,
            Linearize = true,
            PreserveMetadata = true,
            PreserveForms = true,
            PreserveAnnotations = true
        };

        // Act & Assert
        options.SaveMode.Should().Be(SaveMode.Linearized);
        options.Linearize.Should().BeTrue();
    }

    [Fact]
    public void Clone_MultipleTimes_CreatesIndependentCopies()
    {
        // Arrange
        var original = new SaveOptions { SaveMode = SaveMode.Full };

        // Act
        var clone1 = original.Clone();
        var clone2 = original.Clone();

        // Assert
        clone1.Should().NotBeSameAs(original);
        clone2.Should().NotBeSameAs(original);
        clone1.Should().NotBeSameAs(clone2);
        clone1.SaveMode.Should().Be(SaveMode.Full);
        clone2.SaveMode.Should().Be(SaveMode.Full);
    }
}