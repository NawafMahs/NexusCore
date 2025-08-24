using FluentAssertions;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Recipes.Events;
using Xunit;

namespace NexusCore.Tests.Entities;

/// <summary>
/// Unit tests for the Recipe entity.
/// Tests cover factory methods, update methods, validation, business rules, and Machine integration.
/// </summary>
public class RecipeTests
{
    #region Create Factory Method Tests

    [Fact]
    public void Create_WithValidData_ShouldCreateRecipeSuccessfully()
    {
        // Arrange
        var name = "Dark Chocolate Tempering";
        var code = "DC-001";
        var description = "Premium dark chocolate tempering recipe";
        var targetMachineId = Guid.NewGuid();
        var createdBy = "admin";

        // Act
        var recipe = Recipe.Create(name, code, description, targetMachineId, createdBy);

        // Assert
        recipe.Should().NotBeNull();
        recipe.Name.Should().Be(name);
        recipe.Code.Should().Be(code.ToUpperInvariant());
        recipe.Description.Should().Be(description);
        recipe.TargetMachineId.Should().Be(targetMachineId);
        recipe.CreatedBy.Should().Be(createdBy);
        recipe.IsActive.Should().BeTrue();
        recipe.IsApproved.Should().BeFalse();
        recipe.Version.Should().Be(1);
        recipe.Id.Should().NotBeEmpty();
        recipe.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        recipe.TemperatureTolerance.Should().Be(1.0m);
        recipe.EstimatedCycleTimeMinutes.Should().Be(45);
        recipe.Steps.Should().BeEmpty();
    }

    [Fact]
    public void Create_WithValidData_ShouldRaiseDomainEvent()
    {
        // Arrange
        var name = "Dark Chocolate Tempering";
        var code = "DC-001";
        var description = "Premium dark chocolate tempering recipe";
        var targetMachineId = Guid.NewGuid();
        var createdBy = "admin";

        // Act
        var recipe = Recipe.Create(name, code, description, targetMachineId, createdBy);

        // Assert
        recipe.DomainEvents.Should().HaveCount(1);
        recipe.DomainEvents.First().Should().BeOfType<RecipeCreatedEvent>();
    }

