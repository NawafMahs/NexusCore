using NexusCore.Domain.Common;

namespace NexusCore.Domain.Companies.Events;

/// <summary>
/// Event raised when a company is deactivated.
/// </summary>
public sealed class CompanyDeactivatedEvent : DomainEvent
{
    /// <summary>
    /// The name of the company that was deactivated.
    /// </summary>
    public string CompanyName { get; }

    /// <summary>
    /// The reason for deactivation.
    /// </summary>
    public string Reason { get; }

    /// <summary>
    /// Who deactivated the company.
    /// </summary>
    public string DeactivatedBy { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CompanyDeactivatedEvent"/> class.
    /// </summary>
    /// <param name="companyId">The ID of the deactivated company.</param>
    /// <param name="companyName">The name of the company.</param>
    /// <param name="reason">The reason for deactivation.</param>
    /// <param name="deactivatedBy">Who deactivated the company.</param>
    public CompanyDeactivatedEvent(
        Guid companyId,
        string companyName,
        string reason,
        string deactivatedBy)
        : base(companyId, "Company")
    {
        CompanyName = companyName ?? throw new ArgumentNullException(nameof(companyName));
        Reason = reason ?? throw new ArgumentNullException(nameof(reason));
        DeactivatedBy = deactivatedBy ?? throw new ArgumentNullException(nameof(deactivatedBy));
    }
}

