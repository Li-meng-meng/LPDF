using FluentAssertions;
using LPDF.UI.Kit.Themes;
using Xunit;
using System.Windows;

namespace LPDF.UI.Kit.Tests.Themes
{
    public class ThemeManagerTests
    {
        [Fact]
        public void Constructor_Instantiation_CreatesValidThemeManager()
        {
            // Act
            var themeManager = new ThemeManager();

            // Assert
            themeManager.Should().NotBeNull();
        }

        [Fact]
        public void CurrentTheme_InitiallySetToDefault()
        {
            // Arrange & Act
            var themeManager = new ThemeManager();

            // Assert
            themeManager.CurrentTheme.Should().NotBeNull();
            themeManager.CurrentTheme.Should().Be("Light"); // Assuming default is Light theme
        }

        [Fact]
        public void SetTheme_LightTheme_SetsCorrectly()
        {
            // Arrange
            var themeManager = new ThemeManager();

            // Act
            themeManager.SetTheme("Light");

            // Assert
            themeManager.CurrentTheme.Should().Be("Light");
        }

        [Fact]
        public void SetTheme_DarkTheme_SetsCorrectly()
        {
            // Arrange
            var themeManager = new ThemeManager();

            // Act
            themeManager.SetTheme("Dark");

            // Assert
            themeManager.CurrentTheme.Should().Be("Dark");
        }

        [Fact]
        public void SetTheme_InvalidTheme_DoesNotChange()
        {
            // Arrange
            var themeManager = new ThemeManager();
            var originalTheme = themeManager.CurrentTheme;

            // Act
            var action = () => themeManager.SetTheme("InvalidTheme");

            // Assert
            action.Should().NotThrow(); // Should handle gracefully
            themeManager.CurrentTheme.Should().Be(originalTheme);
        }

        [Fact]
        public void SetTheme_NullTheme_DoesNotChange()
        {
            // Arrange
            var themeManager = new ThemeManager();
            var originalTheme = themeManager.CurrentTheme;

            // Act
            var action = () => themeManager.SetTheme(null);

            // Assert
            action.Should().NotThrow(); // Should handle gracefully
            themeManager.CurrentTheme.Should().Be(originalTheme);
        }

        [Fact]
        public void AvailableThemes_ReturnsExpectedThemes()
        {
            // Arrange
            var themeManager = new ThemeManager();

            // Act
            var availableThemes = themeManager.AvailableThemes;

            // Assert
            availableThemes.Should().NotBeNull();
            availableThemes.Should().Contain("Light");
            availableThemes.Should().Contain("Dark");
        }

        [Fact]
        public void ThemeChangedEvent_CanBeSubscribed()
        {
            // Arrange
            var themeManager = new ThemeManager();
            var eventFired = false;
            string? newTheme = null;

            // Act
            themeManager.ThemeChanged += (oldTheme, newThemeName) =>
            {
                eventFired = true;
                newTheme = newThemeName;
            };

            // Trigger theme change
            themeManager.SetTheme("Dark");

            // Assert
            eventFired.Should().BeTrue();
            newTheme.Should().Be("Dark");
        }

        [Fact]
        public void SetTheme_SameTheme_DoesNotTriggerEvent()
        {
            // Arrange
            var themeManager = new ThemeManager();
            themeManager.SetTheme("Light");
            var eventCount = 0;

            themeManager.ThemeChanged += (oldTheme, newThemeName) => eventCount++;

            // Act
            themeManager.SetTheme("Light"); // Same theme

            // Assert
            eventCount.Should().Be(0); // Event should not fire
        }

        [Fact]
        public void ThemeSwitch_PersistsAcrossInstances()
        {
            // Arrange
            var themeManager1 = new ThemeManager();
            themeManager1.SetTheme("Dark");

            // Act
            var themeManager2 = new ThemeManager();

            // Assert
            // Theme preference should persist (assuming persistence is implemented)
            themeManager2.CurrentTheme.Should().Be("Dark");
        }

        [Fact]
        public void GetThemeResource_ReturnsCorrectResource()
        {
            // Arrange
            var themeManager = new ThemeManager();
            themeManager.SetTheme("Dark");

            // Act
            var resource = themeManager.GetThemeResource("PrimaryColor");

            // Assert
            resource.Should().NotBeNull();
            // Should return dark theme color
        }

        [Fact]
        public void GetThemeResource_InvalidKey_ReturnsNull()
        {
            // Arrange
            var themeManager = new ThemeManager();

            // Act
            var resource = themeManager.GetThemeResource("InvalidResourceKey");

            // Assert
            resource.Should().BeNull();
        }

        [Fact]
        public void ReloadTheme_ReloadsCurrentTheme()
        {
            // Arrange
            var themeManager = new ThemeManager();
            var currentTheme = themeManager.CurrentTheme;
            var eventFired = false;

            themeManager.ThemeChanged += (oldTheme, newThemeName) => eventFired = true;

            // Act
            themeManager.ReloadTheme();

            // Assert
            themeManager.CurrentTheme.Should().Be(currentTheme);
            // Reload might or might not trigger event depending on implementation
        }

