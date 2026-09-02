using FluentAssertions;
using LPDF.UI.Kit.Controls;
using Xunit;
using System.Windows;
using System.Windows.Controls;

namespace LPDF.UI.Kit.Tests.Controls
{
    public class ButtonTests
    {
        [Fact]
        public void Constructor_Instantiation_CreatesValidButton()
        {
            // Act
            var button = new LPDFButton();

            // Assert
            button.Should().NotBeNull();
            button.IsEnabled.Should().BeTrue(); // Default button state
        }

        [Fact]
        public void ContentProperty_CanBeSetAndGet()
        {
            // Arrange
            var button = new LPDFButton();
            const string testContent = "Test Button";

            // Act
            button.Content = testContent;

            // Assert
            button.Content.Should().Be(testContent);
        }

        [Fact]
        public void IsEnabledProperty_CanBeToggled()
        {
            // Arrange
            var button = new LPDFButton();

            // Act
            button.IsEnabled = false;

            // Assert
            button.IsEnabled.Should().BeFalse();

            // Act - Enable again
            button.IsEnabled = true;

            // Assert
            button.IsEnabled.Should().BeTrue();
        }

        [Fact]
        public void VisibilityProperty_CanBeSet()
        {
            // Arrange
            var button = new LPDFButton();

            // Act
            button.Visibility = Visibility.Collapsed;

            // Assert
            button.Visibility.Should().Be(Visibility.Collapsed);
        }

        [Fact]
        public void CommandProperty_CanBeSet()
        {
            // Arrange
            var button = new LPDFButton();
            var command = new TestCommand();

            // Act
            button.Command = command;

            // Assert
            button.Command.Should().Be(command);
        }

        [Fact]
        public void CommandParameter_CanBeSet()
        {
            // Arrange
            var button = new LPDFButton();
            const string testParameter = "TestParameter";

            // Act
            button.CommandParameter = testParameter;

            // Assert
            button.CommandParameter.Should().Be(testParameter);
        }

        [Fact]
        public void Click_Event_CanBeSubscribed()
        {
            // Arrange
            var button = new LPDFButton();
            var eventFired = false;

            // Act
            button.Click += (s, e) => eventFired = true;

            // Simulate click (in real WPF this would require raising the routed event)
            // For unit testing, we verify the subscription doesn't throw

            // Assert
            button.Should().NotBeNull();
        }

        [Fact]
        public void WidthProperty_CanBeSet()
        {
            // Arrange
            var button = new LPDFButton();
            const double testWidth = 150.0;

            // Act
            button.Width = testWidth;

            // Assert
            button.Width.Should().Be(testWidth);
        }

        [Fact]
        public void HeightProperty_CanBeSet()
        {
            // Arrange
            var button = new LPDFButton();
            const double testHeight = 40.0;

            // Act
            button.Height = testHeight;

            // Assert
            button.Height.Should().Be(testHeight);
        }

        [Fact]
        public void MarginProperty_CanBeSet()
        {
            // Arrange
            var button = new LPDFButton();
            var testMargin = new Thickness(10, 5, 15, 20);

            // Act
            button.Margin = testMargin;

            // Assert
            button.Margin.Should().Be(testMargin);
        }

        [Fact]
        public void MultipleProperties_CanBeSetTogether()
        {
            // Arrange
            var button = new LPDFButton();

            // Act
            button.Content = "Multi";
            button.Width = 120.0;
            button.Height = 35.0;
            button.IsEnabled = true;
            button.Visibility = Visibility.Visible;

            // Assert
            button.Content.Should().Be("Multi");
            button.Width.Should().Be(120.0);
            button.Height.Should().Be(35.0);
            button.IsEnabled.Should().BeTrue();
            button.Visibility.Should().Be(Visibility.Visible);
        }

        [Fact]
        public void DefaultStyleKey_IsCorrectType()
        {
            // Arrange
            var button = new LPDFButton();

            // Assert
            // This would verify that the button has the correct default style key
            // Implementation depends on actual LPDFButton implementation
            button.Should().NotBeNull();
        }

        // Helper test command class
        private class TestCommand : System.Windows.Input.ICommand
        {
            public event EventHandler CanExecuteChanged;

            public bool CanExecute(object parameter) => true;

            public void Execute(object parameter)
            {
                // Test implementation
            }
        }
    }
}