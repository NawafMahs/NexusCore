namespace NexusCore.Core.SharedKernel;

public class ValidationError
{
    public string Identifier { get; set; } = default!;
    public string ErrorMessage { get; set; } = default!;
    public string ErrorCode { get; set; } = default!;
    public ValidationSeverity Severity { get; set; }
    public ValidationError() { }

    public ValidationError(string identifier,
                           string errorMessage,
                           string errorCode,
                           ValidationSeverity severity)
    {
        Identifier = identifier;
        ErrorMessage = errorMessage;
        ErrorCode = errorCode;
        Severity = severity;
    }
}