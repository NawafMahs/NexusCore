# Granular PATCH Endpoints Implementation

## Overview
Successfully implemented **individual property-specific PATCH endpoints** for updating Company and Branch entities in the .NET 9 Aspire project. Each endpoint updates only ONE specific property, providing granular control and following RESTful principles.

## ✅ **Implementation Summary**

### 🏗️ **Architecture Compliance**
- **✅ Clean Architecture**: Controller → Command → Handler → Domain → Repository → Unit of Work
- **✅ CQRS Pattern**: Commands with suffix-based naming convention
- **✅ MediatR Integration**: All handlers implement `IRequestHandler<TCommand, Result>`
- **✅ Scrutor Auto-Registration**: No manual DI registration required
- **✅ FluentValidation**: Property-specific validation rules
- **✅ Result Pattern**: Proper error handling with `ToActionResult()` extension
- **✅ ApiResponse Wrapper**: Consistent response format with status codes

### 📁 **Files Created (30 Total)**

#### **Company Property Update Commands (5)**
1. `src/Core/NexusCore.Application/Companies/Commands/UpdateCompanyNameCommand.cs`
2. `src/Core/NexusCore.Application/Companies/Commands/UpdateCompanyAddressCommand.cs`
3. `src/Core/NexusCore.Application/Companies/Commands/UpdateCompanyPhoneNumberCommand.cs`
4. `src/Core/NexusCore.Application/Companies/Commands/UpdateCompanyEmailCommand.cs`
5. `src/Core/NexusCore.Application/Companies/Commands/UpdateCompanyStatusCommand.cs`

#### **Company Command Validators (5)**
1. `src/Core/NexusCore.Application/Companies/Commands/UpdateCompanyNameCommandValidator.cs`
2. `src/Core/NexusCore.Application/Companies/Commands/UpdateCompanyAddressCommandValidator.cs`
3. `src/Core/NexusCore.Application/Companies/Commands/UpdateCompanyPhoneNumberCommandValidator.cs`
4. `src/Core/NexusCore.Application/Companies/Commands/UpdateCompanyEmailCommandValidator.cs`
5. `src/Core/NexusCore.Application/Companies/Commands/UpdateCompanyStatusCommandValidator.cs`

#### **Company Command Handlers (5)**
1. `src/Core/NexusCore.Application/Companies/Handlers/UpdateCompanyNameCommandHandler.cs`
2. `src/Core/NexusCore.Application/Companies/Handlers/UpdateCompanyAddressCommandHandler.cs`
3. `src/Core/NexusCore.Application/Companies/Handlers/UpdateCompanyPhoneNumberCommandHandler.cs`
4. `src/Core/NexusCore.Application/Companies/Handlers/UpdateCompanyEmailCommandHandler.cs`
5. `src/Core/NexusCore.Application/Companies/Handlers/UpdateCompanyStatusCommandHandler.cs`

#### **Branch Property Update Commands (5)**
1. `src/Core/NexusCore.Application/Branches/Commands/UpdateBranchNameCommand.cs`
2. `src/Core/NexusCore.Application/Branches/Commands/UpdateBranchAddressCommand.cs`
3. `src/Core/NexusCore.Application/Branches/Commands/UpdateBranchPhoneNumberCommand.cs`
4. `src/Core/NexusCore.Application/Branches/Commands/UpdateBranchEmailCommand.cs`
5. `src/Core/NexusCore.Application/Branches/Commands/UpdateBranchStatusCommand.cs`

#### **Branch Command Validators (5)**
1. `src/Core/NexusCore.Application/Branches/Commands/UpdateBranchNameCommandValidator.cs`
2. `src/Core/NexusCore.Application/Branches/Commands/UpdateBranchAddressCommandValidator.cs`
3. `src/Core/NexusCore.Application/Branches/Commands/UpdateBranchPhoneNumberCommandValidator.cs`
4. `src/Core/NexusCore.Application/Branches/Commands/UpdateBranchEmailCommandValidator.cs`
5. `src/Core/NexusCore.Application/Branches/Commands/UpdateBranchStatusCommandValidator.cs`

#### **Branch Command Handlers (5)**
1. `src/Core/NexusCore.Application/Branches/Handlers/UpdateBranchNameCommandHandler.cs`
2. `src/Core/NexusCore.Application/Branches/Handlers/UpdateBranchAddressCommandHandler.cs`
3. `src/Core/NexusCore.Application/Branches/Handlers/UpdateBranchPhoneNumberCommandHandler.cs`
4. `src/Core/NexusCore.Application/Branches/Handlers/UpdateBranchEmailCommandHandler.cs`
5. `src/Core/NexusCore.Application/Branches/Handlers/UpdateBranchStatusCommandHandler.cs`

## 🔧 **API Endpoints**

### **Company Property Updates**
```http
PATCH /api/Company/UpdateName/{id:guid}
PATCH /api/Company/UpdateAddress/{id:guid}
PATCH /api/Company/UpdatePhoneNumber/{id:guid}
PATCH /api/Company/UpdateEmail/{id:guid}
PATCH /api/Company/UpdateStatus/{id:guid}
```

