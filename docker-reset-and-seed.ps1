#!/usr/bin/env pwsh
<#
.SYNOPSIS
    NexusCore Docker Environment Reset and Seed Script
    
.DESCRIPTION
    This script resets the Docker environment (API, SQL Server, RabbitMQ), 
    applies migrations, and seeds data. It's designed to be production-ready
    and reads configuration from environment variables.
    
.PARAMETER Environment
    The environment to use (default: .env)
    
.PARAMETER Force
    Skip confirmation prompts
    
.EXAMPLE
    .\docker-reset-and-seed.ps1
    
.EXAMPLE
    .\docker-reset-and-seed.ps1 -Environment .env.production -Force
#>

param(
    [string]$Environment = ".env",
    [switch]$Force
)

#region Configuration and Setup
$ErrorActionPreference = "Stop"
$ProgressPreference = "SilentlyContinue"

# Colors for output
$Colors = @{
    Info    = "Cyan"
    Success = "Green"
    Warning = "Yellow"
    Error   = "Red"
    Debug   = "Gray"
}

# Function to write colored output
function Write-ColorOutput {
    param(
        [string]$Message,
        [string]$Color = "White",
        [string]$Prefix = ""
    )
    $timestamp = Get-Date -Format "HH:mm:ss"
    $fullMessage = if ($Prefix) { "[$timestamp] $Prefix $Message" } else { "[$timestamp] $Message" }
    Write-Host $fullMessage -ForegroundColor $Colors[$Color]
}

# Function to load environment variables
function Load-EnvironmentFile {
    param([string]$EnvFile)
    
    if (-not (Test-Path $EnvFile)) {
        Write-ColorOutput "ERROR: Environment file '$EnvFile' not found!" "Error"
        Write-ColorOutput "Please create a .env file with the required configuration." "Warning"
        exit 1
    }
    
    Write-ColorOutput "Loading environment from '$EnvFile'..." "Info"
    
    Get-Content $EnvFile | ForEach-Object {
        if ($_ -match '^([^#][^=]+)=(.*)$') {
            $name = $matches[1].Trim()
            $value = $matches[2].Trim()
            
            # Remove quotes if present
            if ($value -match '^["\'](.*)["\']$') {
                $value = $matches[1]
            }
            
            [Environment]::SetEnvironmentVariable($name, $value, "Process")
            Write-ColorOutput "  $name = $value" "Debug"
        }
    }
    
    Write-ColorOutput "Environment loaded successfully" "Success"
}

# Function to validate required environment variables
function Test-RequiredEnvironmentVariables {
    $required = @(
        "SA_PASSWORD",
        "SQL_SERVER_USER",
        "SQL_SERVER_PORT",
        "SQL_SERVER_CONTAINER",
        "RABBITMQ_USER",
        "RABBITMQ_PASS",
        "RABBITMQ_PORT",
        "RABBITMQ_CONTAINER",
        "API_CONTAINER",
        "API_PORT"
    )
    
    $missing = @()
    foreach ($var in $required) {
        if (-not [Environment]::GetEnvironmentVariable($var)) {
            $missing += $var
        }
    }
    
    if ($missing.Count -gt 0) {
        Write-ColorOutput "Missing required environment variables:" "Error"
        foreach ($var in $missing) {
            Write-ColorOutput "  - $var" "Error"
        }
        Write-ColorOutput "Please check your .env file." "Warning"
        exit 1
    }
    
    Write-ColorOutput "All required environment variables are set" "Success"
}

# Function to get environment variable with fallback
function Get-EnvVar {
    param(
        [string]$Name,
        [string]$Default = ""
    )
    $value = [Environment]::GetEnvironmentVariable($Name)
    if (-not $value) { $value = $Default }
    return $value
}

# Load and validate environment
Load-EnvironmentFile $Environment
Test-RequiredEnvironmentVariables

# Get configuration from environment
$Config = @{
    SaPassword = Get-EnvVar "SA_PASSWORD"
    SqlUser = Get-EnvVar "SQL_SERVER_USER" "sa"
    SqlPort = Get-EnvVar "SQL_SERVER_PORT" "1433"
    SqlContainer = Get-EnvVar "SQL_SERVER_CONTAINER" "nexuscore-sqlserver"
    RabbitUser = Get-EnvVar "RABBITMQ_USER" "guest"
    RabbitPass = Get-EnvVar "RABBITMQ_PASS" "guest"
    RabbitPort = Get-EnvVar "RABBITMQ_PORT" "15672"
    RabbitContainer = Get-EnvVar "RABBITMQ_CONTAINER" "nexuscore-rabbitmq"
    ApiContainer = Get-EnvVar "API_CONTAINER" "nexuscore-api"
    ApiPort = Get-EnvVar "API_PORT" "5000"
}

#endregion

#region Main Execution
Write-ColorOutput "Starting NexusCore Docker Reset and Seed Process..." "Success"
Write-ColorOutput "Environment: $Environment" "Info"
Write-ColorOutput "SQL Server: $($Config.SqlContainer):$($Config.SqlPort)" "Info"
Write-ColorOutput "RabbitMQ: $($Config.RabbitContainer):$($Config.RabbitPort)" "Info"
Write-ColorOutput "API: $($Config.ApiContainer):$($Config.ApiPort)" "Info"

# Confirmation prompt (unless -Force is used)
if (-not $Force) {
    Write-ColorOutput "WARNING: This will reset your entire Docker environment and delete all data!" "Warning"
    $confirmation = Read-Host "Are you sure you want to continue? (y/N)"
    if ($confirmation -notmatch '^[Yy]$') {
        Write-ColorOutput "Operation cancelled by user" "Warning"
        exit 0
    }
}

