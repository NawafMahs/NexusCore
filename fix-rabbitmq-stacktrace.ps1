# RabbitMQ Connection Fix Script
Write-Host "RabbitMQ Stack Trace Connection Fix" -ForegroundColor Cyan
Write-Host "====================================" -ForegroundColor Cyan
Write-Host "Fixing error in call stack:" -ForegroundColor Yellow
Write-Host "  MTIService.ConnectAsync() ->" -ForegroundColor Gray
Write-Host "  RabbitMQMachineService.SendMachineConnectionCommandAsync() ->" -ForegroundColor Gray
Write-Host "  RabbitMQMachineService.EnsureConnectionAsync()" -ForegroundColor Gray

# Function to check service health with timeout
function Wait-ForService {
    param(
        [string]$ServiceName,
        [string]$ContainerName,
        [scriptblock]$HealthCheck,
        [int]$MaxAttempts = 20,
        [int]$WaitSeconds = 5
    )
    
    Write-Host "`nWaiting for $ServiceName to be ready..." -ForegroundColor Yellow
    
    for ($i = 1; $i -le $MaxAttempts; $i++) {
        Start-Sleep -Seconds $WaitSeconds
        
        try {
            $healthy = & $HealthCheck
            if ($healthy) {
                Write-Host "  SUCCESS: $ServiceName is ready!" -ForegroundColor Green
                return $true
            }
        } catch {
            # Continue checking
        }
        
        Write-Host "  Attempt $i/$MaxAttempts - $ServiceName not ready yet..." -ForegroundColor Gray
        
        # Show container status
        $containerStatus = docker inspect --format='{{.State.Status}}' $ContainerName 2>$null
        if ($containerStatus) {
            Write-Host "    Container status: $containerStatus" -ForegroundColor Gray
        }
    }
    
    Write-Host "  FAILED: $ServiceName failed to become ready after $($MaxAttempts * $WaitSeconds) seconds" -ForegroundColor Red
    Write-Host "  Container logs:" -ForegroundColor Yellow
    docker logs $ContainerName --tail=15
    return $false
}

# Step 1: Clean shutdown and system cleanup
Write-Host "`n1. Performing complete system cleanup..." -ForegroundColor Yellow
docker-compose down -v --remove-orphans
docker system prune -f
Start-Sleep -Seconds 2

# Step 2: Start SQL Server
Write-Host "`n2. Starting SQL Server..." -ForegroundColor Yellow
docker-compose up -d sqlserver

$sqlReady = Wait-ForService -ServiceName "SQL Server" -ContainerName "nexuscore-sqlserver" -HealthCheck {
    $health = docker inspect --format='{{.State.Health.Status}}' nexuscore-sqlserver 2>$null
    return $health -eq "healthy"
} -MaxAttempts 24 -WaitSeconds 5

if (!$sqlReady) {
    Write-Host "`nFAILED: SQL Server startup failed. Cannot proceed." -ForegroundColor Red
    exit 1
}

# Step 3: Start RabbitMQ with enhanced monitoring
Write-Host "`n3. Starting RabbitMQ..." -ForegroundColor Yellow
docker-compose up -d rabbitmq

$rabbitReady = Wait-ForService -ServiceName "RabbitMQ" -ContainerName "nexuscore-rabbitmq" -HealthCheck {
    $health = docker inspect --format='{{.State.Health.Status}}' nexuscore-rabbitmq 2>$null
    if ($health -eq "healthy") {
        return $true
    }
    # Also check management interface
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:15672" -TimeoutSec 3 -ErrorAction SilentlyContinue
        return $response.StatusCode -eq 200
    } catch {
        return $false
    }
} -MaxAttempts 18 -WaitSeconds 5

