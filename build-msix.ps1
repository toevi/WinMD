# build-msix.ps1 - builds the Microsoft Store packages (unsigned .msix, x64 only).
#
# The Store re-signs the package, so no certificate is needed. Upload the .msix from
# installer\msix\ in Partner Center (Packages). The version comes from Package.appxmanifest
# (Identity/@Version) - bump it before every submission; the 4th part must stay 0.
#
# The plain .exe / winget build is unchanged: build-installer.ps1.
# Usage:  powershell -File .\build-msix.ps1

$ErrorActionPreference = 'Stop'

$Root      = $PSScriptRoot
$Framework = 'net10.0-windows10.0.19041.0'
$Csproj    = Join-Path $Root 'WinMD.csproj'
$OutDir    = Join-Path $Root 'installer\msix\'

New-Item -ItemType Directory -Force $OutDir | Out-Null

foreach ($arch in @('x64')) {   # PC (x64) only - owner's decision; ARM PCs run it through emulation
    Write-Host "=== MSIX $arch ===" -ForegroundColor Cyan
    dotnet publish $Csproj -c Release -f $Framework -r "win-$arch" `
        -p:Platform=$arch -p:WindowsPackageType=MSIX -p:GenerateAppxPackageOnBuild=true `
        -p:AppxPackageSigningEnabled=false -p:AppxPackageDir=$OutDir
    if ($LASTEXITCODE -ne 0) { throw "dotnet publish ($arch) returned $LASTEXITCODE" }
}

Write-Host "`nDone:" -ForegroundColor Green
Get-ChildItem $OutDir -Recurse -Filter *.msix | ForEach-Object { $_.FullName }
