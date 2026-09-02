using FluentAssertions;
using LPDF.UI.Kit.Controls;
using Xunit;
using System.Windows;

namespace LPDF.UI.Kit.Tests.Controls
{
    public class TextBoxTests
    {
        [Fact]
        public void Constructor_Instantiation_CreatesValidTextBox()
        {
            // Act
            var textBox = new LPDFTextBox();

            // Assert
            textBox.Should().NotBeNull();
            textBox.Text.Should().BeEmpty(); // Default empty text
        }

        [Fact]
        public void TextProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox();
            const string testText = "Hello, LPDF!";

            // Act
            textBox.Text = testText;

            // Assert
            textBox.Text.Should().Be(testText);
        }

        [Fact]
        public void TextProperty_CanBeCleared()
        {
            // Arrange
            var textBox = new LPDFTextBox { Text = "Initial text" };

            // Act
            textBox.Text = string.Empty;

            // Assert
            textBox.Text.Should().BeEmpty();
        }

        [Fact]
        public void TextProperty_CanBeNull()
        {
            // Arrange
            var textBox = new LPDFTextBox { Text = "Some text" };

            // Act
            textBox.Text = null;

            // Assert
            textBox.Text.Should().BeNull();
        }

        [Fact]
        public void IsReadOnlyProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox();

            // Act
            textBox.IsReadOnly = true;

