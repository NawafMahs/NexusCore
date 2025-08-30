namespace NexusCore.Utilities;

public static class Resources
{
    // For display strings
    public static class StatusText
    {
        public const string ON = "ON";
        public const string OFF = "OFF";
        public const string RUNNING = "Running";
        public const string STOPPED = "Stopped";
    }

    // Generic success messages for all CRUD operations
    public static class SuccessMessages
    {
        // Generic CRUD operations
        public const string Created = "Entity created successfully";
        public const string Updated = "Entity updated successfully";
        public const string Deleted = "Entity deleted successfully";
        public const string Retrieved = "Entity retrieved successfully";
        public const string RetrievedMultiple = "Entities retrieved successfully";
        
        // Connection operations
        public const string Connected = "Connection established successfully";
        public const string Disconnected = "Connection terminated successfully";
        
        // Approval operations
        public const string Approved = "Entity approved successfully";
        public const string Sent = "Entity sent successfully";
        
        // Partial updates
        public const string PartialUpdated = "Entity partially updated successfully";
        
        // Telemetry operations
        public const string DataReceived = "Data received successfully";
        public const string DataProcessed = "Data processed successfully";
        
        // General operations
        public const string OperationCompleted = "Operation completed successfully";
        public const string ChangesSaved = "Changes saved successfully";
        public const string StatusChanged = "Status changed successfully";
    }

    // Error messages for common failures
    public static class ErrorMessages
    {
        public const string EntityNotFound = "Entity not found";
        public const string ValidationFailed = "Validation failed";
        public const string OperationFailed = "Operation failed";
        public const string ConnectionFailed = "Connection failed";
        public const string TimeoutOccurred = "Operation timed out";
        public const string DuplicateEntity = "Entity already exists";
        public const string InvalidData = "Invalid data provided";
        public const string Unauthorized = "Unauthorized access";
        public const string Forbidden = "Access forbidden";
    }
}
