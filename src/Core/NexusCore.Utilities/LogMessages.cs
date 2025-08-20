namespace NexusCore.Utilities;

/// <summary>
/// Centralized log messages for the NexusCore application.
/// Provides consistent, clean, and maintainable logging messages.
/// </summary>
public static class LogMessages
{
    #region Machine Operations

    /// <summary>
    /// Machine connection and disconnection messages
    /// </summary>
    public static class MachineConnection
    {
        public const string Connecting = "Connecting to machine {MachineId}";
        public const string Connected = "Successfully connected to machine {MachineId}";
        public const string ConnectionFailed = "Failed to connect to machine {MachineId}";
        public const string Disconnecting = "Disconnecting from machine {MachineId}";
        public const string Disconnected = "Successfully disconnected from machine {MachineId}";
        public const string DisconnectionFailed = "Failed to disconnect from machine {MachineId}";
        public const string ConnectionLost = "Connection lost to machine {MachineId}";
        public const string Reconnecting = "Attempting to reconnect to machine {MachineId}";
    }

    /// <summary>
    /// Machine command messages
    /// </summary>
    public static class MachineCommands
    {
        public const string SendingCommand = "Sending {CommandType} command to machine {MachineId}";
        public const string CommandSent = "Successfully sent {CommandType} command to machine {MachineId}";
        public const string CommandFailed = "Failed to send {CommandType} command to machine {MachineId}";
        public const string CommandReceived = "Received {CommandType} command from machine {MachineId}";
        public const string CommandProcessed = "Successfully processed {CommandType} command from machine {MachineId}";
        public const string CommandProcessingFailed = "Failed to process {CommandType} command from machine {MachineId}";
    }

    /// <summary>
    /// Machine response messages
    /// </summary>
    public static class MachineResponses
    {
        public const string ResponseReceived = "Received response from machine {MachineId} on routing key {RoutingKey}";
        public const string ResponseProcessing = "Processing response for machine {MachineId}";
        public const string ResponseProcessed = "Successfully processed and acknowledged response from machine {MachineId}";
        public const string ResponseProcessingFailed = "Failed to process response from machine {MachineId}";
        public const string ResponseTimeout = "Timeout waiting for response from machine {MachineId}";
        public const string NoResponseReceived = "No response received from machine {MachineId}";
    }

    /// <summary>
    /// Machine telemetry messages
    /// </summary>
    public static class MachineTelemetry
    {
        public const string TelemetryReceived = "Received telemetry data from machine {MachineId}";
        public const string TelemetryProcessed = "Successfully processed telemetry from machine {MachineId}";
        public const string TelemetryProcessingFailed = "Failed to process telemetry from machine {MachineId}";
        public const string TelemetryStored = "Telemetry data stored for machine {MachineId}";
        public const string TelemetryStorageFailed = "Failed to store telemetry data for machine {MachineId}";
    }

    #endregion



    #region RabbitMQ Operations

    /// <summary>
    /// RabbitMQ connection messages
    /// </summary>
    public static class RabbitMQConnection
    {
        public const string Connecting = "Connecting to RabbitMQ";
        public const string Connected = "Successfully connected to RabbitMQ";
        public const string ConnectionFailed = "Failed to connect to RabbitMQ";
        public const string ConnectionLost = "RabbitMQ connection lost";
        public const string Reconnecting = "Attempting to reconnect to RabbitMQ";
        public const string Disconnecting = "Disconnecting from RabbitMQ";
        public const string Disconnected = "Successfully disconnected from RabbitMQ";
    }

    /// <summary>
    /// RabbitMQ channel messages
    /// </summary>
    public static class RabbitMQChannel
    {
        public const string ChannelCreating = "Creating RabbitMQ channel";
        public const string ChannelCreated = "Successfully created RabbitMQ channel";
        public const string ChannelCreationFailed = "Failed to create RabbitMQ channel";
        public const string ChannelClosed = "RabbitMQ channel closed";
        public const string ChannelReopening = "Reopening RabbitMQ channel";
    }

