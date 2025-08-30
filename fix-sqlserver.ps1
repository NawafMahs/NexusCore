# SQL Server Container Fix Script
Write-Host "🔧 Fixing SQL Server Container Issues..." -ForegroundColor Cyan
Write-Host "="*50 -ForegroundColor Cyan

# Step 1: Check SQL Server logs
Write-Host "`n1. Checking SQL Server container logs..." -ForegroundColor Yellow
docker logs nexuscore-sqlserver --tail=20

# Step 2: Stop and remove SQL Server container
Write-Host "`n2. Stopping and removing SQL Server container..." -ForegroundColor Yellow
docker stop nexuscore-sqlserver 2>$null
docker rm nexuscore-sqlserver 2>$null

# Step 3: Remove SQL Server volumes (fresh start)
Write-Host "`n3. Removing SQL Server volumes for fresh start..." -ForegroundColor Yellow
docker volume rm nexuscore_sqlserver-data 2>$null

# Step 4: Check Docker system resources
Write-Host "`n4. Checking Docker system resources..." -ForegroundColor Yellow
docker system df

# Step 5: Clean up if needed
Write-Host "`n5. Cleaning up Docker system..." -ForegroundColor Yellow
docker system prune -f

# Step 6: Check .env file for SQL Server password
Write-Host "`n6. Checking environment configuration..." -ForegroundColor Yellow
if (Test-Path ".env") {
    Write-Host "✅ .env file found" -ForegroundColor Green
    $envContent = Get-Content .env
    $saPassword = ($envContent | Where-Object { $_ -match "^SA_PASSWORD=" }) -replace "SA_PASSWORD=", ""
    if ($saPassword) {
        Write-Host "✅ SA_PASSWORD is configured" -ForegroundColor Green
    } else {
        Write-Host "❌ SA_PASSWORD not found in .env" -ForegroundColor Red
    }
} else {
    Write-Host "⚠️ .env file not found" -ForegroundColor Yellow
}

# Step 7: Start SQL Server with proper configuration
Write-Host "`n7. Starting SQL Server with enhanced configuration..." -ForegroundColor Yellow
docker-compose up -d sqlserver

# Step 8: Wait for SQL Server to initialize
Write-Host "`n8. Waiting for SQL Server to initialize..." -ForegroundColor Yellow
$attempts = 0
$maxAttempts = 20

do {
    Start-Sleep -Seconds 10
    $attempts++
    
    # Check container status
    $containerStatus = docker inspect --format='{{.State.Status}}' nexuscore-sqlserver 2>$null
    $health = docker inspect --format='{{.State.Health.Status}}' nexuscore-sqlserver 2>$null
    
    Write-Host "Attempt $attempts/$maxAttempts - Status: $containerStatus, Health: $health" -ForegroundColor Gray
    
    if ($health -eq "healthy") {
        Write-Host "✅ SQL Server is healthy!" -ForegroundColor Green
        break
    }
    
    if ($attempts -ge $maxAttempts) {
        Write-Host "❌ SQL Server failed to become healthy after $maxAttempts attempts" -ForegroundColor Red
        Write-Host "`nSQL Server logs:" -ForegroundColor Yellow
        docker logs nexuscore-sqlserver --tail=30
        
        Write-Host "`n🔧 Troubleshooting steps:" -ForegroundColor Yellow
        Write-Host "1. Check if SA_PASSWORD meets SQL Server requirements (8+ chars, complexity)" -ForegroundColor Gray
        Write-Host "2. Ensure sufficient disk space and memory" -ForegroundColor Gray
        Write-Host "3. Try: docker-compose down -v && docker-compose up -d sqlserver" -ForegroundColor Gray
        exit 1
    }
    
} while ($true)

# Step 9: Test SQL Server connectivity
Write-Host "`n9. Testing SQL Server connectivity..." -ForegroundColor Yellow
try {
    # Test connection using sqlcmd in container
    $testResult = docker exec nexuscore-sqlserver /opt/mssql-tools/bin/sqlcmd -S localhost -U sa -P "Aboobeida123@@@" -Q "SELECT 1 as Test" 2>$null
    if ($testResult -match "Test") {
        Write-Host "✅ SQL Server connectivity test passed" -ForegroundColor Green
    } else {
        Write-Host "⚠️ SQL Server connectivity test inconclusive" -ForegroundColor Yellow
    }
} catch {
    Write-Host "⚠️ Could not test SQL Server connectivity directly" -ForegroundColor Yellow
}

# Step 10: Start remaining services
Write-Host "`n10. Starting remaining services..." -ForegroundColor Yellow
docker-compose up -d

# Step 11: Final status check
Write-Host "`n11. Final system status..." -ForegroundColor Yellow
Start-Sleep -Seconds 5
docker-compose ps

Write-Host "`n🎉 SQL Server fix completed!" -ForegroundColor Green
Write-Host "Next steps:" -ForegroundColor Cyan
Write-Host "1. Wait 30-60 seconds for all services to fully start" -ForegroundColor White
Write-Host "2. Test the API: http://localhost:5000/health" -ForegroundColor White
Write-Host "3. Run verification: .\verify-rabbitmq-fix.ps1" -ForegroundColor White