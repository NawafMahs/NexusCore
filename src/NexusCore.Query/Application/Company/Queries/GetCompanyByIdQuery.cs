using MediatR;
using NexusCore.Core.SharedKernel;
using NexusCore.Query.QueriesModel.Company;

namespace NexusCore.Query.Application.Company.Queries;

/// <summary>
/// Query to retrieve a specific company by its ID.
/// </summary>
/// <param name="Id">The ID of the company to retrieve.</param>
public record GetCompanyByIdQuery(Guid Id) : IRequest<Result<CompanyQueryModel>>;
