<#
.SYNOPSIS
    Khởi chạy Backend API (GymManagement.Server.Api).
.EXAMPLE
    .\scripts\run-api.ps1
    .\scripts\run-api.ps1 -Profile https
#>

[CmdletBinding()]
param(
    [ValidateSet("http", "https")]
    [string]$Profile = "http"
)

$ErrorActionPreference = "Stop"
$RepoRoot = Split-Path -Parent $PSScriptRoot
Push-Location $RepoRoot

try {
    Write-Host "Đang khởi chạy GymManagement.Server.Api (profile: $Profile)..." -ForegroundColor Cyan
    dotnet run --project src/Server/GymManagement.Server.Api --launch-profile $Profile
}
finally {
    Pop-Location
}
