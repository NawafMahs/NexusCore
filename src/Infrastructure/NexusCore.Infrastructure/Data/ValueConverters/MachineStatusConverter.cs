using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NexusCore.Domain.Machines.ValueObjects;

namespace NexusCore.Infrastructure.Data.ValueConverters
{
    /// <summary>
    /// Converts MachineStatus to string and back for database storage
    /// </summary>
    public class MachineStatusConverter : ValueConverter<MachineStatus, string>
    {
        public MachineStatusConverter() 
            : base(
                v => v.Name,
                v => MachineStatus.FromName(v))
        {
        }
    }
}













