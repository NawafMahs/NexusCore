#!/bin/bash

# Bash script to run all Machine Monitoring unit tests
# This script runs comprehensive tests for the Machine Monitoring system

echo "🚀 Running Machine Monitoring System Tests"
echo "=========================================="

# Set error handling
set -e

# Get script directory
SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
ROOT_DIR="$(dirname "$SCRIPT_DIR")"

echo "📁 Root Directory: $ROOT_DIR"

# Test projects
TEST_PROJECTS=(
    "tests/NexusCore.Application.Tests/NexusCore.Application.Tests.csproj"
    "tests/NexusCore.Dashboard.API.Tests/NexusCore.Dashboard.API.Tests.csproj"
)

# Function to run tests for a specific project
run_test_project() {
    local project_path="$1"
    local test_name="$2"
    
    echo ""
    echo "🧪 Running $test_name Tests..."
    echo "Project: $project_path"
    
    local full_path="$ROOT_DIR/$project_path"
    
    if [ ! -f "$full_path" ]; then
        echo "❌ Test project not found: $full_path"
        return 1
    fi
    
    if dotnet test "$full_path" --verbosity normal --logger "console;verbosity=detailed"; then
        echo "✅ $test_name Tests PASSED"
        return 0
    else
        echo "❌ $test_name Tests FAILED"
        return 1
    fi
}

# Function to run specific test classes
run_specific_tests() {
    local project_path="$1"
    local test_class="$2"
    local description="$3"
    
    echo ""
    echo "🎯 Running $description..."
    
    local full_path="$ROOT_DIR/$project_path"
    
    if dotnet test "$full_path" --filter "FullyQualifiedName~$test_class" --verbosity normal; then
        echo "✅ $description PASSED"
        return 0
    else
        echo "❌ $description FAILED"
        return 1
    fi
}

# Change to root directory
cd "$ROOT_DIR"

# Build the solution first
echo ""
echo "🔨 Building Solution..."
if dotnet build --no-restore; then
    echo "✅ Build successful"
else
    echo "❌ Build failed. Cannot run tests."
    exit 1
fi

# Track test results
declare -a test_results=()
passed_tests=0
total_tests=0

# Run Application Layer Tests
echo ""
echo "📋 APPLICATION LAYER TESTS"
echo "========================="

if run_test_project "tests/NexusCore.Application.Tests/NexusCore.Application.Tests.csproj" "Application Layer"; then
    test_results+=("Application Layer Tests: PASSED")
    ((passed_tests++))
else
    test_results+=("Application Layer Tests: FAILED")
fi
((total_tests++))

# Run specific Application tests
if [ -f "$ROOT_DIR/tests/NexusCore.Application.Tests/NexusCore.Application.Tests.csproj" ]; then
    if run_specific_tests "tests/NexusCore.Application.Tests/NexusCore.Application.Tests.csproj" "GetMachineHeatingDataQueryValidatorTests" "Query Validator Tests"; then
        test_results+=("Query Validator Tests: PASSED")
        ((passed_tests++))
    else
        test_results+=("Query Validator Tests: FAILED")
    fi
    ((total_tests++))
    
    if run_specific_tests "tests/NexusCore.Application.Tests/NexusCore.Application.Tests.csproj" "GetMachineHeatingDataQueryHandlerTests" "Query Handler Tests"; then
        test_results+=("Query Handler Tests: PASSED")
        ((passed_tests++))
    else
        test_results+=("Query Handler Tests: FAILED")
    fi
    ((total_tests++))
fi

# Run API Layer Tests
echo ""
echo "🌐 API LAYER TESTS"
echo "================="

if run_test_project "tests/NexusCore.Dashboard.API.Tests/NexusCore.Dashboard.API.Tests.csproj" "API Layer"; then
    test_results+=("API Layer Tests: PASSED")
    ((passed_tests++))
else
    test_results+=("API Layer Tests: FAILED")
fi
((total_tests++))

