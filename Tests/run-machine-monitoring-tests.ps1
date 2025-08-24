# PowerShell script to run all Machine Monitoring unit tests
# This script runs comprehensive tests for the Machine Monitoring system

Write-Host "🚀 Running Machine Monitoring System Tests" -ForegroundColor Green
Write-Host "==========================================" -ForegroundColor Green

# Set error action preference
$ErrorActionPreference = "Stop"

# Get the script directory
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$RootDir = Split-Path -Parent $ScriptDir

Write-Host "📁 Root Directory: $RootDir" -ForegroundColor Cyan

# Test projects
$TestProjects = @(
    "tests\NexusCore.Application.Tests\NexusCore.Application.Tests.csproj",
    "tests\NexusCore.Dashboard.API.Tests\NexusCore.Dashboard.API.Tests.csproj"
)

# Function to run tests for a specific project
function Run-TestProject {
    param(
        [string]$ProjectPath,
        [string]$TestName
    )
    
    Write-Host "`n🧪 Running $TestName Tests..." -ForegroundColor Yellow
    Write-Host "Project: $ProjectPath" -ForegroundColor Gray
    
    try {
        $FullPath = Join-Path $RootDir $ProjectPath
        
        if (-not (Test-Path $FullPath)) {
            Write-Host "❌ Test project not found: $FullPath" -ForegroundColor Red
            return $false
        }
        
        # Run the tests with detailed output
        dotnet test $FullPath --verbosity normal --logger "console;verbosity=detailed"
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host "✅ $TestName Tests PASSED" -ForegroundColor Green
            return $true
        } else {
            Write-Host "❌ $TestName Tests FAILED" -ForegroundColor Red
            return $false
        }
    }
    catch {
        Write-Host "❌ Error running $TestName tests: $($_.Exception.Message)" -ForegroundColor Red
        return $false
    }
}

# Function to run specific test classes
function Run-SpecificTests {
    param(
        [string]$ProjectPath,
        [string]$TestClass,
        [string]$Description
    )
    
    Write-Host "`n🎯 Running $Description..." -ForegroundColor Yellow
    
    try {
        $FullPath = Join-Path $RootDir $ProjectPath
        dotnet test $FullPath --filter "FullyQualifiedName~$TestClass" --verbosity normal
        
        if ($LASTEXITCODE -eq 0) {
            Write-Host "✅ $Description PASSED" -ForegroundColor Green
            return $true
        } else {
            Write-Host "❌ $Description FAILED" -ForegroundColor Red
            return $false
        }
    }
    catch {
        Write-Host "❌ Error running $Description: $($_.Exception.Message)" -ForegroundColor Red
        return $false
    }
}

# Change to root directory
Set-Location $RootDir

# Build the solution first
Write-Host "`n🔨 Building Solution..." -ForegroundColor Yellow
try {
    dotnet build --no-restore
    if ($LASTEXITCODE -ne 0) {
        Write-Host "❌ Build failed. Cannot run tests." -ForegroundColor Red
        exit 1
    }
    Write-Host "✅ Build successful" -ForegroundColor Green
}
catch {
    Write-Host "❌ Build error: $($_.Exception.Message)" -ForegroundColor Red
    exit 1
}

# Track test results
$TestResults = @()

# Run Application Layer Tests
Write-Host "`n📋 APPLICATION LAYER TESTS" -ForegroundColor Magenta
Write-Host "=========================" -ForegroundColor Magenta

$AppTestResult = Run-TestProject "tests\NexusCore.Application.Tests\NexusCore.Application.Tests.csproj" "Application Layer"
$TestResults += @{ Name = "Application Layer Tests"; Passed = $AppTestResult }

# Run specific Application tests
if (Test-Path (Join-Path $RootDir "tests\NexusCore.Application.Tests\NexusCore.Application.Tests.csproj")) {
    $ValidatorResult = Run-SpecificTests "tests\NexusCore.Application.Tests\NexusCore.Application.Tests.csproj" "GetMachineHeatingDataQueryValidatorTests" "Query Validator Tests"
    $TestResults += @{ Name = "Query Validator Tests"; Passed = $ValidatorResult }
    
    $HandlerResult = Run-SpecificTests "tests\NexusCore.Application.Tests\NexusCore.Application.Tests.csproj" "GetMachineHeatingDataQueryHandlerTests" "Query Handler Tests"
    $TestResults += @{ Name = "Query Handler Tests"; Passed = $HandlerResult }
}

# Run API Layer Tests
Write-Host "`n🌐 API LAYER TESTS" -ForegroundColor Magenta
Write-Host "=================" -ForegroundColor Magenta

$ApiTestResult = Run-TestProject "tests\NexusCore.Dashboard.API.Tests\NexusCore.Dashboard.API.Tests.csproj" "API Layer"
$TestResults += @{ Name = "API Layer Tests"; Passed = $ApiTestResult }

