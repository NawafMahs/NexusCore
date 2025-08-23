# Admin API Controllers

This directory contains API controllers following the CategoryController pattern with the following characteristics:

## Controller Pattern

All controllers in this directory follow these conventions:

### 1. **Attributes**
- `[Area(nameof(Admin))]` - Groups controllers under Admin area
- `[ApiVersion("1.0")]` - Specifies API version
- `[Route("api/[controller]")]` - Base route pattern
- `[ApiController]` - Enables API-specific behaviors

### 2. **Constructor Pattern**
```csharp
public class EntityController(IMediator mediator) : ControllerBase
{
    private readonly IMediator _mediator = mediator;
}
```

### 3. **Action Method Pattern**
- All actions use `async Task<IActionResult>`
- All actions use `.ToActionResult()` extension method
- Expression-bodied methods where possible
- Consistent HTTP attributes and response types

### 4. **Standard Actions**

#### GetAll
```csharp
[HttpGet("GetEntities")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
[ProducesResponseType(typeof(ApiResponse<IEnumerable<EntityQuery>>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
public async Task<IActionResult> GetAll() =>
    (await _mediator.Send(new GetAllEntityQuery())).ToActionResult();
```

#### GetWithRelations
```csharp
[HttpGet("GetEntityWithRelations/{id:guid}")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
[ProducesResponseType(typeof(ApiResponse<EntityQuery>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
public async Task<IActionResult> GetWithRelations([Required] Guid id) =>
    (await _mediator.Send(new GetEntityByIdQuery(id))).ToActionResult();
```

#### Create
```csharp
[HttpPost("CreateEntity")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
[ProducesResponseType(typeof(ApiResponse<CreatedEntityResponse>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
public async Task<IActionResult> Create([FromBody][Required] CreateEntityCommand command) =>
    (await _mediator.Send(command)).ToActionResult();
```

#### Update
```csharp
[HttpPut]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
public async Task<IActionResult> Update([FromBody][Required] UpdateEntityCommand command) =>
    (await _mediator.Send(command)).ToActionResult();
```

#### Delete
```csharp
[HttpDelete("DeleteEntity/{id:guid}")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
public async Task<IActionResult> Delete([Required] Guid id) =>
    (await _mediator.Send(new DeleteEntityCommand(id))).ToActionResult();
```

#### UpdatePartial
```csharp
[HttpPatch("UpdatePartial/{id:guid}")]
[Consumes(MediaTypeNames.Application.Json)]
[Produces(MediaTypeNames.Application.Json)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
[ProducesResponseType(typeof(ApiResponse), StatusCodes.Status500InternalServerError)]
public async Task<IActionResult> UpdatePartial([Required] Guid id, [FromBody][Required] UpdateEntityPartialCommand command)
{
    command.Id = id;
    return (await _mediator.Send(command)).ToActionResult();
}
```

## Available Controllers

### 1. **BranchController**
- Manages branch operations
- Routes: `/api/Branch/...`
- Commands: Create, Update, Delete, UpdatePartial
- Queries: GetBranches, GetBranchWithRelations

### 2. **CompanyController**
- Manages company operations
- Routes: `/api/Company/...`
- Commands: Create, Update, Delete, UpdatePartial
- Queries: GetCompanies, GetCompanyWithRelations

### 3. **MachineController**
- Manages machine operations
- Routes: `/api/Machine/...`
- Commands: Register, Connect, Disconnect, Update, Delete, UpdatePartial
- Queries: GetMachines, GetMachineWithRelations

### 4. **RecipeController**
- Manages recipe operations
- Routes: `/api/Recipe/...`
- Commands: Create, Update, Delete, UpdatePartial, Approve, SendToMachine
- Queries: GetRecipes, GetRecipeWithRelations

## Key Features

### 1. **Consistent Response Format**
All responses use `ApiResponse<T>` wrapper:
- Success: `{ success: true, result: T, statusCode: 200 }`
- Error: `{ success: false, errors: [...], statusCode: 400/404/500 }`

### 2. **Automatic Result Mapping**
The `.ToActionResult()` extension method automatically:
- Maps `Result<T>` to appropriate HTTP status codes
- Wraps responses in `ApiResponse<T>`
- Handles validation errors, not found, and other statuses

### 3. **CQRS Pattern**
- All business logic delegated to Commands/Queries via MediatR
- Controllers remain thin and focused on HTTP concerns
- No direct database access or business logic

### 4. **API Versioning**
- All controllers support versioning via `[ApiVersion("1.0")]`
- Future versions can be added without breaking existing clients

### 5. **Content Negotiation**
- All actions specify `Consumes` and `Produces` attributes
- Ensures proper content type handling

## Usage Examples

### Create a Branch
```http
POST /api/Branch/CreateBranch
Content-Type: application/json

{
  "name": "Main Branch",
  "address": "123 Main St",
  "phoneNumber": "+1234567890",
  "email": "main@company.com",
  "companyId": "3fa85f64-5717-4562-b3fc-2c963f66afa6"
}
```

### Get All Companies with Pagination
```http
GET /api/Company/GetCompanies?activeOnly=true&pageNumber=1&pageSize=10
```

### Partial Update a Machine
```http
PATCH /api/Machine/UpdatePartial/3fa85f64-5717-4562-b3fc-2c963f66afa6
Content-Type: application/json

{
  "name": "Updated Machine Name",
  "location": "New Location"
}
```

### Approve a Recipe
```http
POST /api/Recipe/ApproveRecipe/3fa85f64-5717-4562-b3fc-2c963f66afa6
Content-Type: application/json

{
  "approvedBy": "John Doe",
  "approvalComments": "Recipe tested and approved for production"
}
```

## Notes

- All ID parameters use GUID format with route constraint `{id:guid}`
- Required parameters use `[Required]` attribute for validation
- Partial updates only send changed fields (null = no change)
- All actions are async for better scalability
- Error responses include detailed error information for debugging

