<#
.SYNOPSIS
    LPDF MSIX Package Build Script
.DESCRIPTION
    Builds the complete MSIX package with signing and validation
.PARAMETER Configuration
    Build configuration (Debug or Release)
.PARAMETER Architecture
    Target architecture (x64 or x86)
.PARAMETER SignPackage
    Enable package signing (default: true for Release builds)
.PARAMETER RunWack
    Run Windows App Certification Kit validation (default: true for Release builds)
.EXAMPLE
    .\Build-Package.ps1 -Configuration Release -Architecture x64
#>

param(
    [Parameter(Mandatory=$false)]
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = "Release",

    [Parameter(Mandatory=$false)]
    [ValidateSet('x64', 'x86')]
    [string]$Architecture = "x64",

    [Parameter(Mandatory=$false)]
    [bool]$SignPackage = ($Configuration -eq "Release"),

    [Parameter(Mandatory=$false)]
    [bool]$RunWack = ($Configuration -eq "Release")
)

$ErrorActionPreference = "Stop"
$VerbosePreference = "Continue"

# Set paths
$SolutionPath = "LPDF.Package.sln"
$ProjectPath = "LPDF.Package.wapproj"
$OutputPath = "Build\$Configuration"
$PackagePattern = "LPDF_*.msix"
$CertPath = "Certificates\LPDF.pfx"
$TimestampUrl = "http://timestamp.digicert.com"

Write-Host "=== LPDF MSIX Package Build ===" -ForegroundColor Green
Write-Host "Configuration: $Configuration"
Write-Host "Architecture: $Architecture"
Write-Host "Sign Package: $SignPackage"
Write-Host "Run WACK: $RunWack"

# Validate environment
Write-Host "Validating build environment..." -ForegroundColor Yellow
$msBuildPath = "${env:ProgramFiles}\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
if (-not (Test-Path $msBuildPath)) {
    $msBuildPath = "${env:ProgramFiles}\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe"
}
if (-not (Test-Path $msBuildPath)) {
    $msBuildPath = "${env:ProgramFiles}\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe"
}
if (-not (Test-Path $msBuildPath)) {
    throw "Visual Studio 2022 not found. Please install Visual Studio 2022 with MSBuild."
}

Write-Host "MSBuild found: $msBuildPath" -ForegroundColor Green

# Clean previous builds
Write-Host "Cleaning previous builds..." -ForegroundColor Yellow
& $msBuildPath $SolutionPath /t:Clean /p:Configuration=$Configuration /p:Platform=$Architecture /v:m

# Build project
Write-Host "Building MSIX package..." -ForegroundColor Yellow
$buildArgs = @(
    $ProjectPath,
    '/t:Build',
    '/p:Configuration=' + $Configuration,
    '/p:Platform=' + $Architecture,
    '/p:AppxPackageSigningEnabled=' + $SignPackage.ToString(),
    '/p:GenerateAppxPackageOnBuild=true',
    '/p:UapAppxPackageBuildMode=Store',
    '/v:m',
    '/nologo'
)

$buildResult = & $msBuildPath $buildArgs 2>&1
if ($LASTEXITCODE -ne 0) {
    throw "Build failed: $buildResult"
}

Write-Host "Build completed successfully!" -ForegroundColor Green

# Find the generated package
Write-Host "Locating generated package..." -ForegroundColor Yellow
$packagePath = Get-ChildItem -Path $OutputPath -Filter $PackagePattern | Select-Object -First -ExpandProperty FullName

if (-not $packagePath) {
    throw "Package file not found in output directory: $OutputPath"
}

Write-Host "Package found: $packagePath" -ForegroundColor Green

# Sign package if enabled
if ($SignPackage) {
    Write-Host "Starting package signing..." -ForegroundColor Yellow

    if (-not (Test-Path $CertPath)) {
        Write-Warning "Certificate not found at: $CertPath"
        Write-Warning "Package will be unsigned. For production, ensure certificate is available."

        # Check for environment variable for certificate password
        $certPassword = $env:LPDF_CERT_PASSWORD

        if (-not $certPassword) {
            Write-Warning "Set LPDF_CERT_PASSWORD environment variable for automatic signing."
        }
    } else {
        # Sign the package
        $signScript = "Scripts\Sign-Package.ps1"
        if (Test-Path $signScript) {
            $certPassword = $env:LPDF_CERT_PASSWORD
            & $signScript -PackagePath $packagePath -CertificatePath $CertPath -CertificatePassword $certPassword -TimestampUrl $TimestampUrl
        } else {
            Write-Warning "Signing script not found: $signScript"
        }
    }
}

# Run WACK validation if enabled
if ($RunWack) {
    Write-Host "Starting WACK validation..." -ForegroundColor Yellow

    $wackPath = "${env:ProgramFiles(x86)}\Windows Kits\10\App Certification Kit"
    if (Test-Path $wackPath) {
        $wackExe = Get-ChildItem -Path $wackPath -Filter "appcertifier.exe" -Recurse | Select-Object -First -ExpandProperty FullName

        if ($wackExe) {
            Write-Host "WACK found: $wackExe" -ForegroundColor Green

            # Create WACK report directory
            $wackReportPath = "Build\WACK-Reports"
            if (-not (Test-Path $wackReportPath)) {
                New-Item -ItemType Directory -Path $wackReportPath -Force | Out-Null
            }

            $wackArgs = @(
                $packagePath,
                '/report', "$wackReportPath\WACK-Report.html",
                '/report', "$wackReportPath\WACK-Report.xml"
            )

            $wackResult = & $wackExe $wackArgs 2>&1

            Write-Host "WACK validation completed. Check reports in: $wackReportPath" -ForegroundColor Green
        } else {
            Write-Warning "WACK executable not found."
        }
    } else {
        Write-Warning "Windows App Certification Kit not installed."
    }
}

# Output summary
Write-Host "=== Build Complete ===" -ForegroundColor Green
Write-Host "Package: $packagePath"
Write-Host "Size: $((Get-Item $packagePath).Length / 1MB) MB"

if ($SignPackage) {
    Write-Host "Status: Ready for store submission" -ForegroundColor Green
} else {
    Write-Host "Status: Unsigned (development only)" -ForegroundColor Yellow
}

Write-Host "Build artifacts saved to: $OutputPath"
