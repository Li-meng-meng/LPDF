# LPDF.UI.Kit Test Runner Script
# PowerShell script for building and running C# WPF UI tests

param(
    [string]$BuildType = "Debug",
    [bool]$RunTests = $true,
    [bool]$CleanFirst = $false,
    [string]$TestFilter = "",
    [bool]$Coverage = $false,
    [bool]$Verbose = $false
)

$ErrorActionPreference = "Stop"

# Script configuration
$TestProject = "E:\LPDF\LPDF\Tests\LPDF.UI.Kit.Tests\LPDF.UI.Kit.Tests.csproj"

Write-Host "=== LPDF.UI.Kit Test Runner ===" -ForegroundColor Cyan
Write-Host "Build Type: $BuildType" -ForegroundColor Gray
Write-Host "Run Tests: $RunTests" -ForegroundColor Gray
Write-Host "Coverage: $Coverage" -ForegroundColor Gray
Write-Host "Clean First: $CleanFirst" -ForegroundColor Gray
Write-Host ""

# Check prerequisites
Write-Host "Checking prerequisites..." -ForegroundColor Yellow
try {
    $dotnetVersion = dotnet --version
    Write-Host "✓ .NET SDK version: $dotnetVersion" -ForegroundColor Green
}
catch {
    Write-Host "❌ .NET SDK not found. Please install .NET 10.0 SDK or later." -ForegroundColor Red
    exit 1
}

# Clean build if requested
if ($CleanFirst) {
    Write-Host "Cleaning build..." -ForegroundColor Yellow
    dotnet clean $TestProject
    if ($LASTEXITCODE -ne 0) {
        Write-Host "❌ Clean failed" -ForegroundColor Red
        exit 1
    }
    Write-Host "✓ Build cleaned" -ForegroundColor Green
}

# Restore packages
Write-Host "Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore $TestProject
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Package restore failed" -ForegroundColor Red
    exit 1
}
Write-Host "✓ Packages restored" -ForegroundColor Green

# Build tests
Write-Host "Building tests..." -ForegroundColor Yellow
$buildArgs = @("build", $TestProject, "--configuration", $BuildType)
& dotnet @buildArgs
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Build failed" -ForegroundColor Red
    exit 1
}
Write-Host "✓ Tests built successfully" -ForegroundColor Green

# Run tests if requested
if ($RunTests) {
    Write-Host "Running tests..." -ForegroundColor Yellow

    # Build test arguments
    $testArgs = @("test", $TestProject, "--configuration", $BuildType, "--no-build")

    if ($Verbose) {
        $testArgs += "--logger", "console;verbosity=detailed"
    }
    else {
        $testArgs += "--logger", "console;verbosity=normal"
    }

    if ($TestFilter) {
        $testArgs += "--filter", $TestFilter
    }

    if ($Coverage) {
        $testArgs += "--collect", "XPlat Code Coverage"
    }

    # Run tests
    & dotnet @testArgs
    $testExitCode = $LASTEXITCODE

    Write-Host ""
    if ($testExitCode -eq 0) {
        Write-Host "✓ All tests passed!" -ForegroundColor Green

        if ($Coverage) {
            Write-Host ""
            Write-Host "Coverage report generated in TestResults/ directory" -ForegroundColor Cyan
            Write-Host "To view HTML coverage report, install ReportGenerator:" -ForegroundColor Gray
            Write-Host "dotnet tool install -g dotnet-reportgenerator-globaltool" -ForegroundColor Gray
            Write-Host "reportgenerator -reports:**/coverage.cobertura.xml -targetdir:./coverage-report" -ForegroundColor Gray
        }
    }
    else {
        Write-Host "❌ Some tests failed (exit code: $testExitCode)" -ForegroundColor Red
        exit $testExitCode
    }
}

Write-Host ""
Write-Host "=== Test execution completed successfully ===" -ForegroundColor Green

# Display statistics
Write-Host ""
Write-Host "Test Statistics:" -ForegroundColor Cyan
Write-Host "- Framework: xUnit 2.6+" -ForegroundColor Gray
Write-Host "- Assertions: FluentAssertions 6.12+" -ForegroundColor Gray
Write-Host "- Mocking: Moq 4.20+" -ForegroundColor Gray
Write-Host "- Target: .NET 10.0-windows" -ForegroundColor Gray