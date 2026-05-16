<#
.SYNOPSIS
    Seeds the database with demo users and appointments for testing.
.DESCRIPTION
    Registers demo users via the API (so passwords are properly hashed),
    creates future appointments, and inserts past appointments directly
    into SQL to demonstrate the loyalty discount.
.EXAMPLE
    .\scripts\seed-demo-data.ps1
.NOTES
    Requires the backend API to be running on https://localhost:7226
#>
param(
    [string]$ApiBaseUrl = "https://localhost:7226",
    [string]$Server = "localhost",
    [string]$Database = "DogGroomingQueue"
)

$ErrorActionPreference = "Stop"

# Bypass SSL cert validation for localhost dev cert
[System.Net.ServicePointManager]::ServerCertificateValidationCallback = { $true }

Write-Host "=== Dog Grooming Queue - Demo Data Seeding ===" -ForegroundColor Cyan
Write-Host "API: $ApiBaseUrl"
Write-Host ""

function Register-Or-Login {
    param([string]$Username, [string]$Password, [string]$FirstName)

    $regBody = @{ username = $Username; password = $Password; firstName = $FirstName } | ConvertTo-Json
    try {
        $resp = Invoke-RestMethod -Uri "$ApiBaseUrl/api/auth/register" -Method POST -ContentType "application/json" -Body $regBody
        Write-Host "  Registered: $FirstName ($Username)" -ForegroundColor Green
        return $resp.token
    }
    catch {
        $loginBody = @{ username = $Username; password = $Password } | ConvertTo-Json
        $resp = Invoke-RestMethod -Uri "$ApiBaseUrl/api/auth/login" -Method POST -ContentType "application/json" -Body $loginBody
        Write-Host "  Already exists, logged in: $FirstName ($Username)" -ForegroundColor DarkYellow
        return $resp.token
    }
}

function New-Appointment {
    param([string]$Token, [int]$HaircutTypeId, [string]$ScheduledAt)

    $headers = @{ Authorization = "Bearer $Token" }
    $body = @{ haircutTypeId = $HaircutTypeId; scheduledAt = $ScheduledAt } | ConvertTo-Json
    $resp = Invoke-RestMethod -Uri "$ApiBaseUrl/api/appointments" -Method POST -ContentType "application/json" -Headers $headers -Body $body
    $dateStr = ([datetime]$ScheduledAt).ToString("yyyy-MM-dd HH:mm")
    Write-Host "    Created: $dateStr" -ForegroundColor Gray
    return $resp
}

# --- Step 1: Register demo users ---
Write-Host "[1/3] Registering demo users..." -ForegroundColor Yellow

$tokenDana = Register-Or-Login -Username "dana" -Password "Dana1234" -FirstName "Dana"
$tokenYoav = Register-Or-Login -Username "yoav" -Password "Yoav1234" -FirstName "Yoav"
$tokenNoa  = Register-Or-Login -Username "noa"  -Password "Noa12345" -FirstName "Noa"
$tokenOfek = Register-Or-Login -Username "ofek" -Password "Ofek1234" -FirstName "Ofek"

# --- Step 2: Create future appointments via API ---
Write-Host ""
Write-Host "[2/3] Creating future appointments..." -ForegroundColor Yellow

Write-Host "  Dana:" -ForegroundColor White
New-Appointment -Token $tokenDana -HaircutTypeId 1 -ScheduledAt "2026-06-10T09:00:00Z"
New-Appointment -Token $tokenDana -HaircutTypeId 3 -ScheduledAt "2026-06-20T14:00:00Z"

Write-Host "  Yoav:" -ForegroundColor White
New-Appointment -Token $tokenYoav -HaircutTypeId 2 -ScheduledAt "2026-06-12T11:00:00Z"
New-Appointment -Token $tokenYoav -HaircutTypeId 1 -ScheduledAt "2026-06-25T16:00:00Z"

Write-Host "  Noa:" -ForegroundColor White
New-Appointment -Token $tokenNoa -HaircutTypeId 3 -ScheduledAt "2026-07-01T10:00:00Z"

Write-Host "  Ofek:" -ForegroundColor White
New-Appointment -Token $tokenOfek -HaircutTypeId 2 -ScheduledAt "2026-06-18T13:00:00Z"

# --- Step 3: Insert past appointments for Dana (loyalty discount demo) ---
Write-Host ""
Write-Host "[3/3] Inserting past appointments for Dana (loyalty discount)..." -ForegroundColor Yellow

$danaIdRaw = sqlcmd -S $Server -E -d $Database -h -1 -Q "SET NOCOUNT ON; SELECT Id FROM Users WHERE Username = 'dana'"
$danaId = $danaIdRaw.Trim()

if ($danaId -and $danaId -ne "") {
    $insertSql = "INSERT INTO Appointments (CustomerId, HaircutTypeId, ScheduledAt, CreatedAt) VALUES ($danaId, 1, '2026-01-15 10:00:00', '2026-01-10 08:00:00'), ($danaId, 2, '2026-02-20 14:00:00', '2026-02-15 09:00:00'), ($danaId, 3, '2026-03-10 11:00:00', '2026-03-05 07:00:00'), ($danaId, 1, '2026-04-05 09:00:00', '2026-04-01 10:00:00')"
    sqlcmd -S $Server -E -d $Database -Q $insertSql
    if ($LASTEXITCODE -eq 0) {
        Write-Host "  Inserted 4 past appointments for Dana." -ForegroundColor Green
        Write-Host "  Dana now has >3 past appointments = 10% loyalty discount." -ForegroundColor Green
    }
    else {
        Write-Host "  Warning: Could not insert past appointments." -ForegroundColor DarkYellow
    }
}
else {
    Write-Host "  Warning: Could not find Dana user ID." -ForegroundColor DarkYellow
}

Write-Host ""
Write-Host "=== Seeding Complete ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "Demo accounts:" -ForegroundColor White
Write-Host "  dana  / Dana1234  (has loyalty discount)" -ForegroundColor Gray
Write-Host "  yoav  / Yoav1234  (no discount)" -ForegroundColor Gray
Write-Host "  noa   / Noa12345  (no discount)" -ForegroundColor Gray
Write-Host "  ofek  / Ofek1234  (no discount)" -ForegroundColor Gray
Write-Host ""
Write-Host "Open http://localhost:5173 and log in with any account." -ForegroundColor Green