    /// <summary>
    /// RabbitMQ queue messages
    /// </summary>
    public static class RabbitMQQueue
    {
        public const string QueueDeclaring = "Declaring queue {QueueName}";
        public const string QueueDeclared = "Successfully declared queue {QueueName}";
        public const string QueueDeclarationFailed = "Failed to declare queue {QueueName}";
        public const string QueueBinding = "Binding queue {QueueName} to exchange {ExchangeName} with routing key {RoutingKey}";
        public const string QueueBound = "Successfully bound queue {QueueName} to exchange {ExchangeName}";
        public const string QueueBindingFailed = "Failed to bind queue {QueueName} to exchange {ExchangeName}";
        public const string QueueExists = "Queue {QueueName} exists with {MessageCount} messages and {ConsumerCount} consumers";
        public const string QueueNotFound = "Queue {QueueName} not found";
    }

    /// <summary>
    /// RabbitMQ consumer messages
    /// </summary>
    public static class RabbitMQConsumer
    {
        public const string ConsumerSettingUp = "Setting up {ConsumerType} consumer for machine {MachineId} on queue {QueueName}";
        public const string ConsumerSetup = "Successfully set up {ConsumerType} consumer for machine {MachineId} on queue {QueueName}";
        public const string ConsumerSetupFailed = "Failed to set up {ConsumerType} consumer for machine {MachineId}";
        public const string ConsumerRemoving = "Removing {ConsumerType} consumer for machine {MachineId}";
        public const string ConsumerRemoved = "Successfully removed {ConsumerType} consumer for machine {MachineId}";
        public const string ConsumerNotFound = "{ConsumerType} consumer not found for machine {MachineId}";
        public const string ConsumerAlreadyExists = "Consumer already exists for machine {MachineId}, removing old one first";
        public const string ConsumerVerification = "Consumer verification: Queue {QueueName} now has {ConsumerCount} consumers";
        public const string ConsumerStatus = "Consumer status for machine {MachineId}: {Status}";
    }

    /// <summary>
    /// RabbitMQ message publishing messages
    /// </summary>
    public static class RabbitMQPublishing
    {
        public const string MessagePublishing = "Publishing message to {Target} for machine {MachineId}";
        public const string MessagePublished = "Successfully published message to {Target} for machine {MachineId}";
        public const string MessagePublishingFailed = "Failed to publish message to {Target} for machine {MachineId}";
        public const string MessageReceived = "Received message from {Source} for machine {MachineId}";
        public const string MessageAcknowledged = "Message acknowledged for machine {MachineId}";
        public const string MessageRejected = "Message rejected and requeued for machine {MachineId}";
    }

    #endregion

    #region API Operations

    /// <summary>
    /// API controller messages
    /// </summary>
    public static class APIController
    {
        public const string RequestReceived = "API request received: {Method} {Endpoint} for machine {MachineId}";
        public const string RequestProcessing = "Processing API request for machine {MachineId}";
        public const string RequestCompleted = "API request completed successfully for machine {MachineId}";
        public const string RequestFailed = "API request failed for machine {MachineId}";
        public const string ValidationFailed = "Request validation failed for machine {MachineId}";
        public const string AuthorizationFailed = "Authorization failed for machine {MachineId}";
        public const string ResourceNotFound = "Resource not found for machine {MachineId}";
        public const string InternalServerError = "Internal server error occurred for machine {MachineId}";
    }

    /// <summary>
    /// API response messages
    /// </summary>
    public static class APIResponse
    {
        public const string Success = "Operation completed successfully";
        public const string Created = "Resource created successfully";
        public const string Updated = "Resource updated successfully";
        public const string Deleted = "Resource deleted successfully";
        public const string NotFound = "Resource not found";
        public const string BadRequest = "Bad request";
        public const string Unauthorized = "Unauthorized access";
        public const string Forbidden = "Access forbidden";
        public const string Conflict = "Resource conflict";
        public const string Timeout = "Request timeout";
        public const string InternalError = "Internal server error";
    }

    #endregion

    #region Database Operations