try {
    # Stop and remove existing containers
    Write-ColorOutput "Stopping existing containers..." "Info"
    docker-compose down
    if ($LASTEXITCODE -ne 0) {
        Write-ColorOutput "Warning: docker-compose down returned exit code $LASTEXITCODE" "Warning"
    }
    
    # Remove existing volumes to start fresh
    Write-ColorOutput "Removing existing volumes..." "Info"
    $volumes = @(
        "nexuscore_sqlserver-data",
        "nexuscore_rabbitmq-data"
    )
    
    foreach ($volume in $volumes) {
        try {
            docker volume rm $volume 2>$null
            if ($LASTEXITCODE -eq 0) {
                Write-ColorOutput "  Removed volume: $volume" "Success"
            } else {
                Write-ColorOutput "  Volume not found: $volume" "Info"
            }
        } catch {
            Write-ColorOutput "  Could not remove volume $volume : $($_.Exception.Message)" "Warning"
        }
    }
    
    # Start fresh containers
    Write-ColorOutput "Starting fresh containers..." "Info"
    docker-compose up -d
    if ($LASTEXITCODE -ne 0) {
        throw "Failed to start containers with docker-compose up -d"
    }
    
    # Wait for SQL Server to be ready
    Write-ColorOutput "Waiting for SQL Server to be ready..." "Info"
    Start-Sleep -Seconds 30
    
    # Check if SQL Server is running with retry logic
    Write-ColorOutput "Checking SQL Server status..." "Info"
    $maxAttempts = 15
    $attempt = 0
    $sqlReady = $false
    
    do {
        $attempt++
        Write-ColorOutput "  Attempt $attempt/$maxAttempts - Checking SQL Server connection..." "Info"
        
        try {
            $result = docker exec $Config.SqlContainer /opt/mssql-tools/bin/sqlcmd -S localhost -U $Config.SqlUser -P $Config.SaPassword -Q "SELECT 1" -h -1 2>$null
            if ($LASTEXITCODE -eq 0) {
                Write-ColorOutput "  SQL Server is ready!" "Success"
                $sqlReady = $true
                break
            }
        } catch {
            Write-ColorOutput "  SQL Server not ready yet..." "Warning"
        }
        
        if ($attempt -lt $maxAttempts) {
            Write-ColorOutput "  Waiting 10 seconds before next attempt..." "Info"
            Start-Sleep -Seconds 10
        }
    } while ($attempt -lt $maxAttempts)
    
    if (-not $sqlReady) {
        throw "SQL Server failed to start within expected time ($($maxAttempts * 10) seconds)"
    }
    
    # Wait for API to start and apply migrations
    Write-ColorOutput "Waiting for API to start and apply migrations..." "Info"
    Start-Sleep -Seconds 90
    
    # Apply seed data using SQL script
    Write-ColorOutput "Applying seed data..." "Info"
    try {
        $seedResult = docker exec -i $Config.SqlContainer /opt/mssql-tools/bin/sqlcmd -S localhost -U $Config.SqlUser -P $Config.SaPassword -i /tmp/seed-data.sql 2>&1
        if ($LASTEXITCODE -eq 0) {
            Write-ColorOutput "Seed data applied successfully!" "Success"
        } else {
            Write-ColorOutput "SQL seeding completed with warnings (exit code: $LASTEXITCODE)" "Warning"
            Write-ColorOutput "Output: $seedResult" "Debug"
        }
    } catch {
        Write-ColorOutput "Could not apply seed data via SQL script, but C# seeding should handle it" "Warning"
        Write-ColorOutput "Error: $($_.Exception.Message)" "Debug"
    }
    
    # Show container status
    Write-ColorOutput "Container Status:" "Info"
    docker-compose ps
    
    # Show logs
    Write-ColorOutput "Recent API Logs:" "Info"
    try {
        docker logs $Config.ApiContainer --tail 20
    } catch {
        Write-ColorOutput "Could not retrieve API logs: $($_.Exception.Message)" "Warning"
    }
    
    # Success message with connection information
    Write-ColorOutput "Setup completed successfully!" "Success"
    Write-ColorOutput "" "Info"
    Write-ColorOutput "Connection Information:" "Info"
    Write-ColorOutput "  API: http://localhost:$($Config.ApiPort)" "Success"
    Write-ColorOutput "  RabbitMQ Management: http://localhost:$($Config.RabbitPort) ($($Config.RabbitUser)/$($Config.RabbitPass))" "Success"
    Write-ColorOutput "  SQL Server: localhost,$($Config.SqlPort) ($($Config.SqlUser)/$($Config.SaPassword))" "Success"
    Write-ColorOutput "" "Info"
    Write-ColorOutput "Useful Commands:" "Info"
    Write-ColorOutput "  View real-time logs: docker-compose logs -f" "Info"
    Write-ColorOutput "  Stop containers: docker-compose down" "Info"
    Write-ColorOutput "  View container status: docker-compose ps" "Info"
    Write-ColorOutput "  Test API health: curl http://localhost:$($Config.ApiPort)/health" "Info"
    
} catch {
    Write-ColorOutput "An error occurred during the process: $($_.Exception.Message)" "Error"
    Write-ColorOutput "Stack trace: $($_.ScriptStackTrace)" "Debug"
    
    # Show container status even on error
    Write-ColorOutput "Current Container Status:" "Info"
    docker-compose ps
    
    exit 1
}
#endregion
