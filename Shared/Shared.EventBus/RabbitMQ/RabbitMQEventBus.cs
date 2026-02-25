using System.Text;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Shared.EventBus.Abstractions;

namespace Shared.EventBus.RabbitMQ;

public class RabbitMQEventBus : IEventBus
{
    private readonly RabbitMQConnection _connection;
    private readonly IServiceProvider _serviceProvider;
    private readonly IModel _channel;
    private readonly ILogger<RabbitMQEventBus> _logger;
    private const string ExchangeName = "nike.franchise.events";
    private const string DeadLetterExchangeName = "nike.franchise.events.dlx";
    private const int MaxRetryAttempts = 3;

    public RabbitMQEventBus(
        RabbitMQConnection connection,
        IServiceProvider serviceProvider,
        ILogger<RabbitMQEventBus> logger)
    {
        _connection = connection;
        _serviceProvider = serviceProvider;
        _logger = logger;
        _channel = _connection.CreateModel();

        // Declare main exchange
        _channel.ExchangeDeclare(
            exchange: ExchangeName,
            type: ExchangeType.Topic,
            durable: true);

        // Declare Dead Letter Exchange
        _channel.ExchangeDeclare(
            exchange: DeadLetterExchangeName,
            type: ExchangeType.Direct,
            durable: true);
    }

    public Task PublishAsync(IntegrationEvent @event)
    {
        var routingKey = @event.GetType().Name;
        var message = JsonSerializer.Serialize(
            value: @event,
            inputType: @event.GetType(),
            options: new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
        var body = Encoding.UTF8.GetBytes(message);

        var properties = _channel.CreateBasicProperties();
        properties.Persistent = true; // Make message persistent
        properties.DeliveryMode = 2;

        try
        {
            _channel.BasicPublish(
                exchange: ExchangeName,
                routingKey: routingKey,
                basicProperties: properties,
                body: body);

            _logger.LogInformation(
                "Published event {EventType} with ID {EventId}",
                @event.GetType().Name,
                @event.EventId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Failed to publish event {EventType} with ID {EventId}",
                @event.GetType().Name,
                @event.EventId);
            throw;
        }

        return Task.CompletedTask;
    }

    public void Subscribe<T, TH>()
        where T : IntegrationEvent
        where TH : IIntegrationEventHandler<T>
    {
        var eventName = typeof(T).Name;
        var queueName = $"{eventName}.queue";
        var deadLetterQueueName = $"{eventName}.dlq";

        // Setup Dead Letter Queue
        _channel.QueueDeclare(
            queue: deadLetterQueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        _channel.QueueBind(
            queue: deadLetterQueueName,
            exchange: DeadLetterExchangeName,
            routingKey: eventName);

        // Setup main queue with DLX configuration
        var queueArguments = new Dictionary<string, object>
        {
            { "x-dead-letter-exchange", DeadLetterExchangeName },
            { "x-dead-letter-routing-key", eventName }
        };

        _channel.QueueDeclare(
            queue: queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: queueArguments);

        _channel.QueueBind(
            queue: queueName,
            exchange: ExchangeName,
            routingKey: eventName);

        var consumer = new EventingBasicConsumer(_channel);

        consumer.Received += async (sender, args) =>
        {
            var body = args.Body.ToArray();
            var json = Encoding.UTF8.GetString(body);
            var retryCount = 0;

            // Get retry count from message headers
            if (args.BasicProperties.Headers != null &&
                args.BasicProperties.Headers.TryGetValue("x-retry-count", out var retryCountObj))
            {
                retryCount = Convert.ToInt32(retryCountObj);
            }

            try
            {
                var @event = JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                if (@event == null)
                {
                    _logger.LogError("Failed to deserialize event {EventType}", eventName);
                    _channel.BasicNack(args.DeliveryTag, false, false);
                    return;
                }

                // Retry logic with exponential backoff
                await RetryWithExponentialBackoffAsync(async () =>
                {
                    using var scope = _serviceProvider.CreateScope();
                    var handler = scope.ServiceProvider.GetRequiredService<TH>();
                    await handler.Handle(@event);
                }, retryCount);

                // Success - Acknowledge the message
                _channel.BasicAck(args.DeliveryTag, false);

                _logger.LogInformation(
                    "Successfully processed event {EventType} with ID {EventId}",
                    eventName,
                    @event.EventId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Failed to process event {EventType} after {RetryCount} retries. Moving to DLQ.",
                    eventName,
                    retryCount);

                // If max retries reached, reject and send to DLQ
                if (retryCount >= MaxRetryAttempts)
                {
                    _channel.BasicNack(args.DeliveryTag, false, false);
                }
                else
                {
                    // Increment retry count and requeue
                    retryCount++;
                    var properties = _channel.CreateBasicProperties();
                    properties.Headers = new Dictionary<string, object>
                    {
                        { "x-retry-count", retryCount }
                    };
                    properties.Persistent = true;

                    _channel.BasicPublish(
                        exchange: ExchangeName,
                        routingKey: eventName,
                        basicProperties: properties,
                        body: body);

                    _channel.BasicAck(args.DeliveryTag, false);

                    _logger.LogWarning(
                        "Requeued event {EventType} for retry attempt {RetryCount}",
                        eventName,
                        retryCount);
                }
            }
        };

        // Set prefetch count to 1 for better load distribution
        _channel.BasicQos(prefetchSize: 0, prefetchCount: 1, global: false);

        // Manual acknowledgment mode (autoAck = false)
        _channel.BasicConsume(
            queue: queueName,
            autoAck: false,
            consumer: consumer);

        _logger.LogInformation(
            "Subscribed to event {EventType} with handler {HandlerType}",
            typeof(T).Name,
            typeof(TH).Name);
    }

    private async Task RetryWithExponentialBackoffAsync(Func<Task> action, int currentRetryCount)
    {
        if (currentRetryCount > 0)
        {
            // Exponential backoff: 2^retryCount seconds
            var delaySeconds = Math.Pow(2, currentRetryCount);
            await Task.Delay(TimeSpan.FromSeconds(delaySeconds));
        }

        await action();
    }
}