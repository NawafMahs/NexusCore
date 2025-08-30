using System;
using Microsoft.EntityFrameworkCore;
using NexusCore.Domain.Machines.Entities;
using NexusCore.Domain.Machines.ValueObjects;
using NexusCore.Domain.Sensors.Entities;
using NexusCore.Infrastructure.Data;

namespace ReferenceTest
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Testing references...");
            
            // Test MachineStatus reference
            var status = MachineStatus.Offline;
            Console.WriteLine($"Machine status: {status.Name}");
            
            // Test SensorReading reference
            Console.WriteLine($"SensorReading type: {typeof(SensorReading).FullName}");
            
            // Test NexusCoreDbContext reference
            Console.WriteLine($"NexusCoreDbContext type: {typeof(NexusCoreDbContext).FullName}");
            
            Console.WriteLine("All references are working!");
        }
    }
}













