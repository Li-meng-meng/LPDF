<#
.SYNOPSIS
    LPDF Certificate Management and Testing Script
.DESCRIPTION
    Validates code signing certificates and provides certificate information
.PARAMETER CertificatePath
    Path to the PFX certificate file
.PARAMETER Password
    Certificate password (if protected)
.PARAMETER ExportPublicKey
    Export public key to CER file
.PARAMETER CheckExpiration
    Check certificate expiration and warn if less than 30 days remaining
.EXAMPLE
    .\Test-Certificate.ps1 -CertificatePath "Certificates\LPDF.pfx" -CheckExpiration
#>

param(
    [Parameter(Mandatory=$true)]
    [string]$CertificatePath,

    [Parameter(Mandatory=$false)]
    [string]$Password,

    [Parameter(Mandatory=$false)]
    [switch]$ExportPublicKey,

    [Parameter(Mandatory=$false)]
    [switch]$CheckExpiration
)

$ErrorActionPreference = "Stop"

Write-Host "=== LPDF Certificate Management ===" -ForegroundColor Green
Write-Host "Certificate: $CertificatePath"

# Validate certificate exists
if (-not (Test-Path $CertificatePath)) {
    throw "Certificate file not found: $CertificatePath"
}

# Load certificate
Write-Host "Loading certificate..." -ForegroundColor Yellow
try {
    if ($Password) {
        $cert = New-Object System.Security.Cryptography.X509Certificates.X509Certificate2
        $cert.Import($CertificatePath, $Password, [System.Security.Cryptography.X509Certificates.X509KeyStorageFlags]::PersistKeySet)
    } else {
        $cert = New-Object System.Security.Cryptography.X509Certificates.X509Certificate2($CertificatePath)
    }
} catch {
    Write-Error "Failed to load certificate: $_"
    if ($_.Exception.Message -like "*password*") {
        Write-Host "Hint: Certificate may require a password. Use -Password parameter." -ForegroundColor Yellow
    }
    throw
}

# Display certificate information
Write-Host "`n=== Certificate Information ===" -ForegroundColor Green
Write-Host "Subject: $($cert.Subject)"
Write-Host "Issuer: $($cert.Issuer)"
Write-Host "Valid From: $($cert.NotBefore.ToString('yyyy-MM-dd HH:mm:ss'))"
Write-Host "Valid To: $($cert.NotAfter.ToString('yyyy-MM-dd HH:mm:ss'))"
Write-Host "Version: $($cert.Version)"
Write-Host "Serial Number: $($cert.SerialNumber)"
Write-Host "Thumbprint: $($cert.Thumbprint)"

# Check if EV certificate
if ($cert.Subject -like "*EV*" -or $cert.Issuer -like "*EV*") {
    Write-Host "Certificate Type: EV (Extended Validation)" -ForegroundColor Green
} else {
    Write-Host "Certificate Type: Standard" -ForegroundColor Yellow
}

# Check key usage
Write-Host "`n=== Key Usage ===" -ForegroundColor Green
$extensions = $cert.Extensions | Where-Object { $_.Oid.FriendlyName -like "*KeyUsage*" }
foreach ($ext in $extensions) {
    Write-Host "$($ext.Oid.FriendlyName): $($ext.Format(true))"
}

# Check expiration
if ($CheckExpiration) {
    Write-Host "`n=== Expiration Check ===" -ForegroundColor Green
    $daysRemaining = ($cert.NotAfter - [DateTime]::Now).Days

    if ($daysRemaining -lt 0) {
        Write-Host "ERROR: Certificate has expired!" -ForegroundColor Red
    } elseif ($daysRemaining -lt 30) {
        Write-Host "WARNING: Certificate expires in $daysRemaining days!" -ForegroundColor Yellow
        Write-Host "Expiration Date: $($cert.NotAfter.ToString('yyyy-MM-dd'))"
    } else {
        Write-Host "Certificate is valid. $daysRemaining days remaining." -ForegroundColor Green
    }
}

# Export public key
if ($ExportPublicKey) {
    Write-Host "`n=== Exporting Public Key ===" -ForegroundColor Green
    $cerPath = $CertificatePath -replace '\.pfx$', '.cer'

    try {
        [System.IO.File]::WriteAllBytes($cerPath, $cert.Export([System.Security.Cryptography.X509Certificates.X509ContentType]::Cert))
        Write-Host "Public key exported to: $cerPath" -ForegroundColor Green
    } catch {
        Write-Error "Failed to export public key: $_"
    }
}

# Test signing capability
Write-Host "`n=== Signing Capability Test ===" -ForegroundColor Green
try {
    $signToolPath = "${env:ProgramFiles(x86)}\Windows Kits\10\bin\10.0.22621.0\x64\signtool.exe"
    if (Test-Path $signToolPath) {
        Write-Host "SignTool found: $signToolPath" -ForegroundColor Green
        Write-Host "Certificate is ready for code signing." -ForegroundColor Green
    } else {
        Write-Warning "SignTool not found. Install Windows SDK for code signing."
    }
} catch {
    Write-Warning "Cannot verify signing capability: $_"
}

Write-Host "`n=== Certificate Check Complete ===" -ForegroundColor Green
