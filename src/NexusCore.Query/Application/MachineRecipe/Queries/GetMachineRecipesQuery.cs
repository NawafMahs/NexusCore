using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.QueriesModel.MachineRecipe;

namespace NexusCore.Query.Application.MachineRecipe.Queries;

/// <summary>
/// Query to get machine recipes with optional filtering and pagination.
/// </summary>
public sealed class GetMachineRecipesQuery : IRequest<Result<PaginatedList<MachineRecipeQueryModel>>>
{
    /// <summary>
    /// Gets or sets the page number.
    /// </summary>
    public int PageNumber { get; set; } = 1;

    /// <summary>
    /// Gets or sets the page size.
    /// </summary>
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// Gets or sets whether to return only active machine recipes.
    /// </summary>
    public bool ActiveOnly { get; set; } = false;

    /// <summary>
    /// Gets or sets the list of machine serial numbers to filter by.
    /// If null or empty, all machines will be included.
    /// </summary>
    public IEnumerable<string>? MachineSerialNumbers { get; set; }

    /// <summary>
    /// Gets or sets the search term.
    /// </summary>
    public string? SearchTerm { get; set; }
}
