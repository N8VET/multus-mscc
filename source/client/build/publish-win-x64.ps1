# Publish MSCC-AV for Windows x64. The self-contained folder holds MSCC-AV.exe.
# Run from anywhere (the script locates itself). No installer and no copy into C:\mscc-net9.

$ErrorActionPreference = "Stop"
$Build = Split-Path -Parent $MyInvocation.MyCommand.Path
$Client = Split-Path -Parent $Build
Set-Location $Client

Write-Host "Building framework-dependent win-x64 → publish\win-x64" -ForegroundColor Cyan
dotnet publish src\MSCC.Avalonia\MSCC.Avalonia.csproj `
  -c Release -r win-x64 --self-contained false `
  -o "$Client\publish\win-x64"

Write-Host "Building self-contained win-x64 → publish\win-x64-sc" -ForegroundColor Cyan
dotnet publish src\MSCC.Avalonia\MSCC.Avalonia.csproj `
  -c Release -r win-x64 --self-contained true `
  -p:DebugType=none -p:DebugSymbols=false `
  -o "$Client\publish\win-x64-sc"

Write-Host ""
Write-Host "Done." -ForegroundColor Green
Write-Host "  Framework-dependent: $Client\publish\win-x64      (needs .NET 9)"
Write-Host "  Self-contained:      $Client\publish\win-x64-sc   (larger; copy the whole folder)"
Write-Host "Next: powershell -ExecutionPolicy Bypass -File .\build\deploy-to-working-folder.ps1 -NoShortcut"
