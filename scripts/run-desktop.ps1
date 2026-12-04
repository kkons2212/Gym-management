<#
.SYNOPSIS
    Khởi chạy Frontend Desktop WinUI 3 (GymManagement.Desktop - x64).
.EXAMPLE
    .\scripts\run-desktop.ps1
    .\scripts\run-desktop.ps1 -UseMockApi
#>

[CmdletBinding()]
param(
    [switch]$UseMockApi
)

$ErrorActionPreference = "Stop"
$RepoRoot = Split-Path -Parent $PSScriptRoot
Push-Location $RepoRoot

try {
    if ($UseMockApi) {
        $env:USE_MOCK_API = "true"
        Write-Host "Bật chế độ USE_MOCK_API=true." -ForegroundColor Yellow
    }

    Write-Host "Đang khởi chạy GymManagement.Desktop (x64)..." -ForegroundColor Cyan
    dotnet run --project src/Client/GymManagement.Desktop -p:Platform=x64
}
finally {
    Pop-Location
}