    /// <summary>
    /// Database operation messages
    /// </summary>
    public static class Database
    {
        public const string ConnectionEstablished = "Database connection established";
        public const string ConnectionFailed = "Database connection failed";
        public const string QueryExecuting = "Executing database query: {QueryType}";
        public const string QueryExecuted = "Database query executed successfully: {QueryType}";
        public const string QueryFailed = "Database query failed: {QueryType}";
        public const string TransactionStarted = "Database transaction started";
        public const string TransactionCommitted = "Database transaction committed";
        public const string TransactionRolledBack = "Database transaction rolled back";
        public const string DataSaved = "Data saved successfully to database";
        public const string DataRetrieved = "Data retrieved successfully from database";
        public const string DataNotFound = "Data not found in database";
    }

    #endregion

    #region Validation and Error Handling

    /// <summary>
    /// Validation messages
    /// </summary>
    public static class Validation
    {
        public const string ValidationPassed = "Validation passed for {EntityType} {EntityId}";
        public const string ValidationFailed = "Validation failed for {EntityType} {EntityId}";
        public const string RequiredFieldMissing = "Required field {FieldName} is missing";
        public const string InvalidFormat = "Invalid format for field {FieldName}";
        public const string ValueOutOfRange = "Value for field {FieldName} is out of range";
        public const string DuplicateValue = "Duplicate value for field {FieldName}";
        public const string InvalidReference = "Invalid reference for {ReferenceType} {ReferenceId}";
    }

    /// <summary>
    /// Error handling messages
    /// </summary>
    public static class ErrorHandling
    {
        public const string ErrorOccurred = "An error occurred: {ErrorMessage}";
        public const string ErrorLogged = "Error logged with ID {ErrorId}";
        public const string ErrorRecovered = "Error recovered successfully";
        public const string ErrorUnrecoverable = "Unrecoverable error occurred";
        public const string RetryAttempt = "Retry attempt {AttemptNumber} of {MaxAttempts}";
        public const string MaxRetriesExceeded = "Maximum retry attempts exceeded";
        public const string FallbackExecuted = "Fallback operation executed";
    }

    #endregion

    #region System and Health

    /// <summary>
    /// System health and monitoring messages
    /// </summary>
    public static class SystemHealth
    {
        public const string HealthCheckStarted = "Health check started";
        public const string HealthCheckPassed = "Health check passed";
        public const string HealthCheckFailed = "Health check failed";
        public const string ServiceStarting = "Service {ServiceName} starting";
        public const string ServiceStarted = "Service {ServiceName} started successfully";
        public const string ServiceStopping = "Service {ServiceName} stopping";
        public const string ServiceStopped = "Service {ServiceName} stopped successfully";
        public const string ServiceFailed = "Service {ServiceName} failed";
        public const string ResourceUsage = "Resource usage: CPU {CpuUsage}%, Memory {MemoryUsage}MB";
    }

    /// <summary>
    /// Performance monitoring messages
    /// </summary>
    public static class Performance
    {
        public const string OperationStarted = "Operation {OperationName} started";
        public const string OperationCompleted = "Operation {OperationName} completed in {Duration}ms";
        public const string OperationSlow = "Operation {OperationName} is slow: {Duration}ms";
        public const string PerformanceWarning = "Performance warning: {WarningMessage}";
        public const string PerformanceCritical = "Critical performance issue: {IssueMessage}";
    }

    #endregion

    #region General Operations

    /// <summary>
    /// General operation messages
    /// </summary>
    public static class General
    {
        public const string OperationStarted = "Operation started: {OperationName}";
        public const string OperationCompleted = "Operation completed: {OperationName}";
        public const string OperationFailed = "Operation failed: {OperationName}";
        public const string ProcessingStarted = "Processing started for {EntityType} {EntityId}";
        public const string ProcessingCompleted = "Processing completed for {EntityType} {EntityId}";
        public const string ProcessingFailed = "Processing failed for {EntityType} {EntityId}";
        public const string StatusChanged = "Status changed from {OldStatus} to {NewStatus} for {EntityType} {EntityId}";
        public const string ConfigurationLoaded = "Configuration loaded successfully";
        public const string ConfigurationFailed = "Failed to load configuration";
    }

