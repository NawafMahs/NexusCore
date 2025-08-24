# Machine Monitoring System - Unit Tests

This directory contains comprehensive unit tests for the **Machine Monitoring and Control System** implemented in NexusCore. The tests cover all endpoints, business logic, validation, and real-time communication features.

## 🧪 Test Structure

### Test Projects

1. **NexusCore.Application.Tests** - Application layer tests
   - Query handlers
   - Validators
   - Business logic

2. **NexusCore.Dashboard.API.Tests** - API layer tests
   - Controller unit tests
   - Integration tests
   - SignalR hub tests

## 📋 Test Coverage

### Application Layer Tests

#### Query Handler Tests (`GetMachineHeatingDataQueryHandlerTests`)
- ✅ Valid machine heating data retrieval
- ✅ Non-existent machine error handling
- ✅ Inactive machine validation
- ✅ Historical data inclusion
- ✅ Exception handling
- ✅ Sensor data processing
- ✅ Temperature readings generation
- ✅ Heating elements status for producing machines

#### Validator Tests (`GetMachineHeatingDataQueryValidatorTests`)
- ✅ Machine ID validation (required, not empty)
- ✅ RequestedBy validation (required, max length 100)
- ✅ HistoricalDataHours validation (1-168 hours)
- ✅ TimeoutSeconds validation (1-300 seconds)
- ✅ Boundary value testing
- ✅ Edge case handling

### API Layer Tests

#### Controller Tests (`MachineMonitoringControllerTests`)
- ✅ **GetMachineHeatingData** - Full heating system data
- ✅ **GetRealTimeHeatingData** - Multi-machine monitoring
- ✅ **GetHeatingAlerts** - Alert filtering and retrieval
- ✅ **GetTemperatureTrends** - Historical trend data
- ✅ **GetHeatingElements** - Element status monitoring
- ✅ **GetTemperatureComparisons** - Target vs actual analysis
- ✅ Parameter validation and error handling
- ✅ Response format verification

#### Integration Tests (`MachineMonitoringIntegrationTests`)
- ✅ End-to-end HTTP request/response testing
- ✅ Route parameter validation
- ✅ Query parameter handling
- ✅ Content type verification
- ✅ Error response validation
- ✅ Performance testing
- ✅ Concurrent request handling

#### SignalR Hub Tests (`MachineMonitoringHubTests`)
- ✅ Connection/disconnection handling
- ✅ Machine subscription management
- ✅ Branch subscription management
- ✅ Alert subscription filtering
- ✅ Group management
- ✅ Error handling for invalid inputs
- ✅ Ping/pong functionality

#### SignalR Hub Service Tests (`MachineMonitoringHubServiceTests`)
- ✅ Real-time heating data broadcasting
- ✅ Temperature alert distribution
- ✅ Machine status updates
- ✅ Recipe execution updates
- ✅ Broadcast alert messaging
- ✅ Multi-group message routing

## 🚀 Running Tests

### Option 1: PowerShell Script (Windows)
```powershell
.\tests\run-machine-monitoring-tests.ps1
```

### Option 2: Bash Script (Linux/macOS)
```bash
./tests/run-machine-monitoring-tests.sh
```

### Option 3: Manual dotnet commands

#### Run all tests
```bash
dotnet test tests/NexusCore.Application.Tests/
dotnet test tests/NexusCore.Dashboard.API.Tests/
```

#### Run specific test classes
```bash
# Validator tests
dotnet test tests/NexusCore.Application.Tests/ --filter "FullyQualifiedName~GetMachineHeatingDataQueryValidatorTests"

# Controller tests
dotnet test tests/NexusCore.Dashboard.API.Tests/ --filter "FullyQualifiedName~MachineMonitoringControllerTests"

# Integration tests
dotnet test tests/NexusCore.Dashboard.API.Tests/ --filter "FullyQualifiedName~MachineMonitoringIntegrationTests"

# SignalR tests
dotnet test tests/NexusCore.Dashboard.API.Tests/ --filter "FullyQualifiedName~MachineMonitoringHubTests"
```

#### Run with coverage
```bash
dotnet test --collect:"XPlat Code Coverage" --results-directory:TestResults
```

## 📊 Test Categories

### Unit Tests
- **Controller Logic** - Business logic in controllers
- **Query Handlers** - CQRS command/query processing
- **Validators** - Input validation rules
- **SignalR Hubs** - Real-time communication logic

