using NexusCore.Domain.Common;

namespace NexusCore.Domain.Common.Exceptions;

/// <summary>
/// Exception thrown when domain validation fails with multiple errors.
/// </summary>
public sealed class DomainValidationException : DomainException
{
    /// <summary>
    /// The entity being validated.
    /// </summary>
    public string EntityType { get; }

    /// <summary>
    /// The validation errors.
    /// </summary>
    public List<ValidationError> Errors { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="DomainValidationException"/> class.
    /// </summary>
    /// <param name="entityType">The type of entity being validated.</param>
    /// <param name="errors">The validation errors.</param>
    public DomainValidationException(string entityType, IEnumerable<ValidationError> errors)
        : base(
            GetMessage(entityType, errors),
            "DOMAIN_VALIDATION_FAILED")
    {
        EntityType = entityType ?? throw new ArgumentNullException(nameof(entityType));
        Errors = errors?.ToList() ?? throw new ArgumentNullException(nameof(errors));
        
        if (!Errors.Any())
        {
            throw new ArgumentException("At least one validation error must be provided.", nameof(errors));
        }
        
        WithDetail("EntityType", entityType)
            .WithDetail("ErrorCount", Errors.Count);
        
        // Add first few errors to details
        var topErrors = Errors.Take(3).Select(e => $"{e.PropertyName}: {e.ErrorMessage}");
        WithDetail("Errors", string.Join("; ", topErrors));
    }

    /// <summary>
    /// Initializes a new instance with a single error.
    /// </summary>
    /// <param name="entityType">The type of entity being validated.</param>
    /// <param name="propertyName">The property that failed validation.</param>
    /// <param name="errorMessage">The error message.</param>
    public DomainValidationException(string entityType, string propertyName, string errorMessage)
        : this(entityType, new[] { new ValidationError(propertyName, errorMessage) })
    {
    }

    private static string GetMessage(string entityType, IEnumerable<ValidationError> errors)
    {
        var errorList = errors.ToList();
        var errorCount = errorList.Count;
        
        if (errorCount == 1)
        {
            var error = errorList.First();
            return $"Validation failed for {entityType}. {error.PropertyName}: {error.ErrorMessage}";
        }
        
        return $"Validation failed for {entityType} with {errorCount} error(s). " +
               $"First error: {errorList.First().PropertyName}: {errorList.First().ErrorMessage}";
    }

    /// <summary>
    /// Creates a validation exception builder.
    /// </summary>
    /// <param name="entityType">The entity type being validated.</param>
    /// <returns>A new validation builder.</returns>
    public static ValidationBuilder For(string entityType)
    {
        return new ValidationBuilder(entityType);
    }

    /// <summary>
    /// Builder for creating validation exceptions.
    /// </summary>
    public class ValidationBuilder
    {
        private readonly string _entityType;
        private readonly List<ValidationError> _errors = new();

        internal ValidationBuilder(string entityType)
        {
            _entityType = entityType;
        }

        /// <summary>
        /// Adds a validation error.
        /// </summary>
        /// <param name="propertyName">The property name.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <returns>The builder for fluent configuration.</returns>
        public ValidationBuilder AddError(string propertyName, string errorMessage)
        {
            _errors.Add(new ValidationError(propertyName, errorMessage));
            return this;
        }

        /// <summary>
        /// Adds a validation error with error code.
        /// </summary>
        /// <param name="propertyName">The property name.</param>
        /// <param name="errorMessage">The error message.</param>
        /// <param name="errorCode">The error code.</param>
        /// <returns>The builder for fluent configuration.</returns>
        public ValidationBuilder AddError(string propertyName, string errorMessage, string errorCode)
        {
            _errors.Add(new ValidationError(propertyName, errorMessage, errorCode));
            return this;
        }

        /// <summary>
        /// Throws the exception if there are any errors.
        /// </summary>
        public void ThrowIfAny()
        {
            if (_errors.Any())
            {
                throw new DomainValidationException(_entityType, _errors);
            }
        }

        /// <summary>
        /// Builds the exception if there are errors, otherwise returns null.
        /// </summary>
        /// <returns>The exception or null.</returns>
        public DomainValidationException? BuildIfAny()
        {
            return _errors.Any() ? new DomainValidationException(_entityType, _errors) : null;
        }
    }
}

/// <summary>
/// Represents a single validation error.
/// </summary>
public sealed class ValidationError
{
    /// <summary>
    /// The property that failed validation.
    /// </summary>
    public string PropertyName { get; }

    /// <summary>
    /// The error message.
    /// </summary>
    public string ErrorMessage { get; }

    /// <summary>
    /// An optional error code.
    /// </summary>
    public string? ErrorCode { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidationError"/> class.
    /// </summary>
    /// <param name="propertyName">The property name.</param>
    /// <param name="errorMessage">The error message.</param>
    /// <param name="errorCode">The optional error code.</param>
    public ValidationError(string propertyName, string errorMessage, string? errorCode = null)
    {
        PropertyName = propertyName ?? throw new ArgumentNullException(nameof(propertyName));
        ErrorMessage = errorMessage ?? throw new ArgumentNullException(nameof(errorMessage));
        ErrorCode = errorCode;
    }
}

