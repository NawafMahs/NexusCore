using NexusCore.Query.Abstractions;

namespace NexusCore.Query.QueriesModel.Branch;

/// <summary>
/// Represents the branch data returned by branch queries.
/// </summary>
/// <param name="Id">Unique identifier of the branch.</param>
/// <param name="Name">Branch name.</param>
/// <param name="Address">Branch address.</param>
/// <param name="PhoneNumber">Branch phone number.</param>
/// <param name="Email">Branch email.</param>
/// <param name="IsActive">Whether the branch is active.</param>
/// <param name="CompanyId">ID of the company this branch belongs to.</param>
/// <param name="CreatedDate">Date when the branch was created.</param>
public record BranchQueryModel(
    Guid Id,
    string Name,
    string Address,
    string PhoneNumber,
    string Email,
    bool IsActive,
    Guid CompanyId,
    DateTime CreatedDate
) : IQueryModel<Guid>;
