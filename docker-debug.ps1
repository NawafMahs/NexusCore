# NexusCore Docker Debugging Script
# Run this script to diagnose Docker issues

Write-Host "🔍 NexusCore Docker Diagnostics" -ForegroundColor Cyan
Write-Host "================================" -ForegroundColor Cyan

# Check if Docker is running
Write-Host "`n1. Checking Docker status..." -ForegroundColor Yellow
docker --version
if ($LASTEXITCODE -ne 0) {
    Write-Host "❌ Docker is not installed or not running!" -ForegroundColor Red
    exit 1
}

Write-Host "`n2. Checking Docker Compose..." -ForegroundColor Yellow
docker-compose --version

Write-Host "`n3. Current containers status..." -ForegroundColor Yellow
docker-compose ps

Write-Host "`n4. Container logs..." -ForegroundColor Yellow
Write-Host "=== SQL Server Logs ===" -ForegroundColor Magenta
docker-compose logs --tail=20 sqlserver

Write-Host "`n=== RabbitMQ Logs ===" -ForegroundColor Magenta
docker-compose logs --tail=20 rabbitmq

Write-Host "`n=== API Logs ===" -ForegroundColor Magenta
docker-compose logs --tail=20 nexuscore-api

Write-Host "`n5. Network connectivity..." -ForegroundColor Yellow
docker network ls | Select-String "nexuscore"

Write-Host "`n6. Port status..." -ForegroundColor Yellow
Write-Host "Checking if ports are available..." -ForegroundColor Gray
$ports = @(1433, 5672, 15672, 5000)
foreach ($port in $ports) {
    $result = Test-NetConnection -ComputerName localhost -Port $port -InformationLevel Quiet
    if ($result) {
        Write-Host "✅ Port $port is OPEN" -ForegroundColor Green
    } else {
        Write-Host "❌ Port $port is CLOSED" -ForegroundColor Red
    }
}

Write-Host "`n7. Environment variables..." -ForegroundColor Yellow
if (Test-Path ".env") {
    Write-Host "✅ .env file exists" -ForegroundColor Green
    Get-Content .env
} else {
    Write-Host "❌ .env file missing!" -ForegroundColor Red
}

Write-Host "`n8. Disk space..." -ForegroundColor Yellow
docker system df

Write-Host "`n9. Container health status..." -ForegroundColor Yellow
docker ps --format "table {{.Names}}\t{{.Status}}\t{{.Ports}}"

Write-Host "`n🔧 Common fixes:" -ForegroundColor Cyan
Write-Host "- To restart everything: docker-compose down && docker-compose up -d" -ForegroundColor Gray
Write-Host "- To rebuild API: docker-compose build nexuscore-api" -ForegroundColor Gray
Write-Host "- To view real-time logs: docker-compose logs -f" -ForegroundColor Gray
Write-Host "- To clean up: docker-compose down -v && docker system prune -f" -ForegroundColor Gray