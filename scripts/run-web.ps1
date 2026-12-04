<#
.SYNOPSIS
    Khởi chạy Frontend Blazor Web (GymManagement.Web).
.EXAMPLE
    .\scripts\run-web.ps1
    .\scripts\run-web.ps1 -UseMockApi
#>

[CmdletBinding()]
param(
    [ValidateSet("http", "https")]
    [string]$Profile = "http",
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

    Write-Host "Đang khởi chạy GymManagement.Web (profile: $Profile)..." -ForegroundColor Cyan
    dotnet run --project src/Client/GymManagement.Web --launch-profile $Profile
}
finally {
    Pop-Location
}
