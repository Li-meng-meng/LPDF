# LPDFkit.Native Tests CMake Configuration
# GoogleTest-based unit test framework

cmake_minimum_required(VERSION 3.20)

# Find GoogleTest
find_package(GTest REQUIRED)

# Include GoogleTest
include_directories(${GTEST_INCLUDE_DIRS})

# Test executable
add_executable(lpdfkit_tests
    # Test files (to be added)
    placeholder_tests.cpp
)

# Link GoogleTest and the main library
target_link_libraries(lpdfkit_tests
    ${GTEST_BOTH_LIBRARIES}
    LPDFkit.Static
    pthread
)

# Enable testing
enable_testing()

# Register tests with CTest
add_test(NAME LPDFKitUnitTests COMMAND lpdfkit_tests)

# Google test parameters
set_target_properties(lpdfkit_tests PROPERTIES
    CXX_STANDARD 17
    CXX_STANDARD_REQUIRED ON
)

# Copy test resources
add_custom_command(TARGET lpdfkit_tests POST_BUILD
    COMMAND ${CMAKE_COMMAND} -E copy_directory
    ${CMAKE_CURRENT_SOURCE_DIR}/test_data
    $<TARGET_FILE_DIR:lpdfkit_tests>/test_data
    COMMENT "Copying test data files"
)