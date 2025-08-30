namespace NexusCore.Infrastructure.Messaging.RabbitMQ
{
    /// <summary>
    /// Configuration options for RabbitMQ.
    /// </summary>
    public class RabbitMQOptions
    {
        /// <summary>
        /// Gets or sets the hostname.
        /// </summary>
        public string HostName { get; set; } = "localhost";

        /// <summary>
        /// Gets or sets the port number.
        /// </summary>
        public int Port { get; set; } = 5672;

        /// <summary>
        /// Gets or sets the username.
        /// </summary>
        public string UserName { get; set; } = "guest";

        /// <summary>
        /// Gets or sets the password.
        /// </summary>
        public string Password { get; set; } = "guest";

        /// <summary>
        /// Gets or sets the virtual host.
        /// </summary>
        public string VirtualHost { get; set; } = "/";

        /// <summary>
        /// Gets or sets the connection timeout in seconds.
        /// </summary>
        public int ConnectionTimeoutSeconds { get; set; } = 30;

        /// <summary>
        /// Gets or sets whether to automatically reconnect.
        /// </summary>
        public bool AutomaticRecoveryEnabled { get; set; } = true;

        /// <summary>
        /// Gets or sets whether RabbitMQ is enabled.
        /// </summary>
        public bool Enabled { get; set; } = true;

        /// <summary>
        /// Gets or sets the network recovery interval in seconds.
        /// </summary>
        public int NetworkRecoveryIntervalSeconds { get; set; } = 10;

        /// <summary>
        /// Gets or sets the maximum retries for operations.
        /// </summary>
        public int MaxRetries { get; set; } = 3;

        /// <summary>
        /// Gets or sets the retry interval in seconds.
        /// </summary>
        public int RetryIntervalSeconds { get; set; } = 2;
    }
}

