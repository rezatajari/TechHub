param(
    [string]$Version = "0.1.0"
)

$ErrorActionPreference = "Stop"

$repoRoot = Split-Path -Parent $PSScriptRoot
$projectPath = Join-Path $repoRoot "src\TechHub.Desktop\TechHub.Desktop.csproj"
$publishDir = Join-Path $repoRoot "artifacts\publish\win-x64"
$issPath = Join-Path $PSScriptRoot "TechHub.iss"

Write-Host "Publishing TechHub $Version (self-contained win-x64)..."
dotnet publish $projectPath -c Release -r win-x64 --self-contained true -p:Version=$Version -o $publishDir
if ($LASTEXITCODE -ne 0) { throw "dotnet publish failed with exit code $LASTEXITCODE." }

$isccCandidates = @()
if (${env:ProgramFiles(x86)}) { $isccCandidates += Join-Path ${env:ProgramFiles(x86)} "Inno Setup 6\ISCC.exe" }
if ($env:ProgramFiles) { $isccCandidates += Join-Path $env:ProgramFiles "Inno Setup 6\ISCC.exe" }
if ($env:LOCALAPPDATA) { $isccCandidates += Join-Path $env:LOCALAPPDATA "Programs\Inno Setup 6\ISCC.exe" }

$iscc = $isccCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) {
    $cmd = Get-Command ISCC.exe -ErrorAction SilentlyContinue
    if ($cmd) { $iscc = $cmd.Source }
}
if (-not $iscc) {
    throw "Inno Setup 6 (ISCC.exe) was not found. Install it with: winget install --id JRSoftware.InnoSetup"
}

Write-Host "Building installer with Inno Setup..."
& $iscc "/DMyAppVersion=$Version" "/DPublishDir=$publishDir" $issPath
if ($LASTEXITCODE -ne 0) { throw "ISCC failed with exit code $LASTEXITCODE." }

$setupPath = Join-Path $repoRoot "artifacts\installer\TechHub-Setup-$Version.exe"
Write-Host ""
Write-Host "Installer ready: $setupPath"
Write-Host ("SHA-256: " + (Get-FileHash $setupPath -Algorithm SHA256).Hash)