### Integration Tests
- **HTTP Endpoints** - Full request/response cycle
- **Route Testing** - URL routing and parameter binding
- **Error Handling** - Exception and error response testing
- **Performance** - Response time and concurrent request testing

### Mock Objects
- **IMediator** - CQRS mediator pattern
- **ILogger** - Logging infrastructure
- **IApplicationDbContext** - Database context
- **IHubContext** - SignalR hub context
- **HttpClient** - HTTP client for integration tests

## 🎯 Test Scenarios

### Heating Data Retrieval
- Valid machine with complete heating data
- Machine not found scenarios
- Inactive machine handling
- Historical data inclusion/exclusion
- Timeout and error scenarios

### Real-time Monitoring
- Single machine subscription
- Branch-level monitoring
- Alert severity filtering
- Connection management
- Group subscription handling

### API Endpoint Testing
- All 7 heating monitoring endpoints
- Parameter validation
- Response format verification
- Error status codes
- Content type handling

### SignalR Communication
- Connection lifecycle
- Group management
- Message broadcasting
- Error propagation
- Client notification

## 📈 Test Metrics

### Coverage Goals
- **Line Coverage**: >90%
- **Branch Coverage**: >85%
- **Method Coverage**: >95%

### Performance Benchmarks
- **API Response Time**: <2 seconds
- **SignalR Message Delivery**: <500ms
- **Concurrent Requests**: 10+ simultaneous

## 🔧 Test Configuration

### Dependencies
- **xUnit** - Test framework
- **FluentAssertions** - Assertion library
- **Moq** - Mocking framework
- **Microsoft.AspNetCore.Mvc.Testing** - Integration testing
- **FluentValidation.TestHelper** - Validation testing

### Test Data
- Mock machine entities
- Sample heating data responses
- Test sensor readings
- Mock alerts and notifications

## 🐛 Debugging Tests

### Common Issues
1. **Database Context Mocking** - Ensure proper DbSet mocking
2. **SignalR Hub Context** - Mock all required hub dependencies
3. **Async Method Testing** - Use proper async/await patterns
4. **Entity Relationships** - Set up complete object graphs

### Debug Commands
```bash
# Run tests with detailed output
dotnet test --verbosity diagnostic

# Run specific failing test
dotnet test --filter "TestMethodName" --verbosity normal

# Debug test in IDE
# Set breakpoints and use "Debug Test" in Visual Studio/Rider
```

## 📚 Test Documentation

### Endpoint Testing Matrix

| Endpoint | Unit Tests | Integration Tests | Error Cases | Performance |
|----------|------------|-------------------|-------------|-------------|
| GetMachineHeatingData | ✅ | ✅ | ✅ | ✅ |
| GetRealTimeHeatingData | ✅ | ✅ | ✅ | ✅ |
| GetHeatingAlerts | ✅ | ✅ | ✅ | ✅ |
| GetTemperatureTrends | ✅ | ✅ | ✅ | ✅ |
| GetHeatingElements | ✅ | ✅ | ✅ | ✅ |
| GetTemperatureComparisons | ✅ | ✅ | ✅ | ✅ |
| SignalR Hub | ✅ | ✅ | ✅ | ✅ |

### Test Execution Flow
1. **Build Verification** - Ensure solution compiles
2. **Unit Tests** - Fast, isolated component testing
3. **Integration Tests** - End-to-end scenario testing
4. **Coverage Analysis** - Code coverage reporting
5. **Performance Validation** - Response time verification

## 🎉 Success Criteria

Tests are considered successful when:
- ✅ All unit tests pass
- ✅ All integration tests pass
- ✅ Code coverage meets targets
- ✅ Performance benchmarks are met
- ✅ No memory leaks or resource issues
- ✅ All error scenarios are handled gracefully

## 🔗 Related Documentation

- [Machine Monitoring API Documentation](../src/NexusCore.Dashboard.API/README.md)
- [HTTP Test Endpoints](../src/NexusCore.Dashboard.API/NexusCore.Dashboard.API.http)
- [TypeScript Interfaces](../src/NexusCore.Dashboard.API/wwwroot/js/machine-monitoring-types.ts)
- [SignalR Hub Documentation](../src/NexusCore.Dashboard.API/Hubs/README.md)
