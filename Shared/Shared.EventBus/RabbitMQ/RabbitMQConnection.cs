using RabbitMQ.Client;

namespace Shared.EventBus.RabbitMQ;

public class RabbitMQConnection
{
    private readonly IConnection _connection;

    public RabbitMQConnection(string hostName)
    {
        var factory = new ConnectionFactory()
        {
            HostName = hostName
        };

        _connection = factory.CreateConnection();
    }

    public IModel CreateModel() => _connection.CreateModel();
}