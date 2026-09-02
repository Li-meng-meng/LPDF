@echo off
REM LPDFkit.Native Build Script for Windows
REM Requires: CMake 3.20+, Ninja, MSVC 2019+

echo =====================================
echo LPDFkit.Native Build Script
echo =====================================
echo.

REM Parse command line arguments
set BUILD_TYPE=Release
set BUILD_DIR=build
set GENERATOR="Ninja"

:parse_args
if "%~1"=="" goto :end_parse_args
if /i "%~1"=="debug" set BUILD_TYPE=Debug
if /i "%~1"=="release" set BUILD_TYPE=Release
if /i "%~1"=="--help" goto :show_help
shift
goto :parse_args

:end_parse_args

echo Build Configuration:
echo - Build Type: %BUILD_TYPE%
echo - Build Directory: %BUILD_DIR%
echo - Generator: %GENERATOR%
echo.

REM Check for CMake
where cmake >nul 2>&1
if errorlevel 1 (
    echo ERROR: CMake not found in PATH
    echo Please install CMake 3.20 or later from https://cmake.org/download/
    exit /b 1
)

REM Check for Ninja
where ninja >nul 2>&1
if errorlevel 1 (
    echo ERROR: Ninja not found in PATH
    echo Please install Ninja from https://github.com/ninja-build/ninja/releases
    exit /b 1
)

REM Check for MSVC environment
if not defined VSINSTALLDIR (
    echo ERROR: MSVC environment not detected
    echo Please run this script from Visual Studio Developer Command Prompt
    echo Or run: "C:\Program Files\Microsoft Visual Studio\2022\Community\VC\Auxiliary\Build\vcvars64.bat"
    exit /b 1
)

echo Prerequisites check passed!
echo.

REM Create build directory
if not exist %BUILD_DIR% (
    echo Creating build directory: %BUILD_DIR%
    mkdir %BUILD_DIR%
)

REM Configure
echo Configuring CMake...
cd %BUILD_DIR%
cmake -G %GENERATOR% -DCMAKE_BUILD_TYPE=%BUILD_TYPE% ..
if errorlevel 1 (
    echo ERROR: CMake configuration failed
    cd ..
    exit /b 1
)

REM Build
echo.
echo Building LPDFkit.Native...
ninja
if errorlevel 1 (
    echo ERROR: Build failed
    cd ..
    exit /b 1
)

cd ..

echo.
echo =====================================
echo Build completed successfully!
echo =====================================
echo Output location: %BUILD_DIR%\bin\
echo Library location: %BUILD_DIR%\lib\
echo.
echo Next steps:
echo 1. Test the library: cd %BUILD_DIR% && ctest
echo 2. Install: cmake --install . --prefix <install_path>
echo.

goto :end

:show_help
echo LPDFkit.Native Build Script
echo.
echo Usage: build.bat [debug|release]
echo.
echo Arguments:
echo   debug    - Build Debug configuration (default: Release)
echo   release - Build Release configuration
echo   --help   - Show this help message
echo.
echo Prerequisites:
echo   - CMake 3.20+
echo   - Ninja
echo   - MSVC 2019+ (run from Developer Command Prompt)
echo.
goto :end

:end
