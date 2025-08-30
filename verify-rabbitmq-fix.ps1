# NexusCore RabbitMQ Connection Fix Verification Script
Write-Host "🔍 Verifying RabbitMQ Connection Fix..." -ForegroundColor Cyan
Write-Host "="*60 -ForegroundColor Cyan

# Function to test API endpoint
function Test-ApiEndpoint {
    param(
        [string]$Url,
        [string]$Method = "GET",
        [string]$Description
    )
    
    try {
        Write-Host "📡 Testing: $Description" -ForegroundColor Yellow
        
        if ($Method -eq "POST") {
            $response = Invoke-RestMethod -Uri $Url -Method $Method -ContentType "application/json" -TimeoutSec 10
        } else {
            $response = Invoke-RestMethod -Uri $Url -Method $Method -TimeoutSec 10
        }
        
        Write-Host "   ✅ SUCCESS: $Description" -ForegroundColor Green
        return $true
    } catch {
        Write-Host "   ❌ FAILED: $Description" -ForegroundColor Red
        Write-Host "   Error: $($_.Exception.Message)" -ForegroundColor Gray
        return $false
    }
}

# Step 1: Check if Docker services are running
Write-Host "`n1. Checking Docker services..." -ForegroundColor Yellow
$containers = docker ps --format "table {{.Names}}\t{{.Status}}"
Write-Host $containers

# Step 2: Check RabbitMQ Management UI
Write-Host "`n2. Testing RabbitMQ Management UI..." -ForegroundColor Yellow
$rabbitMQTest = Test-ApiEndpoint -Url "http://localhost:15672" -Description "RabbitMQ Management UI"

# Step 3: Check API Health
Write-Host "`n3. Testing API Health..." -ForegroundColor Yellow
$healthTest = Test-ApiEndpoint -Url "http://localhost:5000/health" -Description "API Health Check"

# Step 4: Test Machine Connection (the main fix)
Write-Host "`n4. Testing Machine Connection (Main Fix)..." -ForegroundColor Yellow
$machineId = "DCD92541-9054-4D09-A3BD-1CC7E364ADCD"
$connectTest = Test-ApiEndpoint -Url "http://localhost:5000/api/mti/ConnectMachine" -Method "POST" -Description "Machine Connection via MTI"

# Step 5: Test Connected Machine Recipes (should work without RabbitMQ errors)
Write-Host "`n5. Testing Connected Machine Recipes..." -ForegroundColor Yellow
$recipesTest = Test-ApiEndpoint -Url "http://localhost:5000/api/machinerecipes/GetConnectedMachineRecipes" -Description "Connected Machine Recipes"

# Step 6: Test Machine Recipes (general endpoint)
Write-Host "`n6. Testing General Machine Recipes..." -ForegroundColor Yellow
$generalRecipesTest = Test-ApiEndpoint -Url "http://localhost:5000/api/machinerecipes/GetMachineRecipes" -Description "All Machine Recipes"

# Final Results
Write-Host "`n" + "="*60 -ForegroundColor Cyan
Write-Host "🎯 VERIFICATION RESULTS:" -ForegroundColor Cyan
Write-Host "="*60 -ForegroundColor Cyan

$tests = @{
    "RabbitMQ Management UI" = $rabbitMQTest
    "API Health Check" = $healthTest
    "Machine Connection" = $connectTest
    "Connected Machine Recipes" = $recipesTest
    "General Machine Recipes" = $generalRecipesTest
}

$passedTests = 0
$totalTests = $tests.Count

foreach ($test in $tests.GetEnumerator()) {
    $status = if ($test.Value) { "✅ PASS" } else { "❌ FAIL" }
    $color = if ($test.Value) { "Green" } else { "Red" }
    Write-Host "  $($test.Key): $status" -ForegroundColor $color
    if ($test.Value) { $passedTests++ }
}

Write-Host "`nSUMMARY: $passedTests/$totalTests tests passed" -ForegroundColor $(if ($passedTests -eq $totalTests) { "Green" } else { "Yellow" })

if ($passedTests -eq $totalTests) {
    Write-Host "`n🎉 ALL TESTS PASSED!" -ForegroundColor Green
    Write-Host "✅ RabbitMQ connection issue has been RESOLVED!" -ForegroundColor Green
    Write-Host "`n🌐 Your services are available at:" -ForegroundColor Cyan
    Write-Host "  - API: http://localhost:5000" -ForegroundColor White
    Write-Host "  - Health: http://localhost:5000/health" -ForegroundColor White
    Write-Host "  - RabbitMQ: http://localhost:15672 (guest/guest)" -ForegroundColor White
    Write-Host "  - Connected Recipes: http://localhost:5000/api/machinerecipes/GetConnectedMachineRecipes" -ForegroundColor White
} else {
    Write-Host "`n⚠️ Some tests failed. Check the errors above." -ForegroundColor Yellow
    Write-Host "`n🔧 Next steps:" -ForegroundColor Yellow
    Write-Host "  1. Ensure Docker services are running: docker-compose ps" -ForegroundColor Gray
    Write-Host "  2. Check API logs: docker-compose logs nexuscore-api" -ForegroundColor Gray
    Write-Host "  3. Restart services: docker-compose restart" -ForegroundColor Gray
}

Write-Host "`n📋 Quick Commands:" -ForegroundColor Cyan
Write-Host "  - View logs: docker-compose logs -f nexuscore-api" -ForegroundColor Gray
Write-Host "  - Restart API: docker-compose restart nexuscore-api" -ForegroundColor Gray
Write-Host "  - Full restart: docker-compose down && docker-compose up -d" -ForegroundColor Gray