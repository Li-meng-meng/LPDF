# LPDF Integration Tests

## Overview

This directory contains integration tests for LPDF that verify the interaction between different components across the entire application stack. Integration tests focus on end-to-end workflows, native-to-managed interop, and component integration.

## Test Framework

- **Framework**: xUnit 2.6+
- **Assertions**: FluentAssertions 6.12+
- **Target**: > 60% coverage of integration scenarios
- **Focus**: Component interaction, not unit testing

## Integration Test Categories

### 1. Document Workflow Tests
Complete end-to-end document operations:
- Load → Modify → Save → Reload workflows
- Multi-document concurrent operations
- Annotation creation and persistence
- Form filling and validation
- Large document processing
- Security (password-protected documents)
- Error recovery for corrupted files

### 2. Native Interop Tests
Native-to-managed boundary testing:
- P/Invoke marshaling correctness
- Memory management across boundaries
- Handle lifetime management
- Error code translation
- Thread safety across boundaries
- Resource cleanup and disposal
- Async operations with native callbacks

### 3. UI Integration Tests
UI component integration:
- UI controls → ViewModel → Native API
- User interaction workflows
- Async operation handling
- Progress reporting
- MVVM pattern validation

### 4. Performance Integration Tests
Real-world performance scenarios:
- Large document handling
- Memory usage under stress
- Concurrent document operations
- Resource cleanup verification

## Building and Running Tests

### Prerequisites

1. .NET 10.0 SDK or later
2. Native LPDFkit library (when available)
3. Test data files in `TestData/` directory

### Build Commands

```bash
# Navigate to integration test directory
cd E:/LPDF/LPDF/Tests/LPDF.Integration.Tests

# Restore packages
dotnet restore

# Build tests
dotnet build

# Build with release configuration
dotnet build --configuration Release
```

### Running Tests

```bash
# Run all integration tests
dotnet test

# Run with detailed output
dotnet test --logger "console;verbosity=detailed"

# Run specific test category
dotnet test --filter "FullyQualifiedName~DocumentWorkflow"

# Run specific test
dotnet test --filter "FullyQualifiedName~DocumentLoadingWorkflow_LoadSaveReload_PreservesContent"

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

## Test Data Organization

Integration tests require sample PDF files:

```
LPDF.Integration.Tests/
├── TestData/
│   ├── valid/
│   │   ├── basic.pdf              # Simple PDF file
│   │   ├── forms.pdf              # PDF with form fields
│   │   ├── annotations.pdf         # PDF with annotations
│   │   ├── encrypted.pdf          # Password-protected PDF
│   │   └── large_100pages.pdf     # Large document
│   ├── corrupted/
│   │   ├── invalid_header.pdf
│   │   └── malformed_streams.pdf
│   └── performance/
│       └── benchmark_reference.pdf
├── Integration/
│   └── DocumentWorkflowTests.cs
├── Interop/
│   └── NativeInteropTests.cs
└── README.md
```

## Writing Integration Tests

### Basic Integration Test Template

```csharp
using FluentAssertions;
using Xunit;
using System.Threading.Tasks;

