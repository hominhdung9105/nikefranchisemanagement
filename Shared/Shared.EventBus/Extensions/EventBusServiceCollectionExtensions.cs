using Microsoft.Extensions.DependencyInjection;
using Shared.EventBus.Abstractions;
using Shared.EventBus.RabbitMQ;

namespace Shared.EventBus.Extensions;

public static class EventBusServiceCollectionExtensions
{
    public static IServiceCollection AddEventBus(
        this IServiceCollection services,
        string rabbitMqHost)
    {
        services.AddSingleton(new RabbitMQConnection(rabbitMqHost));
        services.AddSingleton<IEventBus, RabbitMQEventBus>();

        return services;
    }
}