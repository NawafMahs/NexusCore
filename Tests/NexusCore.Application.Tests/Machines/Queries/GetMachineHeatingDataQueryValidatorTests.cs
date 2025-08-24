using Xunit;
using FluentValidation;
using FluentAssertions;
using NexusCore.Application.Machines.Queries;

namespace NexusCore.Application.Tests.Machines.Queries;

/// <summary>
/// Unit tests for the GetMachineHeatingDataQueryValidator.
/// Tests all validation rules for the heating data query.
/// </summary>
public class GetMachineHeatingDataQueryValidatorTests
{
    private readonly GetMachineHeatingDataQueryValidator _validator;

    public GetMachineHeatingDataQueryValidatorTests()
    {
        _validator = new GetMachineHeatingDataQueryValidator();
    }

    #region MachineId Validation Tests

    [Fact]
    public void Validate_WithValidMachineId_ShouldNotHaveValidationError()
    {
        // Arrange
        var query = new GetMachineHeatingDataQuery
        {
            MachineId = Guid.NewGuid(),
            RequestedBy = "TestUser"
        };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().NotContain(e => e.PropertyName == nameof(query.MachineId));
    }

    [Fact]
    public void Validate_WithEmptyMachineId_ShouldHaveValidationError()
    {
        // Arrange
        var query = new GetMachineHeatingDataQuery
        {
            MachineId = Guid.Empty,
            RequestedBy = "TestUser"
        };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(query.MachineId) &&
                                           e.ErrorMessage == "Machine ID is required.");
    }

    #endregion

    #region Basic Validation Tests

    [Fact]
    public void Validate_WithValidQuery_ShouldPass()
    {
        // Arrange
        var query = new GetMachineHeatingDataQuery
        {
            MachineId = Guid.NewGuid(),
            RequestedBy = "TestUser",
            HistoricalDataHours = 24,
            TimeoutSeconds = 30
        };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Fact]
    public void Validate_WithInvalidQuery_ShouldFail()
    {
        // Arrange
        var query = new GetMachineHeatingDataQuery
        {
            MachineId = Guid.Empty,
            RequestedBy = "",
            HistoricalDataHours = 0,
            TimeoutSeconds = 0
        };

        // Act
        var result = _validator.Validate(query);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCountGreaterThan(0);
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("ValidUser", true)]
    [InlineData("A", true)]
    public void Validate_RequestedBy_ShouldValidateCorrectly(string requestedBy, bool shouldBeValid)
    {
        // Arrange
        var query = new GetMachineHeatingDataQuery
        {
            MachineId = Guid.NewGuid(),
            RequestedBy = requestedBy
        };

        // Act
        var result = _validator.Validate(query);

        // Assert
        if (shouldBeValid)
        {
            result.Errors.Should().NotContain(e => e.PropertyName == nameof(query.RequestedBy));
        }
        else
        {
            result.Errors.Should().Contain(e => e.PropertyName == nameof(query.RequestedBy));
        }
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(24, true)]
    [InlineData(168, true)]
    [InlineData(0, false)]
    [InlineData(169, false)]
    public void Validate_HistoricalDataHours_ShouldValidateCorrectly(int hours, bool shouldBeValid)
    {
        // Arrange
        var query = new GetMachineHeatingDataQuery
        {
            MachineId = Guid.NewGuid(),
            RequestedBy = "TestUser",
            HistoricalDataHours = hours
        };

        // Act
        var result = _validator.Validate(query);

        // Assert
        if (shouldBeValid)
        {
            result.Errors.Should().NotContain(e => e.PropertyName == nameof(query.HistoricalDataHours));
        }
        else
        {
            result.Errors.Should().Contain(e => e.PropertyName == nameof(query.HistoricalDataHours));
        }
    }

    [Theory]
    [InlineData(1, true)]
    [InlineData(30, true)]
    [InlineData(300, true)]
    [InlineData(0, false)]
    [InlineData(301, false)]
    public void Validate_TimeoutSeconds_ShouldValidateCorrectly(int timeout, bool shouldBeValid)
    {
        // Arrange
        var query = new GetMachineHeatingDataQuery
        {
            MachineId = Guid.NewGuid(),
            RequestedBy = "TestUser",
            TimeoutSeconds = timeout
        };

        // Act
        var result = _validator.Validate(query);

        // Assert
        if (shouldBeValid)
        {
            result.Errors.Should().NotContain(e => e.PropertyName == nameof(query.TimeoutSeconds));
        }
        else
        {
            result.Errors.Should().Contain(e => e.PropertyName == nameof(query.TimeoutSeconds));
        }
    }

    #endregion
}
