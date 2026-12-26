param(
    [string]$Version = "1.0.0",
    [string]$Configuration = "Release",
    [string]$Platform = "x64"
)

$ErrorActionPreference = "Stop"

function Find-MSBuild {
    $vswhere = "${env:ProgramFiles(x86)}\Microsoft Visual Studio\Installer\vswhere.exe"
    if (Test-Path $vswhere) {
        $found = & $vswhere -latest -requires Microsoft.Component.MSBuild -find "MSBuild\**\Bin\MSBuild.exe" | Select-Object -First 1
        if ($found -and (Test-Path $found)) { return $found }
    }

    $candidates = @(
        "C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe",
        "C:\Program Files (x86)\Microsoft Visual Studio\2022\BuildTools\MSBuild\Current\Bin\MSBuild.exe"
    )
    foreach ($c in $candidates) {
        if (Test-Path $c) { return $c }
    }
    throw "Visual Studio 2022 MSBuild.exe not found. Please install Visual Studio 2022 with .NET desktop development."
}

$repoRoot = $PSScriptRoot
$msbuild = Find-MSBuild
Write-Host "Using MSBuild: $msbuild" -ForegroundColor Cyan

$projects = @(
    "source\BulkCrapUninstaller.ModernUI\BulkCrapUninstaller.ModernUI.csproj",
    "source\StoreAppHelper\StoreAppHelper.csproj",
    "source\SteamHelper\SteamHelper.csproj",
    "source\WinUpdateHelper\WinUpdateHelper.csproj",
    "source\UninstallerAutomatizer\UninstallerAutomatizer.csproj",
    "source\OculusHelper\OculusHelper.csproj",
    "source\ScriptHelper\ScriptHelper.csproj",
    "source\UniversalUninstaller\UniversalUninstaller.csproj",
    "source\BCU-console\BCU-console.csproj"
)

Write-Host "Restoring packages..." -ForegroundColor Cyan
foreach ($proj in $projects) {
    $fullProj = Join-Path $repoRoot $proj
    & dotnet restore $fullProj -r "win-$Platform" | Out-Null
    if ($LASTEXITCODE -ne 0) { throw "dotnet restore failed for $proj" }
}

$buildOut = Join-Path $repoRoot "bin\$Configuration\$Platform"
if (Test-Path $buildOut) {
    Remove-Item $buildOut -Recurse -Force
}

Write-Host "Building Modern UI and all BCU helper projects ($Configuration | $Platform)..." -ForegroundColor Cyan
foreach ($proj in $projects) {
    $fullProj = Join-Path $repoRoot $proj
    Write-Host "  -> $proj"
    & $msbuild $fullProj /p:Configuration=$Configuration /p:Platform=$Platform /m:1 /nr:false /v:minimal /clp:ErrorsOnly
    if ($LASTEXITCODE -ne 0) { throw "MSBuild failed for $proj" }
}

# Stage clean portable release bundle
$releasesDir = Join-Path $repoRoot "releases"
$stageDir = Join-Path $releasesDir "stage-win-$Platform"
if (Test-Path $stageDir) { Remove-Item $stageDir -Recurse -Force }
New-Item -ItemType Directory -Path $stageDir -Force | Out-Null

Copy-Item -Path "$buildOut\*" -Destination $stageDir -Recurse -Force

# Copy required legal & utility files
foreach ($extra in @("Licence.txt", "NOTICE", "PrivacyPolicy.txt", "source\es.exe")) {
    $src = Join-Path $repoRoot $extra
    if (Test-Path $src) {
        Copy-Item -Path $src -Destination $stageDir -Force
    }
}

# Clean debug symbols and temporary files from release package
Get-ChildItem -Path $stageDir -Recurse -Include *.pdb, InfoCache.xml | Remove-Item -Force -ErrorAction SilentlyContinue

$zipName = "BCUninstaller-Modern-v$Version-win-$Platform.zip"
$zipPath = Join-Path $releasesDir $zipName
if (Test-Path $zipPath) { Remove-Item $zipPath -Force }

Write-Host "Creating release archive: $zipPath" -ForegroundColor Cyan
Compress-Archive -Path "$stageDir\*" -DestinationPath $zipPath -CompressionLevel Optimal

$checksumLines = @()
$zipHash = (Get-FileHash -Path $zipPath -Algorithm SHA256).Hash.ToLowerInvariant()
$checksumLines += "$zipHash  $zipName"

# Build single-file Inno Setup installer (uninstaller.exe) if ISCC.exe is available
$isccCandidates = @(
    "C:\Program Files (x86)\Inno Setup 6\ISCC.exe",
    "C:\Program Files\Inno Setup 6\ISCC.exe"
)
$iscc = $isccCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) {
    $cmd = Get-Command iscc -ErrorAction SilentlyContinue
    if ($cmd) { $iscc = $cmd.Source }
}

$installerExe = Join-Path $releasesDir "uninstaller.exe"
if ($iscc) {
    Write-Host "Building Inno Setup installer (uninstaller.exe) using $iscc..." -ForegroundColor Cyan
    $issPath = Join-Path $repoRoot "installer\ModernInstaller.iss"
    & $iscc "/DAppVersion=$Version" "/DSourceDir=$stageDir" "/DOutputDir=$releasesDir" $issPath
    if ($LASTEXITCODE -ne 0) { throw "Inno Setup compilation failed" }

    if (Test-Path $installerExe) {
        $exeHash = (Get-FileHash -Path $installerExe -Algorithm SHA256).Hash.ToLowerInvariant()
        $checksumLines += "$exeHash  uninstaller.exe"
    }
} else {
    Write-Host "Inno Setup (ISCC.exe) not found locally — skipping uninstaller.exe build (GitHub Actions will build it automatically)." -ForegroundColor Yellow
}

# Generate SHA-256 checksum file
$checksumPath = Join-Path $releasesDir "SHA256SUMS.txt"
$checksumLines | Set-Content -Path $checksumPath -Encoding ASCII

# Cleanup staging folder
Remove-Item $stageDir -Recurse -Force

Write-Host ""
Write-Host "Release package ready!" -ForegroundColor Green
Write-Host "  Archive   : $zipPath"
if (Test-Path $installerExe) {
    Write-Host "  Installer : $installerExe"
}
Write-Host "  Checksums : $checksumPath"
