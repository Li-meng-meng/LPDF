# LPDF MSIX Packaging & Microsoft Store Submission

## 📋 Overview

This directory contains the complete infrastructure for packaging LPDF Reader as an MSIX application and submitting it to the Microsoft Store. The packaging system includes build automation, code signing, validation tools, and store asset preparation.

## 🎯 Quick Start

### Prerequisites
- Visual Studio 2022 with MSIX workload
- Windows 10 SDK (includes SignTool and WACK)
- .NET 10.0 SDK
- Code signing certificate (PFX format)
- Microsoft Store developer account

### Build Package
```powershell
cd E:\LPDF\LPDF\Packaging
.\Scripts\Build-Package.ps1 -Configuration Release -Architecture x64 -SignPackage -RunWack
```

### Sign Existing Package
```powershell
.\Scripts\Sign-Package.ps1 -PackagePath "Build\Release\LPDF_1.0.0.0_x64.msix" -CertificatePath "Certificates\LPDF.pfx"
```

### Test Certificate
```powershell
.\Scripts\Test-Certificate.ps1 -CertificatePath "Certificates\LPDF.pfx" -CheckExpiration
```

## 📁 Directory Structure

```
Packaging/
├── Build/
│   └── Release/                    # Output directory for MSIX packages
├── Certificates/
│   └── LPDF.pfx                    # Code signing certificate (not included)
├── Scripts/
│   ├── Build-Package.ps1           # Main build automation script
│   ├── Sign-Package.ps1            # Package signing script
│   └── Test-Certificate.ps1        # Certificate validation script
├── StoreAssets/
│   ├── Icons/                      # Application icons (all sizes)
│   ├── Screenshots/                # Store screenshots (1920x1080)
│   ├── PromotionalImages/          # Promotional assets (1920x600)
│   └── StoreListings/              # Store listing templates
├── LPDF.Package.wapproj            # MSIX packaging project
├── LPDF.Package.sln                # Solution file
├── Package.appxmanifest            # Application manifest
├── Setup-Guide.md                  # Complete setup instructions
└── README.md                       # This file
```

## 🔧 Build Process

### 1. Build Application
```powershell
# Build the WPF application first
msbuild ..\LPDF.UI.Kit.Demo\LPDF.UI.Kit.Demo.csproj /t:Build /p:Configuration=Release
```

### 2. Create MSIX Package
```powershell
# Open solution and build packaging project
msbuild LPDF.Package.sln /t:Build /p:Configuration=Release /p:Platform=x64
```

### 3. Sign Package (Optional but Recommended)
```powershell
# Sign with certificate and timestamp
.\Scripts\Sign-Package.ps1 -PackagePath "Build\Release\LPDF_1.0.0.0_x64.msix" -CertificatePath "Certificates\LPDF.pfx"
```

### 4. Validate with WACK
```powershell
# Run Windows App Certification Kit validation
& "${env:ProgramFiles(x86)}\Windows Kits\10\App Certification Kit\appcertifier.exe" "Build\Release\LPDF_1.0.0.0_x64.msix"
```

## 📝 Configuration

### Package Identity
Update `Package.appxmanifest` with your publisher information:
```xml
<Identity
  Name="53823LPDF.LPDFReader"
  Publisher="CN=YourPublisherID"
  Version="1.0.0.0"
  ProcessorArchitecture="x64"/>
```

### Certificate Setup
1. Place certificate in `Certificates\LPDF.pfx`
2. Set environment variable: `LPDF_CERT_PASSWORD`
3. Test certificate: `.\Scripts\Test-Certificate.ps1`

### Build Configuration
The build script supports several options:
- `-Configuration`: Debug or Release
- `-Architecture`: x64 or x86
- `-SignPackage`: Enable/disable signing (default: true for Release)
- `-RunWack`: Enable/disable WACK validation (default: true for Release)

## 🎨 Store Assets

### Required Icons
- StoreLogo.png (50x50)
- Square44x44Logo.png (44x44)
- Square150x150Logo.png (150x150)
- Square310x310Logo.png (310x310)
- Wide310x150Logo.png (310x150)
- SplashScreen.png (620x300)

See `StoreAssets/Icons/Icon-Requirements.md` for detailed specifications.

### Screenshots
- Resolution: 1920x1080 pixels
- Count: 4-10 screenshots
- Format: PNG or JPEG
- Size: Under 1MB each

See `StoreAssets/Screenshots/Screenshot-Guide.md` for content guidelines.

