# Quick RabbitMQ Connection Test
Write-Host "🐰 Testing RabbitMQ Connection..." -ForegroundColor Cyan

# Test 1: Check if RabbitMQ container is running
Write-Host "`n1. Checking RabbitMQ container status..." -ForegroundColor Yellow
$rabbitStatus = docker ps --filter "name=nexuscore-rabbitmq" --format "{{.Status}}"
if ($rabbitStatus -like "*Up*") {
    Write-Host "✅ RabbitMQ container is running" -ForegroundColor Green
} else {
    Write-Host "❌ RabbitMQ container is not running" -ForegroundColor Red
    Write-Host "Starting RabbitMQ..." -ForegroundColor Yellow
    docker-compose up -d rabbitmq
    Start-Sleep -Seconds 15
}

# Test 2: Check RabbitMQ Management UI
Write-Host "`n2. Testing RabbitMQ Management UI..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "http://localhost:15672" -TimeoutSec 10 -ErrorAction Stop
    Write-Host "✅ RabbitMQ Management UI is accessible" -ForegroundColor Green
    Write-Host "   URL: http://localhost:15672 (guest/guest)" -ForegroundColor Cyan
} catch {
    Write-Host "❌ RabbitMQ Management UI is not accessible" -ForegroundColor Red
}

# Test 3: Check AMQP port
Write-Host "`n3. Testing AMQP port (5672)..." -ForegroundColor Yellow
$portTest = Test-NetConnection -ComputerName localhost -Port 5672 -InformationLevel Quiet -WarningAction SilentlyContinue
if ($portTest) {
    Write-Host "✅ AMQP port 5672 is open" -ForegroundColor Green
} else {
    Write-Host "❌ AMQP port 5672 is closed" -ForegroundColor Red
}

# Test 4: Check RabbitMQ logs for errors
Write-Host "`n4. Checking RabbitMQ logs for errors..." -ForegroundColor Yellow
$logs = docker-compose logs rabbitmq --tail=10
if ($logs -match "error|failed|exception") {
    Write-Host "⚠️ Found errors in RabbitMQ logs:" -ForegroundColor Yellow
    docker-compose logs rabbitmq --tail=20
} else {
    Write-Host "✅ No errors found in recent RabbitMQ logs" -ForegroundColor Green
}

# Test 5: Environment variables
Write-Host "`n5. Checking environment variables..." -ForegroundColor Yellow
$envVars = docker exec nexuscore-rabbitmq printenv | Select-String "RABBITMQ"
Write-Host "RabbitMQ environment variables:" -ForegroundColor Cyan
$envVars

Write-Host "`n🔧 If RabbitMQ is still not working:" -ForegroundColor Yellow
Write-Host "   • Run: docker-compose restart rabbitmq" -ForegroundColor Gray
Write-Host "   • Or run: .\docker-fix.ps1 for complete reset" -ForegroundColor Gray