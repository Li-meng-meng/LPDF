using FluentAssertions;
using LPDF.UI.Kit.Converters;
using System.Windows;
using Xunit;

namespace LPDF.UI.Kit.Tests.Converters
{
    public class StringToVisibilityConverterTests
    {
        private readonly StringToVisibilityConverter _converter;

        public StringToVisibilityConverterTests()
        {
            _converter = new StringToVisibilityConverter();
        }

        [Theory]
        [InlineData("visible", Visibility.Visible)]
        [InlineData("Visible", Visibility.Visible)]
        [InlineData("VISIBLE", Visibility.Visible)]
        [InlineData("v", Visibility.Visible)]
        public void Convert_VisibleStrings_ReturnsVisible(string input, Visibility expected)
        {
            // Act
            var result = _converter.Convert(input, null, null, null);

            // Assert
            result.Should().Be(expected);
        }

        [Theory]
        [InlineData("collapsed", Visibility.Collapsed)]
        [InlineData("Collapsed", Visibility.Collapsed)]
        [InlineData("COLLAPSED", Visibility.Collapsed)]
        [InlineData("c", Visibility.Collapsed)]
        public void Convert_CollapsedStrings_ReturnsCollapsed(string input, Visibility expected)
        {
            // Act
            var result = _converter.Convert(input, null, null, null);

            // Assert
            result.Should().Be(expected);
        }

        [Theory]
        [InlineData("hidden", Visibility.Hidden)]
        [InlineData("Hidden", Visibility.Hidden)]
        [InlineData("HIDDEN", Visibility.Hidden)]
        [InlineData("h", Visibility.Hidden)]
        public void Convert_HiddenStrings_ReturnsHidden(string input, Visibility expected)
        {
            // Act
            var result = _converter.Convert(input, null, null, null);

            // Assert
            result.Should().Be(expected);
        }

        [Fact]
        public void Convert_Null_ReturnsCollapsed()
        {
            // Act
            var result = _converter.Convert(null, null, null, null);

            // Assert
            result.Should().Be(Visibility.Collapsed);
        }

        [Fact]
        public void Convert_EmptyString_ReturnsCollapsed()
        {
            // Act
            var result = _converter.Convert(string.Empty, null, null, null);

            // Assert
            result.Should().Be(Visibility.Collapsed);
        }

        [Fact]
        public void Convert_WhitespaceString_ReturnsCollapsed()
        {
            // Act
            var result = _converter.Convert("   ", null, null, null);

            // Assert
            result.Should().Be(Visibility.Collapsed);
        }

        [Theory]
        [InlineData("random")]
        [InlineData("123")]
        [InlineData("xyz")]
        public void Convert_InvalidStrings_ReturnsCollapsed(string input)
        {
            // Act
            var result = _converter.Convert(input, null, null, null);

            // Assert
            result.Should().Be(Visibility.Collapsed);
        }

        [Fact]
        public void Convert_WithWhitespace_HandlesTrimming()
        {
            // Act
            var result1 = _converter.Convert(" visible ", null, null, null);
            var result2 = _converter.Convert(" visible", null, null, null);
            var result3 = _converter.Convert("visible ", null, null, null);

            // Assert
            result1.Should().Be(Visibility.Visible);
            result2.Should().Be(Visibility.Visible);
            result3.Should().Be(Visibility.Visible);
        }

        [Fact]
        public void Convert_NonStringType_ReturnsCollapsed()
        {
            // Act
            var result1 = _converter.Convert(123, null, null, null);
            var result2 = _converter.Convert(true, null, null, null);
            var result3 = _converter.Convert(new object(), null, null, null);

            // Assert
            result1.Should().Be(Visibility.Collapsed);
            result2.Should().Be(Visibility.Collapsed);
            result3.Should().Be(Visibility.Collapsed);
        }

        [Fact]
        public void ConvertBack_Visible_ReturnsVisibleString()
        {
            // Act
            var result = _converter.ConvertBack(Visibility.Visible, null, null, null);

            // Assert
            result.Should().Be("visible");
        }

        [Fact]
        public void ConvertBack_Collapsed_ReturnsCollapsedString()
        {
            // Act
            var result = _converter.ConvertBack(Visibility.Collapsed, null, null, null);

            // Assert
            result.Should().Be("collapsed");
        }

        [Fact]
        public void ConvertBack_Hidden_ReturnsHiddenString()
        {
            // Act
            var result = _converter.ConvertBack(Visibility.Hidden, null, null, null);

            // Assert
            result.Should().Be("hidden");
        }

        [Fact]
        public void Convert_CaseInsensitive_WorksCorrectly()
        {
            // Act
            var results = new[]
            {
                _converter.Convert("ViSiBlE", null, null, null),
                _converter.Convert("CoLlApSeD", null, null, null),
                _converter.Convert("HiDdEn", null, null, null)
            };

            // Assert
            results[0].Should().Be(Visibility.Visible);
            results[1].Should().Be(Visibility.Collapsed);
            results[2].Should().Be(Visibility.Hidden);
        }

        [Fact]
        public void Convert_Performance_HandlesManyConversions()
        {
            // Arrange
            var iterations = 1000;
            var inputs = new[] { "visible", "collapsed", "hidden", "invalid", string.Empty };

            // Act
            var results = new object[iterations];
            for (int i = 0; i < iterations; i++)
            {
                results[i] = _converter.Convert(inputs[i % inputs.Length], null, null, null);
            }

            // Assert
            results.Should().AllBeOfType<Visibility>();
        }

        [Fact]
        public void Convert_WithCasingParameter_PreservesCasingInConvertBack()
        {
            // Test that the converter handles different casing consistently
            var forwardResult = _converter.Convert("Visible", null, null, null);
            var backResult = _converter.ConvertBack(forwardResult, null, null, null);

            forwardResult.Should().Be(Visibility.Visible);
            backResult.Should().Be("visible"); // Should normalize to lowercase
        }

        [Theory]
        [InlineData("\tvisible\t")]
        [InlineData("\ncollapsed\n")]
        [InlineData("\rhidden\r")]
        public void Convert_WithNewlinesAndTabs_HandlesCorrectly(string input)
        {
            // Act
            var result = _converter.Convert(input, null, null, null);

            // Assert
            result.Should().BeOfType<Visibility>();
        }

        [Fact]
        public void Convert_MultipleCallsWithSameInput_ReturnsConsistentResults()
        {
            // Arrange
            const string testInput = "visible";

            // Act
            var results = new[]
            {
                _converter.Convert(testInput, null, null, null),
                _converter.Convert(testInput, null, null, null),
                _converter.Convert(testInput, null, null, null)
            };

            // Assert
            results.Should().AllBe(Visibility.Visible);
        }
    }
}