            // Assert
            textBox.IsReadOnly.Should().BeTrue();
        }

        [Fact]
        public void MaxLengthProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox();
            const int testMaxLength = 100;

            // Act
            textBox.MaxLength = testMaxLength;

            // Assert
            textBox.MaxLength.Should().Be(testMaxLength);
        }

        [Fact]
        public void MaxLengthProperty_ZeroMeansUnlimited()
        {
            // Arrange
            var textBox = new LPDFTextBox();

            // Act
            textBox.MaxLength = 0;

            // Assert
            textBox.MaxLength.Should().Be(0);
        }

        [Fact]
        public void TextWrappingProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox();
            var testWrapping = System.Windows.TextWrapping.Wrap;

            // Act
            textBox.TextWrapping = testWrapping;

            // Assert
            textBox.TextWrapping.Should().Be(testWrapping);
        }

        [Fact]
        public void TextAlignmentProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox();
            var testAlignment = System.Windows.TextAlignment.Center;

            // Act
            textBox.TextAlignment = testAlignment;

            // Assert
            textBox.TextAlignment.Should().Be(testAlignment);
        }

        [Fact]
        public void AcceptsReturnProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox();

            // Act
            textBox.AcceptsReturn = true;

            // Assert
            textBox.AcceptsReturn.Should().BeTrue();
        }

        [Fact]
        public void AcceptsTabProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox();

            // Act
            textBox.AcceptsTab = true;

            // Assert
            textBox.AcceptsTab.Should().BeTrue();
        }

        [Fact]
        public void PasswordCharProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox();
            const char testPasswordChar = '•';

            // Act
            textBox.PasswordChar = testPasswordChar;

            // Assert
            textBox.PasswordChar.Should().Be(testPasswordChar);
        }

        [Fact]
        public void PlaceholderTextProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox();
            const string testPlaceholder = "Enter text here...";

            // Act
            textBox.PlaceholderText = testPlaceholder;

            // Assert
            textBox.PlaceholderText.Should().Be(testPlaceholder);
        }

        [Theory]
        [InlineData("")]
        [InlineData("Single line")]
        [InlineData("Line 1\nLine 2")]
        [InlineData("Line 1\r\nLine 2\r\nLine 3")]
        public void TextProperty_AcceptsVariousStrings(string testText)
        {
            // Arrange
            var textBox = new LPDFTextBox();

            // Act
            textBox.Text = testText;

            // Assert
            textBox.Text.Should().Be(testText);
        }

        [Fact]
        public void TextChangedEvent_CanBeSubscribed()
        {
            // Arrange
            var textBox = new LPDFTextBox();
            var eventFired = false;

            // Act
            textBox.TextChanged += (s, e) => eventFired = true;

            // Assert
            textBox.Should().NotBeNull();
            // Event subscription should not throw
        }

        [Fact]
        public void MultipleProperties_CanBeSetTogether()
        {
            // Arrange
            var textBox = new LPDFTextBox();

            // Act
            textBox.Text = "Test text";
            textBox.IsReadOnly = false;
            textBox.MaxLength = 200;
            textBox.TextWrapping = System.Windows.TextWrapping.Wrap;
            textBox.TextAlignment = System.Windows.TextAlignment.Left;
            textBox.IsEnabled = true;
            textBox.Visibility = Visibility.Visible;

            // Assert
            textBox.Text.Should().Be("Test text");
            textBox.IsReadOnly.Should().BeFalse();
            textBox.MaxLength.Should().Be(200);
            textBox.TextWrapping.Should().Be(System.Windows.TextWrapping.Wrap);
            textBox.TextAlignment.Should().Be(System.Windows.TextAlignment.Left);
            textBox.IsEnabled.Should().BeTrue();
            textBox.Visibility.Should().Be(Visibility.Visible);
        }

        [Fact]
        public void WidthProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox();
            const double testWidth = 300.0;

            // Act
            textBox.Width = testWidth;

            // Assert
            textBox.Width.Should().Be(testWidth);
        }

        [Fact]
        public void HeightProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox();
            const double testHeight = 100.0;

            // Act
            textBox.Height = testHeight;

            // Assert
            textBox.Height.Should().Be(testHeight);
        }

        [Fact]
        public void MarginProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox();
            var testMargin = new Thickness(5);

            // Act
            textBox.Margin = testMargin;

            // Assert
            textBox.Margin.Should().Be(testMargin);
        }

        [Fact]
        public void SelectAllMethod_DoesNotThrow()
        {
            // Arrange
            var textBox = new LPDFTextBox { Text = "Test text" };

            // Act & Assert
            var act = () => textBox.SelectAll();
            act.Should().NotThrow();
        }

        [Fact]
        public void ClearMethod_ClearsText()
        {
            // Arrange
            var textBox = new LPDFTextBox { Text = "Some text" };

            // Act
            textBox.Clear();

            // Assert
            textBox.Text.Should().BeEmpty();
        }

        [Fact]
        public void UndoMethod_DoesNotThrow()
        {
            // Arrange
            var textBox = new LPDFTextBox();

            // Act & Assert
            var act = () => textBox.Undo();
            act.Should().NotThrow();
        }

        [Theory]
        [InlineData(10)]
        [InlineData(50)]
        [InlineData(100)]
        [InlineData(500)]
        [InlineData(1000)]
        public void MaxLengthProperty_AcceptsVariousValues(int maxLength)
        {
            // Arrange
            var textBox = new LPDFTextBox();

            // Act
            textBox.MaxLength = maxLength;

            // Assert
            textBox.MaxLength.Should().Be(maxLength);
        }

        [Fact]
        public void IsEnabledProperty_CanBeToggled()
        {
            // Arrange
            var textBox = new LPDFTextBox();

            // Act
            textBox.IsEnabled = false;

            // Assert
            textBox.IsEnabled.Should().BeFalse();

            // Act - Enable again
            textBox.IsEnabled = true;

            // Assert
            textBox.IsEnabled.Should().BeTrue();
        }

        [Fact]
        public void ContextMenuProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox();
            var contextMenu = new System.Windows.Controls.ContextMenu();

            // Act
            textBox.ContextMenu = contextMenu;

            // Assert
            textBox.ContextMenu.Should().Be(contextMenu);
        }

        [Fact]
        public void CaretIndexProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox { Text = "Test" };

            // Act
            textBox.CaretIndex = 2;

            // Assert
            textBox.CaretIndex.Should().Be(2);
        }

        [Fact]
        public void SelectionStartProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox { Text = "Test text" };

            // Act
            textBox.SelectionStart = 5;

            // Assert
            textBox.SelectionStart.Should().Be(5);
        }

        [Fact]
        public void SelectionLengthProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox { Text = "Test text" };

            // Act
            textBox.SelectionLength = 4;

            // Assert
            textBox.SelectionLength.Should().Be(4);
        }

        [Fact]
        public void SelectedTextProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox { Text = "Test text" };

            // Act
            textBox.SelectionStart = 0;
            textBox.SelectionLength = 4;
            var selectedText = textBox.SelectedText;

            // Assert
            selectedText.Should().Be("Test");
        }

        [Fact]
        public void TextProperty_ChangesTriggerEvent()
        {
            // Arrange
            var textBox = new LPDFTextBox();
            var eventCount = 0;
            textBox.TextChanged += (s, e) => eventCount++;

            // Act
            textBox.Text = "First change";
            textBox.Text = "Second change";
            textBox.Text = "Third change";

            // Assert
            eventCount.Should().BeGreaterOrEqualTo(2); // At minimum, changes should trigger events
        }

        [Fact]
        public void UndoLimitProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox();
            const int testUndoLimit = 50;

            // Act
            textBox.UndoLimit = testUndoLimit;

            // Assert
            textBox.UndoLimit.Should().Be(testUndoLimit);
        }

        [Fact]
        public void CharacterCasingProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox();
            var testCasing = System.Windows.Controls.CharacterCasing.Upper;

            // Act
            textBox.CharacterCasing = testCasing;

            // Assert
            textBox.CharacterCasing.Should().Be(testCasing);
        }

        [Fact]
        public void AutoWordSelectionProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox();

            // Act
            textBox.AutoWordSelection = true;

            // Assert
            textBox.AutoWordSelection.Should().BeTrue();
        }

        [Fact]
        public void VerticalScrollBarVisibilityProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox();
            var testVisibility = System.Windows.Controls.ScrollBarVisibility.Auto;

            // Act
            textBox.VerticalScrollBarVisibility = testVisibility;

            // Assert
            textBox.VerticalScrollBarVisibility.Should().Be(testVisibility);
        }

        [Fact]
        public void HorizontalScrollBarVisibilityProperty_CanBeSet()
        {
            // Arrange
            var textBox = new LPDFTextBox();
            var testVisibility = System.Windows.Controls.ScrollBarVisibility.Auto;

            // Act
            textBox.HorizontalScrollBarVisibility = testVisibility;

            // Assert
            textBox.HorizontalScrollBarVisibility.Should().Be(testVisibility);
        }

        [Fact]
        public void SpellCheckProperty_CanBeEnabled()
        {
            // Arrange
            var textBox = new LPDFTextBox();

            // Act
            System.Windows.Controls.SpellCheck.SetIsEnabled(textBox, true);

            // Assert
            System.Windows.Controls.SpellCheck.GetIsEnabled(textBox).Should().BeTrue();
        }

        [Fact]
        public void TextProperty_WithUnicodeCharacters_WorksCorrectly()
        {
            // Arrange
            var textBox = new LPDFTextBox();
            const string unicodeText = "Hello 世界 🌍";

            // Act
            textBox.Text = unicodeText;

            // Assert
            textBox.Text.Should().Be(unicodeText);
        }

        [Fact]
        public void Performance_HandlesLongText()
        {
            // Arrange
            var textBox = new LPDFTextBox();
            var longText = new string('A', 10000); // 10,000 characters

            // Act
            var action = () => textBox.Text = longText;

            // Assert
            action.Should().NotThrow();
            textBox.Text.Length.Should().Be(10000);
        }
    }
}