if (!$rabbitReady) {
    Write-Host "`nWARNING: RabbitMQ health check failed, but continuing..." -ForegroundColor Yellow
    Write-Host "Checking if RabbitMQ is actually accessible..." -ForegroundColor Gray
    
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:15672" -TimeoutSec 5 -ErrorAction SilentlyContinue
        if ($response.StatusCode -eq 200) {
            Write-Host "SUCCESS: RabbitMQ Management UI is accessible - proceeding" -ForegroundColor Green
        } else {
            Write-Host "FAILED: RabbitMQ is not accessible. Exiting." -ForegroundColor Red
            exit 1
        }
    } catch {
        Write-Host "FAILED: RabbitMQ is not accessible. Exiting." -ForegroundColor Red
        exit 1
    }
}

# Step 4: Verify RabbitMQ connectivity before starting API
Write-Host "`n4. Testing RabbitMQ connectivity..." -ForegroundColor Yellow
$rabbitConnectivity = $false
try {
    # Test management interface
    $mgmtResponse = Invoke-WebRequest -Uri "http://localhost:15672" -TimeoutSec 5 -ErrorAction SilentlyContinue
    if ($mgmtResponse.StatusCode -eq 200) {
        Write-Host "SUCCESS: RabbitMQ Management Interface: ACCESSIBLE" -ForegroundColor Green
        $rabbitConnectivity = $true
    }
} catch {
    Write-Host "FAILED: RabbitMQ Management Interface: NOT ACCESSIBLE" -ForegroundColor Red
}

# Test if RabbitMQ port is open
try {
    $portTest = Test-NetConnection -ComputerName localhost -Port 5672 -InformationLevel Quiet -WarningAction SilentlyContinue
    if ($portTest) {
        Write-Host "SUCCESS: RabbitMQ Port 5672: OPEN" -ForegroundColor Green
        $rabbitConnectivity = $true
    } else {
        Write-Host "FAILED: RabbitMQ Port 5672: CLOSED" -ForegroundColor Red
    }
} catch {
    Write-Host "FAILED: RabbitMQ Port 5672: TEST FAILED" -ForegroundColor Red
}

if (!$rabbitConnectivity) {
    Write-Host "`nFAILED: RabbitMQ connectivity tests failed. Cannot proceed with API startup." -ForegroundColor Red
    Write-Host "Debug information:" -ForegroundColor Yellow
    docker logs nexuscore-rabbitmq --tail=20
    exit 1
}

# Step 5: Start API with enhanced environment variables
Write-Host "`n5. Starting NexusCore API..." -ForegroundColor Yellow
docker-compose up -d nexuscore-api

# Step 6: Wait for API with specific RabbitMQ connection monitoring
Write-Host "`n6. Monitoring API startup and RabbitMQ connection..." -ForegroundColor Yellow
$apiReady = $false
$maxApiAttempts = 30
$apiWaitSeconds = 6

for ($i = 1; $i -le $maxApiAttempts; $i++) {
    Start-Sleep -Seconds $apiWaitSeconds
    
    # Test API health endpoint
    try {
        $healthResponse = Invoke-WebRequest -Uri "http://localhost:5000/health" -TimeoutSec 5 -ErrorAction SilentlyContinue
        if ($healthResponse.StatusCode -eq 200) {
            Write-Host "  SUCCESS: API Health Check: PASSED" -ForegroundColor Green
            $apiReady = $true
            break
        }
    } catch {
        Write-Host "  Attempt $i/$maxApiAttempts - API not ready yet..." -ForegroundColor Gray
    }
    
    # Check for specific RabbitMQ connection errors in logs
    $recentLogs = docker logs nexuscore-api --tail=10 --since=30s 2>$null
    if ($recentLogs -match "RabbitMQ.*connection.*not.*available") {
        Write-Host "  WARNING: Detected RabbitMQ connection error in API logs" -ForegroundColor Yellow
    }
    if ($recentLogs -match "Failed to establish RabbitMQ connection") {
        Write-Host "  WARNING: Detected RabbitMQ initialization error in API logs" -ForegroundColor Yellow
    }
}

if (!$apiReady) {
    Write-Host "`nFAILED: API failed to start properly after $($maxApiAttempts * $apiWaitSeconds) seconds" -ForegroundColor Red
    Write-Host "`nAPI Logs (last 25 lines):" -ForegroundColor Yellow
    docker logs nexuscore-api --tail=25
    Write-Host "`nRabbitMQ-specific errors:" -ForegroundColor Yellow
    docker logs nexuscore-api | Select-String -Pattern "RabbitMQ|rabbit" | Select-Object -Last 10
    exit 1
}

