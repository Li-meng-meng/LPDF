using FluentAssertions;
using LPDF.UI.Kit.Converters;
using System.Windows.Media;
using Xunit;

namespace LPDF.UI.Kit.Tests.Converters
{
    public class ColorToBrushConverterTests
    {
        private readonly ColorToBrushConverter _converter;

        public ColorToBrushConverterTests()
        {
            _converter = new ColorToBrushConverter();
        }

        [Fact]
        public void Convert_ValidColor_ReturnsSolidColorBrush()
        {
            // Arrange
            var testColor = Colors.Red;

            // Act
            var result = _converter.Convert(testColor, null, null, null);

            // Assert
            result.Should().BeOfType<SolidColorBrush>();
            var brush = (SolidColorBrush)result;
            brush.Color.Should().Be(testColor);
        }

        [Fact]
        public void Convert_WhiteColor_ReturnsWhiteBrush()
        {
            // Act
            var result = _converter.Convert(Colors.White, null, null, null);

            // Assert
            var brush = result.Should().BeOfType<SolidColorBrush>().Subject;
            brush.Color.Should().Be(Colors.White);
        }

        [Fact]
        public void Convert_BlackColor_ReturnsBlackBrush()
        {
            // Act
            var result = _converter.Convert(Colors.Black, null, null, null);

            // Assert
            var brush = result.Should().BeOfType<SolidColorBrush>().Subject;
            brush.Color.Should().Be(Colors.Black);
        }

        [Fact]
        public void Convert_TransparentColor_ReturnsTransparentBrush()
        {
            // Act
            var result = _converter.Convert(Colors.Transparent, null, null, null);

            // Assert
            var brush = result.Should().BeOfType<SolidColorBrush>().Subject;
            brush.Color.A.Should().Be(0);
        }

        [Fact]
        public void Convert_Null_ReturnsNull()
        {
            // Act
            var result = _converter.Convert(null, null, null, null);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public void Convert_CustomColor_ReturnsCorrectBrush()
        {
            // Arrange
            var customColor = Color.FromRgb(128, 64, 192);

            // Act
            var result = _converter.Convert(customColor, null, null, null);

            // Assert
            var brush = result.Should().BeOfType<SolidColorBrush>().Subject;
            brush.Color.Should().Be(customColor);
            brush.Color.R.Should().Be(128);
            brush.Color.G.Should().Be(64);
            brush.Color.B.Should().Be(192);
        }

        [Fact]
        public void Convert_SameColorMultipleTimes_ReturnsSameBrush()
        {
            // Arrange
            var testColor = Colors.Blue;

            // Act
            var result1 = _converter.Convert(testColor, null, null, null);
            var result2 = _converter.Convert(testColor, null, null, null);

            // Assert
            result1.Should().BeOfType<SolidColorBrush>();
            result2.Should().BeOfType<SolidColorBrush>();
            ((SolidColorBrush)result1).Color.Should().Be(((SolidColorBrush)result2).Color);
        }

        [Fact]
        public void Convert_DifferentColors_ReturnsDifferentBrushes()
        {
            // Act
            var redBrush = _converter.Convert(Colors.Red, null, null, null);
            var blueBrush = _converter.Convert(Colors.Blue, null, null, null);

            // Assert
            ((SolidColorBrush)redBrush).Color.Should().NotBe(((SolidColorBrush)blueBrush).Color);
        }

        [Fact]
        public void Convert_Back_NotSupported_ThrowsNotImplementedException()
        {
            // Act
            var act = () => _converter.ConvertBack(null, null, null, null);

            // Assert
            act.Should().Throw<NotImplementedException>();
        }

        [Theory]
        [InlineData("Red")]
        [InlineData("#FF0000")]
        [InlineData(123)]
        public void Convert_InvalidTypes_ReturnsNull(object invalidValue)
        {
            // Act
            var result = _converter.Convert(invalidValue, null, null, null);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public void Convert_WithAlphaChannel_PreservesAlpha()
        {
            // Arrange
            var semiTransparentRed = Color.FromArgb(128, 255, 0, 0);

            // Act
            var result = _converter.Convert(semiTransparentRed, null, null, null);

            // Assert
            var brush = result.Should().BeOfType<SolidColorBrush>().Subject;
            brush.Color.A.Should().Be(128);
            brush.Color.R.Should().Be(255);
        }

        [Fact]
        public void Convert_Performance_HandlesManyConversions()
        {
            // Arrange
            var iterations = 1000;
            var colors = new[] { Colors.Red, Colors.Green, Colors.Blue, Colors.Yellow, Colors.Purple };

            // Act
            var results = new object[iterations];
            for (int i = 0; i < iterations; i++)
            {
                results[i] = _converter.Convert(colors[i % colors.Length], null, null, null);
            }

            // Assert
            results.Should().AllBeOfType<SolidColorBrush>();
        }
    }
}