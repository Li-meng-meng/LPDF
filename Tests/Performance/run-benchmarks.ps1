# LPDF Performance Benchmark Runner Script
# PowerShell script for running performance benchmarks

param(
    [string]$Configuration = "Release",
    [string]$Job = "Medium",
    [string]$Filter = "",
    [string]$ExportFormat = "html,markdown",
    [int]$MinIterations = 15,
    [int]$MaxIterations = 30,
    [int]$WarmupCount = 5,
    [switch]$MemoryDiagnostics,
    [switch]$QuickRun,
    [switch]$Detailed
)

$ErrorActionPreference = "Stop"

# Script configuration
$BenchmarkProject = "E:\LPDF\LPDF\Tests\Performance\Performance.Benchmarks.csproj"
$ArtifactsDir = ".\BenchmarkDotNet.Artifacts"

Write-Host "=== LPDF Performance Benchmark Runner ===" -ForegroundColor Cyan
Write-Host "Configuration: $Configuration" -ForegroundColor Gray
Write-Host "Job: $Job" -ForegroundColor Gray
Write-Host "Export Format: $ExportFormat" -ForegroundColor Gray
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

# Clean previous results if requested
if ($Detailed) {
    Write-Host "Cleaning previous benchmark results..." -ForegroundColor Yellow
    if (Test-Path $ArtifactsDir) {
        Remove-Item -Path $ArtifactsDir -Recurse -Force
    }
    Write-Host "✓ Previous results cleaned" -ForegroundColor Green
}

# Restore packages
Write-Host "Restoring NuGet packages..." -ForegroundColor Yellow
dotnet restore $BenchmarkProject
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Package restore failed" -ForegroundColor Red
    exit 1
}
Write-Host "✓ Packages restored" -ForegroundColor Green

# Build benchmarks
Write-Host "Building benchmarks..." -ForegroundColor Yellow
dotnet build $BenchmarkProject --configuration $Configuration
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Build failed" -ForegroundColor Red
    exit 1
}
Write-Host "✓ Benchmarks built successfully" -ForegroundColor Green

# Build benchmark arguments
$benchmarkArgs = @("run", "--configuration", $Configuration, "--no-build", "--",
    "--job", $Job,
    "--exporters", $ExportFormat,
    "--minIterationCount", $MinIterations,
    "--maxIterationCount", $MaxIterations,
    "--warmupCount", $WarmupCount)

if ($Filter) {
    $benchmarkArgs += "--filter", $Filter
}

if ($MemoryDiagnostics) {
    $benchmarkArgs += "--memory-diagnosers"
}

if ($QuickRun) {
    $benchmarkArgs += "--job", "Short"
    Write-Host "Using quick run configuration..." -ForegroundColor Yellow
}

# Run benchmarks
Write-Host ""
Write-Host "Running performance benchmarks..." -ForegroundColor Yellow
Write-Host "This may take several minutes depending on the job configuration." -ForegroundColor Gray
Write-Host ""

$stopwatch = [System.Diagnostics.Stopwatch]::StartNew()

& dotnet @benchmarkArgs
$benchmarkExitCode = $LASTEXITCODE

$stopwatch.Stop()
$duration = $stopwatch.Elapsed

Write-Host ""
if ($benchmarkExitCode -eq 0) {
    Write-Host "✓ Benchmarks completed successfully" -ForegroundColor Green
    Write-Host "Duration: $($duration.ToString('mm\:ss'))" -ForegroundColor Gray

    # Display results location
    if (Test-Path $ArtifactsDir) {
        Write-Host ""
        Write-Host "Results available in: $ArtifactsDir" -ForegroundColor Cyan

        # List result files
        $resultFiles = Get-ChildItem -Path $ArtifactsDir -Recurse -File
        if ($resultFiles.Count -gt 0) {
            Write-Host "Generated files:" -ForegroundColor Gray
            $resultFiles | ForEach-Object {
                Write-Host "  - $($_.FullName)" -ForegroundColor Gray
            }
        }

        # Check for HTML report
        $htmlReport = Get-ChildItem -Path $ArtifactsDir -Recurse -Filter "*.html" | Select-Object -First 1
        if ($htmlReport) {
            Write-Host ""
            Write-Host "HTML Report: $($htmlReport.FullName)" -ForegroundColor Cyan
            Write-Host "Open the HTML report in a browser for detailed analysis." -ForegroundColor Gray
        }
    }

    # Performance summary
    Write-Host ""
    Write-Host "Performance Guidelines:" -ForegroundColor Cyan
    Write-Host "- Compare results against established baselines" -ForegroundColor Gray
    Write-Host "- Look for ±5% variance tolerance (±10% warning threshold)" -ForegroundColor Gray
    Write-Host "- Check memory allocations for efficiency" -ForegroundColor Gray
    Write-Host "- Review standard deviation for consistency" -ForegroundColor Gray
    Write-Host "- Update baseline documentation if improvements made" -ForegroundColor Gray
}
else {
    Write-Host "❌ Benchmarks failed (exit code: $benchmarkExitCode)" -ForegroundColor Red
    exit $benchmarkExitCode
}

Write-Host ""
Write-Host "=== Benchmark execution completed ===" -ForegroundColor Green

# Display configuration summary
Write-Host ""
Write-Host "Configuration Summary:" -ForegroundColor Cyan
Write-Host "- Framework: BenchmarkDotNet 0.14.0" -ForegroundColor Gray
Write-Host "- Job: $Job" -ForegroundColor Gray
Write-Host "- Iterations: $MinIterations - $MaxIterations" -ForegroundColor Gray
Write-Host "- Warmup: $WarmupCount iterations" -ForegroundColor Gray
Write-Host "- Memory Diagnostics: $(if ($MemoryDiagnostics) { 'Enabled' } else { 'Disabled' })" -ForegroundColor Gray
Write-Host "- Export Format: $ExportFormat" -ForegroundColor Gray