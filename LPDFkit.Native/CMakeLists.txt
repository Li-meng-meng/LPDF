# LPDFkit.Native CMake Configuration
# Builds LPDF Native C API library based on PDFium

cmake_minimum_required(VERSION 3.20)
project(LPDFkit.Native VERSION 1.0.0 LANGUAGES C CXX)

# Set C++ standard
set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_C_STANDARD 11)
set(CMAKE_C_STANDARD_REQUIRED ON)

# Platform detection
if(WIN32)
    message(STATUS "Building on Windows platform")
    if(CMAKE_SIZEOF_VOID_P EQUAL 8)
        message(STATUS "Target architecture: x64")
        set(LPDF_ARCH "x64")
    elseif(CMAKE_SIZEOF_VOID_P EQUAL 4)
        message(STATUS "Target architecture: x86")
        set(LPDF_ARCH "x86")
    endif()
else()
    message(FATAL_ERROR "Only Windows platform is currently supported")
endif()

# Build type
if(NOT CMAKE_BUILD_TYPE)
    set(CMAKE_BUILD_TYPE Release CACHE STRING "Build type" FORCE)
    message(STATUS "Default build type: Release")
endif()

# Output directories
set(CMAKE_LIBRARY_OUTPUT_DIRECTORY ${CMAKE_BINARY_DIR}/bin)
set(CMAKE_ARCHIVE_OUTPUT_DIRECTORY ${CMAKE_BINARY_DIR}/lib)
set(CMAKE_RUNTIME_OUTPUT_DIRECTORY ${CMAKE_BINARY_DIR}/bin)

# PDFium path (relative to project root)
set(PDFIUM_SOURCE_DIR "${CMAKE_CURRENT_SOURCE_DIR}/../../../pdfium_dev" CACHE PATH "PDFium source directory")

if(NOT EXISTS "${PDFIUM_SOURCE_DIR}")
    message(FATAL_ERROR "PDFium source not found at: ${PDFIUM_SOURCE_DIR}")
endif()

message(STATUS "PDFium source directory: ${PDFIUM_SOURCE_DIR}")

# Include directories
include_directories(
    ${CMAKE_CURRENT_SOURCE_DIR}/include
    ${PDFIUM_SOURCE_DIR}
    ${PDFIUM_SOURCE_DIR}/public
    ${PDFIUM_SOURCE_DIR}/third_party
)

# Source files
set(LPDFKIT_SOURCES
    src/lpdfkit_impl.cpp
)

# Header files
set(LPDFKIT_HEADERS
    include/lpdfkit.h
)

# Main library - shared library (DLL)
add_library(LPDFkit SHARED ${LPDFKIT_SOURCES})

# Set library properties
set_target_properties(LPDFkit PROPERTIES
    VERSION ${PROJECT_VERSION}
    SOVERSION 1
    OUTPUT_NAME "LPDFkit"
    PREFIX ""
)

# Windows-specific settings
if(WIN32)
    # Export symbols
    target_compile_definitions(LPDFkit PRIVATE LPDFKIT_EXPORTS)

    # Disable some warnings for PDFium compatibility
    target_compile_options(LPDFkit PRIVATE
        /W3
        /wd4996  # Deprecated functions
        /wd4100  # Unreferenced formal parameter
        /wd4201  # Nameless struct/union
    )

    # Runtime library
    if(MSVC)
        set_target_properties(LPDFkit PROPERTIES
            MSVC_RUNTIME_LIBRARY "MultiThreaded$<$<CONFIG:Debug>:Debug>DLL"
        )
    endif()
endif()

# Static library for testing
add_library(LPDFkit.Static STATIC ${LPDFKIT_SOURCES})
set_target_properties(LPDFkit.Static PROPERTIES
    OUTPUT_NAME "LPDFkit_static"
    PREFIX ""
)

# Install rules
install(TARGETS LPDFkit LPDFkit.Static
    LIBRARY DESTINATION lib
    ARCHIVE DESTINATION lib
    RUNTIME DESTINATION bin
)

install(FILES ${LPDFKIT_HEADERS}
    DESTINATION include/lpdfkit
)

# Add tests subdirectory
option(BUILD_TESTS "Build unit tests" ON)
if(BUILD_TESTS)
    add_subdirectory(tests)
    message(STATUS "Tests: ENABLED")
else()
    message(STATUS "Tests: DISABLED")
endif()

# Print configuration summary
message(STATUS "=== LPDFkit.Native Configuration ===")
message(STATUS "Version: ${PROJECT_VERSION}")
message(STATUS "Build type: ${CMAKE_BUILD_TYPE}")
message(STATUS "Architecture: ${LPDF_ARCH}")
message(STATUS "C Compiler: ${CMAKE_C_COMPILER}")
message(STATUS "CXX Compiler: ${CMAKE_CXX_COMPILER}")
message(STATUS "Install prefix: ${CMAKE_INSTALL_PREFIX}")
message(STATUS "Tests: ${BUILD_TESTS}")
message(STATUS "=====================================")
