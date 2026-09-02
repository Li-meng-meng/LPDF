<#
.SYNOPSIS
    LPDF MSIX Package Signing Script
.DESCRIPTION
    Signs MSIX packages with code signing certificate and timestamp
.PARAMETER PackagePath
    Path to the MSIX package to sign
.PARAMETER CertificatePath
    Path to the PFX certificate file
.PARAMETER CertificatePassword
    Password for the PFX certificate
.PARAMETER TimestampUrl
    URL for timestamp server (default: DigiCert SHA-256)
.EXAMPLE
    .\Sign-Package.ps1 -PackagePath "Build\Release\LPDF_1.0.0.0_x64.msix" -CertificatePath "Certificates\LPDF.pfx"
#>

param(
    [Parameter(Mandatory=$true)]
    [string]$PackagePath,

    [Parameter(Mandatory=$true)]
    [string]$CertificatePath,

    [Parameter(Mandatory=$false)]
    [string]$CertificatePassword,

    [Parameter(Mandatory=$false)]
    [string]$TimestampUrl = "http://timestamp.digicert.com"
)

$ErrorActionPreference = "Stop"
$VerbosePreference = "Continue"

Write-Host "=== LPDF MSIX Package Signing ===" -ForegroundColor Green
Write-Host "Package: $PackagePath"
Write-Host "Certificate: $CertificatePath"
Write-Host "Timestamp: $TimestampUrl"

# Validate package exists
if (-not (Test-Path $PackagePath)) {
    throw "Package file not found: $PackagePath"
}

# Validate certificate exists
if (-not (Test-Path $CertificatePath)) {
    throw "Certificate file not found: $CertificatePath"
}

# Load certificate
Write-Host "Loading certificate..." -ForegroundColor Yellow
try {
    if ($CertificatePassword) {
        $cert = New-Object System.Security.Cryptography.X509Certificates.X509Certificate2
        $cert.Import($CertificatePath, $CertificatePassword, [System.Security.Cryptography.X509Certificates.X509KeyStorageFlags]::PersistKeySet)
    } else {
        $cert = New-Object System.Security.Cryptography.X509Certificates.X509Certificate2($CertificatePath)
    }
    Write-Host "Certificate loaded successfully: $($cert.Subject)" -ForegroundColor Green
} catch {
    throw "Failed to load certificate: $_"
}

# Sign the package
Write-Host "Signing package..." -ForegroundColor Yellow
try {
    $signToolPath = "${env:ProgramFiles(x86)}\Windows Kits\10\bin\10.0.22621.0\x64\signtool.exe"
    if (-not (Test-Path $signToolPath)) {
        throw "SignTool not found. Please install Windows SDK."
    }

    $signArgs = @(
        'sign',
        '/f', $CertificatePath,
        '/fd', 'SHA256',
        '/tr', $TimestampUrl,
        '/td', 'SHA256',
        '/v',
        $PackagePath
    )

    if ($CertificatePassword) {
        $signArgs += '/p', $CertificatePassword
    }

    $result = & $signToolPath $signArgs 2>&1

    if ($LASTEXITCODE -eq 0) {
        Write-Host "Package signed successfully!" -ForegroundColor Green

        # Verify signature
        Write-Host "Verifying signature..." -ForegroundColor Yellow
        $verifyArgs = @('verify', '/pa', '/v', $PackagePath)
        $verifyResult = & $signToolPath $verifyArgs 2>&1

        if ($LASTEXITCODE -eq 0) {
            Write-Host "Signature verified successfully!" -ForegroundColor Green
        } else {
            Write-Warning "Signature verification failed: $verifyResult"
        }
    } else {
        throw "Signing failed: $result"
    }
} catch {
    throw "Failed to sign package: $_"
}

Write-Host "=== Signing Complete ===" -ForegroundColor Green
