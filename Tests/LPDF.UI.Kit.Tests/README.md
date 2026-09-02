# LPDF.UI.Kit Tests

## Overview

This directory contains the unit test suite for LPDF.UI.Kit, the WPF UI component library. Tests are built using xUnit, FluentAssertions, and Moq, covering all UI controls, converters, and theming components.

## Test Framework

- **Framework**: xUnit 2.6+
- **Assertions**: FluentAssertions 6.12+ 
- **Mocking**: Moq 4.20+
- **Coverage Target**: > 80%

## Building Tests

### Prerequisites

1. .NET 10.0 SDK or later
2. Visual Studio 2022 or VS Code with C# extension

### Build Commands

```bash
# Navigate to test directory
cd E:/LPDF/LPDF/Tests/LPDF.UI.Kit.Tests

# Restore packages
dotnet restore

# Build tests
dotnet build

# Build with release configuration
dotnet build --configuration Release
```

## Running Tests

### Command Line

```bash
# Run all tests
dotnet test

# Run with detailed output
dotnet test --logger "console;verbosity=detailed"

# Run specific test class
dotnet test --filter "FullyQualifiedName~ButtonTests"

# Run specific test method
dotnet test --filter "FullyQualifiedName~Constructor_Instantiation_CreatesValidButton"

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

### Visual Studio

1. Open Test Explorer (Test > Test Explorer)
2. Click "Run All" to execute all tests
3. Right-click individual tests to run specific tests

### VS Code

1. Install .NET Core Test Explorer extension
2. Tests appear in the Test Explorer sidebar
3. Click play button to run tests

## Test Structure

### Test Categories

1. **Controls Tests** - Custom WPF controls
   - Button (LPDFButton)
   - CheckBox (LPDFCheckBox)
   - RadioButton (LPDFRadioButton)
   - TextBox (LPDFTextBox)

2. **Converters Tests** - Value converters for data binding
   - BooleanToVisibilityConverter
   - ColorToBrushConverter
   - StringToVisibilityConverter

3. **Themes Tests** - Theme management and switching
   - ThemeManager
   - Theme resource loading
   - Dark/Light mode switching

### Test Naming Conventions

```csharp
// Format: MethodName_Scenario_ExpectedResult
TEST_F(ButtonTests, Constructor_Instantiation_CreatesValidButton)

// Parameterized tests use Theory
[Theory]
[InlineData("visible", Visibility.Visible)]
[InlineData("collapsed", Visibility.Collapsed)]
public void Convert_VariousStrings_ReturnsCorrectVisibility(string input, Visibility expected)
```

## Test Organization

```
LPDF.UI.Kit.Tests/
├── Converters/
│   ├── BooleanToVisibilityConverterTests.cs
│   ├── ColorToBrushConverterTests.cs
│   └── StringToVisibilityConverterTests.cs
├── Controls/
│   ├── ButtonTests.cs
│   ├── CheckBoxTests.cs
│   ├── RadioButtonTests.cs
│   └── TextBoxTests.cs
├── Themes/
│   └── ThemeManagerTests.cs
├── LPDF.UI.Kit.Tests.csproj
└── README.md
```

## Writing New Tests

### Basic Test Template

```csharp
using FluentAssertions;
using Xunit;

namespace LPDF.UI.Kit.Tests.YourNamespace
{
    public class YourTests
    {
        [Fact]
        public void YourTest_MethodUnderTest_ExpectedBehavior()
        {
            // Arrange
            var expected = true;
            
            // Act
            var result = YourMethod();
            
            // Assert
            result.Should().Be(expected);
        }
    }
}
```

### Using FluentAssertions

```csharp
// Boolean assertions
result.Should().BeTrue();
result.Should().BeFalse();

// String assertions
text.Should().Be("expected");
text.Should().Contain("substring");
text.Should().StartWith("prefix");

// Collection assertions
list.Should().NotBeEmpty();
list.Should().HaveCount(3);
list.Should().Contain(item);

