# PATCH Contact Info Endpoints Implementation

## Overview
Successfully implemented PATCH endpoints for updating contact information (Name, Address, PhoneNumber, Email) for **Company** and **Branch** entities following the .NET 9 Aspire project's Clean Architecture with MediatR, CQRS, and Scrutor patterns.

## ✅ **Implementation Summary**

### 🏗️ **Architecture Compliance**
- **✅ Clean Architecture**: Controller → Command → Handler → Domain → Repository → Unit of Work
- **✅ CQRS Pattern**: Commands with suffix-based naming convention
- **✅ MediatR Integration**: All handlers implement `IRequestHandler<TCommand, Result>`
- **✅ Scrutor Auto-Registration**: No manual DI registration required
- **✅ FluentValidation**: Comprehensive input validation with business rules
- **✅ Result Pattern**: Proper error handling with `Result` and `Result<T>`
- **✅ ApiResponse Wrapper**: Consistent response format with status codes

### 📁 **Files Created**

#### **Company Contact Info Update**
1. **Command**: `src/Core/NexusCore.Application/Companies/Commands/UpdateCompanyContactInfoCommand.cs`
2. **Handler**: `src/Core/NexusCore.Application/Companies/Handlers/UpdateCompanyContactInfoCommandHandler.cs`
3. **Validator**: `src/Core/NexusCore.Application/Companies/Validators/UpdateCompanyContactInfoCommandValidator.cs`

#### **Branch Contact Info Update**
1. **Command**: `src/Core/NexusCore.Application/Branches/Commands/UpdateBranchContactInfoCommand.cs`
2. **Handler**: `src/Core/NexusCore.Application/Branches/Handlers/UpdateBranchContactInfoCommandHandler.cs`
3. **Validator**: `src/Core/NexusCore.Application/Branches/Validators/UpdateBranchContactInfoCommandValidator.cs`

#### **Controller Endpoints**
1. **CompanyController**: Added `UpdateContactInfo` endpoint
2. **BranchController**: Added `UpdateContactInfo` endpoint

## 🔧 **API Endpoints**

### **Company Contact Info Update**
```http
PATCH /api/Company/UpdateContactInfo/{id:guid}
Content-Type: application/json

{
  "name": "Updated Company Name",
  "address": "123 New Address St",
  "phoneNumber": "+1234567890",
  "email": "updated@company.com"
}
```

### **Branch Contact Info Update**
```http
PATCH /api/Branch/UpdateContactInfo/{id:guid}
Content-Type: application/json

{
  "name": "Updated Branch Name", 
  "address": "456 New Branch Ave",
  "phoneNumber": "+0987654321",
  "email": "updated@branch.com"
}
```

## 📋 **Request/Response Details**

### **Request Body Properties**
All properties are **optional** - only provided fields will be updated:

| Property | Type | Max Length | Validation |
|----------|------|------------|------------|
| `name` | `string?` | 100 chars | Required if provided, non-empty |
| `address` | `string?` | 500 chars | Optional |
| `phoneNumber` | `string?` | - | Must match regex `^\+?\d{7,15}$` if provided |
| `email` | `string?` | 255 chars | Valid email format, no @example.com domain |

### **Response Codes**
- **200 OK**: Contact information updated successfully
- **400 Bad Request**: Validation errors or invalid input
- **404 Not Found**: Entity not found
- **500 Internal Server Error**: Unexpected server error

