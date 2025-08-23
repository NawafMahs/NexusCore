using MediatR;
using NexusCore.Application.Machines.Responses;
using NexusCore.Core.SharedKernel;

namespace NexusCore.Application.Machines.Commands.RegisterMachine;
 

public sealed record RegisterMachineCommand : IRequest<Result<RegisterMachineResponse>>
{
    public string Name { get; set; } = default!;
    public string SerialNumber { get; set; } = default!;
    public string ModelNumber { get; set; } = default!;
    public DateOnly ManufactureDate { get; set; }
    public decimal Power { get; set; }
    public decimal Voltage { get; set; }
    public decimal Frequency { get; set; }
    public string Address { get; set; } = default!;
    public Guid BranchId { get; set; }

    //public MTIConnectionType ConnectionType { get; init; }


    //public string? Host { get; init; }


    //public int? Port { get; init; }

    //public string? SerialPort { get; init; }


    //public int? BaudRate { get; init; }


    //public MTIParity? Parity { get; init; }

    //public MTIStopBits? StopBits { get; init; }


    //public int? DataBits { get; init; }


    //public int? TimeoutMs { get; init; }


    //public int? RetryCount { get; init; }


    //public byte? SlaveId { get; init; }


    //public string? MachineName { get; init; }


    //public string? Description { get; init; }


    //public string? Location { get; init; }


    //public string? RegisteredBy { get; init; }
}