namespace LPDF.Integration.Tests.YourCategory
{
    public class YourIntegrationTests
    {
        [Fact]
        public async Task CompleteWorkflow_FromStartToFinish_Succeeds()
        {
            // Arrange - Set up test environment and data
            
            // Act - Execute the complete workflow
            
            // Assert - Verify the end-to-end result
        }
    }
}
```

### Integration Test Best Practices

1. **Test Real Interactions**: Focus on actual component communication
2. **Use Real Dependencies**: Don't mock components you're integrating
3. **Test Error Scenarios**: Verify error handling across boundaries
4. **Verify Resource Cleanup**: Ensure no memory/resource leaks
5. **Test Concurrency**: Verify thread-safe operations
6. **Measure Performance**: Include performance assertions

### Example Integration Test

```csharp
[Fact]
public async Task DocumentWorkflow_CreateModifySave_CompletesSuccessfully()
{
    // Arrange
    var testFile = "test_document.pdf";
    var modificationText = "Modified content";

    // Act
    var document = await DocumentService.LoadAsync(testFile);
    document.AddAnnotation(modificationText);
    await document.SaveAsync("modified_" + testFile);
    var reloadedDocument = await DocumentService.LoadAsync("modified_" + testFile);

    // Assert
    reloadedDocument.Annotations.Should().Contain(a => a.Text == modificationText);
    reloadedDocument.PageCount.Should().Be(document.PageCount);
}
```

## Test Status

### Currently Implemented
- ✅ Basic test infrastructure
- ✅ Document workflow placeholders
- ✅ Native interop test structure
- ✅ Memory management test framework
- ✅ Async operation testing
- ✅ Error handling patterns

### Pending Implementation
- ⏳ Actual native library integration
- ⏳ Real PDF file operations
- ⏳ Performance benchmarking
- ⏳ UI component integration
- ⏳ Security workflow tests

### Dependencies Required
- ⏳ Native LPDFkit library (LPDFkit.Native)
- ⏳ Interop layer (LPDFkit.Interop)
- ⏳ Sample PDF files
- ⏳ Document service implementation

## Integration vs Unit Tests

| Aspect | Unit Tests | Integration Tests |
|--------|-----------|------------------|
| **Scope** | Single component | Multiple components |
| **Speed** | Fast (< 0.1s each) | Slower (0.5-5s each) |
| **Dependencies** | Mocked | Real |
| **Focus** | Logic correctness | Interaction correctness |
| **Location** | Component.Tests | Integration.Tests |

## Performance Expectations

Integration tests should complete within:
- **Fast integration tests**: < 1 second each
- **Normal integration tests**: 1-5 seconds each
- **Slow integration tests**: 5-30 seconds each
- **Total suite**: < 5 minutes

## Continuous Integration

```yaml
# .github/workflows/test-pipeline.yml
- name: Run Integration Tests
  run: |
    cd LPDF/Tests/LPDF.Integration.Tests
    dotnet test --logger GitHubActions
  timeout-minutes: 10
```

## Troubleshooting

### Common Issues

**Issue**: Tests fail with "Native library not found"
```bash
Solution: Ensure LPDFkit.Native.dll is in the output directory
# Or set PATH to include the native library location
```

**Issue**: Tests fail with "Test data not found"
```bash
Solution: Ensure TestData directory is populated with sample PDFs
# Tests should skip gracefully if files are missing
```

**Issue**: Intermittent test failures
```bash
Solution: Check for timing issues, race conditions, or resource conflicts
# Integration tests should be deterministic
```

## Test Maintenance

### Regular Tasks
- [ ] Update test data when document format changes
- [ ] Review and update performance baselines
- [ ] Add new integration scenarios for features
- [ ] Remove obsolete test cases
- [ ] Update test documentation

### When Features Change
1. Add new integration tests for new workflows
2. Update existing tests if behavior changes
3. Verify error handling still works
4. Check performance is not degraded

## Resources

- [xUnit Documentation](https://xunit.net/)
- [FluentAssertions Documentation](https://fluentAssertions.net/)
- [Integration Testing Best Practices](https://martinfowler.com/bliki/IntegrationTest.html)
- [Testing Document-Based Applications](https://www.microsoft.com/en-us/research/publication/testing-document-based-applications/)

## Contributing

When adding integration tests:

1. **Focus on workflows**: Test complete user scenarios
2. **Use real dependencies**: Don't mock components you're integrating
3. **Handle missing dependencies**: Tests should skip gracefully if dependencies aren't available
4. **Document assumptions**: Clearly state what the test requires
5. **Clean up resources**: Ensure no side effects between tests
6. **Include error cases**: Test what happens when things go wrong

---

**Last Updated**: 2026-08-22  
**Maintainer**: LPDF-Quality-Lead  
**Test Framework Version**: .NET 10.0, xUnit 2.6.8, FluentAssertions 6.12.0  
**Integration Coverage**: Target > 60%