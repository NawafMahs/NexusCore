using System.Text.Json.Serialization;

namespace NexusCore.Dashboard.API.Models;

[method: JsonConstructor]
public sealed class ApiErrorResponse(string message)
{
    public string ErrorMessage { get; } = message;
    public override string ToString() => ErrorMessage;
}
