namespace NexusCore.Core.SharedKernel;

public interface IResult
{
    ResultStatus Status { get; }
    IEnumerable<string> Errors { get; }
    List<ValidationError> ValidationErrors { get; }
    Type ValueType { get; }
    bool IsSuccess { get; }
    object GetValue();
}