    [Fact]
    public void Create_WithEmptyName_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "";
        var code = "DC-001";
        var description = "Premium dark chocolate tempering recipe";
        var targetMachineId = Guid.NewGuid();
        var createdBy = "admin";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Recipe.Create(name, code, description, targetMachineId, createdBy));
        
        exception.Message.Should().Contain("Recipe name must not be empty");
        exception.ParamName.Should().Be("name");
    }

    [Fact]
    public void Create_WithWhitespaceOnlyName_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "   ";
        var code = "DC-001";
        var description = "Premium dark chocolate tempering recipe";
        var targetMachineId = Guid.NewGuid();
        var createdBy = "admin";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Recipe.Create(name, code, description, targetMachineId, createdBy));
        
        exception.Message.Should().Contain("Recipe name must not be empty");
        exception.ParamName.Should().Be("name");
    }

    [Fact]
    public void Create_WithNullName_ShouldThrowArgumentException()
    {
        // Arrange
        string name = null!;
        var code = "DC-001";
        var description = "Premium dark chocolate tempering recipe";
        var targetMachineId = Guid.NewGuid();
        var createdBy = "admin";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Recipe.Create(name, code, description, targetMachineId, createdBy));
        
        exception.Message.Should().Contain("Recipe name must not be empty");
        exception.ParamName.Should().Be("name");
    }

    [Fact]
    public void Create_WithNameExceeding100Characters_ShouldThrowArgumentException()
    {
        // Arrange
        var name = new string('A', 101); // 101 characters
        var code = "DC-001";
        var description = "Premium dark chocolate tempering recipe";
        var targetMachineId = Guid.NewGuid();
        var createdBy = "admin";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Recipe.Create(name, code, description, targetMachineId, createdBy));
        
        exception.Message.Should().Contain("Recipe name cannot exceed 100 characters");
        exception.ParamName.Should().Be("name");
    }

    [Fact]
    public void Create_WithEmptyCode_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "Dark Chocolate Tempering";
        var code = "";
        var description = "Premium dark chocolate tempering recipe";
        var targetMachineId = Guid.NewGuid();
        var createdBy = "admin";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Recipe.Create(name, code, description, targetMachineId, createdBy));
        
        exception.Message.Should().Contain("Recipe code must not be empty");
        exception.ParamName.Should().Be("code");
    }

    [Fact]
    public void Create_WithCodeExceeding20Characters_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "Dark Chocolate Tempering";
        var code = new string('A', 21); // 21 characters
        var description = "Premium dark chocolate tempering recipe";
        var targetMachineId = Guid.NewGuid();
        var createdBy = "admin";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Recipe.Create(name, code, description, targetMachineId, createdBy));
        
        exception.Message.Should().Contain("Recipe code cannot exceed 20 characters");
        exception.ParamName.Should().Be("code");
    }

    [Fact]
    public void Create_WithDescriptionExceeding500Characters_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "Dark Chocolate Tempering";
        var code = "DC-001";
        var description = new string('A', 501); // 501 characters
        var targetMachineId = Guid.NewGuid();
        var createdBy = "admin";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Recipe.Create(name, code, description, targetMachineId, createdBy));
        
        exception.Message.Should().Contain("Recipe description cannot exceed 500 characters");
        exception.ParamName.Should().Be("description");
    }

    [Fact]
    public void Create_WithEmptyCreatedBy_ShouldThrowArgumentException()
    {
        // Arrange
        var name = "Dark Chocolate Tempering";
        var code = "DC-001";
        var description = "Premium dark chocolate tempering recipe";
        var targetMachineId = Guid.NewGuid();
        var createdBy = "";

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => 
            Recipe.Create(name, code, description, targetMachineId, createdBy));
        
        exception.Message.Should().Contain("Created by must not be empty");
        exception.ParamName.Should().Be("createdBy");
    }

    [Fact]
    public void Create_WithInputsContainingWhitespace_ShouldTrimInputs()
    {
        // Arrange
        var name = "  Dark Chocolate Tempering  ";
        var code = "  dc-001  ";
        var description = "  Premium dark chocolate tempering recipe  ";
        var targetMachineId = Guid.NewGuid();
        var createdBy = "  admin  ";

        // Act
        var recipe = Recipe.Create(name, code, description, targetMachineId, createdBy);

        // Assert
        recipe.Name.Should().Be("Dark Chocolate Tempering");
        recipe.Code.Should().Be("DC-001");
        recipe.Description.Should().Be("Premium dark chocolate tempering recipe");
        recipe.CreatedBy.Should().Be("admin");
    }

    [Fact]
    public void Create_WithNullDescription_ShouldSetToEmptyString()
    {
        // Arrange
        var name = "Dark Chocolate Tempering";
        var code = "DC-001";
        string? description = null;
        var targetMachineId = Guid.NewGuid();
        var createdBy = "admin";

        // Act
        var recipe = Recipe.Create(name, code, description, targetMachineId, createdBy);

        // Assert
        recipe.Description.Should().Be("");
    }

    #endregion

    #region Update Methods Tests

    [Fact]
    public void SetName_WithValidName_ShouldUpdateNameSuccessfully()
    {
        // Arrange
        var recipe = CreateValidRecipe();
        var newName = "Updated Recipe Name";

        // Act
        recipe.SetName(newName);

        // Assert
        recipe.Name.Should().Be(newName);
        recipe.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void SetName_WithNameContainingWhitespace_ShouldTrimAndUpdate()
    {
        // Arrange
        var recipe = CreateValidRecipe();
        var newName = "  Updated Recipe Name  ";

        // Act
        recipe.SetName(newName);

        // Assert
        recipe.Name.Should().Be("Updated Recipe Name");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void SetName_WithInvalidName_ShouldThrowArgumentException(string invalidName)
    {
        // Arrange
        var recipe = CreateValidRecipe();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => recipe.SetName(invalidName));
        exception.Message.Should().Contain("Recipe name cannot be empty");
        exception.ParamName.Should().Be("name");
    }

    [Fact]
    public void SetName_WithNullName_ShouldThrowArgumentException()
    {
        // Arrange
        var recipe = CreateValidRecipe();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => recipe.SetName(null!));
        exception.Message.Should().Contain("Recipe name cannot be empty");
        exception.ParamName.Should().Be("name");
    }

    [Fact]
    public void SetDescription_WithValidDescription_ShouldUpdateDescriptionSuccessfully()
    {
        // Arrange
        var recipe = CreateValidRecipe();
        var newDescription = "Updated recipe description";

        // Act
        recipe.SetDescription(newDescription);

        // Assert
        recipe.Description.Should().Be(newDescription);
        recipe.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void SetDescription_WithNullDescription_ShouldSetToEmptyString()
    {
        // Arrange
        var recipe = CreateValidRecipe();

        // Act
        recipe.SetDescription(null);

        // Assert
        recipe.Description.Should().Be("");
    }

    [Fact]
    public void SetTargetMachine_WithValidMachineId_ShouldUpdateTargetMachine()
    {
        // Arrange
        var recipe = CreateValidRecipe();
        var newMachineId = Guid.NewGuid();

        // Act
        recipe.SetTargetMachine(newMachineId);

        // Assert
        recipe.TargetMachineId.Should().Be(newMachineId);
        recipe.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void SetTargetMachine_WithEmptyMachineId_ShouldThrowArgumentException()
    {
        // Arrange
        var recipe = CreateValidRecipe();

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => recipe.SetTargetMachine(Guid.Empty));
        exception.Message.Should().Contain("Machine ID cannot be empty");
        exception.ParamName.Should().Be("machineId");
    }

    #endregion

    #region Recipe Steps Tests

    [Fact]
    public void AddStep_WithValidData_ShouldAddStepSuccessfully()
    {
        // Arrange
        var recipe = CreateValidRecipe();
        var stepNumber = 1;
        var description = "Heat chocolate to target temperature";
        var durationMinutes = 15;
        var targetTemperature = 45.0m;

        // Act
        recipe.AddStep(stepNumber, description, durationMinutes, targetTemperature);

        // Assert
        recipe.Steps.Should().HaveCount(1);
        var step = recipe.Steps.First();
        step.StepNumber.Should().Be(stepNumber);
        step.Description.Should().Be(description);
        step.DurationMinutes.Should().Be(durationMinutes);
        step.TargetTemperature.Should().Be(targetTemperature);
        recipe.EstimatedCycleTimeMinutes.Should().Be(durationMinutes);
    }

    [Fact]
    public void AddStep_WithMachineId_ShouldAddStepWithMachineConnection()
    {
        // Arrange
        var recipe = CreateValidRecipe();
        var stepNumber = 1;
        var description = "Heat chocolate to target temperature";
        var durationMinutes = 15;
        var targetTemperature = 45.0m;
        var machineId = Guid.NewGuid();

        // Act
        recipe.AddStep(stepNumber, description, durationMinutes, targetTemperature, machineId);

        // Assert
        recipe.Steps.Should().HaveCount(1);
        var step = recipe.Steps.First();
        step.MachineId.Should().Be(machineId);
        recipe.TargetMachineId.Should().Be(machineId); // Should update target machine for step 1
    }

    [Fact]
    public void AddStep_FirstStepWithoutMachine_ShouldUseTargetMachine()
    {
        // Arrange
        var recipe = CreateValidRecipe();
        var stepNumber = 1;
        var description = "Heat chocolate to target temperature";
        var durationMinutes = 15;

        // Act
        recipe.AddStep(stepNumber, description, durationMinutes);

        // Assert
        recipe.Steps.Should().HaveCount(1);
        var step = recipe.Steps.First();
        step.MachineId.Should().BeNull(); // Machine ID is optional for steps
    }

    [Fact]
    public void AddStep_FirstStepWithEmptyTargetMachine_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var recipe = Recipe.Create("Test Recipe", "TR-001", "Test", Guid.Empty, "admin");
        var stepNumber = 1;
        var description = "Heat chocolate to target temperature";
        var durationMinutes = 15;

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() =>
            recipe.AddStep(stepNumber, description, durationMinutes));

        exception.Message.Should().Contain("First step must be connected to a machine");
    }

    [Fact]
    public void AddStep_DuplicateStepNumber_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var recipe = CreateValidRecipe();
        recipe.AddStep(1, "First step", 10);

        // Act & Assert
        var exception = Assert.Throws<InvalidOperationException>(() =>
            recipe.AddStep(1, "Duplicate step", 15));

        exception.Message.Should().Contain("Step 1 already exists");
    }

    [Fact]
    public void AddStep_MultipleSteps_ShouldUpdateEstimatedCycleTime()
    {
        // Arrange
        var recipe = CreateValidRecipe();

        // Act
        recipe.AddStep(1, "Heat chocolate", 15);
        recipe.AddStep(2, "Cool chocolate", 20);
        recipe.AddStep(3, "Pour chocolate", 10);

        // Assert
        recipe.Steps.Should().HaveCount(3);
        recipe.EstimatedCycleTimeMinutes.Should().Be(45); // 15 + 20 + 10
    }

    [Fact]
    public void AddStep_ShouldRaiseDomainEvent()
    {
        // Arrange
        var recipe = CreateValidRecipe();
        recipe.ClearDomainEvents(); // Clear creation event

        // Act
        recipe.AddStep(1, "Heat chocolate", 15, 45.0m);

        // Assert
        recipe.DomainEvents.Should().HaveCount(1);
        recipe.DomainEvents.First().Should().BeOfType<RecipeStepAddedEvent>();
    }

    #endregion

    #region Activation Tests

    [Fact]
    public void Activate_WhenRecipeIsInactive_ShouldActivateRecipe()
    {
        // Arrange
        var recipe = CreateValidRecipe();
        recipe.Deactivate();

        // Act
        recipe.Activate();

        // Assert
        recipe.IsActive.Should().BeTrue();
        recipe.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void Deactivate_WhenRecipeIsActive_ShouldDeactivateRecipe()
    {
        // Arrange
        var recipe = CreateValidRecipe();

        // Act
        recipe.Deactivate();

        // Assert
        recipe.IsActive.Should().BeFalse();
        recipe.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    #endregion

    #region Approval Tests

    [Fact]
    public void Approve_WithValidData_ShouldApproveRecipe()
    {
        // Arrange
        var recipe = CreateValidRecipe();
        var approvedBy = "supervisor";

        // Act
        recipe.Approve(approvedBy);

        // Assert
        recipe.IsApproved.Should().BeTrue();
        recipe.ApprovedBy.Should().Be(approvedBy);
        recipe.ApprovedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        recipe.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void RevokeApproval_WhenRecipeIsApproved_ShouldRevokeApproval()
    {
        // Arrange
        var recipe = CreateValidRecipe();
        recipe.Approve("supervisor");

        // Act
        recipe.RevokeApproval();

        // Assert
        recipe.IsApproved.Should().BeFalse();
        recipe.ApprovedBy.Should().BeNull();
        recipe.ApprovedAt.Should().BeNull();
        recipe.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    #endregion

    #region Temperature Parameter Tests

    [Fact]
    public void SetTemperatures_WithValidTemperatures_ShouldUpdateTemperatures()
    {
        // Arrange
        var recipe = CreateValidRecipe();
        var heatingTemp = 50.0m;
        var coolingTemp = 28.0m;
        var pouringTemp = 32.0m;

        // Act
        recipe.SetTemperatures(heatingTemp, coolingTemp, pouringTemp);

        // Assert
        recipe.HeatingTemperature.Should().Be(heatingTemp);
        recipe.CoolingTemperature.Should().Be(coolingTemp);
        recipe.PouringTemperature.Should().Be(pouringTemp);
        recipe.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void SetTemperatureTolerance_WithValidTolerance_ShouldUpdateTolerance()
    {
        // Arrange
        var recipe = CreateValidRecipe();
        var tolerance = 2.0m;

        // Act
        recipe.SetTemperatureTolerance(tolerance);

        // Assert
        recipe.TemperatureTolerance.Should().Be(tolerance);
        recipe.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public void SetEstimatedCycleTime_WithValidTime_ShouldUpdateCycleTime()
    {
        // Arrange
        var recipe = CreateValidRecipe();
        var cycleTime = 60;

        // Act
        recipe.SetEstimatedCycleTime(cycleTime);

        // Assert
        recipe.EstimatedCycleTimeMinutes.Should().Be(cycleTime);
        recipe.LastModifiedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    #endregion

    #region Helper Methods

    /// <summary>
    /// Creates a valid recipe instance for testing.
    /// </summary>
    private static Recipe CreateValidRecipe()
    {
        return Recipe.Create(
            "Test Recipe",
            "TR-001",
            "Test recipe description",
            Guid.NewGuid(),
            "admin"
        );
    }

    #endregion
}