    #endregion

    #region Application Layer

    /// <summary>
    /// Application layer operation messages
    /// </summary>
    public static class Application
    {
        public const string QueryStarted = "Starting query {QueryName}";
        public const string QueryCompleted = "Query {QueryName} completed in {ElapsedMilliseconds}ms";
        public const string QuerySlow = "Slow query {QueryName} completed in {ElapsedMilliseconds}ms";
        public const string QueryFailed = "Query {QueryName} failed after {ElapsedMilliseconds}ms";
        public const string CommandStarted = "Starting command {CommandName}";
        public const string CommandCompleted = "Command {CommandName} completed in {ElapsedMilliseconds}ms";
        public const string CommandFailed = "Command {CommandName} failed after {ElapsedMilliseconds}ms";
        public const string RequestStarted = "Starting request {RequestName}";
        public const string RequestCompleted = "Request {RequestName} completed in {ElapsedMilliseconds}ms";
        public const string RequestSlow = "Slow request {RequestName} completed in {ElapsedMilliseconds}ms";
        public const string RequestFailed = "Request {RequestName} failed after {ElapsedMilliseconds}ms";
    }

    /// <summary>
    /// Machine registration and management messages
    /// </summary>
    public static class MachineRegistration
    {
        public const string RegistrationStarted = "Starting machine registration: {MachineId}";
        public const string NewMachineCreated = "Created new machine: {MachineId}";
        public const string ExistingMachineUpdated = "Updated existing machine: {MachineId}";
        public const string RegistrationCompleted = "Machine registered successfully: {MachineId} - ID: {Id}";
        public const string RegistrationFailed = "Failed to register machine: {MachineId}";
        public const string ConnectionStarted = "Starting connection to machine: {MachineId} via {ConnectionType}";
        public const string ConnectionCompleted = "Successfully connected to machine: {MachineId} via {ConnectionType}";
        public const string ConnectionFailed = "Failed to connect to machine: {MachineId}";
        public const string ConnectionWarning = "Failed to connect to machine: {MachineId}: {Error}";
        public const string DisconnectionStarted = "Starting disconnection from machine: {MachineId}";
        public const string DisconnectionCompleted = "Successfully disconnected from machine: {MachineId}";
        public const string DisconnectionFailed = "Failed to disconnect from machine: {MachineId}";
        public const string ConnectionTimeout = "Machine {MachineId} connection timed out";
        public const string HealthCheckError = "Error during health check";
        public const string DisposalError = "Error disconnecting machine {MachineId} during disposal";
    }

