# LPDF Microsoft Store Setup Guide

## Overview

This guide provides step-by-step instructions for setting up the Microsoft Store submission infrastructure for LPDF Reader. This process involves obtaining a developer account, acquiring code signing certificates, and preparing for Windows App Certification Kit (WACK) validation.

## Prerequisites Checklist

Before starting the Microsoft Store submission process:

- [ ] Valid business or individual identity
- [ ] Credit card or payment method for registration fees
- [ ] Business email address (recommended)
- [ ] Tax identification information
- [ ] Physical business address
- [ ] Windows 10/11 development machine
- [ ] Visual Studio 2022 (or later)
- [ ] Windows SDK installed

---

## Phase 1: Microsoft Store Developer Account Setup

### T6.1.1: Establish Microsoft Store Developer Account

#### Registration Process

1. **Create Microsoft Account**
   - Navigate to: https://partner.microsoft.com/dashboard
   - Sign in with existing Microsoft account or create new one
   - Use business email for professional appearance

2. **Begin Developer Registration**
   - Click "Become a developer" or "Join the program"
   - Select account type: Individual or Company
   - Company accounts require business verification

3. **Account Type Selection**

   **Individual Account** ($19 USD one-time fee):
   - Suitable for solo developers
   - Personal tax information required
   - Simpler verification process

   **Company Account** ($99 USD one-time fee):
   - Required for business applications
   - Business verification needed
   - Multiple user access support
   - Enhanced store listing capabilities

4. **Provide Registration Information**
   - Legal entity name
   - Physical address (no P.O. boxes)
   - Tax identification number (EIN, VAT, etc.)
   - Contact information
   - Publisher display name

5. **Payment and Verification**
   - Pay registration fee (credit card required)
   - Complete identity verification
   - Provide additional documentation if requested
   - Wait for approval (1-5 business days)

#### Account Configuration

1. **Publisher Profile Setup**
   - Set publisher display name: "Your Publisher Name"
   - Add contact information
   - Configure notification preferences
   - Set up two-factor authentication (2FA)

2. **Developer Dashboard Access**
   - Explore dashboard interface
   - Review program policies
   - Configure payout settings
   - Set up reporting preferences

#### Important Notes

- **Publisher ID**: After registration, you'll receive a Publisher ID (format: CN=XXXXXXXX-XXXX-XXXX-XXXX-XXXXXXXXXXXX)
- **Display Name**: Choose carefully; this appears in all store listings
- **Geographic Availability**: Configure target regions
- **Tax Forms**: Complete tax forms for your region to receive payments

---

## Phase 2: Code Signing Certificate Acquisition

### T6.1.2: Obtain Code Signing Certificate

#### Certificate Types

**EV Code Signing Certificate** (Recommended):
- Higher trust level
- Immediate reputation in Windows SmartScreen
- Hardware token required
- More expensive ($300-$500/year)
- Faster verification process

**Standard Code Signing Certificate**:
- Basic code signing capability
- Software-based certificate
- Less expensive ($100-$200/year)
- May trigger SmartScreen warnings initially

#### Recommended Certificate Authorities

1. **DigiCert** (Recommended)
   - Industry leader in code signing certificates
   - Excellent support and reputation
   - Fast verification process
   - Website: https://www.digicert.com

2. **Sectigo**
   - Competitive pricing
   - Good reputation
   - Website: https://sectigo.com

3. **GlobalSign**
   - International coverage
   - Strong reputation
   - Website: https://www.globalsign.com

4. **SSL.com**
   - Budget-friendly options
   - Good for small developers
   - Website: https://www.ssl.com

#### Certificate Purchase Process

1. **Choose Certificate Type**
   - EV Certificate for maximum trust
   - Standard Certificate for cost savings

2. **Organization Verification**
   - Provide business documentation
   - Verify physical address
   - Confirm phone number
   - Submit government registration documents

3. **Identity Verification**
   - Complete authentication process
   - Provide government ID for individual accounts
   - Business registration documents for companies

4. **Certificate Generation**
   - Generate certificate signing request (CSR)
   - Submit CSR to certificate authority
   - Wait for certificate issuance
   - Download certificate files