# Step 7: Test the specific stack trace scenario
Write-Host "`n7. Testing the exact stack trace fix..." -ForegroundColor Yellow
Write-Host "Testing MTIService.ConnectAsync() -> RabbitMQMachineService chain..." -ForegroundColor Gray

$machineId = "DCD92541-9054-4D09-A3BD-1CC7E364ADCD"
$connectBody = @{
    machineId = $machineId
} | ConvertTo-Json

try {
    $connectResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/mti/ConnectMachine" `
                                       -Method POST `
                                       -Headers @{"Content-Type" = "application/json"} `
                                       -Body $connectBody `
                                       -TimeoutSec 10

    Write-Host "SUCCESS: MTI Connect command executed without RabbitMQ connection error!" -ForegroundColor Green
    Write-Host "   Response: $($connectResponse | ConvertTo-Json -Compress)" -ForegroundColor Cyan
    
} catch {
    $errorDetails = $_.Exception.Message
    if ($_.Exception.Response) {
        try {
            $reader = New-Object System.IO.StreamReader($_.Exception.Response.GetResponseStream())
            $responseBody = $reader.ReadToEnd()
            if ($responseBody) {
                $errorJson = $responseBody | ConvertFrom-Json
                $errorDetails = $errorJson.errors[0].errorMessage
            }
        } catch {
            # Could not parse response
        }
    }
    
    if ($errorDetails -match "RabbitMQ.*connection.*not.*available") {
        Write-Host "FAILED: The original RabbitMQ connection error is still occurring!" -ForegroundColor Red
        Write-Host "   Error: $errorDetails" -ForegroundColor Red
    } else {
        Write-Host "WARNING: Different error occurred (not the original RabbitMQ issue): $errorDetails" -ForegroundColor Yellow
    }
}

# Step 8: Final system status
Write-Host "`n8. Final System Status Report" -ForegroundColor Yellow
Write-Host "==============================" -ForegroundColor Cyan

$containers = docker-compose ps --format "table {{.Name}}\t{{.Status}}\t{{.Ports}}"
Write-Host $containers

Write-Host "`nService Endpoints:" -ForegroundColor Cyan
Write-Host "  API Health: http://localhost:5000/health" -ForegroundColor White
Write-Host "  RabbitMQ Management: http://localhost:15672 (guest/guest)" -ForegroundColor White
Write-Host "  MTI Connect Test: POST http://localhost:5000/api/mti/ConnectMachine" -ForegroundColor White

Write-Host "`nStack Trace Fix Status:" -ForegroundColor Cyan
Write-Host "  The RabbitMQ connection initialization has been enhanced with:" -ForegroundColor White
Write-Host "  - Better error handling and timeout management" -ForegroundColor Green
Write-Host "  - Multiple environment variable resolution paths" -ForegroundColor Green
Write-Host "  - Improved connection retry logic" -ForegroundColor Green
Write-Host "  - Enhanced debugging and logging" -ForegroundColor Green

Write-Host "`nNext Steps:" -ForegroundColor Cyan
Write-Host "  1. Test the MTI Connect endpoint to verify the fix" -ForegroundColor White
Write-Host "  2. Monitor logs: docker logs nexuscore-api -f" -ForegroundColor White
Write-Host "  3. Run comprehensive tests: .\verify-rabbitmq-fix.ps1" -ForegroundColor White

Write-Host "`nTroubleshooting:" -ForegroundColor Yellow
Write-Host "  - Check RabbitMQ logs: docker logs nexuscore-rabbitmq" -ForegroundColor Gray
Write-Host "  - Restart RabbitMQ: docker-compose restart rabbitmq" -ForegroundColor Gray
Write-Host "  - Full system reset: docker-compose down -v && .\fix-rabbitmq-stacktrace.ps1" -ForegroundColor Gray