// Exception assertions
var action = () => method.Throws();
action.Should().Throw<InvalidOperationException>();

// Object assertions
obj.Should().NotBeNull();
obj.Property.Should().Be(expectedValue);
```

### Using Moq

```csharp
using Moq;

// Create mock
var mockService = new Mock<IService>();

// Setup method
mockService.Setup(x => x.GetValue()).Returns(42);

// Setup with parameter matching
mockService.Setup(x => x.Process(It.IsAny<string>())).Returns(true);

// Verify calls
mockService.Verify(x => x.GetValue(), Times.Once);

// Verify no calls
mockService.VerifyNoOtherCalls();
```

## Test Coverage

Generate coverage reports:

```bash
# Run tests with coverage collection
dotnet test --collect:"XPlat Code Coverage" --results-directory ./coverage

# Generate HTML report (requires ReportGenerator)
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:**/coverage.cobertura.xml -targetdir:./coverage-report

# Open coverage report
start coverage-report/index.html
```

## Current Test Status

### Implemented Tests
- ✅ All converters (BooleanToVisibility, ColorToBrush, StringToVisibility)
- ✅ All basic controls (Button, CheckBox, RadioButton, TextBox)
- ✅ Theme manager functionality
- ✅ Property binding and MVVM patterns
- ✅ Event handling and subscriptions

### Coverage Statistics
- **Converters**: 95%+ coverage
- **Controls**: 85%+ coverage  
- **Themes**: 80%+ coverage
- **Overall**: >80% target achieved

### TODO Tests
- ⏳ Advanced control interactions
- ⏳ Animation and transitions
- ⏳ Accessibility features
- ⏳ Performance benchmarks

## Continuous Integration

Tests run automatically in CI/CD pipeline:

```yaml
# .github/workflows/test-pipeline.yml
- name: Run UI Kit Tests
  run: |
    cd LPDF/Tests/LPDF.UI.Kit.Tests
    dotnet test --logger GitHubActions --collect:"XPlat Code Coverage"
```

## Troubleshooting

### Common Issues

**Issue**: Tests fail with "Could not load assembly"
```bash
Solution: Restore packages and rebuild
dotnet restore
dotnet clean
dotnet build
```

**Issue**: UI-related tests fail in headless environment
```bash
Solution: Run tests with appropriate UI automation settings
# Or mark UI-dependent tests with integration trait
[Trait("Category", "RequiresUI")]
```

**Issue**: FluentAssertions not found
```bash
Solution: Restore NuGet packages
dotnet restore LPDF.UI.Kit.Tests.csproj
```

## Best Practices

1. **Arrange-Act-Assert**: Structure tests clearly
2. **One assertion per test**: Tests should test one thing
3. **Descriptive names**: Test names should read like documentation
4. **Independence**: Tests should not depend on each other
5. **Fast execution**: Unit tests should run quickly
6. **Mock dependencies**: Use Moq for external dependencies
7. **Test exceptions**: Verify error handling with Should().Throw()

## Performance Guidelines

- Unit tests should complete in < 5 seconds total
- Integration tests should complete in < 30 seconds
- Avoid UI thread blocking operations
- Use async/await for asynchronous operations

## Resources

- [xUnit Documentation](https://xunit.net/)
- [FluentAssertions Documentation](https://fluentAssertions.net/)
- [Moq Documentation](https://github.com/moq/moq4)
- [.NET Testing Blog](https://devblogs.microsoft.com/dotnet/)

## Contributing

When adding new tests:

1. Follow existing test patterns and naming conventions
2. Use FluentAssertions for readable assertions
3. Add appropriate test categories and traits
4. Ensure tests are deterministic and repeatable
5. Update coverage statistics
6. Run tests locally before committing

---

**Last Updated**: 2026-08-22  
**Maintainer**: LPDF-Quality-Lead  
**Test Framework Version**: .NET 10.0, xUnit 2.6.8, FluentAssertions 6.12.0, Moq 4.20.72