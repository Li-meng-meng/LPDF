using FluentAssertions;
using LPDF.UI.Kit.Converters;
using System.Windows;
using Xunit;

namespace LPDF.UI.Kit.Tests.Converters
{
    public class BooleanToVisibilityConverterTests
    {
        private readonly BooleanToVisibilityConverter _converter;

        public BooleanToVisibilityConverterTests()
        {
            _converter = new BooleanToVisibilityConverter();
        }

        [Fact]
        public void Convert_True_ReturnsVisible()
        {
            // Act
            var result = _converter.Convert(true, null, null, null);

            // Assert
            result.Should().Be(Visibility.Visible);
        }

        [Fact]
        public void Convert_False_ReturnsCollapsed()
        {
            // Act
            var result = _converter.Convert(false, null, null, null);

            // Assert
            result.Should().Be(Visibility.Collapsed);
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
        public void Convert_WithStringTrue_ReturnsVisible()
        {
            // Act
            var result = _converter.Convert("true", null, null, null);

            // Assert
            result.Should().Be(Visibility.Visible);
        }

        [Fact]
        public void Convert_WithStringFalse_ReturnsCollapsed()
        {
            // Act
            var result = _converter.Convert("false", null, null, null);

            // Assert
            result.Should().Be(Visibility.Collapsed);
        }

        [Fact]
        public void ConvertBack_Visible_ReturnsTrue()
        {
            // Act
            var result = _converter.ConvertBack(Visibility.Visible, null, null, null);

            // Assert
            result.Should().Be(true);
        }

        [Fact]
        public void ConvertBack_Collapsed_ReturnsFalse()
        {
            // Act
            var result = _converter.ConvertBack(Visibility.Collapsed, null, null, null);

            // Assert
            result.Should().Be(false);
        }

        [Fact]
        public void ConvertBack_Hidden_ReturnsFalse()
        {
            // Act
            var result = _converter.ConvertBack(Visibility.Hidden, null, null, null);

            // Assert
            result.Should().Be(false);
        }

        [Theory]
        [InlineData(1)]
        [InlineData("yes")]
        [InlineData(-1)]
        public void Convert_TruthyValues_ReturnsVisible(object value)
        {
            // Act
            var result = _converter.Convert(value, null, null, null);

            // Assert
            result.Should().Be(Visibility.Visible);
        }

        [Theory]
        [InlineData(0)]
        [InlineData("no")]
        [InlineData("")]
        public void Convert_FalsyValues_ReturnsCollapsed(object value)
        {
            // Act
            var result = _converter.Convert(value, null, null, null);

            // Assert
            result.Should().Be(Visibility.Collapsed);
        }

        [Fact]
        public void Convert_CalledMultipleTimes_ReturnsConsistentResults()
        {
            // Act
            var results = new[]
            {
                _converter.Convert(true, null, null, null),
                _converter.Convert(true, null, null, null),
                _converter.Convert(true, null, null, null)
            };

            // Assert
            results.Should().AllBeEquivalentTo(Visibility.Visible);
        }

        [Fact]
        public void Convert_WithParameter_IgnoresParameter()
        {
            // Act
            var result = _converter.Convert(true, null, "someParameter", null);

            // Assert
            result.Should().Be(Visibility.Visible);
        }

        [Fact]
        public void Convert_WithCulture_IgnoresCulture()
        {
            // Act
            var result = _converter.Convert(true, null, null, System.Globalization.CultureInfo.InvariantCulture);

            // Assert
            result.Should().Be(Visibility.Visible);
        }
    }
}