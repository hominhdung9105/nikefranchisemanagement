using RabbitMQ.Client;

namespace Shared.EventBus.RabbitMQ;

public class RabbitMQConnection
{
    private readonly IConnection _connection;

    public RabbitMQConnection(string hostName = "rabbitmq")
    {
        var factory = new ConnectionFactory()
        {
            HostName = hostName,
            Port = 5672, // m?c ??nh
            UserName = "guest", // m?c ??nh
            Password = "guest" // m?c ??nh
        };

        _connection = factory.CreateConnection();
    }

    public IModel CreateModel() => _connection.CreateModel();
}