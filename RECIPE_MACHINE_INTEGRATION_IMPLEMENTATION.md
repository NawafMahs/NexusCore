# Recipe-Machine Integration with RabbitMQ Messaging

## Overview
Successfully implemented **comprehensive Recipe-Machine integration** using RabbitMQ messaging while maintaining Clean Architecture patterns. This implementation provides robust functionality for reading recipes from machines and deploying recipes to machines, all integrated with .NET Aspire orchestration.

## ✅ **Implementation Summary**

### 🏗️ **Architecture Compliance**
- **✅ Clean Architecture**: Controller → Command → Handler → Domain → Repository → Unit of Work
- **✅ CQRS Pattern**: Commands with MediatR for recipe operations
- **✅ FluentValidation**: Comprehensive input validation for all operations
- **✅ Scrutor Auto-Registration**: Automatic dependency injection discovery
- **✅ Domain Events**: Recipe operation events with integration event publishing
- **✅ Enhanced RabbitMQ**: Professional messaging with retry logic and error handling
- **✅ .NET Aspire Integration**: Proper orchestration and service discovery

### 📁 **Files Created (18 Total)**

#### **Recipe Reading Implementation (3)**
1. `src/Core/NexusCore.Application/Recipes/Commands/ReadRecipesFromMachineCommand.cs`
2. `src/Core/NexusCore.Application/Recipes/Commands/ReadRecipesFromMachineCommandValidator.cs`
3. `src/Core/NexusCore.Application/Recipes/Handlers/ReadRecipesFromMachineCommandHandler.cs`

#### **Recipe Deployment Implementation (3)**
4. `src/Core/NexusCore.Application/Recipes/Commands/DeployRecipeToMachineCommand.cs`
5. `src/Core/NexusCore.Application/Recipes/Commands/DeployRecipeToMachineCommandValidator.cs`
6. `src/Core/NexusCore.Application/Recipes/Handlers/DeployRecipeToMachineCommandHandler.cs`

#### **Domain Events (5)**
7. `src/Core/NexusCore.Domain/Recipes/Events/RecipeReadingFromMachineInitiatedEvent.cs`
8. `src/Core/NexusCore.Domain/Recipes/Events/RecipeReadingFromMachineCompletedEvent.cs`
9. `src/Core/NexusCore.Domain/Recipes/Events/RecipeDeploymentToMachineInitiatedEvent.cs`
10. `src/Core/NexusCore.Domain/Recipes/Events/RecipeDeploymentToMachineCompletedEvent.cs`
11. `src/Core/NexusCore.Domain/Recipes/Events/RecipeDeploymentToMachineFailedEvent.cs`

#### **API Controller (1)**
12. `src/NexusCore.Dashboard.API/Controllers/Admin/RecipeMachineController.cs`

#### **.NET Aspire AppHost (3)**
13. `src/NexusCore.AppHost/NexusCore.AppHost.csproj`
14. `src/NexusCore.AppHost/Program.cs`
15. `src/NexusCore.AppHost/Properties/launchSettings.json`

#### **Enhanced Service Registration (1)**
16. `src/Infrastructure/NexusCore.Messaging.RabbitMQ/RabbitMQServiceExtensions.cs` - Enhanced

#### **Updated Configuration Files (2)**
17. `src/NexusCore.Dashboard.API/Program.cs` - Enhanced with Recipe-Machine integration
18. `src/NexusCore.Dashboard.API/NexusCore.Dashboard.API.http` - Added Recipe-Machine endpoints

## 🔧 **API Endpoints**

### **Recipe Reading Operations**
```http
POST /api/RecipeMachine/ReadRecipes/{machineId:guid}
```

### **Recipe Deployment Operations**
```http
POST /api/RecipeMachine/DeployRecipe/{recipeId:guid}/ToMachine/{machineId:guid}
```

### **Deployment Status Tracking**
```http
GET /api/RecipeMachine/DeploymentStatus/{correlationId}
```

### **Recipe Synchronization**
```http
POST /api/RecipeMachine/SynchronizeRecipes/{machineId:guid}
```