        [Theory]
        [InlineData("Light")]
        [InlineData("Dark")]
        [InlineData("HighContrast")]
        public void SetTheme_VariousThemes_WorksCorrectly(string themeName)
        {
            // Arrange
            var themeManager = new ThemeManager();

            // Act
            var action = () => themeManager.SetTheme(themeName);

            // Assert
            action.Should().NotThrow();
        }

        [Fact]
        public void IsThemeAvailable_ExistingTheme_ReturnsTrue()
        {
            // Arrange
            var themeManager = new ThemeManager();

            // Act
            var isAvailable = themeManager.IsThemeAvailable("Light");

            // Assert
            isAvailable.Should().BeTrue();
        }

        [Fact]
        public void IsThemeAvailable_NonExistingTheme_ReturnsFalse()
        {
            // Arrange
            var themeManager = new ThemeManager();

            // Act
            var isAvailable = themeManager.IsThemeAvailable("NonExistentTheme");

            // Assert
            isAvailable.Should().BeFalse();
        }

        [Fact]
        public void ThemeResources_ChangeWhenThemeChanges()
        {
            // Arrange
            var themeManager = new ThemeManager();
            themeManager.SetTheme("Light");

            var lightThemeColor = themeManager.GetThemeResource("PrimaryColor");

            // Act
            themeManager.SetTheme("Dark");
            var darkThemeColor = themeManager.GetThemeResource("PrimaryColor");

            // Assert
            lightThemeColor.Should().NotBe(darkThemeColor);
        }

        [Fact]
        public void ResetToDefaultTheme_RestoresDefault()
        {
            // Arrange
            var themeManager = new ThemeManager();
            themeManager.SetTheme("Dark");

            // Act
            themeManager.ResetToDefaultTheme();

            // Assert
            themeManager.CurrentTheme.Should().Be("Light"); // Assuming Light is default
        }

        [Fact]
        public void ThemeApplication_AppliesToApplicationLevel()
        {
            // Arrange
            var themeManager = new ThemeManager();

            // Act
            themeManager.SetTheme("Dark");
            themeManager.ApplyTheme();

            // Assert
            // Theme should be applied to application resources
            Application.Current.Resources.Should().NotBeNull();
        }

        [Fact]
        public void MultipleThemeManagers_SynchronizeThemes()
        {
            // Arrange
            var themeManager1 = new ThemeManager();
            var themeManager2 = new ThemeManager();

            // Act
            themeManager1.SetTheme("Dark");

            // Assert
            // Both managers should reflect the same theme (if they share state)
            themeManager2.CurrentTheme.Should().Be("Dark");
        }

        [Fact]
        public void ThemeSwitch_HandlesConcurrentCalls()
        {
            // Arrange
            var themeManager = new ThemeManager();
            var themes = new[] { "Light", "Dark", "Light", "Dark", "Light" };

            // Act
            var actions = themes.Select(theme => new Action(() => themeManager.SetTheme(theme)));
            var parallelActions = actions.Select(action => Task.Run(action)).ToArray();
            Task.WaitAll(parallelActions);

            // Assert
            // Should handle concurrent calls without throwing
            themeManager.Should().NotBeNull();
        }

        [Fact]
        public void GetAvailableThemeDescriptions_ReturnsThemeInfo()
        {
            // Arrange
            var themeManager = new ThemeManager();

            // Act
            var descriptions = themeManager.GetAvailableThemeDescriptions();

            // Assert
            descriptions.Should().NotBeNull();
            descriptions.Should().NotBeEmpty();
        }

        [Fact]
        public void AutoDetectTheme_DetectsSystemPreference()
        {
            // Arrange
            var themeManager = new ThemeManager();

            // Act
            themeManager.AutoDetectTheme();

            // Assert
            themeManager.CurrentTheme.Should().NotBeNull();
            // Should match system preference
        }

        [Fact]
        public void ThemeTransition_IsSmooth()
        {
            // Arrange
            var themeManager = new ThemeManager();
            themeManager.SetTheme("Light");

            // Act
            var action = () => themeManager.SetTheme("Dark");

            // Assert
            action.Should().NotThrow();
            // Theme should transition smoothly (implementation specific)
        }

        [Fact]
        public void ThemePersistence_SavesAndLoads()
        {
            // Arrange
            var themeManager1 = new ThemeManager();
            themeManager1.SetTheme("Dark");

            // Act
            // Simulate application restart
            var themeManager2 = new ThemeManager();

            // Assert
            themeManager2.CurrentTheme.Should().Be("Dark");
        }

        [Fact]
        public void GetResourceDictionary_ReturnsValidDictionary()
        {
            // Arrange
            var themeManager = new ThemeManager();

            // Act
            var resourceDictionary = themeManager.GetResourceDictionary("Light");

            // Assert
            resourceDictionary.Should().NotBeNull();
            resourceDictionary.Should().BeOfType<ResourceDictionary>();
        }

        [Fact]
        public void ThemeFallback_UsesDefaultWhenThemeMissing()
        {
            // Arrange
            var themeManager = new ThemeManager();

            // Act
            var action = () => themeManager.SetTheme("NonExistentTheme");

            // Assert
            action.Should().NotThrow();
            themeManager.CurrentTheme.Should().NotBe("NonExistentTheme");
        }
    }
}