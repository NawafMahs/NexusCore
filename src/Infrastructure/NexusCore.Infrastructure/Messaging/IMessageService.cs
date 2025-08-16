using System;
using System.Threading.Tasks;

namespace NexusCore.Infrastructure.Messaging
{
    /// <summary>
    /// Interface for message services that can publish and subscribe to messages.
    /// </summary>
    public interface IMessageService : IDisposable
    {
        /// <summary>
        /// Publishes a message to the specified topic.
        /// </summary>
        /// <typeparam name="T">The type of the message.</typeparam>
        /// <param name="topic">The topic to publish to.</param>
        /// <param name="message">The message to publish.</param>
        /// <param name="routingKey">Optional routing key for message routing.</param>
        Task PublishAsync<T>(string topic, T message, string routingKey = "") where T : class;
        
        /// <summary>
        /// Subscribes to a topic to receive messages.
        /// </summary>
        /// <typeparam name="T">The expected message type.</typeparam>
        /// <param name="topic">The topic to subscribe to.</param>
        /// <param name="handler">The handler to process received messages.</param>
        /// <param name="routingKey">Optional routing key for message filtering.</param>
        Task SubscribeAsync<T>(string topic, Func<T, Task> handler, string routingKey = "#") where T : class;
        
        /// <summary>
        /// Initializes the message service.
        /// </summary>
        Task InitializeAsync();
    }
}

