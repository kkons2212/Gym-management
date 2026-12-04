<#
.SYNOPSIS
    Thiết lập toàn bộ môi trường (Docker SQL Server + Database + .NET Restore + Dev Cert) cho dự án Gym Management.
#>

[CmdletBinding()]
param(
    [string]$ContainerName = "mssql",
    [string]$SaPassword = "SqlServer@2026",
    [switch]$SkipHttpsCert
)

$ErrorActionPreference = "Stop"
$RepoRoot = Split-Path -Parent $PSScriptRoot
Push-Location $RepoRoot

try {
    Write-Host "=== 1. KIỂM TRA CÔNG CỤ (.NET 8 & DOCKER) ===" -ForegroundColor Cyan
    if (-not (Get-Command "dotnet" -ErrorAction SilentlyContinue)) {
        Write-Error "Chưa cài đặt .NET 8 SDK."
        exit 1
    }
    if (-not (Get-Command "docker" -ErrorAction SilentlyContinue)) {
        Write-Error "Chưa cài đặt Docker Desktop."
        exit 1
    }
    Write-Host "dotnet: $(dotnet --version)" -ForegroundColor Green

    Write-Host "=== 2. KHỞI CHẠY DOCKER SQL SERVER ===" -ForegroundColor Cyan
    $existingContainer = docker ps -a --filter "name=^/${ContainerName}$" --format "{{.Names}}"
    if ([string]::IsNullOrWhiteSpace($existingContainer)) {
        Write-Host "Đang tạo mới container '$ContainerName'..." -ForegroundColor Yellow
        docker pull mcr.microsoft.com/mssql/server:2022-latest
        docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=$SaPassword" -p 1433:1433 --name $ContainerName -d mcr.microsoft.com/mssql/server:2022-latest
        if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    }
    else {
        $runningContainer = docker ps --filter "name=^/${ContainerName}$" --format "{{.Names}}"
        if ([string]::IsNullOrWhiteSpace($runningContainer)) {
            Write-Host "Đang khởi động lại container '$ContainerName'..." -ForegroundColor Yellow
            docker start $ContainerName
            if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
        }
        else {
            Write-Host "Container '$ContainerName' đang chạy." -ForegroundColor Green
        }
    }

    Write-Host "Đợi SQL Server sẵn sàng nhận kết nối..." -ForegroundColor Yellow
    $ready = $false
    for ($i = 0; $i -lt 30; $i++) {
        docker exec $ContainerName /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P $SaPassword -C -Q "SELECT 1" *> $null
        if ($LASTEXITCODE -eq 0) {
            $ready = $true
            break
        }
        Start-Sleep -Seconds 2
    }

    if (-not $ready) {
        Write-Error "SQL Server trong container '$ContainerName' chưa phản hồi sau 60 giây."
        exit 1
    }

    Write-Host "=== 3. NẠP DATABASE (init_docker_db.sql) ===" -ForegroundColor Cyan
    & "$PSScriptRoot\setup-docker-db.ps1" -ContainerName $ContainerName -Password $SaPassword
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    Write-Host "=== 4. RESTORE NUGET PACKAGES ===" -ForegroundColor Cyan
    dotnet restore GymManagement.sln
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    if (-not $SkipHttpsCert) {
        Write-Host "=== 5. TIN CẬY CHỨNG CHỈ HTTPS DEV ===" -ForegroundColor Cyan
        dotnet dev-certs https --trust
    }

    Write-Host "`nHoàn tất thiết lập môi trường! Dùng run-api.ps1, run-web.ps1 và run-desktop.ps1 để chạy." -ForegroundColor Green
}
finally {
    Pop-Location
}
