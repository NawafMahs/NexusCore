namespace NexusCore.Query.QueriesModel.Machine;

/// <summary>
/// Represents the query parameters for retrieving machines with filtering, searching,
/// paging, and sorting options.
/// </summary>
/// <param name="PageNumber">The page number for pagination (starts from 1).</param>
/// <param name="PageSize">The number of items per page for pagination.</param>
/// <param name="IsActive">Filter by active status (null = all machines).</param>
/// <param name="Status">Filter by machine status.</param>
/// <param name="SearchTerm">Search term for machine name or ID.</param>
/// <param name="ConnectionType">Filter by connection type (e.g., serial, network, etc.).</param>
/// <param name="Location">Filter by machine location.</param>
/// <param name="OrderBy">The property to order the results by (e.g., CreatedAt, MachineName, LastConnectedAt).</param>
/// <param name="OrderAscending">Order direction: true for ascending, false for descending.</param>
public record MachineQueryModel(
    int PageNumber = 1,
    int PageSize = 20,
    bool? IsActive = null,
    string? Status = null,
    string? SearchTerm = null,
    int? ConnectionType = null,
    string? Location = null,
    string OrderBy = "CreatedAt",
    bool OrderAscending = false
);
