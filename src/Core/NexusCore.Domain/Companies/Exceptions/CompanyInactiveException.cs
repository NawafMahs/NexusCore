using NexusCore.Domain.Common;

namespace NexusCore.Domain.Companies.Exceptions;

/// <summary>
/// Exception thrown when an operation is attempted on an inactive company.
/// </summary>
public sealed class CompanyInactiveException : DomainException
{
    /// <summary>
    /// The ID of the inactive company.
    /// </summary>
    public Guid CompanyId { get; }

    /// <summary>
    /// The name of the company.
    /// </summary>
    public string CompanyName { get; }

    /// <summary>
    /// The operation that was attempted.
    /// </summary>
    public string AttemptedOperation { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CompanyInactiveException"/> class.
    /// </summary>
    /// <param name="companyId">The company ID.</param>
    /// <param name="companyName">The company name.</param>
    /// <param name="attemptedOperation">The operation that was attempted.</param>
    public CompanyInactiveException(
        Guid companyId, 
        string companyName, 
        string attemptedOperation)
        : base(
            $"Cannot perform operation '{attemptedOperation}' on inactive company '{companyName}'.",
            "COMPANY_INACTIVE")
    {
        CompanyId = companyId;
        CompanyName = companyName ?? throw new ArgumentNullException(nameof(companyName));
        AttemptedOperation = attemptedOperation ?? throw new ArgumentNullException(nameof(attemptedOperation));
        
        WithDetail("CompanyId", companyId)
            .WithDetail("CompanyName", companyName)
            .WithDetail("Operation", attemptedOperation);
    }
}