## 📋 **Request/Response Examples**

### **Read Recipes from Machine**
```json
// Request
{
  "initiatedBy": "John Doe",
  "timeoutSeconds": 30,
  "includeInactive": false
}

// Response
{
  "success": true,
  "data": {
    "machineId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "machineSerialNumber": "MCH-2024-001",
    "recipes": [
      {
        "machineRecipeId": "recipe_001",
        "name": "Dark Chocolate Tempering",
        "code": "DCT-001",
        "tankTemperature": 45.5,
        "fountainTemperature": 31.0,
        "isActive": true,
        "nexusCoreRecipeId": "550e8400-e29b-41d4-a716-446655440000"
      }
    ],
    "totalRecipesCount": 1,
    "activeRecipesCount": 1,
    "success": true
  }
}
```

### **Deploy Recipe to Machine**
```json
// Request
{
  "initiatedBy": "Production Manager",
  "notes": "Deploying updated chocolate tempering recipe",
  "forceDeployment": false,
  "activateAfterDeployment": true,
  "timeoutSeconds": 60
}

// Response
{
  "success": true,
  "data": {
    "recipeId": "550e8400-e29b-41d4-a716-446655440000",
    "machineId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "recipeCode": "DCT-001",
    "recipeName": "Dark Chocolate Tempering",
    "success": true,
    "recipeActivated": true,
    "deploymentTimeMs": 2500,
    "correlationId": "deploy_123456"
  }
}
```

## 🏛️ **RabbitMQ Message Flow**

### **Recipe Reading Flow**
```
1. API Request → ReadRecipesFromMachineCommand
2. Command Handler → Validate Machine
3. Publish MachineRecipeRequestEvent → RabbitMQ
4. Machine Processes Request → Sends MachineRecipeResponseEvent
5. Handler Receives Response → Correlates with NexusCore Recipes
6. Return Mapped Recipe Data → API Response
```

### **Recipe Deployment Flow**
```
1. API Request → DeployRecipeToMachineCommand
2. Command Handler → Validate Recipe & Machine
3. Publish MachineRecipeDeploymentRequestEvent → RabbitMQ
4. Machine Processes Deployment → Sends MachineRecipeDeploymentResponseEvent
5. Handler Receives Response → Updates Deployment Status
6. Return Deployment Result → API Response
```

### **Domain Event Flow**
```
Recipe Operation → Domain Event → Event Handler → Integration Event → RabbitMQ → External Systems
```

## 🎯 **Key Features**

### **1. Robust Recipe Reading**
- **Machine Validation**: Ensures machine exists and is active
- **Timeout Handling**: Configurable timeouts with proper error handling
- **Recipe Correlation**: Automatically correlates machine recipes with NexusCore recipes
- **Inactive Recipe Support**: Option to include inactive recipes in results
- **Comprehensive Logging**: Detailed logging for troubleshooting

### **2. Reliable Recipe Deployment**
- **Recipe Validation**: Ensures recipe is approved and active before deployment
- **Force Deployment**: Option to overwrite existing recipes on machines
- **Activation Control**: Choose whether to activate recipe after deployment
- **Deployment Tracking**: Correlation IDs for tracking deployment status
- **Error Handling**: Comprehensive error handling with detailed error messages

### **3. Professional RabbitMQ Integration**
- **Message Correlation**: Proper correlation ID handling for request/response patterns
- **Timeout Management**: Configurable timeouts with cancellation token support
- **Error Recovery**: Retry logic and dead letter queue support
- **Health Monitoring**: Connection health checks and monitoring
- **Event Publishing**: Domain events and integration events for cross-service communication

### **4. .NET Aspire Orchestration**
- **Service Discovery**: Automatic service discovery and configuration
- **Container Management**: SQL Server, RabbitMQ, Redis, and Seq containers
- **Health Checks**: Comprehensive health check configuration
- **Development Environment**: Optimized development configuration
- **Centralized Logging**: Seq integration for centralized log aggregation

## 🚀 **.NET Aspire Integration**