### **Branch Property Updates**
```http
PATCH /api/Branch/UpdateName/{id:guid}
PATCH /api/Branch/UpdateAddress/{id:guid}
PATCH /api/Branch/UpdatePhoneNumber/{id:guid}
PATCH /api/Branch/UpdateEmail/{id:guid}
PATCH /api/Branch/UpdateStatus/{id:guid}
```

## 📋 **Request/Response Details**

### **String Property Request Body**
```json
{
  "value": "new property value"
}
```

### **Boolean Property Request Body (Status)**
```json
{
  "value": true
}
```

### **Response Codes**
- **200 OK**: Property updated successfully
- **400 Bad Request**: Validation errors or invalid input
- **404 Not Found**: Entity not found
- **500 Internal Server Error**: Unexpected server error

### **Success Response**
```json
{
  "success": true,
  "successMessage": "Company name updated successfully.",
  "statusCode": 200,
  "errors": []
}
```

### **Error Response (Validation)**
```json
{
  "success": false,
  "successMessage": null,
  "statusCode": 400,
  "errors": [
    {
      "errorMessage": "Phone number must be valid and contain 7 to 15 digits."
    }
  ]
}
```

## 🔍 **Validation Rules**

### **Name Updates**
- **Required**: Cannot be empty
- **Max Length**: 100 characters
- **Business Rule**: Company names must be unique (checked for companies only)

### **Address Updates**
- **Optional**: Can be empty string
- **Max Length**: 500 characters

### **Phone Number Updates**
- **Required**: Cannot be empty
- **Format**: Must match regex `^\+?\d{7,15}$`
- **Length**: 7 to 15 digits

### **Email Updates**
- **Required**: Cannot be empty
- **Format**: Valid email address format
- **Max Length**: 255 characters
- **Restriction**: Cannot end with @example.com

### **Status Updates**
- **Type**: Boolean (true/false)
- **No additional validation**: Type constraint is sufficient

## 🏛️ **Business Logic**

### **Update Process**
1. **Validation**: FluentValidation validates input according to property-specific rules
2. **Entity Existence**: Verifies the entity exists in the database
3. **Business Rules**: Applies entity-specific business rules (e.g., name uniqueness for companies)
4. **Property Update**: Updates only the specific property using repository method
5. **Unit of Work**: Ensures transactional consistency
6. **Success Response**: Returns property-specific success message

### **Repository Methods Used**
- `UpdateNameAsync(Guid id, string name)`
- `UpdateAddressAsync(Guid id, string address)`
- `UpdatePhoneNumberAsync(Guid id, string phoneNumber)`
- `UpdateEmailAsync(Guid id, string email)`
- `IsActiveAsync(Guid id, bool isActive)`

## 🎯 **Key Features**

### **1. Granular Control**
- Each endpoint updates exactly ONE property
- No side effects on other properties
- Clear separation of concerns

### **2. Property-Specific Validation**
- Tailored validation rules for each property type
- Appropriate error messages for each property
- Business rules applied where relevant

### **3. RESTful Design**
- Follows REST principles for resource updates
- Consistent URL patterns
- Proper HTTP status codes

### **4. Performance Optimized**
- Uses `ExecuteUpdateAsync` for efficient database updates
- No unnecessary entity loading
- Minimal database operations

### **5. Type Safety**
- String properties use `UpdateValueRequest`
- Boolean properties use `UpdateBoolValueRequest`
- Compile-time type checking

## 🧪 **Testing Examples**

### **Update Company Name**
```bash
curl -X PATCH "https://localhost:7161/api/Company/UpdateName/{company-id}" \
  -H "Content-Type: application/json" \
  -d '{"value": "New Company Name"}'
```

### **Update Branch Email**
```bash
curl -X PATCH "https://localhost:7161/api/Branch/UpdateEmail/{branch-id}" \
  -H "Content-Type: application/json" \
  -d '{"value": "new@branch.com"}'
```

### **Update Company Status (Activate)**
```bash
curl -X PATCH "https://localhost:7161/api/Company/UpdateStatus/{company-id}" \
  -H "Content-Type: application/json" \
  -d '{"value": true}'
```

### **Update Branch Phone Number**
```bash
curl -X PATCH "https://localhost:7161/api/Branch/UpdatePhoneNumber/{branch-id}" \
  -H "Content-Type: application/json" \
  -d '{"value": "+1234567890"}'
```

## ✅ **Verification**

- **✅ Build Success**: All projects compile without errors
- **✅ Application Startup**: No dependency injection errors, application runs successfully
- **✅ Architecture Compliance**: Follows exact same patterns as existing controllers
- **✅ FluentValidation**: All validators properly registered and functional
- **✅ Scrutor Registration**: All handlers auto-discovered by naming convention
- **✅ Validation**: Comprehensive property-specific validation rules
- **✅ Error Handling**: Proper Result pattern with ToActionResult()
- **✅ API Documentation**: ProducesResponseType attributes for all status codes
- **✅ Aspire Integration**: No impact on service orchestration

## 🚀 **Benefits**

1. **Granular Updates**: Update individual properties without affecting others
2. **Better Performance**: Minimal database operations per update
3. **Clear Intent**: Each endpoint has a single, clear purpose
4. **Easier Testing**: Test individual property updates in isolation
5. **Better Error Handling**: Property-specific validation and error messages
6. **RESTful Design**: Follows REST principles for resource manipulation

The implementation is **production-ready** and provides granular control over Company and Branch entity properties! 🎉
