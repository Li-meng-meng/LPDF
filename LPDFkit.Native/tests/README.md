# LPDFkit.Native Tests

## Overview

This directory contains the unit test suite for LPDFkit.Native, the core C/C++ PDF rendering library. Tests are built using GoogleTest (gtest) and cover the native C API functionality.

## Test Framework

- **Framework**: GoogleTest (gtest) + GoogleMock (gmock)
- **Language**: C++17
- **Build System**: CMake 3.20+
- **Coverage Target**: > 85%

## Building Tests

### Prerequisites

1. Install GoogleTest development package:
```bash
# On Ubuntu/Debian
sudo apt-get install libgtest-dev

# On Windows with vcpkg
vcpkg install gtest:x64-windows

# Or build from source
git clone https://github.com/google/googletest.git
cd googletest
mkdir build && cd build
cmake .. -DCMAKE_INSTALL_PREFIX=/usr/local
make && sudo make install
```

### Build Commands

```bash
# Navigate to LPDFkit.Native directory
cd E:/LPDF/LPDF/LPDFkit.Native

# Create build directory
mkdir build && cd build

# Configure with tests enabled
cmake .. -DBUILD_TESTS=ON

# Build tests
cmake --build . --target lpdfkit_tests

# Alternative: Build everything including tests
cmake --build .
```

## Running Tests

### Command Line

```bash
# From build directory
./bin/lpdfkit_tests.exe

# With verbose output
./bin/lpdfkit_tests.exe --gtest_verbose=1

# Run specific test
./bin/lpdfkit_tests.exe --gtest_filter=LPDFkitTest.InitializeSuccess

# Run all tests in a test suite
./bin/lpdfkit_tests.exe --gtest_filter=LPDFkitTest.*

# Repeat tests (useful for finding intermittent failures)
./bin/lpdfkit_tests.exe --gtest_repeat=3
```

### Using CTest

```bash
# Run all tests
ctest

# Run with verbose output
ctest --verbose

# Run specific test
ctest -R LPDFKitUnitTests

# Run tests in parallel
ctest --parallel 4
```

## Test Structure

### Test Categories

1. **Initialization Tests** - Validate library startup and shutdown
2. **Document Loading Tests** - Test PDF file loading and error handling
3. **Document Operations Tests** - Page management, metadata, navigation
4. **Rendering Tests** - Page rendering, zoom, quality
5. **Text Extraction Tests** - Text content, positions, search
6. **Resource Management Tests** - Memory leaks, cleanup, thread safety
7. **Security Tests** - Malicious PDF sample handling
8. **Performance Tests** - Startup time, rendering speed, memory usage

### Test Fixture

The `LPDFkitTest` class provides a common test fixture:

```cpp
class LPDFkitTest : public ::testing::Test {
protected:
    void SetUp() override {
        // Initialize LPDFkit before each test
        result = lpdfkit_initialize();
        ASSERT_EQ(result, LPDFKIT_SUCCESS);
    }

    void TearDown() override {
        // Cleanup after each test
        lpdfkit_shutdown();
    }

    // Helper methods
    std::string GetTestFilePath(const char* filename);
    bool FileExists(const std::string& path);

    lpdfkit_result_t result;
    lpdfkit_document_t document = nullptr;
};
```

## Test Data Organization

```
tests/
├── test_data/
│   ├── valid/
│   │   ├── basic/              # Simple PDF files
│   │   ├── complex/            # Forms, annotations, encryption
│   │   ├── large/              # 100+ page documents
│   │   └── edge_cases/         # Valid but unusual PDFs
│   ├── malicious/             # Security test samples (quarantined)
│   │   ├── buffer_overflows/
│   │   ├── parsing_vulnerabilities/
│   │   └── resource_exhaustion/
│   └── performance/            # Benchmark reference files
├── CMakeLists.txt              # Test build configuration
├── README.md                   # This file
└── placeholder_tests.cpp       # Initial test implementations
```

## Writing New Tests

### Basic Test Template

