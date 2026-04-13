$ErrorActionPreference = "Stop"

function New-RandomBase64([int]$bytes = 64) {
  $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
  $data = New-Object byte[] $bytes
  $rng.GetBytes($data)
  $rng.Dispose()
  return [Convert]::ToBase64String($data)
}

function Ensure-EnvFile {
  if (Test-Path ".\\.env") { return }

  $pgPassword = New-RandomBase64 24
  @"
POSTGRES_DB=PulseInventoryDb
POSTGRES_USER=postgres
POSTGRES_PASSWORD=$pgPassword
POSTGRES_PORT=5434
"@ | Set-Content -Encoding UTF8 ".\\.env"
}

function Get-EnvValue([string]$key) {
  if (-not (Test-Path ".\\.env")) { return $null }
  $line = Get-Content ".\\.env" | Where-Object { $_ -match ("^" + [Regex]::Escape($key) + "=") } | Select-Object -First 1
  if (-not $line) { return $null }
  return ($line -split "=", 2)[1]
}

function Ensure-UserSecrets([string]$projectPath) {
  $env:ASPNETCORE_ENVIRONMENT = "Development"

  $pgDb = Get-EnvValue "POSTGRES_DB"
  $pgUser = Get-EnvValue "POSTGRES_USER"
  $pgPassword = Get-EnvValue "POSTGRES_PASSWORD"
  $pgPort = Get-EnvValue "POSTGRES_PORT"

  if (-not $pgDb -or -not $pgUser -or -not $pgPassword -or -not $pgPort) {
    throw "Missing PostgreSQL env values in .env"
  }

  $conn = "Host=localhost;Port=$pgPort;Database=$pgDb;Username=$pgUser;Password=$pgPassword"

  $secrets = & dotnet user-secrets list --project $projectPath 2>$null
  if (-not ($secrets | Select-String -SimpleMatch "Jwt:Key")) {
    & dotnet user-secrets set "Jwt:Key" (New-RandomBase64 64) --project $projectPath | Out-Null
  }
  if (-not ($secrets | Select-String -SimpleMatch "ConnectionStrings:DefaultConnection")) {
    & dotnet user-secrets set "ConnectionStrings:DefaultConnection" $conn --project $projectPath | Out-Null
  }

  # seed users for demo (only if not configured)
  if (-not ($secrets | Select-String -SimpleMatch "SeedUsers:Admin:UserName")) {
    & dotnet user-secrets set "SeedUsers:Admin:UserName" "admin" --project $projectPath | Out-Null
    & dotnet user-secrets set "SeedUsers:Admin:Email" "admin@example.com" --project $projectPath | Out-Null
    & dotnet user-secrets set "SeedUsers:Admin:FullName" "Admin" --project $projectPath | Out-Null
    & dotnet user-secrets set "SeedUsers:Admin:Password" "Admin_123!" --project $projectPath | Out-Null
  }
  if (-not ($secrets | Select-String -SimpleMatch "SeedUsers:Manager:UserName")) {
    & dotnet user-secrets set "SeedUsers:Manager:UserName" "manager" --project $projectPath | Out-Null
    & dotnet user-secrets set "SeedUsers:Manager:Email" "manager@example.com" --project $projectPath | Out-Null
    & dotnet user-secrets set "SeedUsers:Manager:FullName" "Manager" --project $projectPath | Out-Null
    & dotnet user-secrets set "SeedUsers:Manager:Password" "Manager_123!" --project $projectPath | Out-Null
  }
  if (-not ($secrets | Select-String -SimpleMatch "SeedUsers:Accountant:UserName")) {
    & dotnet user-secrets set "SeedUsers:Accountant:UserName" "accountant" --project $projectPath | Out-Null
    & dotnet user-secrets set "SeedUsers:Accountant:Email" "accountant@example.com" --project $projectPath | Out-Null
    & dotnet user-secrets set "SeedUsers:Accountant:FullName" "Accountant" --project $projectPath | Out-Null
    & dotnet user-secrets set "SeedUsers:Accountant:Password" "Accountant_123!" --project $projectPath | Out-Null
  }
}

function Wait-Postgres([int]$port) {
  $deadline = (Get-Date).AddMinutes(2)
  while ((Get-Date) -lt $deadline) {
    try {
      $ok = Test-NetConnection -ComputerName "localhost" -Port $port -WarningAction SilentlyContinue
      if ($ok.TcpTestSucceeded) { return }
    } catch {}
    Start-Sleep -Seconds 2
  }
  throw "PostgreSQL is not reachable on localhost:$port"
}

function Test-DockerDaemon {
  try {
    & docker info *> $null
    return ($LASTEXITCODE -eq 0)
  } catch {
    return $false
  }
}

function Main {
  $root = Get-Location
  $projectPath = Join-Path $root "PulseInventoryApi\\PulseInventoryApi.csproj"

  $env:DOTNET_CLI_HOME = Join-Path $root ".dotnet-home"
  $env:DOTNET_SKIP_FIRST_TIME_EXPERIENCE = "1"
  $env:ASPNETCORE_ENVIRONMENT = "Development"

  $conn = $null

  if (Test-DockerDaemon) {
    Ensure-EnvFile

    Write-Host "Starting PostgreSQL via docker compose..."
    & docker compose up -d postgres | Out-Null

    $pgDb = Get-EnvValue "POSTGRES_DB"
    $pgUser = Get-EnvValue "POSTGRES_USER"
    $pgPassword = Get-EnvValue "POSTGRES_PASSWORD"
    $pgPort = [int](Get-EnvValue "POSTGRES_PORT")
    Wait-Postgres $pgPort

    $conn = "Host=localhost;Port=$pgPort;Database=$pgDb;Username=$pgUser;Password=$pgPassword"
  } else {
    Write-Warning "Docker daemon is not available. Falling back to local PostgreSQL (appsettings.json)."

    $appsettingsPath = Join-Path $root "PulseInventoryApi\\appsettings.json"
    if (-not (Test-Path $appsettingsPath)) {
      throw "Cannot find PulseInventoryApi\\appsettings.json to get a local PostgreSQL connection string."
    }

    $cfg = Get-Content $appsettingsPath -Raw | ConvertFrom-Json
    $conn = $cfg.ConnectionStrings.DefaultConnection
    if (-not $conn) {
      throw "Missing ConnectionStrings:DefaultConnection in PulseInventoryApi\\appsettings.json"
    }
  }

  # Always override via env vars so a stale user-secrets value can't break local startup.
  $env:ConnectionStrings__DefaultConnection = $conn

  Write-Host "Configuring user-secrets..."
  try {
    Ensure-UserSecrets $projectPath
  } catch {
    Write-Warning ("Skipping user-secrets setup: " + $_.Exception.Message)
  }

  Write-Host "Applying EF Core migrations..."
  & dotnet ef database update --project $projectPath | Out-Null

  $url = "http://localhost:5206"
  $swagger = "$url/swagger"
  Write-Host ""
  Write-Host "API is starting. Swagger: $swagger"
  Write-Host "Seed users (default passwords):"
  Write-Host "  admin / Admin_123!"
  Write-Host "  manager / Manager_123!"
  Write-Host "  accountant / Accountant_123!"
  Write-Host ""

  & dotnet run --project $projectPath --urls $url
}

Main
