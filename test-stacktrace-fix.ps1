# Test the Specific RabbitMQ Connection Stack Trace Fix
Write-Host "🎯 Testing Specific RabbitMQ Connection Fix..." -ForegroundColor Cyan
Write-Host "="*60 -ForegroundColor Cyan
Write-Host "Stack trace being tested:" -ForegroundColor Yellow
Write-Host "  MTIService.ConnectAsync() →" -ForegroundColor Gray
Write-Host "  RabbitMQMachineService.SendMachineConnectionCommandAsync() →" -ForegroundColor Gray  
Write-Host "  RabbitMQMachineService.EnsureConnectionAsync()" -ForegroundColor Gray
Write-Host ""

# Function to test API with detailed error reporting
function Test-SpecificEndpoint {
    param(
        [string]$Url,
        [string]$Method = "POST",
        [string]$Body = $null,
        [string]$Description
    )
    
    Write-Host "🧪 Testing: $Description" -ForegroundColor Yellow
    
    try {
        $headers = @{"Content-Type" = "application/json"}
        
        if ($Method -eq "POST" -and $Body) {
            $response = Invoke-RestMethod -Uri $Url -Method $Method -Headers $headers -Body $Body -TimeoutSec 15
        } elseif ($Method -eq "POST") {
            $response = Invoke-RestMethod -Uri $Url -Method $Method -Headers $headers -TimeoutSec 15
        } else {
            $response = Invoke-RestMethod -Uri $Url -Method $Method -TimeoutSec 15
        }
        
        Write-Host "   ✅ SUCCESS: $Description" -ForegroundColor Green
        if ($response) {
            Write-Host "   📄 Response: $($response | ConvertTo-Json -Compress)" -ForegroundColor Cyan
        }
        return $true
        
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
        
        Write-Host "   ❌ FAILED: $Description" -ForegroundColor Red
        Write-Host "   🔍 Error: $errorDetails" -ForegroundColor Red
        
        # Check if it's the specific RabbitMQ error we fixed
        if ($errorDetails -match "RabbitMQ.*disabled.*configuration") {
            Write-Host "   ⚠️  This is the EXACT error we fixed!" -ForegroundColor Yellow
            Write-Host "   💡 Solution: Run .\complete-startup.ps1 to fix configuration" -ForegroundColor Cyan
        } elseif ($errorDetails -match "RabbitMQ.*connection.*not.*available") {
            Write-Host "   ⚠️  This is the EXACT error we fixed!" -ForegroundColor Yellow  
            Write-Host "   💡 Solution: Run .\complete-startup.ps1 to restart with fix" -ForegroundColor Cyan
        }
        
        return $false
    }
}

# Test 1: Check if API is running
Write-Host "1. Checking API availability..." -ForegroundColor Yellow
$apiAvailable = Test-SpecificEndpoint -Url "http://localhost:5000/health" -Method "GET" -Description "API Health Check"

if (!$apiAvailable) {
    Write-Host "`n❌ API is not available. Please start the system first:" -ForegroundColor Red
    Write-Host "   Run: .\complete-startup.ps1" -ForegroundColor Cyan
    exit 1
}

# Test 2: Test the exact stack trace scenario - MTI Connect
Write-Host "`n2. Testing MTI Connect (exact stack trace scenario)..." -ForegroundColor Yellow
$machineId = "DCD92541-9054-4D09-A3BD-1CC7E364ADCD"
$connectBody = @{
    machineId = $machineId
} | ConvertTo-Json

$mtiConnectSuccess = Test-SpecificEndpoint -Url "http://localhost:5000/api/mti/ConnectMachine" -Method "POST" -Body $connectBody -Description "MTI ConnectMachine (triggers the stack trace)"

# Test 3: Test alternative connection method
Write-Host "`n3. Testing alternative connection method..." -ForegroundColor Yellow  
$altConnectSuccess = Test-SpecificEndpoint -Url "http://localhost:5000/api/mti/ConnectMachine" -Method "POST" -Description "MTI ConnectMachine (no body)"

# Test 4: Test machine recipes (depends on connectivity)
Write-Host "`n4. Testing dependent functionality..." -ForegroundColor Yellow
$recipesSuccess = Test-SpecificEndpoint -Url "http://localhost:5000/api/machinerecipes/GetConnectedMachineRecipes" -Method "GET" -Description "Connected Machine Recipes"

# Test 5: Check RabbitMQ status
Write-Host "`n5. Checking RabbitMQ Management..." -ForegroundColor Yellow
try {
    $rabbitResponse = Invoke-WebRequest -Uri "http://localhost:15672" -TimeoutSec 5 -ErrorAction SilentlyContinue
    if ($rabbitResponse.StatusCode -eq 200) {
        Write-Host "   ✅ RabbitMQ Management UI is accessible" -ForegroundColor Green
    }
} catch {
    Write-Host "   ⚠️ RabbitMQ Management UI not accessible" -ForegroundColor Yellow
}

# Results Summary
Write-Host "`n" + "="*60 -ForegroundColor Cyan
Write-Host "🎯 STACK TRACE FIX TEST RESULTS" -ForegroundColor Cyan  
Write-Host "="*60 -ForegroundColor Cyan

$tests = @{
    "API Health" = $apiAvailable
    "MTI Connect (Main Fix)" = $mtiConnectSuccess
    "Alternative Connect" = $altConnectSuccess  
    "Connected Recipes" = $recipesSuccess
}

$passed = 0
foreach ($test in $tests.GetEnumerator()) {
    $status = if ($test.Value) { "✅ PASS" } else { "❌ FAIL" }
    $color = if ($test.Value) { "Green" } else { "Red" }
    Write-Host "  $($test.Key): $status" -ForegroundColor $color
    if ($test.Value) { $passed++ }
}

Write-Host "`nResult: $passed/$($tests.Count) tests passed" -ForegroundColor $(if ($passed -eq $tests.Count) { "Green" } else { "Yellow" })

if ($mtiConnectSuccess) {
    Write-Host "`n🎉 SUCCESS! The exact stack trace error has been FIXED!" -ForegroundColor Green
    Write-Host "✅ MTIService.ConnectAsync() → RabbitMQMachineService chain works!" -ForegroundColor Green
} else {
    Write-Host "`n⚠️ The stack trace error still occurs. Next steps:" -ForegroundColor Yellow
    Write-Host "1. Run: .\complete-startup.ps1" -ForegroundColor Cyan
    Write-Host "2. Wait for all services to be healthy" -ForegroundColor Cyan  
    Write-Host "3. Re-run: .\test-stacktrace-fix.ps1" -ForegroundColor Cyan
}

Write-Host "`n📋 For complete system verification:" -ForegroundColor Cyan
Write-Host "   .\verify-rabbitmq-fix.ps1" -ForegroundColor Gray