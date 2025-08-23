using NexusCore.Domain.Companies.Entities;
using NexusCore.Query.QueriesModel.Company;
using System.Linq.Expressions;

namespace NexusCore.Query.Projections;

/// <summary>
/// Provides projection expressions for converting Company entities to query models.
/// </summary>
internal static class CompanyProjection
{
    /// <summary>
    /// Returns an expression that projects a Company entity to a CompanyQueryModel.
    /// </summary>
    /// <returns>Expression to convert Company to CompanyQueryModel.</returns>
    internal static Expression<Func<Company, CompanyQueryModel>> ToQueryModel()
    {
        return company => new CompanyQueryModel(
            company.Id,
            company.Name,
            company.Address,
            company.PhoneNumber,
            company.Email,
            company.IsActive,
            company.CreatedAt,
            company.Branches.Count
        );
    }
}