    /// <summary>
    /// Recipe management messages
    /// </summary>
    public static class RecipeManagement
    {
        public const string RecipeRequested = "Recipe requested from machine {MachineId}";
        public const string RecipeReceived = "Recipe response received from machine {MachineId}";
        public const string RecipeProcessed = "Successfully processed {Count} recipes from machine {MachineId}";
        public const string RecipeProcessingFailed = "Failed to process recipe response from machine {MachineId}";
        public const string RecipeSent = "Recipe sent to machine {MachineId}";
        public const string RecipeSendingFailed = "Failed to send recipe to machine {MachineId}";
        public const string RecipeTimeout = "Timeout waiting for recipe response from machine {MachineId}";
        public const string NoRecipesFound = "No recipes found for machine {MachineId}";
        public const string RecipeCreated = "Created new recipe {RecipeId} - {RecipeName} with code {RecipeCode}";
        public const string RecipeCreationFailed = "Failed to create recipe with code {RecipeCode}";
        public const string RecipeSentToMachine = "Sent recipe {RecipeId} - {RecipeName} to machine {MachineId} by {InitiatedBy}";
        public const string RecipeSendingToMachineFailed = "Failed to send recipe {RecipeId} to machine {MachineId}";
        public const string RecipeRetrieved = "Retrieved {Count} recipes";
        public const string RecipeRetrievalFailed = "Failed to retrieve recipes";
        public const string RecipeRetrievedById = "Retrieved recipe {RecipeId} - {RecipeName}";
        public const string RecipeRetrievalByIdFailed = "Failed to retrieve recipe {RecipeId}";
        public const string RecipeRetrievedForMachine = "Retrieved {Count} recipes for machine {MachineId}";
        public const string RecipeRetrievalForMachineFailed = "Failed to retrieve recipes for machine {MachineId}";
        public const string RecipeUpdated = "Updated recipe {RecipeId} - {RecipeName}";
        public const string RecipeUpdateFailed = "Failed to update recipe {RecipeId}";
        public const string RecipeDeleted = "Deleted recipe {RecipeId} - {RecipeName}";
        public const string RecipeDeletionFailed = "Failed to delete recipe {RecipeId}";
        public const string RecipeApproved = "Approved recipe {RecipeId} - {RecipeName} by {ApprovedBy}";
        public const string RecipeApprovalFailed = "Failed to approve recipe {RecipeId}";
        public const string RecipeCloned = "Cloned recipe {OriginalRecipeId} to new recipe {ClonedRecipeId} - {ClonedRecipeName}";
        public const string RecipeCloningFailed = "Failed to clone recipe {RecipeId}";
        public const string RecipeRequestForMachine = "Recipe request for machine: {MachineId}";
        public const string MachineConnectionCheckFailed = "Failed to check machine connection status: {MachineId} - {Error}";
        public const string MachineNotConnected = "Machine not connected via RabbitMQ: {MachineId} - Status: {Status}";
        public const string MachineConnectionVerified = "Machine RabbitMQ connection verified: {MachineId}";
        public const string RecipesRetrievedForConnectedMachine = "Retrieved {Count} recipes for connected machine: {MachineId}";
        public const string TestRecipeRequest = "Test recipe request for machine: {MachineId}";
        public const string TestRecipeSent = "Test recipe sent successfully to machine: {MachineId}";
        public const string TestRecipeSendingFailed = "Failed to send test recipe to machine: {MachineId}";
        public const string RecipeSendRequest = "Recipe send request {RecipeId} to machine: {MachineId} by: {InitiatedBy}";
        public const string RecipeSentSuccessfully = "Recipe {RecipeId} sent successfully to machine: {MachineId}";
        public const string RecipeSendingWarning = "Failed to send recipe {RecipeId} to machine: {MachineId} - {Error}";
        public const string RecipeSendingError = "Error sending recipe {RecipeId} to machine: {MachineId}";
        public const string RabbitMQConnectionCheck = "Checking RabbitMQ connection for recipe - Machine: {MachineId}";
        public const string MachinePingFailed = "Failed to ping machine: {MachineId} - {Error}";
        public const string MachineNotResponding = "Machine not responding to ping: {MachineId} - {Error}";
        public const string RabbitMQConnectionVerified = "RabbitMQ connection verified successfully for machine: {MachineId} - Response: {ResponseTime}ms";
        public const string RabbitMQConnectionCheckFailed = "Error checking RabbitMQ connection for recipe - Machine: {MachineId}";
    }

    /// <summary>
    /// MTI (Machine to Interface) messages
    /// </summary>
    public static class MTI
    {
        public const string ConnectionStarted = "Starting RabbitMQ-First connection process for machine: {MachineId}";
        public const string RabbitMQConnectionCreationFailed = "Failed to create RabbitMQ connection for machine: {MachineId} - {Error}";
        public const string RabbitMQConnectionCreated = "RabbitMQ connection created for machine: {MachineId}";
        public const string HandshakeFailed = "Failed to handshake with machine: {MachineId} - {Error}";
        public const string MachineResponseVerified = "Machine response verified via RabbitMQ: {MachineId}";
        public const string AllQueuesCreated = "Created and bound all queues for machine {MachineId}";
        public const string MachineAddedToRegistrationQueue = "Machine {MachineId} added to registration queue";
        public const string UnexpectedConnectionError = "Unexpected error in RabbitMQ-First connection process for machine: {MachineId}";
        public const string DisconnectionDuringErrorFailed = "Failed to disconnect RabbitMQ during error handling for machine: {MachineId}";
        public const string AutomaticRegistration = "Automatic machine registration: {MachineId}";
        public const string AutomaticRegistrationCompleted = "Machine automatically registered: {MachineId} - ID: {Id}";
        public const string AutomaticRegistrationFailed = "Failed to automatically register machine: {MachineId} - {Error}";
    }