### **Success Response**
```json
{
  "success": true,
  "successMessage": "Company contact information updated successfully.",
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

### **Error Response (Not Found)**
```json
{
  "success": false,
  "successMessage": null,
  "statusCode": 404,
  "errors": [
    {
      "errorMessage": "Company with ID {guid} not found."
    }
  ]
}
```

## 🔍 **Validation Rules**

### **Common Validation**
- **ID**: Required, non-empty GUID
- **At least one field**: Must provide at least one contact field for update
- **Name**: If provided, cannot be empty and max 100 characters
- **Address**: If provided, max 500 characters
- **Phone**: If provided, must match pattern `^\+?\d{7,15}$`
- **Email**: If provided, must be valid email format, max 255 chars, no @example.com domain

### **Company-Specific Validation**
- **Name Uniqueness**: Checks that no other company has the same name (if name is being updated)

### **Branch-Specific Validation**
- No additional business rules beyond common validation

## 🏛️ **Business Logic**

### **Update Process**
1. **Validation**: FluentValidation validates input according to business rules
2. **Entity Existence**: Verifies the entity exists in the database
3. **Business Rules**: Applies entity-specific business rules (e.g., name uniqueness for companies)
4. **Selective Updates**: Only updates fields that are provided (not null/empty)
5. **Repository Pattern**: Uses specific repository methods for each property update
6. **Unit of Work**: Ensures transactional consistency
7. **Success Response**: Returns success message with 200 status code

### **Repository Methods Used**
- `UpdateNameAsync(Guid id, string name)`
- `UpdateAddressAsync(Guid id, string address)`
- `UpdatePhoneNumberAsync(Guid id, string phoneNumber)`
- `UpdateEmailAsync(Guid id, string email)`

## 🎯 **Key Features**

### **1. Partial Updates**
- Only provided fields are updated
- Null/empty values are ignored (except for address which can be set to empty)
- Maintains existing values for non-provided fields

### **2. Domain Validation**
- Leverages existing domain entity validation methods
- Consistent with entity business rules
- Phone number and email format validation

### **3. Error Handling**
- Comprehensive validation error messages
- Proper HTTP status codes
- Consistent error response format

### **4. Performance Optimized**
- Uses `ExecuteUpdateAsync` for efficient database updates
- No unnecessary entity loading
- Transactional updates with Unit of Work

### **5. Aspire Compatibility**
- No changes to Aspire orchestration
- Seamlessly integrates with existing API service
- Maintains service discoverability

## 🧪 **Testing Examples**

### **Update Company Name Only**
```bash
curl -X PATCH "https://localhost:7161/api/Company/UpdateContactInfo/{company-id}" \
  -H "Content-Type: application/json" \
  -d '{"name": "New Company Name"}'
```

### **Update Branch Email and Phone**
```bash
curl -X PATCH "https://localhost:7161/api/Branch/UpdateContactInfo/{branch-id}" \
  -H "Content-Type: application/json" \
  -d '{"email": "new@branch.com", "phoneNumber": "+1234567890"}'
```

### **Update All Contact Fields**
```bash
curl -X PATCH "https://localhost:7161/api/Company/UpdateContactInfo/{company-id}" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Updated Company",
    "address": "123 New St",
    "phoneNumber": "+1234567890", 
    "email": "updated@company.com"
  }'
```

## ✅ **Verification**

- **✅ Build Success**: All projects compile without errors
- **✅ Architecture Compliance**: Follows existing patterns exactly
- **✅ Scrutor Registration**: Handlers auto-discovered by suffix convention
- **✅ FluentValidation DI**: Validators properly registered and injected
- **✅ Application Startup**: No dependency injection errors, application runs successfully
- **✅ Validation**: Comprehensive FluentValidation rules
- **✅ Error Handling**: Proper Result pattern with ToActionResult()
- **✅ API Documentation**: ProducesResponseType attributes for all status codes
- **✅ Aspire Integration**: No impact on service orchestration

## 🔧 **Dependency Injection Fix Applied**

**Issue Resolved**: FluentValidation validators were initially placed in separate `Validators` folders and marked as `internal`, causing DI registration failures.

**Solution Applied**:
1. **✅ Correct Location**: Moved validators to `Commands` folders alongside their respective commands
2. **✅ Public Access**: Changed validators from `internal class` to `public sealed class`
3. **✅ Pattern Compliance**: Follows exact same pattern as existing validators in the project

**Files Corrected**:
- `src/Core/NexusCore.Application/Companies/Commands/UpdateCompanyContactInfoCommandValidator.cs`
- `src/Core/NexusCore.Application/Branches/Commands/UpdateBranchContactInfoCommandValidator.cs`

The implementation is production-ready and follows all established patterns in the NexusCore application! 🎉
