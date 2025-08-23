using NexusCore.Domain.Companies.Entities;
using NexusCore.Query.QueriesModel.Branch;
using System.Linq.Expressions;

namespace NexusCore.Query.Projections;

/// <summary>
/// Provides projection expressions for converting Branch entities to query models.
/// </summary>
internal static class BranchProjection
{
    /// <summary>
    /// Returns an expression that projects a Branch entity to a BranchQueryModel.
    /// </summary>
    /// <returns>Expression to convert Branch to BranchQueryModel.</returns>
    internal static Expression<Func<Branch, BranchQueryModel>> ToQueryModel()
    {
        return branch => new BranchQueryModel(
            branch.Id,
            branch.Name,
            branch.Address,
            branch.PhoneNumber,
            branch.Email,
            branch.IsActive,
            branch.CompanyRef,
            branch.CreatedDate
        );
    }
}