# Run specific API tests
if (Test-Path (Join-Path $RootDir "tests\NexusCore.Dashboard.API.Tests\NexusCore.Dashboard.API.Tests.csproj")) {
    $ControllerResult = Run-SpecificTests "tests\NexusCore.Dashboard.API.Tests\NexusCore.Dashboard.API.Tests.csproj" "MachineMonitoringControllerTests" "Controller Unit Tests"
    $TestResults += @{ Name = "Controller Unit Tests"; Passed = $ControllerResult }
    
    $IntegrationResult = Run-SpecificTests "tests\NexusCore.Dashboard.API.Tests\NexusCore.Dashboard.API.Tests.csproj" "MachineMonitoringIntegrationTests" "Integration Tests"
    $TestResults += @{ Name = "Integration Tests"; Passed = $IntegrationResult }
    
    $HubResult = Run-SpecificTests "tests\NexusCore.Dashboard.API.Tests\NexusCore.Dashboard.API.Tests.csproj" "MachineMonitoringHubTests" "SignalR Hub Tests"
    $TestResults += @{ Name = "SignalR Hub Tests"; Passed = $HubResult }
    
    $HubServiceResult = Run-SpecificTests "tests\NexusCore.Dashboard.API.Tests\NexusCore.Dashboard.API.Tests.csproj" "MachineMonitoringHubServiceTests" "SignalR Hub Service Tests"
    $TestResults += @{ Name = "SignalR Hub Service Tests"; Passed = $HubServiceResult }
}

# Generate Test Coverage Report (if coverlet is available)
Write-Host "`n📊 GENERATING TEST COVERAGE..." -ForegroundColor Magenta
Write-Host "==============================" -ForegroundColor Magenta

try {
    foreach ($Project in $TestProjects) {
        $FullPath = Join-Path $RootDir $Project
        if (Test-Path $FullPath) {
            Write-Host "📈 Collecting coverage for: $Project" -ForegroundColor Cyan
            dotnet test $FullPath --collect:"XPlat Code Coverage" --results-directory:"$RootDir\TestResults" --verbosity quiet
        }
    }
    Write-Host "✅ Coverage data collected in TestResults folder" -ForegroundColor Green
}
catch {
    Write-Host "⚠️  Coverage collection failed: $($_.Exception.Message)" -ForegroundColor Yellow
}

# Summary Report
Write-Host "`n📋 TEST SUMMARY REPORT" -ForegroundColor Magenta
Write-Host "=====================" -ForegroundColor Magenta

$PassedTests = 0
$TotalTests = $TestResults.Count

foreach ($Result in $TestResults) {
    $Status = if ($Result.Passed) { "✅ PASSED" } else { "❌ FAILED" }
    $Color = if ($Result.Passed) { "Green" } else { "Red" }
    
    Write-Host "$($Result.Name): $Status" -ForegroundColor $Color
    
    if ($Result.Passed) {
        $PassedTests++
    }
}

Write-Host "`n📊 OVERALL RESULTS:" -ForegroundColor Cyan
Write-Host "Passed: $PassedTests/$TotalTests tests" -ForegroundColor $(if ($PassedTests -eq $TotalTests) { "Green" } else { "Yellow" })

if ($PassedTests -eq $TotalTests) {
    Write-Host "`n🎉 ALL TESTS PASSED! Machine Monitoring System is ready for deployment." -ForegroundColor Green
    exit 0
} else {
    Write-Host "`n⚠️  Some tests failed. Please review the output above." -ForegroundColor Yellow
    exit 1
}

# Test Endpoints Documentation
Write-Host "`n📚 AVAILABLE TEST ENDPOINTS:" -ForegroundColor Cyan
Write-Host "============================" -ForegroundColor Cyan
Write-Host "1. GET /api/MachineMonitoring/Heating/{machineId}" -ForegroundColor White
Write-Host "2. GET /api/MachineMonitoring/Heating/RealTime" -ForegroundColor White
Write-Host "3. GET /api/MachineMonitoring/Heating/{machineId}/Alerts" -ForegroundColor White
Write-Host "4. GET /api/MachineMonitoring/Heating/{machineId}/Trends" -ForegroundColor White
Write-Host "5. GET /api/MachineMonitoring/Heating/{machineId}/Elements" -ForegroundColor White
Write-Host "6. GET /api/MachineMonitoring/Heating/{machineId}/Comparisons" -ForegroundColor White
Write-Host "7. SignalR Hub: /hubs/machine-monitoring" -ForegroundColor White

Write-Host "`n🔗 Use the HTTP test file for manual testing:" -ForegroundColor Cyan
Write-Host "   src/NexusCore.Dashboard.API/NexusCore.Dashboard.API.http" -ForegroundColor White
