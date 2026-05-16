<#
.SYNOPSIS
    Creates (or recreates) the DogGroomingQueue database and runs all SQL scripts.
.DESCRIPTION
    Drops the database if it already exists, creates it fresh, then runs all
    migration scripts (tables, view, stored procedure, seed data).
.EXAMPLE
    .\scripts\setup-db.ps1
    .\scripts\setup-db.ps1 -Server ".\SQLEXPRESS"
#>
param(
    [string]$Server = "localhost",
    [string]$Database = "DogGroomingQueue"
)

$ErrorActionPreference = "Stop"
$SqlDir = Join-Path $PSScriptRoot "..\src\DogGroomingQueue.Infrastructure\Sql"

Write-Host "=== Dog Grooming Queue - Database Setup ===" -ForegroundColor Cyan
Write-Host ""

# Step 1: Drop existing database if it exists
Write-Host "[1/6] Checking for existing database..." -ForegroundColor Yellow
$query = "SET NOCOUNT ON; SELECT COUNT(*) FROM sys.databases WHERE name = '$Database'"
$exists = sqlcmd -S $Server -E -h -1 -Q $query 2>$null
if ($exists.Trim() -eq "1") {
    Write-Host "       Database exists. Dropping..." -ForegroundColor DarkYellow
    $dropQuery = "ALTER DATABASE [$Database] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [$Database]"
    sqlcmd -S $Server -E -Q $dropQuery
    if ($LASTEXITCODE -ne 0) { Write-Host "ERROR: Failed to drop database." -ForegroundColor Red; exit 1 }
    Write-Host "       Dropped." -ForegroundColor Green
}
else {
    Write-Host "       Database does not exist. Creating fresh." -ForegroundColor Green
}

# Step 2: Create database
Write-Host "[2/6] Creating database..." -ForegroundColor Yellow
sqlcmd -S $Server -E -Q "CREATE DATABASE [$Database]"
if ($LASTEXITCODE -ne 0) { Write-Host "ERROR: Failed to create database." -ForegroundColor Red; exit 1 }
Write-Host "       Done." -ForegroundColor Green

# Steps 3-6: Run SQL scripts in order
$scripts = @(
    @{ File = "001_CreateTables.sql";          Desc = "Creating tables" },
    @{ File = "002_CreateView.sql";            Desc = "Creating VIEW (vw_AppointmentDetails)" },
    @{ File = "003_CreateStoredProcedure.sql"; Desc = "Creating stored procedure (sp_DeleteAppointment)" },
    @{ File = "004_SeedData.sql";              Desc = "Seeding haircut types" }
)

$step = 3
foreach ($s in $scripts) {
    $filePath = Join-Path $SqlDir $s.File
    Write-Host "[$step/6] $($s.Desc)..." -ForegroundColor Yellow
    sqlcmd -S $Server -E -d $Database -i $filePath
    if ($LASTEXITCODE -ne 0) {
        Write-Host "ERROR: Failed on $($s.File)" -ForegroundColor Red
        exit 1
    }
    Write-Host "       Done." -ForegroundColor Green
    $step++
}

# Verify
Write-Host ""
Write-Host "=== Setup Complete ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "Verifying seed data:" -ForegroundColor Yellow
sqlcmd -S $Server -E -d $Database -Q "SELECT Id, Name, DurationMinutes, BasePriceILS FROM HaircutTypes"
Write-Host ""
Write-Host "Database is ready. You can now run the backend." -ForegroundColor Green
