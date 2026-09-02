using FluentAssertions;
using LPDF.UI.Kit.Controls;
using Xunit;
using System.Windows;
using System.Windows.Controls;

namespace LPDF.UI.Kit.Tests.Controls
{
    public class RadioButtonTests
    {
        [Fact]
        public void Constructor_Instantiation_CreatesValidRadioButton()
        {
            // Act
            var radioButton = new LPDFRadioButton();

            // Assert
            radioButton.Should().NotBeNull();
            radioButton.IsChecked.Should().BeFalse(); // Default unchecked state
        }

        [Fact]
        public void IsCheckedProperty_CanBeSetToTrue()
        {
            // Arrange
            var radioButton = new LPDFRadioButton();

            // Act
            radioButton.IsChecked = true;

            // Assert
            radioButton.IsChecked.Should().BeTrue();
        }

        [Fact]
        public void IsCheckedProperty_CanBeSetToFalse()
        {
            // Arrange
            var radioButton = new LPDFRadioButton { IsChecked = true };

            // Act
            radioButton.IsChecked = false;

            // Assert
            radioButton.IsChecked.Should().BeFalse();
        }

        [Fact]
        public void GroupNameProperty_CanBeSet()
        {
            // Arrange
            var radioButton = new LPDFRadioButton();
            const string testGroup = "OptionsGroup";

            // Act
            radioButton.GroupName = testGroup;

            // Assert
            radioButton.GroupName.Should().Be(testGroup);
        }

        [Fact]
        public void ContentProperty_CanBeSet()
        {
            // Arrange
            var radioButton = new LPDFRadioButton();
            const string testContent = "Option 1";

            // Act
            radioButton.Content = testContent;

            // Assert
            radioButton.Content.Should().Be(testContent);
        }

        [Fact]
        public void Checked_Event_CanBeSubscribed()
        {
            // Arrange
            var radioButton = new LPDFRadioButton();
            var eventFired = false;

            // Act
            radioButton.Checked += (s, e) => eventFired = true;

            // Assert
            radioButton.Should().NotBeNull();
            // Event subscription should not throw
        }

        [Fact]
        public void Unchecked_Event_CanBeSubscribed()
        {
            // Arrange
            var radioButton = new LPDFRadioButton();
            var eventFired = false;

            // Act
            radioButton.Unchecked += (s, e) => eventFired = true;

            // Assert
            radioButton.Should().NotBeNull();
            // Event subscription should not throw
        }

        [Fact]
        public void RadioButtonsInSameGroup_ExclusiveBehavior()
        {
            // Arrange
            var group = "TestGroup";
            var radio1 = new LPDFRadioButton { GroupName = group };
            var radio2 = new LPDFRadioButton { GroupName = group };
            var radio3 = new LPDFRadioButton { GroupName = group };

            // Act
            radio1.IsChecked = true;
            radio2.IsChecked = true;

            // Assert
            // In WPF, setting one radio button to true should uncheck others in the same group
            // This test verifies that behavior
            radio1.IsChecked.Should().BeFalse(); // Should be unchecked when radio2 is checked
            radio2.IsChecked.Should().BeTrue();
            radio3.IsChecked.Should().BeFalse();
        }

        [Fact]
        public void RadioButtonsInDifferentGroups_IndependentBehavior()
        {
            // Arrange
            var radio1 = new LPDFRadioButton { GroupName = "Group1" };
            var radio2 = new LPDFRadioButton { GroupName = "Group2" };

            // Act
            radio1.IsChecked = true;
            radio2.IsChecked = true;

            // Assert
            // Radio buttons in different groups should be independent
            radio1.IsChecked.Should().BeTrue();
            radio2.IsChecked.Should().BeTrue();
        }

        [Fact]
        public void RadioButtonsWithoutGroupName_IndependentBehavior()
        {
            // Arrange
            var radio1 = new LPDFRadioButton(); // No group name
            var radio2 = new LPDFRadioButton(); // No group name

            // Act
            radio1.IsChecked = true;
            radio2.IsChecked = true;

            // Assert
            // Radio buttons without group names should be independent
            radio1.IsChecked.Should().BeTrue();
            radio2.IsChecked.Should().BeTrue();
        }

        [Fact]
        public void MultipleProperties_CanBeSetTogether()
        {
            // Arrange
            var radioButton = new LPDFRadioButton();

            // Act
            radioButton.Content = "Test Option";
            radioButton.IsChecked = true;
            radioButton.GroupName = "TestGroup";
            radioButton.IsEnabled = true;
            radioButton.Visibility = Visibility.Visible;

            // Assert
            radioButton.Content.Should().Be("Test Option");
            radioButton.IsChecked.Should().BeTrue();
            radioButton.GroupName.Should().Be("TestGroup");
            radioButton.IsEnabled.Should().BeTrue();
            radioButton.Visibility.Should().Be(Visibility.Visible);
        }

        [Fact]
        public void CommandProperty_CanBeSet()
        {
            // Arrange
            var radioButton = new LPDFRadioButton();
            var command = new TestCommand();

            // Act
            radioButton.Command = command;

            // Assert
            radioButton.Command.Should().Be(command);
        }

        [Fact]
        public void CommandParameter_CanBeSet()
        {
            // Arrange
            var radioButton = new LPDFRadioButton();
            const string testParameter = "RadioParam";

            // Act
            radioButton.CommandParameter = testParameter;

            // Assert
            radioButton.CommandParameter.Should().Be(testParameter);
        }

        [Theory]
        [InlineData("")]
        [InlineData("Group1")]
        [InlineData("Test_Group_123")]
        [InlineData("Special-Chars-123")]
        public void GroupNameProperty_AcceptsVariousStrings(string groupName)
        {
            // Arrange
            var radioButton = new LPDFRadioButton();

            // Act
            radioButton.GroupName = groupName;

            // Assert
            radioButton.GroupName.Should().Be(groupName);
        }

        [Fact]
        public void NullGroupNameProperty_HandlesGracefully()
        {
            // Arrange
            var radioButton = new LPDFRadioButton { GroupName = "Test" };

            // Act
            radioButton.GroupName = null;

            // Assert
            radioButton.GroupName.Should().BeNull();
        }

        [Fact]
        public void IsEnabledProperty_CanBeToggled()
        {
            // Arrange
            var radioButton = new LPDFRadioButton();

            // Act
            radioButton.IsEnabled = false;

            // Assert
            radioButton.IsEnabled.Should().BeFalse();

            // Act - Enable again
            radioButton.IsEnabled = true;

            // Assert
            radioButton.IsEnabled.Should().BeTrue();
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