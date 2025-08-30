namespace NexusCore.Query.QueriesModel.MachineTelemetry;

/// <summary>
/// Represents the query parameters for retrieving machine telemetry with filtering, searching,
/// paging, and sorting options.
/// </summary>
/// <param name="PageNumber">The page number for pagination (starts from 1).</param>
/// <param name="PageSize">The number of items per page for pagination.</param>
/// <param name="IsActive">Filter by active status (null = all telemetry records).</param>
/// <param name="MachineId">Filter by machine ID.</param>
/// <param name="StartDate">Filter by start date.</param>
/// <param name="EndDate">Filter by end date.</param>
/// <param name="SearchTerm">Search term for telemetry description or sensor type.</param>
/// <param name="OrderBy">The property to order the results by (e.g., Timestamp, MachineId, SensorType).</param>
/// <param name="OrderAscending">Order direction: true for ascending, false for descending.</param>
public record MachineTelemetryQueryModel(
    int PageNumber = 1,
    int PageSize = 20,
    bool? IsActive = null,
    string? MachineId = null,
    DateTime? StartDate = null,
    DateTime? EndDate = null,
    string? SearchTerm = null,
    string OrderBy = "Timestamp",
    bool OrderAscending = false
);
