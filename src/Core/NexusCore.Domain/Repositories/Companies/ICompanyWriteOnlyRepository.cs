using NexusCore.Domain.Companies.Entities;
using NexusCore.Domain.Repositories.Base;

namespace NexusCore.Domain.Repositories.Companies;

/// <summary>
/// Repository interface for write-only company operations.
/// </summary>
public interface ICompanyWriteOnlyRepository : IWriteOnlyRepository<Company, Guid>
{
    /// <summary>
    /// Updates the company name.
    /// </summary>
    /// <param name="id">Company ID.</param>
    /// <param name="name">New company name.</param>
    Task UpdateNameAsync(Guid id, string name);
    
    /// <summary>
    /// Updates the company address.
    /// </summary>
    /// <param name="id">Company ID.</param>
    /// <param name="address">New company address.</param>
    Task UpdateAddressAsync(Guid id, string address);
    
    /// <summary>
    /// Updates the company phone number.
    /// </summary>
    /// <param name="id">Company ID.</param>
    /// <param name="phoneNumber">New company phone number.</param>
    Task UpdatePhoneNumberAsync(Guid id, string phoneNumber);
    
    /// <summary>
    /// Updates the company email.
    /// </summary>
    /// <param name="id">Company ID.</param>
    /// <param name="email">New company email.</param>
    Task UpdateEmailAsync(Guid id, string email);
    
    /// <summary>
    /// Updates the company active status.
    /// </summary>
    /// <param name="id">Company ID.</param>
    /// <param name="isActive">New active status.</param>
    Task IsActiveAsync(Guid id, bool isActive);
}
