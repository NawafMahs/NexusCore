using NexusCore.Core.SharedKernel;

namespace NexusCore.Domain.Machines.Entities;

/// <summary>
/// Represents a type of machine output.
/// </summary>
public class OutputType : BaseEntity
{
    private readonly List<MachineOutput> _outputs = new();

    /// <summary>
    /// Gets or sets the name of the output type.
    /// </summary>
    public string Name { get; set; } = default!;

    /// <summary>
    /// Gets or sets the description of the output type.
    /// </summary>
    public string Description { get; set; } = default!;

    /// <summary>
    /// Gets or sets the category of the output type.
    /// </summary>
    public string Category { get; set; } = default!;

    /// <summary>
    /// Gets the outputs of this type.
    /// </summary>
    public ICollection<MachineOutput> Outputs => _outputs.AsReadOnly();

    /// <summary>
    /// Protected constructor for ORM.
    /// </summary>
    protected OutputType() { }

    /// <summary>
    /// Creates a new output type.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="description">The description.</param>
    /// <param name="category">The category.</param>
    public OutputType(string name, string description, string category)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        Category = category ?? throw new ArgumentNullException(nameof(category));
    }

    /// <summary>
    /// Adds an output to this type.
    /// </summary>
    /// <param name="output">The output to add.</param>
    public void AddOutput(MachineOutput output)
    {
        if (output == null)
            throw new ArgumentNullException(nameof(output));
            
        if (output.OutputTypeRef != Id)
            throw new ArgumentException("Output belongs to a different type.");
            
        if (!_outputs.Contains(output))
            _outputs.Add(output);
    }

    /// <summary>
    /// Removes an output from this type.
    /// </summary>
    /// <param name="output">The output to remove.</param>
    /// <returns>Whether the output was removed.</returns>
    public bool RemoveOutput(MachineOutput output)
    {
        if (output == null)
            throw new ArgumentNullException(nameof(output));
            
        return _outputs.Remove(output);
    }
}