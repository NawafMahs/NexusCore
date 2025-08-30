# NexusCore Complete System Startup Script
Write-Host "🚀 Starting NexusCore Complete System..." -ForegroundColor Cyan
Write-Host "="*60 -ForegroundColor Cyan

# Function to check service health
function Wait-ForServiceHealth {
    param(
        [string]$ServiceName,
        [string]$ContainerName,
        [int]$MaxAttempts = 15,
        [int]$WaitSeconds = 10
    )
    
    Write-Host "`n🔄 Waiting for $ServiceName to be healthy..." -ForegroundColor Yellow
    
    for ($i = 1; $i -le $MaxAttempts; $i++) {
        Start-Sleep -Seconds $WaitSeconds
        
        $health = docker inspect --format='{{.State.Health.Status}}' $ContainerName 2>$null
        $status = docker inspect --format='{{.State.Status}}' $ContainerName 2>$null
        
        Write-Host "  Attempt $i/$MaxAttempts - Status: $status, Health: $health" -ForegroundColor Gray
        
        if ($health -eq "healthy") {
            Write-Host "  ✅ $ServiceName is healthy!" -ForegroundColor Green
            return $true
        }
        
        if ($status -eq "exited") {
            Write-Host "  ❌ $ServiceName container has exited" -ForegroundColor Red
            docker logs $ContainerName --tail=10
            return $false
        }
    }
    
    Write-Host "  ❌ $ServiceName failed to become healthy after $($MaxAttempts * $WaitSeconds) seconds" -ForegroundColor Red
    docker logs $ContainerName --tail=20
    return $false
}

# Step 1: Clean shutdown
Write-Host "`n1. Stopping all services..." -ForegroundColor Yellow
docker-compose down -v
Start-Sleep -Seconds 3

# Step 2: Clean Docker system
Write-Host "`n2. Cleaning Docker system..." -ForegroundColor Yellow
docker system prune -f

# Step 3: Check environment
Write-Host "`n3. Checking environment configuration..." -ForegroundColor Yellow
if (Test-Path ".env") {
    Write-Host "✅ .env file found" -ForegroundColor Green
    $envVars = Get-Content .env | Where-Object { $_ -match "=" }
    Write-Host "Environment variables:" -ForegroundColor Gray
    foreach ($var in $envVars) {
        if ($var -match "PASSWORD|PASS") {
            $name = ($var -split "=")[0]
            Write-Host "  $name=***" -ForegroundColor Gray
        } else {
            Write-Host "  $var" -ForegroundColor Gray
        }
    }
} else {
    Write-Host "⚠️ .env file not found, using defaults" -ForegroundColor Yellow
}

# Step 4: Start SQL Server first
Write-Host "`n4. Starting SQL Server..." -ForegroundColor Yellow
docker-compose up -d sqlserver

if (!(Wait-ForServiceHealth -ServiceName "SQL Server" -ContainerName "nexuscore-sqlserver" -MaxAttempts 20)) {
    Write-Host "`n❌ SQL Server startup failed. Exiting..." -ForegroundColor Red
    exit 1
}

# Step 5: Start RabbitMQ
Write-Host "`n5. Starting RabbitMQ..." -ForegroundColor Yellow
docker-compose up -d rabbitmq

if (!(Wait-ForServiceHealth -ServiceName "RabbitMQ" -ContainerName "nexuscore-rabbitmq" -MaxAttempts 12)) {
    Write-Host "`n❌ RabbitMQ startup failed. Exiting..." -ForegroundColor Red
    exit 1
}

# Step 6: Test RabbitMQ Management UI
Write-Host "`n6. Testing RabbitMQ Management UI..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "http://localhost:15672" -TimeoutSec 10 -ErrorAction SilentlyContinue
    if ($response.StatusCode -eq 200) {
        Write-Host "✅ RabbitMQ Management UI is accessible" -ForegroundColor Green
    }
} catch {
    Write-Host "⚠️ RabbitMQ Management UI not yet accessible" -ForegroundColor Yellow
}

# Step 7: Start API
Write-Host "`n7. Starting NexusCore API..." -ForegroundColor Yellow
docker-compose up -d nexuscore-api

