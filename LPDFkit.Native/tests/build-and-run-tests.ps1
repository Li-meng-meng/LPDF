# LPDFkit.Native Test Runner Script
# PowerShell script for building and running native C/C++ tests

param(
    [string]$BuildType = "Debug",
    [bool]$RunTests = $true,
    [bool]$CleanFirst = $false,
    [string]$TestFilter = "",
    [bool]$Verbose = $false
)

$ErrorActionPreference = "Stop"

# Script configuration
$ProjectRoot = "E:\LPDF\LPDF"
$NativeDir = "$ProjectRoot\LPDFkit.Native"
$BuildDir = "$NativeDir\build"
$TestExecutable = "$BuildDir\bin\lpdfkit_tests.exe"

Write-Host "=== LPDFkit.Native Test Runner ===" -ForegroundColor Cyan
Write-Host "Build Type: $BuildType" -ForegroundColor Gray
Write-Host "Run Tests: $RunTests" -ForegroundColor Gray
Write-Host "Clean First: $CleanFirst" -ForegroundColor Gray
Write-Host ""

# Function to check if GoogleTest is available
function Test-GoogleTest {
    $gtestPaths = @(
        "C:\vcpkg\installed\x64-windows\include",
        "C:\Program Files\gtest\include",
        "$env:GTEST_ROOT"
    )

    foreach ($path in $gtestPaths) {
        if ($path -and (Test-Path "$path\gtest")) {
            return $true
        }
    }
    return $false
}

# Check prerequisites
Write-Host "Checking prerequisites..." -ForegroundColor Yellow
if (-not (Test-GoogleTest)) {
    Write-Host "❌ GoogleTest not found. Please install:" -ForegroundColor Red
    Write-Host "   vcpkg install gtest:x64-windows" -ForegroundColor Gray
    Write-Host "   Or set GTEST_ROOT environment variable" -ForegroundColor Gray
    exit 1
}
Write-Host "✓ GoogleTest found" -ForegroundColor Green

# Clean build directory if requested
if ($CleanFirst) {
    Write-Host "Cleaning build directory..." -ForegroundColor Yellow
    if (Test-Path $BuildDir) {
        Remove-Item -Path $BuildDir -Recurse -Force
    }
    Write-Host "✓ Build directory cleaned" -ForegroundColor Green
}

# Create build directory
if (-not (Test-Path $BuildDir)) {
    New-Item -ItemType Directory -Path $BuildDir -Force | Out-Null
}

# Configure CMake
Write-Host "Configuring CMake..." -ForegroundColor Yellow
Push-Location $BuildDir
try {
    cmake .. -DBUILD_TESTS=ON -DCMAKE_BUILD_TYPE=$BuildType
    if ($LASTEXITCODE -ne 0) {
        Write-Host "❌ CMake configuration failed" -ForegroundColor Red
        exit 1
    }
    Write-Host "✓ CMake configured successfully" -ForegroundColor Green
}
finally {
    Pop-Location
}

# Build tests
Write-Host "Building tests..." -ForegroundColor Yellow
Push-Location $BuildDir
try {
    cmake --build . --target lpdfkit_tests --config $BuildType
    if ($LASTEXITCODE -ne 0) {
        Write-Host "❌ Build failed" -ForegroundColor Red
        exit 1
    }
    Write-Host "✓ Tests built successfully" -ForegroundColor Green
}
finally {
    Pop-Location
}

# Run tests if requested
if ($RunTests) {
    Write-Host "Running tests..." -ForegroundColor Yellow

    if (-not (Test-Path $TestExecutable)) {
        Write-Host "❌ Test executable not found: $TestExecutable" -ForegroundColor Red
        exit 1
    }

    # Build test arguments
    $testArgs = @()
    if ($Verbose) {
        $testArgs += "--gtest_verbose=1"
    }
    if ($TestFilter) {
        $testArgs += "--gtest_filter=$TestFilter"
    }

    Push-Location (Split-Path $TestExecutable)
    try {
        $testName = if ($TestFilter) { "Filtered Tests ($TestFilter)" } else { "All Tests" }
        Write-Host "Running: $testName" -ForegroundColor Cyan

        & $TestExecutable $testArgs
        $testExitCode = $LASTEXITCODE

        Write-Host ""
        if ($testExitCode -eq 0) {
            Write-Host "✓ All tests passed!" -ForegroundColor Green
        } else {
            Write-Host "❌ Some tests failed (exit code: $testExitCode)" -ForegroundColor Red
            exit $testExitCode
        }
    }
    finally {
        Pop-Location
    }
}

Write-Host ""
Write-Host "=== Test execution completed successfully ===" -ForegroundColor Green