#### Certificate Format Requirements

For MSIX packaging, you need:
- **PFX Format**: Personal Information Exchange format
- **Private Key**: Included in PFX file
- **Password Protection**: Strong password required
- **SHA-256**: Modern hash algorithm

#### Certificate Management

1. **Secure Storage**
   - Store PFX file in secure location
   - Use strong password protection
   - Backup certificate files
   - Document certificate expiration dates

2. **Environment Setup**
   - Install certificate in Windows certificate store
   - Configure build scripts with certificate path
   - Set up environment variables for security
   - Test certificate functionality

3. **Certificate Renewal**
   - Track expiration dates
   - Set up renewal reminders
   - Plan for certificate rollover
   - Update build configurations

#### Security Best Practices

- Never commit certificate files to version control
- Use environment variables for certificate passwords
- Implement access controls for certificate storage
- Regular security audits for certificate management
- Plan for certificate compromise scenarios

---

## Phase 3: Signing Infrastructure Setup

### T6.1.3: Build Signing Infrastructure and Automation

#### Build Environment Setup

1. **Install Required Tools**
   ```powershell
   # Visual Studio 2022 with MSIX workload
   # Windows SDK (includes SignTool)
   # .NET 10.0 SDK
   ```

2. **Configure Build Scripts**
   - Place certificate in: `E:\LPDF\LPDF\Packaging\Certificates\`
   - Set environment variable: `LPDF_CERT_PASSWORD`
   - Test build scripts: `.\Scripts\Build-Package.ps1`

3. **Automated Signing Pipeline**
   - Integrate with CI/CD if available
   - Implement automatic timestamp services
   - Set up certificate validation
   - Configure error handling and logging

#### Integration with Build Scripts

The provided PowerShell scripts handle:
- **Build-Package.ps1**: Complete build with optional signing
- **Sign-Package.ps1**: Standalone package signing
- **Test-Certificate.ps1**: Certificate validation and testing

#### Configuration Files

Update `Package.appxmanifest` with your publisher information:
```xml
<Identity
  Name="53823LPDF.LPDFReader"
  Publisher="CN=YourActualPublisherID"
  Version="1.0.0.0"
  ProcessorArchitecture="x64"/>
