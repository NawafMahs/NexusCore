# Validate NexusCore Docker Fix
Write-Host "🔍 Validating NexusCore Docker Fix..." -ForegroundColor Cyan

$allGood = $true

# Test 1: All containers running
Write-Host "`n1. Checking container status..." -ForegroundColor Yellow
$containers = docker-compose ps --services
$runningContainers = docker-compose ps --filter "status=running" --services

foreach ($container in $containers) {
    if ($runningContainers -contains $container) {
        Write-Host "   ✅ $container is running" -ForegroundColor Green
    } else {
        Write-Host "   ❌ $container is NOT running" -ForegroundColor Red
        $allGood = $false
    }
}

# Test 2: API Health
Write-Host "`n2. Testing API health..." -ForegroundColor Yellow
try {
    $healthResponse = Invoke-RestMethod -Uri "http://localhost:5000/health" -TimeoutSec 10
    Write-Host "   ✅ API Health Check: PASSED" -ForegroundColor Green
    Write-Host "   📊 Status: $($healthResponse.status)" -ForegroundColor Cyan
} catch {
    Write-Host "   ❌ API Health Check: FAILED" -ForegroundColor Red
    Write-Host "   Error: $($_.Exception.Message)" -ForegroundColor Gray
    $allGood = $false
}

# Test 3: RabbitMQ Management
Write-Host "`n3. Testing RabbitMQ Management..." -ForegroundColor Yellow
try {
    $response = Invoke-WebRequest -Uri "http://localhost:15672" -TimeoutSec 5 -ErrorAction Stop
    Write-Host "   ✅ RabbitMQ Management: ACCESSIBLE" -ForegroundColor Green
} catch {
    Write-Host "   ❌ RabbitMQ Management: NOT ACCESSIBLE" -ForegroundColor Red
    $allGood = $false
}

# Test 4: Connected Machine Recipes Endpoint
Write-Host "`n4. Testing Connected Machine Recipes endpoint..." -ForegroundColor Yellow
try {
    $recipesResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/machinerecipes/GetConnectedMachineRecipes?pageSize=1" -TimeoutSec 15
    Write-Host "   ✅ Connected Machine Recipes: ACCESSIBLE" -ForegroundColor Green
    Write-Host "   📊 Response received (success: $($recipesResponse.success))" -ForegroundColor Cyan
} catch {
    Write-Host "   ❌ Connected Machine Recipes: FAILED" -ForegroundColor Red
    Write-Host "   Error: $($_.Exception.Message)" -ForegroundColor Gray
    $allGood = $false
}

# Test 5: Database connectivity (via API)
Write-Host "`n5. Testing database connectivity..." -ForegroundColor Yellow
try {
    $companiesResponse = Invoke-RestMethod -Uri "http://localhost:5000/api/companies/GetCompanies?pageSize=1" -TimeoutSec 10
    Write-Host "   ✅ Database connectivity: WORKING" -ForegroundColor Green
    Write-Host "   📊 Companies endpoint accessible" -ForegroundColor Cyan
} catch {
    Write-Host "   ❌ Database connectivity: FAILED" -ForegroundColor Red
    $allGood = $false
}

# Final Result
Write-Host "`n" + "="*50 -ForegroundColor Cyan
if ($allGood) {
    Write-Host "🎉 ALL TESTS PASSED! NexusCore is working correctly." -ForegroundColor Green
    Write-Host "`n🌐 Your services are available at:" -ForegroundColor Cyan
    Write-Host "   • API: http://localhost:5000" -ForegroundColor White
    Write-Host "   • Health: http://localhost:5000/health" -ForegroundColor White
    Write-Host "   • RabbitMQ: http://localhost:15672 (guest/guest)" -ForegroundColor White
    Write-Host "   • Connected Recipes: http://localhost:5000/api/machinerecipes/GetConnectedMachineRecipes" -ForegroundColor White
} else {
    Write-Host "❌ SOME TESTS FAILED. Please check the issues above." -ForegroundColor Red
    Write-Host "`n🔧 Try running: .\docker-fix.ps1" -ForegroundColor Yellow
}