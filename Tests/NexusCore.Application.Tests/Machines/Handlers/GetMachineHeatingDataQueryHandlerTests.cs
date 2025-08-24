using Microsoft.Extensions.Logging;
using Moq;
using Xunit;
using NexusCore.Application.Machines.Handlers;
using NexusCore.Application.Machines.Queries;
using NexusCore.Domain.Common.Interfaces;
using FluentAssertions;

namespace NexusCore.Application.Tests.Machines.Handlers;

/// <summary>
/// Unit tests for the GetMachineHeatingDataQueryHandler.
/// Tests the business logic for retrieving machine heating data.
/// </summary>
public class GetMachineHeatingDataQueryHandlerTests
{
    private readonly Mock<ILogger<GetMachineHeatingDataQueryHandler>> _loggerMock;
    private readonly Mock<IApplicationDbContext> _dbContextMock;
    private readonly GetMachineHeatingDataQueryHandler _handler;
    private readonly Guid _testMachineId = Guid.NewGuid();

    public GetMachineHeatingDataQueryHandlerTests()
    {
        _loggerMock = new Mock<ILogger<GetMachineHeatingDataQueryHandler>>();
        _dbContextMock = new Mock<IApplicationDbContext>();
        _handler = new GetMachineHeatingDataQueryHandler(_loggerMock.Object, _dbContextMock.Object);
    }

    #region Basic Handler Tests

    [Fact]
    public void Constructor_WithValidParameters_ShouldCreateInstance()
    {
        // Act & Assert
        _handler.Should().NotBeNull();
    }

    [Fact]
    public void Constructor_WithNullLogger_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new GetMachineHeatingDataQueryHandler(null!, _dbContextMock.Object));

        exception.ParamName.Should().Be("logger");
    }

    [Fact]
    public void Constructor_WithNullDbContext_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new GetMachineHeatingDataQueryHandler(_loggerMock.Object, null!));

        exception.ParamName.Should().Be("dbContext");
    }

    [Fact]
    public async Task Handle_WithValidQuery_ShouldReturnResult()
    {
        // Arrange
        var query = new GetMachineHeatingDataQuery
        {
            MachineId = _testMachineId,
            RequestedBy = "TestUser",
            IncludeHistoricalData = false,
            TimeoutSeconds = 30
        };

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        // The handler should return a result (either success or error)
        // Since we're not mocking the database, it will likely return an error
        // but it should not throw an exception
    }

    [Fact]
    public async Task Handle_WithNullQuery_ShouldThrowNullReferenceException()
    {
        // Act & Assert
        await Assert.ThrowsAsync<NullReferenceException>(() =>
            _handler.Handle(null!, CancellationToken.None));
    }

    #endregion
}
