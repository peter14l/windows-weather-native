<#
.SYNOPSIS
    Builds WindowsWeather as an MSIX package, installs it, and launches the application.
#>

[CmdletBinding()]
param(
    [string]$Configuration = "Release",
    [string]$Platform = "x64"
)

$ErrorActionPreference = "Stop"
$ProjectDir = $PSScriptRoot
Set-Location $ProjectDir

Write-Host "==================================================" -ForegroundColor Cyan
Write-Host "  WindowsWeather MSIX Build, Install & Launch     " -ForegroundColor Cyan
Write-Host "==================================================" -ForegroundColor Cyan

# 1. Certificate Setup
$certSubject = "CN=AppPublisher"
$certPassword = "ActionPassword123!"
$pfxPath = Join-Path $ProjectDir "SigningCertificate.pfx"
$cerPath = Join-Path $ProjectDir "SigningCertificate.cer"

if (!(Test-Path $pfxPath) -or !(Test-Path $cerPath)) {
    Write-Host "[1/5] Generating self-signed signing certificate..." -ForegroundColor Yellow
    $cert = New-SelfSignedCertificate `
        -Type Custom `
        -Subject $certSubject `
        -KeyUsage DigitalSignature `
        -FriendlyName "WindowsWeather Packaging Certificate" `
        -CertStoreLocation "Cert:\CurrentUser\My" `
        -TextExtension @("2.5.29.37={text}1.3.6.1.5.5.7.3.3", "2.5.29.19={text}")
    
    $secPassword = ConvertTo-SecureString -String $certPassword -Force -AsPlainText
    Export-PfxCertificate -Cert $cert -FilePath $pfxPath -Password $secPassword | Out-Null
    Export-Certificate -Cert $cert -FilePath $cerPath | Out-Null
}

Write-Host "[1/5] Ensuring certificate is trusted..." -ForegroundColor Green
certutil -addstore -f "TrustedPeople" $cerPath | Out-Null
certutil -addstore -user -f "TrustedPeople" $cerPath | Out-Null

# 2. Uninstall any existing version
Write-Host "[2/5] Checking for previously installed versions..." -ForegroundColor Yellow
$existing = Get-AppxPackage -Name "*472E39A5*" -ErrorAction SilentlyContinue
if ($existing) {
    Write-Host "      Removing previous package: $($existing.PackageFullName)..." -ForegroundColor Yellow
    Remove-AppxPackage -Package $existing.PackageFullName
}

# 3. Build and Package MSIX
$appPackagesDir = Join-Path $ProjectDir "AppPackages"
Write-Host "[3/5] Building and packaging MSIX ($Configuration - $Platform)..." -ForegroundColor Cyan

$buildArgs = @(
    "publish", "WindowsWeather.csproj",
    "-c", $Configuration,
    "-r", "win-$Platform",
    "/p:WindowsPackageType=MSIX",
    "/p:EnableMsixTooling=true",
    "/p:GenerateAppxPackageOnBuild=true",
    "/p:AppxPackageSigningEnabled=true",
    "/p:PackageCertificateKeyFile=$pfxPath",
    "/p:PackageCertificatePassword=$certPassword",
    "/p:AppxPackageDir=$appPackagesDir\",
    "/p:AppxBundle=Never",
    "/p:UapAppxPackageBuildMode=SideloadOnly",
    "/p:PublishTrimmed=false",
    "-v", "minimal"
)

& dotnet @buildArgs
if ($LASTEXITCODE -ne 0) {
    Write-Error "MSIX Build failed with exit code $LASTEXITCODE"
    exit $LASTEXITCODE
}

# 4. Locate MSIX and Install
Write-Host "[4/5] Locating and installing generated MSIX package..." -ForegroundColor Cyan
$msixFile = Get-ChildItem -Path $appPackagesDir -Recurse -Filter "*.msix" | Sort-Object LastWriteTime -Descending | Select-Object -First 1

if (!$msixFile) {
    Write-Error "No MSIX file found in $appPackagesDir"
    exit 1
}

Write-Host "      Installing: $($msixFile.FullName)..." -ForegroundColor Green
Add-AppxPackage -Path $msixFile.FullName

# 5. Launch Application
Write-Host "[5/5] Launching WindowsWeather..." -ForegroundColor Green
$aumid = "472E39A5-0B47-46DB-8A1B-D949E2B4CA7C_1z32rh13vfry6!App"
Start-Process "shell:AppsFolder\$aumid"

Write-Host "==================================================" -ForegroundColor Cyan
Write-Host "  App successfully installed and launched!        " -ForegroundColor Green
Write-Host "==================================================" -ForegroundColor Cyan