```

---

## Phase 4: Windows App Certification Kit (WACK) Validation

### WACK Requirements

#### What is WACK?

Windows App Certification Kit (WACK) is Microsoft's official validation tool that ensures applications meet Microsoft Store quality and compatibility standards.

#### WACK Installation

1. **Install Windows SDK**
   - Download from: https://developer.microsoft.com/windows/downloads/windows-sdk/
   - Select "Windows App Certification Kit" component
   - Install to default location

2. **Verify Installation**
   ```powershell
   # Check for WACK installation
   Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\App Certification Kit" -Recurse -Filter "appcertifier.exe"
   ```

#### WACK Validation Process

1. **Build Release Package**
   ```powershell
   .\Scripts\Build-Package.ps1 -Configuration Release -Architecture x64 -RunWack
   ```

2. **Run WACK Manually**
   - Open Windows App Certification Kit
   - Select "Validate a Windows app package"
   - Choose your MSIX file
   - Run validation tests

3. **Review Results**
   - Check HTML report for issues
   - Review XML report for details
   - Address all critical failures
   - Fix warnings if possible

#### Common WACK Issues and Solutions

**Issue: Missing Capabilities**
- **Solution**: Add required capabilities to `Package.appxmanifest`

**Issue: File Association Errors**
- **Solution**: Verify file type associations in manifest

**Issue: Certificate Issues**
- **Solution**: Ensure certificate is valid and properly installed

**Issue: Compatibility Failures**
- **Solution**: Test on multiple Windows versions

#### WACK Success Criteria

To pass WACK validation:
- ✅ No critical failures
- ✅ All compatibility checks pass
- ✅ Package manifest validates correctly
- ✅ File associations work properly
- ✅ App lifecycle tests pass
- ✅ Performance meets minimum requirements

---

## Phase 5: Store Submission Preparation

### T6.2.1: Complete MSIX Packaging Project

#### Final Package Validation

1. **Build Release Package**
   ```powershell
   cd E:\LPDF\LPDF\Packaging
   .\Scripts\Build-Package.ps1 -Configuration Release -Architecture x64 -SignPackage -RunWack
   ```

2. **Verify Package Components**
   - [ ] MSIX file generated successfully
   - [ ] Package signed with valid certificate
   - [ ] WACK validation passed
   - [ ] All store assets prepared
   - [ ] Descriptions and keywords finalized

3. **Store Assets Checklist**
   - [ ] All icons (6 different sizes)
   - [ ] Screenshots (4-10 images)
   - [ ] Promotional images
   - [ ] Store descriptions (short and full)
   - [ ] Keywords and categories

#### Microsoft Store Submission Process

1. **Access Developer Dashboard**
   - Navigate to: https://partner.microsoft.com/dashboard
   - Sign in with developer account

2. **Create New Submission**
   - Click "Create a new app"
   - Select "App (Windows)" type
   - Add app name (LPDF Reader)

3. **Upload Package**
   - Upload the signed MSIX file
   - Verify package details
   - Select target architectures

4. **Configure Store Listing**
   - Upload all required images
   - Add descriptions and keywords
   - Set pricing and availability
   - Configure age rating

5. **Submit for Certification**
   - Review all information
   - Submit for Microsoft certification
   - Wait for certification results

---

## Timeline and Estimated Costs

### Estimated Timeline

- **Developer Account Setup**: 1-5 business days
- **Certificate Acquisition**: 3-10 business days
- **Infrastructure Setup**: 1-2 days
- **Package Creation**: 1 day
- **WACK Validation**: 1 day
- **Store Submission**: 1 day
- **Certification Process**: 1-5 business days

**Total Estimated Time**: 2-3 weeks

### Estimated Costs

- **Developer Account Registration**:
  - Individual: $19 USD (one-time)
  - Company: $99 USD (one-time)

- **Code Signing Certificate**:
  - EV Certificate: $300-$500 USD/year
  - Standard Certificate: $100-$200 USD/year

- **Development Tools**:
  - Visual Studio 2022 Community: Free
  - Windows SDK: Free
  - Total Development Cost: $0

**Total First Year Cost**: $119-$519 USD
**Annual Recurring Cost**: $100-$500 USD (certificate renewal)

---

## Support Resources

### Official Documentation
- Microsoft Partner Center: https://partner.microsoft.com/dashboard
- MSIX Documentation: https://docs.microsoft.com/windows/msix
- WACK Guide: https://docs.microsoft.com/windows/uwp/debug-test-perf/windows-app-certification-kit

### Community Support
- Microsoft Q&A: https://docs.microsoft.com/answers
- Stack Overflow: https://stackoverflow.com/questions/tagged/msix
- Windows Developer Forums: https://social.msdn.microsoft.com/Forums/windowsapps

### Troubleshooting
- Check build logs for errors
- Verify certificate validity
- Test on multiple Windows versions
- Contact Microsoft Support for certification issues

---

## Next Steps

Once the setup is complete:

1. **Test Submission Flow**
   - Run through entire build and validation process
   - Test on multiple Windows versions
   - Verify all store assets are correct

2. **Prepare for Launch**
   - Create support documentation
   - Set up user feedback channels
   - Prepare update strategy

3. **Launch and Monitor**
   - Submit to Microsoft Store
   - Monitor certification progress
   - Address any issues quickly
   - Prepare for launch day

4. **Post-Launch**
   - Monitor analytics and user feedback
   - Plan regular updates
   - Address issues promptly
   - Improve based on user feedback

---

## Glossary

- **MSIX**: Modern Windows application packaging format
- **WACK**: Windows App Certification Kit
- **EV Certificate**: Extended Validation code signing certificate
- **Publisher ID**: Unique identifier for Microsoft Store publisher
- **SmartScreen**: Windows security feature for downloaded files

---

## Contact Information

For questions about this setup process:
- LPDF Platform Lead: [platform-lead@yourdomain.com]
- Technical Support: [support@yourdomain.com]

*Last Updated: 2026-08-22*
