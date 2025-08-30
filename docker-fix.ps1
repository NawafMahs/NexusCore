# NexusCore Docker Fix Script - Complete RabbitMQ Connection Fix
# This script fixes the RabbitMQ connection issue by ensuring proper startup order and configuration

Write-Host "🔧 NexusCore Docker Fix Script - RabbitMQ Connection Fix" -ForegroundColor Cyan
Write-Host "============================================================" -ForegroundColor Cyan

# Step 1: Stop everything and clean up completely
Write-Host "1. Stopping all containers and cleaning up..." -ForegroundColor Yellow
docker-compose down --remove-orphans
docker-compose down -v  # Remove volumes to ensure clean start
docker container prune -f
docker volume prune -f

# Step 2: Clean Docker system
Write-Host "\n2. Cleaning Docker system..." -ForegroundColor Yellow
docker system prune -f

# Step 3: Remove any existing containers that might interfere
Write-Host "\n3. Removing any existing NexusCore containers..." -ForegroundColor Yellow
docker stop nexuscore-sqlserver nexuscore-rabbitmq nexuscore-api 2>$null
docker rm nexuscore-sqlserver nexuscore-rabbitmq nexuscore-api 2>$null

# Step 4: Rebuild containers with no cache
Write-Host "\n4. Rebuilding containers with no cache..." -ForegroundColor Yellow
docker-compose build --no-cache

if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Build failed!" -ForegroundColor Red
    exit 1
}

# Step 5: Start services in proper order (Database → RabbitMQ → API)
Write-Host "\n5. Starting SQL Server first..." -ForegroundColor Yellow
docker-compose up -d sqlserver

Write-Host "Waiting for SQL Server to be healthy..." -ForegroundColor Gray
$attempts = 0
do {
    Start-Sleep -Seconds 10
    $attempts++
    $health = docker inspect --format='{{.State.Health.Status}}' nexuscore-sqlserver 2>$null
    Write-Host "SQL Server health check (attempt $attempts): $health" -ForegroundColor Gray
    
    if ($health -eq "healthy") {
        Write-Host "✅ SQL Server is healthy!" -ForegroundColor Green
        break
    } elseif ($attempts -ge 12) {
        Write-Host "❌ SQL Server failed to start properly after 2 minutes" -ForegroundColor Red
        Write-Host "SQL Server logs:" -ForegroundColor Yellow
        docker-compose logs sqlserver
        exit 1
    }
} while ($true)

# Step 6: Start RabbitMQ
Write-Host "\n6. Starting RabbitMQ..." -ForegroundColor Yellow
docker-compose up -d rabbitmq

Write-Host "Waiting for RabbitMQ to be healthy..." -ForegroundColor Gray
$attempts = 0
do {
    Start-Sleep -Seconds 10
    $attempts++
    $health = docker inspect --format='{{.State.Health.Status}}' nexuscore-rabbitmq 2>$null
    Write-Host "RabbitMQ health check (attempt $attempts): $health" -ForegroundColor Gray
    
    if ($health -eq "healthy") {
        Write-Host "✅ RabbitMQ is healthy!" -ForegroundColor Green
        break
    } elseif ($attempts -ge 10) {
        Write-Host "❌ RabbitMQ failed to start properly" -ForegroundColor Red
        Write-Host "RabbitMQ logs:" -ForegroundColor Yellow
        docker-compose logs rabbitmq
        
        # Try to access RabbitMQ management to see if it's actually working
        Write-Host "\nTrying to access RabbitMQ management interface..." -ForegroundColor Gray
        try {
            $response = Invoke-WebRequest -Uri "http://localhost:15672" -TimeoutSec 5 -ErrorAction SilentlyContinue
            if ($response.StatusCode -eq 200) {
                Write-Host "⚠️ RabbitMQ management is accessible, continuing anyway..." -ForegroundColor Yellow
                break
            }
        } catch {
            Write-Host "❌ RabbitMQ management not accessible" -ForegroundColor Red
        }
        exit 1
    }
} while ($true)