### Store Listing
Use `StoreAssets/StoreListings/Store-Listing-Template.md` to prepare:
- App descriptions (short and full)
- Keywords and categories
- Age rating information
- Support contact details

## 🔒 Code Signing

### Certificate Requirements
- Format: PFX (Personal Information Exchange)
- Algorithm: SHA-256
- Type: EV Certificate recommended for better trust

### Signing Process
1. Load certificate from file
2. Sign package with SignTool
3. Add timestamp from trusted authority
4. Verify signature

### Security Best Practices
- Never commit certificates to version control
- Use environment variables for passwords
- Store certificates in secure locations
- Monitor certificate expiration dates

## ✅ Validation

### WACK Testing
WACK (Windows App Certification Kit) ensures compliance with Microsoft Store requirements:

```powershell
# Automated validation
.\Scripts\Build-Package.ps1 -Configuration Release -RunWack

# Manual validation
& "${env:ProgramFiles(x86)}\Windows Kits\10\App Certification Kit\appcertifier.exe"
```

### Validation Checklist
- ✅ Package builds successfully
- ✅ Package signed with valid certificate
- ✅ WACK validation passes
- ✅ All store assets meet requirements
- ✅ App runs correctly on Windows 10/11
- ✅ File associations work properly

## 🚀 Microsoft Store Submission

### Preparation Steps
1. ✅ Complete all packaging tasks
2. ✅ Prepare all store assets
3. ✅ Test application thoroughly
4. ✅ Complete store listing information
5. ✅ Verify WACK certification

### Submission Process
1. Access Microsoft Partner Center dashboard
2. Create new app submission
3. Upload MSIX package
4. Configure store listing
5. Set pricing and availability
6. Submit for certification

### Timeline
- Certification: 1-5 business days
- Total submission: 2-3 weeks (including account setup)

## 📚 Documentation

- **Setup-Guide.md**: Complete setup and configuration guide
- **StoreAssets/Icon-Requirements.md**: Icon specifications and creation guide
- **StoreAssets/Screenshot-Guide.md**: Screenshot capture and optimization
- **StoreAssets/Store-Listing-Template.md**: Store listing content template

## 🛠️ Troubleshooting

### Build Issues
- **Build fails**: Check Visual Studio and Windows SDK installation
- **Package not created**: Verify manifest configuration
- **Missing dependencies**: Ensure .NET 10.0 SDK is installed

### Signing Issues
- **Certificate not found**: Check certificate path and password
- **Signing fails**: Verify certificate validity and permissions
- **Timestamp errors**: Check internet connectivity for timestamp server

### WACK Issues
- **WACK not found**: Install Windows SDK with App Certification Kit
- **Validation fails**: Review WACK report for specific issues
- **Compatibility errors**: Test on target Windows versions

## 📞 Support

### Microsoft Resources
- [Microsoft Partner Center](https://partner.microsoft.com/dashboard)
- [MSIX Documentation](https://docs.microsoft.com/windows/msix)
- [Windows App Certification Kit](https://docs.microsoft.com/windows/uwp/debug-test-perf/windows-app-certification-kit)

### Internal Support
- LPDF Platform Lead: [Contact via Multica]
- Technical Documentation: See `docs/` directory
- Build Issues: Check build logs in `Build/Release/`

## 🔄 Maintenance

### Regular Tasks
- Monitor certificate expiration dates
- Update package versions for releases
- Refresh store assets as needed
- Keep dependencies updated
- Review and update documentation

### Update Process
1. Update version numbers in manifest
2. Build and test new version
3. Run WACK validation
4. Sign updated package
5. Submit update to Microsoft Store

## 📊 Status Tracking

### Current Status
- ✅ MSIX packaging infrastructure created
- ✅ Build automation scripts implemented
- ✅ Store asset templates provided
- ⏳ Awaiting: Microsoft Store developer account
- ⏳ Awaiting: Code signing certificate acquisition
- ⏳ Awaiting: Final store asset creation

### Next Steps
1. Acquire Microsoft Store developer account
2. Purchase code signing certificate
3. Create final store assets (icons, screenshots)
4. Build and sign production package
5. Complete WACK validation
6. Submit to Microsoft Store

---

## 📋 Summary

This packaging infrastructure provides everything needed to submit LPDF Reader to the Microsoft Store. The automated build system, signing scripts, and comprehensive documentation streamline the submission process while ensuring compliance with Microsoft Store requirements.

For detailed setup instructions, see `Setup-Guide.md`.

*LPDF Packaging System v1.0 - Created 2026-08-22*