# Run specific API tests
if [ -f "$ROOT_DIR/tests/NexusCore.Dashboard.API.Tests/NexusCore.Dashboard.API.Tests.csproj" ]; then
    if run_specific_tests "tests/NexusCore.Dashboard.API.Tests/NexusCore.Dashboard.API.Tests.csproj" "MachineMonitoringControllerTests" "Controller Unit Tests"; then
        test_results+=("Controller Unit Tests: PASSED")
        ((passed_tests++))
    else
        test_results+=("Controller Unit Tests: FAILED")
    fi
    ((total_tests++))
    
    if run_specific_tests "tests/NexusCore.Dashboard.API.Tests/NexusCore.Dashboard.API.Tests.csproj" "MachineMonitoringIntegrationTests" "Integration Tests"; then
        test_results+=("Integration Tests: PASSED")
        ((passed_tests++))
    else
        test_results+=("Integration Tests: FAILED")
    fi
    ((total_tests++))
    
    if run_specific_tests "tests/NexusCore.Dashboard.API.Tests/NexusCore.Dashboard.API.Tests.csproj" "MachineMonitoringHubTests" "SignalR Hub Tests"; then
        test_results+=("SignalR Hub Tests: PASSED")
        ((passed_tests++))
    else
        test_results+=("SignalR Hub Tests: FAILED")
    fi
    ((total_tests++))
    
    if run_specific_tests "tests/NexusCore.Dashboard.API.Tests/NexusCore.Dashboard.API.Tests.csproj" "MachineMonitoringHubServiceTests" "SignalR Hub Service Tests"; then
        test_results+=("SignalR Hub Service Tests: PASSED")
        ((passed_tests++))
    else
        test_results+=("SignalR Hub Service Tests: FAILED")
    fi
    ((total_tests++))
fi

# Generate Test Coverage Report
echo ""
echo "📊 GENERATING TEST COVERAGE..."
echo "=============================="

for project in "${TEST_PROJECTS[@]}"; do
    full_path="$ROOT_DIR/$project"
    if [ -f "$full_path" ]; then
        echo "📈 Collecting coverage for: $project"
        dotnet test "$full_path" --collect:"XPlat Code Coverage" --results-directory:"$ROOT_DIR/TestResults" --verbosity quiet || true
    fi
done
echo "✅ Coverage data collected in TestResults folder"

# Summary Report
echo ""
echo "📋 TEST SUMMARY REPORT"
echo "====================="

for result in "${test_results[@]}"; do
    if [[ $result == *"PASSED"* ]]; then
        echo "✅ $result"
    else
        echo "❌ $result"
    fi
done

echo ""
echo "📊 OVERALL RESULTS:"
echo "Passed: $passed_tests/$total_tests tests"

if [ $passed_tests -eq $total_tests ]; then
    echo ""
    echo "🎉 ALL TESTS PASSED! Machine Monitoring System is ready for deployment."
    
    # Test Endpoints Documentation
    echo ""
    echo "📚 AVAILABLE TEST ENDPOINTS:"
    echo "============================"
    echo "1. GET /api/MachineMonitoring/Heating/{machineId}"
    echo "2. GET /api/MachineMonitoring/Heating/RealTime"
    echo "3. GET /api/MachineMonitoring/Heating/{machineId}/Alerts"
    echo "4. GET /api/MachineMonitoring/Heating/{machineId}/Trends"
    echo "5. GET /api/MachineMonitoring/Heating/{machineId}/Elements"
    echo "6. GET /api/MachineMonitoring/Heating/{machineId}/Comparisons"
    echo "7. SignalR Hub: /hubs/machine-monitoring"
    
    echo ""
    echo "🔗 Use the HTTP test file for manual testing:"
    echo "   src/NexusCore.Dashboard.API/NexusCore.Dashboard.API.http"
    
    exit 0
else
    echo ""
    echo "⚠️  Some tests failed. Please review the output above."
    exit 1
fi