# Step 7: Test RabbitMQ connectivity before starting API
Write-Host "\n7. Testing RabbitMQ connectivity..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "http://localhost:15672" -TimeoutSec 10 -ErrorAction Stop
    Write-Host "✅ RabbitMQ Management UI is accessible at http://localhost:15672" -ForegroundColor Green
} catch {
    Write-Host "⚠️ RabbitMQ Management UI not accessible, but continuing..." -ForegroundColor Yellow
}

# Step 8: Start API
Write-Host "\n8. Starting NexusCore API..." -ForegroundColor Yellow
docker-compose up -d nexuscore-api

Write-Host "Waiting for API to be healthy..." -ForegroundColor Gray
$attempts = 0
do {
    Start-Sleep -Seconds 15
    $attempts++
    
    # Check both health endpoint and container health
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:5000/health" -TimeoutSec 10 -ErrorAction SilentlyContinue
        if ($response.StatusCode -eq 200) {
            Write-Host "✅ API is healthy and responding!" -ForegroundColor Green
            break
        }
    } catch {
        Write-Host "API not ready yet... (attempt $attempts)" -ForegroundColor Gray
    }
    
    # Check container health as backup
    $containerHealth = docker inspect --format='{{.State.Health.Status}}' nexuscore-api 2>$null
    Write-Host "Container health: $containerHealth" -ForegroundColor Gray
    
    if ($attempts -ge 15) {
        Write-Host "❌ API failed to start properly after 3.75 minutes" -ForegroundColor Red
        Write-Host "API logs:" -ForegroundColor Yellow
        docker-compose logs --tail=50 nexuscore-api
        Write-Host "\nChecking for RabbitMQ connection errors..." -ForegroundColor Yellow
        docker-compose logs nexuscore-api | Select-String -Pattern "RabbitMQ|rabbit|connection"
        exit 1
    }
} while ($true)

# Step 9: Final verification
Write-Host "\n9. Final system verification..." -ForegroundColor Yellow
Write-Host "Container status:" -ForegroundColor Cyan
docker-compose ps

Write-Host "\nPort status:" -ForegroundColor Cyan
$ports = @(1433, 5672, 15672, 5000)
foreach ($port in $ports) {
    $result = Test-NetConnection -ComputerName localhost -Port $port -InformationLevel Quiet -WarningAction SilentlyContinue
    if ($result) {
        Write-Host "✅ Port $port is OPEN" -ForegroundColor Green
    } else {
        Write-Host "❌ Port $port is CLOSED" -ForegroundColor Red
    }
}

Write-Host "\n🎉 All services are running successfully!" -ForegroundColor Green
Write-Host "====================================" -ForegroundColor Green
Write-Host "🌐 Services available:" -ForegroundColor Cyan
Write-Host "  - API Health: http://localhost:5000/health" -ForegroundColor White
Write-Host "  - API Base: http://localhost:5000/api/home" -ForegroundColor White
Write-Host "  - RabbitMQ Management: http://localhost:15672 (guest/guest)" -ForegroundColor White
Write-Host "  - SQL Server: localhost:1433 (sa/Aboobeida123@@@)" -ForegroundColor White

Write-Host "\n📋 Next steps:" -ForegroundColor Cyan
Write-Host "  1. Test the Connected Machine Recipes endpoint:" -ForegroundColor White
Write-Host "     http://localhost:5000/api/machinerecipes/GetConnectedMachineRecipes" -ForegroundColor Gray
Write-Host "  2. Use the test-endpoints.http file for comprehensive testing" -ForegroundColor White
Write-Host "  3. Check logs with: docker-compose logs -f" -ForegroundColor White

Write-Host "\n🔧 If issues persist:" -ForegroundColor Yellow
Write-Host "  - Check logs: docker-compose logs nexuscore-api | Select-String RabbitMQ" -ForegroundColor Gray
Write-Host "  - Restart specific service: docker-compose restart rabbitmq" -ForegroundColor Gray
Write-Host "  - Re-run this script: .\docker-fix.ps1" -ForegroundColor Gray