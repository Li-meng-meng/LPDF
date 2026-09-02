@echo off
REM Build script for LPDFkit.Interop

echo ========================================
echo Building LPDFkit.Interop
echo ========================================

cd /d "%~dp0"

echo.
echo Cleaning previous build...
dotnet clean

echo.
echo Restoring NuGet packages...
dotnet restore

echo.
echo Building project...
dotnet build --configuration Release

echo.
echo ========================================
echo Build Complete!
echo ========================================

if %ERRORLEVEL% EQU 0 (
    echo.
    echo ✓ Build succeeded
    echo Output: bin\Release\net8.0\
    echo.
    echo DLL: LPDFkit.InteropServices.dll
    echo PDB: LPDFkit.InteropServices.pdb
    echo XML: LPDFkit.InteropServices.xml
) else (
    echo.
    echo ✗ Build failed with error code %ERRORLEVEL%
    exit /b %ERRORLEVEL%
)

pause