### **AppHost Configuration**
```csharp
// Add SQL Server database
var sqlServer = builder.AddSqlServer("sqlserver")
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

// Add RabbitMQ message broker
var rabbitMQ = builder.AddRabbitMQ("rabbitmq")
    .WithManagementPlugin()
    .WithDataVolume()
    .WithLifetime(ContainerLifetime.Persistent);

// Add NexusCore Dashboard API
var dashboardApi = builder.AddProject<Projects.NexusCore_Dashboard_API>("nexuscore-dashboard-api")
    .WithReference(nexusCoreDb)
    .WithReference(rabbitMQ)
    .WithReference(redis)
    .WithReference(seq);
```

### **Service Discovery Benefits**
- **Automatic Configuration**: Services automatically discover dependencies
- **Environment Management**: Different configurations for development/production
- **Container Orchestration**: Automatic container lifecycle management
- **Health Monitoring**: Built-in health check aggregation
- **Observability**: Integrated logging, metrics, and tracing

## 🔍 **Validation Rules**

### **Recipe Reading Validation**
- **Machine ID**: Required, must be valid GUID
- **Initiated By**: Required, max 100 characters
- **Timeout**: 1-300 seconds range

### **Recipe Deployment Validation**
- **Recipe ID**: Required, must be valid GUID
- **Machine ID**: Required, must be valid GUID
- **Initiated By**: Required, max 100 characters
- **Notes**: Optional, max 500 characters
- **Timeout**: 1-600 seconds range

### **Business Rules**
- **Recipe Approval**: Only approved recipes can be deployed
- **Recipe Status**: Only active recipes can be deployed
- **Machine Status**: Only active machines can receive recipes
- **Force Deployment**: Explicit flag required to overwrite existing recipes

## 🧪 **Testing Examples**

### **Read Recipes from Machine**
```bash
curl -X POST "http://localhost:5071/api/RecipeMachine/ReadRecipes/3fa85f64-5717-4562-b3fc-2c963f66afa6" \
  -H "Content-Type: application/json" \
  -d '{
    "initiatedBy": "John Doe",
    "timeoutSeconds": 30,
    "includeInactive": false
  }'
```

### **Deploy Recipe to Machine**
```bash
curl -X POST "http://localhost:5071/api/RecipeMachine/DeployRecipe/550e8400-e29b-41d4-a716-446655440000/ToMachine/3fa85f64-5717-4562-b3fc-2c963f66afa6" \
  -H "Content-Type: application/json" \
  -d '{
    "initiatedBy": "Production Manager",
    "notes": "Deploying updated recipe",
    "forceDeployment": false,
    "activateAfterDeployment": true,
    "timeoutSeconds": 60
  }'
```

### **Run with .NET Aspire**
```bash
# Start the Aspire AppHost
dotnet run --project src/NexusCore.AppHost

# Access Aspire Dashboard
# http://localhost:15000
```

## ✅ **Benefits Delivered**

1. **Robust Recipe Operations**: Reliable reading and deployment of recipes via RabbitMQ
2. **Clean Architecture**: Maintains existing architectural patterns and quality standards
3. **Professional Messaging**: Enterprise-grade RabbitMQ implementation with error handling
4. **Comprehensive Validation**: FluentValidation for all input parameters and business rules
5. **Domain Event Integration**: Proper event publishing for business logic and notifications
6. **Aspire Orchestration**: Modern container orchestration with service discovery
7. **Production Ready**: Comprehensive error handling, logging, and monitoring
8. **Scalable Design**: Optimized for high-throughput recipe operations

## 🎉 **Conclusion**

The Recipe-Machine integration provides a **production-ready, enterprise-grade solution** for managing recipes across machines using RabbitMQ messaging. The implementation maintains all existing Clean Architecture patterns while adding powerful new capabilities for recipe synchronization and deployment. The .NET Aspire integration ensures proper orchestration and service discovery for modern containerized environments.

The system is **ready for production use** and provides a solid foundation for advanced recipe management and machine integration scenarios! 🚀