    /// <summary>
    /// Telemetry and monitoring messages
    /// </summary>
    public static class Telemetry
    {
        public const string MachineNotFound = "Machine with serial number {SerialNumber} not found";
        public const string StateTransitionFailed = "Could not transition machine to idle state";
        public const string UnknownMachineStatus = "Unknown machine status: {Status}";
        public const string MachineStatusChanged = "Machine {MachineId} status changed from {OldStatus} to {NewStatus}";
        public const string MachineStatusUpdated = "Machine {MachineId} status updated to {NewStatus}";
        public const string TelemetryProcessingFailed = "Error processing telemetry from machine {MachineId}";
        public const string SensorNotFound = "Sensor {SensorName} not found on machine {MachineId}";
        public const string TelemetryProcessed = "Processed telemetry from machine {MachineId} with {SensorCount} sensor readings";
    }

    /// <summary>
    /// Machine messaging service messages
    /// </summary>
    public static class MachineMessaging
    {
        public const string ServiceInitialized = "Machine messaging service initialized";
        public const string CommandSent = "Command {CommandType} sent to machine {MachineId}";
        public const string CommandAcknowledged = "Command {CommandType} acknowledged by machine {MachineId}";
        public const string CommandTimeout = "Command {CommandType} timeout for machine {MachineId}";
        public const string CommandFailed = "Command {CommandType} failed for machine {MachineId}";
        public const string CommandCallbackError = "Error in command acknowledgment callback";
        public const string TelemetryPublished = "Telemetry published for machine {MachineId} with status {Status}";
        public const string CommandAckPublished = "Command acknowledgment published for machine {MachineId}, command {CommandId}, success: {Success}";
        public const string TelemetryReceived = "Telemetry received from machine {MachineId} with status {Status}";
        public const string CommandAckReceived = "Command acknowledgment received from machine {MachineId}, command {CommandId}, success: {Success}";
    }

    /// <summary>
    /// Recipe response handling messages
    /// </summary>
    public static class RecipeResponseHandling
    {
        public const string ResponseHandlerCreated = "Recipe response handler created for machine {MachineId}";
        public const string ResponseProcessing = "Processing recipe response from machine {MachineId}";
        public const string ResponseConverted = "Successfully converted {Count} recipes to dashboard format for machine {MachineId}";
        public const string ResponseConversionFailed = "Failed to convert recipe response for machine {MachineId}";
        public const string ResponseValidationFailed = "Recipe response validation failed for machine {MachineId}";
        public const string ResponseProcessingStarted = "Processing machine recipe response: {Response}";
        public const string ResponseProcessedWithNewFormat = "Successfully processed machine recipe response with {Count} recipes using new format";
        public const string ResponseProcessedWithFallbackFormat = "Successfully processed machine recipe response with {Count} recipes using fallback format";
        public const string ResponseDeserializationFailed = "Failed to deserialize as MachineRecipeResponse, trying alternative format";
        public const string ResponseFallbackDeserializationFailed = "Failed to deserialize as List<RecipeDto>";
        public const string ResponseProcessingError = "Error processing machine recipe response";
        public const string ResponseMessageInfo = "Message (AR): {MessageAr}, Message (EN): {MessageEn}";
    }

    #endregion

    #region Infrastructure Layer

    /// <summary>
    /// Infrastructure operation messages
    /// </summary>
    public static class Infrastructure
    {
        public const string ServiceDisposed = "Service disposed";
        public const string DisposalError = "Error disposing service";
        public const string HealthCheckWarning = "Service health check warning";
        public const string HealthCheckError = "Service health check error";
    }

    #endregion
}
