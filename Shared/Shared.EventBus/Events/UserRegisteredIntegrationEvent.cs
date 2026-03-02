using Shared.EventBus.Abstractions;

namespace Shared.EventBus.Events;

public class UserRegisteredIntegrationEvent : IntegrationEvent
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Role { get; set; } = null!;
}
