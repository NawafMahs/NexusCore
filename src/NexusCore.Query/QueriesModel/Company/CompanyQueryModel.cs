using NexusCore.Query.Abstractions;

namespace NexusCore.Query.QueriesModel.Company;

/// <summary>
/// Represents the company data returned by company queries.
/// </summary>
/// <param name="Id">Unique identifier of the company.</param>
/// <param name="Name">Company name.</param>
/// <param name="Address">Company address.</param>
/// <param name="PhoneNumber">Company phone number.</param>
/// <param name="Email">Company email.</param>
/// <param name="IsActive">Whether the company is active.</param>
/// <param name="CreatedAt">Date when the company was created.</param>
/// <param name="BranchCount">Number of branches this company has.</param>
public record CompanyQueryModel(
    Guid Id,
    string Name,
    string Address,
    string PhoneNumber,
    string Email,
    bool IsActive,
    DateTime CreatedAt,
    int BranchCount = 0
) : IQueryModel<Guid>;
