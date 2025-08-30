﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NexusCore.Domain.Recipes.Entities;
using NexusCore.Domain.Repositories.Base;

namespace NexusCore.Domain.Repositories.Recipes;

/// <summary>
/// Read-only repository interface for Recipe entities.
/// </summary>
public interface IRecipeReadOnlyRepository : IReadOnlyRepository<Recipe, Guid>
{
    /// <summary>
    /// Checks if a recipe exists with the given code for a specific machine.
    /// </summary>
    /// <param name="machineRef">The machine reference.</param>
    /// <param name="code">The recipe code.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if a recipe exists with the given code.</returns>
    Task<bool> ExistsByCodeAsync(Guid machineRef, string code, CancellationToken cancellationToken = default);


    /// <summary>
    /// Gets all recipes for a specific machine.
    /// </summary>
    /// <param name="machineRef">The machine reference.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>List of recipes for the machine.</returns>
    Task<List<Recipe>> GetByMachineAsync(Guid machineRef, CancellationToken cancellationToken = default);
}
