using NexusCore.Domain.Common;

namespace NexusCore.Domain.Companies.Events;

/// <summary>
/// Event raised when a company is activated.
/// </summary>
public sealed class CompanyActivatedEvent : DomainEvent
{
    /// <summary>
    /// The name of the company that was activated.
    /// </summary>
    public string CompanyName { get; }

    /// <summary>
    /// The reason for activation (if provided).
    /// </summary>
    public string? Reason { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CompanyActivatedEvent"/> class.
    /// </summary>
    /// <param name="companyId">The ID of the activated company.</param>
    /// <param name="companyName">The name of the company.</param>
    /// <param name="reason">The reason for activation.</param>
    public CompanyActivatedEvent(
        Guid companyId,
        string companyName,
        string? reason = null)
        : base(companyId, "Company")
    {
        CompanyName = companyName ?? throw new ArgumentNullException(nameof(companyName));
        Reason = reason;
    }
}

