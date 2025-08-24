namespace NexusCore.Dashboard.API.Models;

/// <summary>
/// Request model for updating a single string property value.
/// </summary>
public class UpdateValueRequest
{
    /// <summary>
    /// Gets or sets the new value.
    /// </summary>
    public string Value { get; set; } = string.Empty;
}

/// <summary>
/// Request model for updating a single boolean property value.
/// </summary>
public class UpdateBoolValueRequest
{
    /// <summary>
    /// Gets or sets the new boolean value.
    /// </summary>
    public bool Value { get; set; }
}