```cpp
TEST_F(LPDFkitTest, MyNewTest) {
    // Arrange
    std::string test_file = GetTestFilePath("valid/basic/simple.pdf");
    
    // Act
    lpdfkit_result_t result = lpdfkit_document_load(test_file.c_str(), &document);
    
    // Assert
    EXPECT_EQ(result, LPDFKIT_SUCCESS);
    ASSERT_NE(document, nullptr);
    
    // Cleanup
    lpdfkit_document_close(document);
}
```

### Test Naming Conventions

- **Test Suite**: `LPDFkitTest` (for general API tests)
- **Test Names**: `CamelCase` describing what is being tested
- **Format**: `FeatureName_Scenario_ExpectedResult`

Examples:
- `LoadValidFile_SimplePDF_Success`
- `LoadInvalidFile_MissingPath_Failure`
- `RenderPage_ComplexPDF_WithinTimeLimit`

### Error Handling Tests

```cpp
TEST_F(LPDFkitTest, HandleNullParameters) {
    int page_count = 0;
    lpdfkit_result_t result = lpdfkit_document_get_page_count(nullptr, &page_count);
    
    EXPECT_NE(result, LPDFKIT_SUCCESS) << "Should handle null document gracefully";
}
```

### Performance Tests

```cpp
TEST_F(LPDFkitTest, RenderingPerformance) {
    auto start = std::chrono::high_resolution_clock::now();
    
    // Perform operation
    lpdfkit_page_render(page, context, &bitmap);
    
    auto end = std::chrono::high_resolution_clock::now();
    auto duration = std::chrono::duration_cast<std::chrono::milliseconds>(end - start);
    
    EXPECT_LT(duration.count(), 100) << "Rendering should complete within 100ms";
}
```

## Continuous Integration

The tests are integrated into the CI/CD pipeline:

```yaml
# .github/workflows/test-pipeline.yml
- name: Run Native Tests
  run: |
    cd LPDF/LPDFkit.Native
    mkdir build && cd build
    cmake .. -DBUILD_TESTS=ON
    cmake --build . --target lpdfkit_tests
    ./bin/lpdfkit_tests.exe --gtest_output=xml:test-results.xml
```

## Coverage Reports

Generate code coverage reports using gcov/lcov:

```bash
# Configure with coverage enabled
cmake .. -DBUILD_TESTS=ON -DCMAKE_BUILD_TYPE=Debug -DENABLE_COVERAGE=ON

# Build and run tests
cmake --build . --target lpdfkit_tests
./bin/lpdfkit_tests.exe

# Generate coverage report
lcov --capture --directory . --output-file coverage.info
genhtml coverage.info --output-directory coverage_report
```

## Current Test Status

### Implemented Tests
- ✅ Initialization and shutdown
- ✅ Basic error handling
- ✅ Null parameter validation
- ✅ Memory leak detection
- ✅ Basic thread safety
- ✅ Performance baseline tests

### TODO Tests
- ⏳ Valid PDF loading (requires sample files)
- ⏳ Document operations (pages, metadata)
- ⏳ Rendering functionality
- ⏳ Text extraction
- ⏳ Malicious sample handling (requires security samples)
- ⏳ Advanced thread safety

## Troubleshooting

### Common Issues

**Issue**: GoogleTest not found
```bash
Solution: Install GoogleTest or set GTEST_ROOT environment variable
```

**Issue**: Test data files not found
```bash
Solution: Ensure test_data directory is copied to build output
```

**Issue**: Tests pass but crash on exit
```bash
Solution: Check for memory leaks in test cleanup
```

## Resources

- [GoogleTest Documentation](https://google.github.io/googletest/)
- [GoogleMock Documentation](https://github.com/google/googletest/blob/main/googlemock/README.md)
- [CMake Testing Guide](https://cmake.org/cmake/help/latest/manual/cmake-tests.7.html)
- [LPDF Architecture Documentation](../../../docs/architecture/)

## Contributing

When adding new tests:

1. Follow existing test patterns and naming conventions
2. Add test data files to appropriate `test_data/` subdirectory
3. Update this README with new test categories
4. Ensure tests are deterministic and don't depend on external state
5. Add appropriate error handling and assertions
6. Run tests locally before committing

---

**Last Updated**: 2026-08-22  
**Maintainer**: LPDF-Quality-Lead  
**Test Framework Version**: GoogleTest 1.14+