# Step 8: Wait for API to be ready
Write-Host "`n8. Waiting for API to be ready..." -ForegroundColor Yellow
$apiReady = $false
for ($i = 1; $i -le 20; $i++) {
    Start-Sleep -Seconds 10
    
    try {
        $healthResponse = Invoke-WebRequest -Uri "http://localhost:5000/health" -TimeoutSec 5 -ErrorAction SilentlyContinue
        if ($healthResponse.StatusCode -eq 200) {
            Write-Host "  ✅ API is responding to health checks!" -ForegroundColor Green
            $apiReady = $true
            break
        }
    } catch {
        Write-Host "  Attempt $i/20 - API not ready yet..." -ForegroundColor Gray
    }
}

if (!$apiReady) {
    Write-Host "  ❌ API failed to respond after 200 seconds" -ForegroundColor Red
    Write-Host "`nAPI Logs:" -ForegroundColor Yellow
    docker logs nexuscore-api --tail=30
}

# Step 9: Final system status
Write-Host "`n9. Final System Status..." -ForegroundColor Yellow
Write-Host "="*60 -ForegroundColor Cyan

$containers = docker-compose ps --format "table {{.Name}}\t{{.Status}}\t{{.Ports}}"
Write-Host $containers

# Step 10: Port connectivity check
Write-Host "`n10. Checking port connectivity..." -ForegroundColor Yellow
$ports = @(1433, 5672, 15672, 5000)
$allPortsOpen = $true

foreach ($port in $ports) {
    try {
        $connection = Test-NetConnection -ComputerName localhost -Port $port -InformationLevel Quiet -WarningAction SilentlyContinue
        if ($connection) {
            Write-Host "✅ Port $port is OPEN" -ForegroundColor Green
        } else {
            Write-Host "❌ Port $port is CLOSED" -ForegroundColor Red
            $allPortsOpen = $false
        }
    } catch {
        Write-Host "❌ Port $port is CLOSED" -ForegroundColor Red
        $allPortsOpen = $false
    }
}

# Final Results
Write-Host "`n" + "="*60 -ForegroundColor Cyan
if ($apiReady -and $allPortsOpen) {
    Write-Host "🎉 SYSTEM STARTUP SUCCESSFUL!" -ForegroundColor Green
    Write-Host "`n🌐 Your services are available at:" -ForegroundColor Cyan
    Write-Host "  • API Health: http://localhost:5000/health" -ForegroundColor White
    Write-Host "  • API Base: http://localhost:5000/api" -ForegroundColor White
    Write-Host "  • RabbitMQ Management: http://localhost:15672 (guest/guest)" -ForegroundColor White
    Write-Host "  • SQL Server: localhost:1433 (sa/Aboobeida123@@@)" -ForegroundColor White
    
    Write-Host "`n🧪 Test the RabbitMQ fix:" -ForegroundColor Cyan
    Write-Host "  Run: .\verify-rabbitmq-fix.ps1" -ForegroundColor White
    
    Write-Host "`n📊 Test Connected Machine Recipes:" -ForegroundColor Cyan
    Write-Host "  GET http://localhost:5000/api/machinerecipes/GetConnectedMachineRecipes" -ForegroundColor White
    
} else {
    Write-Host "⚠️ SYSTEM STARTUP INCOMPLETE" -ForegroundColor Yellow
    Write-Host "`n🔧 Troubleshooting:" -ForegroundColor Yellow
    Write-Host "  • Check logs: docker-compose logs" -ForegroundColor Gray
    Write-Host "  • Restart: docker-compose restart" -ForegroundColor Gray
    Write-Host "  • Full reset: docker-compose down -v && .\complete-startup.ps1" -ForegroundColor Gray
}

Write-Host "`n📋 Useful Commands:" -ForegroundColor Cyan
Write-Host "  • View all logs: docker-compose logs -f" -ForegroundColor Gray
Write-Host "  • Restart API: docker-compose restart nexuscore-api" -ForegroundColor Gray
Write-Host "  • Check status: docker-compose ps" -ForegroundColor Gray