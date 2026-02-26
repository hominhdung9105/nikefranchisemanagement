using Microsoft.Extensions.Logging;
using Shared.EventBus.Abstractions;
using Shared.EventBus.Events;
using UserProfile.Application.Interfaces;
using UserProfile.Domain.Entities;
using UserProfile.Domain.Enums;

namespace UserProfile.Application.EventHandlers;

public class UserRegisteredEventHandler : IIntegrationEventHandler<UserRegisteredIntegrationEvent>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<UserRegisteredEventHandler> _logger;

    public UserRegisteredEventHandler(
        IUnitOfWork unitOfWork,
        ILogger<UserRegisteredEventHandler> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task Handle(UserRegisteredIntegrationEvent @event)
    {
        try
        {
            _logger.LogInformation(
                "Handling UserRegisteredIntegrationEvent for UserId: {UserId}, Username: {Username}",
                @event.UserId,
                @event.Username);

            // Check if profile already exists
            var existingProfile = await _unitOfWork.UserProfiles.GetByIdAsync(@event.UserId);
            if (existingProfile != null)
            {
                _logger.LogWarning(
                    "Profile already exists for UserId: {UserId}. Skipping creation.",
                    @event.UserId);
                return;
            }

            // Determine UserCategory based on Role
            var userCategory = DetermineUserCategory(@event.Role);

            // Create new profile
            var profile = new Profile
            {
                UserId = @event.UserId,
                FullName = @event.Username, // Default to username, user can update later
                PhoneNumber = null,
                UserCategory = userCategory,
                Status = ProfileStatus.Active,
                CreatedAt = DateTime.UtcNow
            };

            // Add specific profile based on category
            if (userCategory == UserCategory.Staff)
            {
                profile.StaffProfile = new StaffProfile
                {
                    UserId = @event.UserId,
                    StoreId = Guid.Empty, // Will be assigned later by admin
                    Position = StaffPosition.SaleStaff,
                    AssignedAt = DateTime.UtcNow
                };
            }
            else if (userCategory == UserCategory.Customer)
            {
                profile.CustomerProfile = new CustomerProfile
                {
                    UserId = @event.UserId,
                    LoyaltyAccountId = null,
                    DateOfBirth = null
                };
            }

            await _unitOfWork.UserProfiles.AddAsync(profile);
            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation(
                "Successfully created profile for UserId: {UserId} with UserCategory: {UserCategory}",
                @event.UserId,
                userCategory);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error handling UserRegisteredIntegrationEvent for UserId: {UserId}",
                @event.UserId);
            throw; // Re-throw to trigger retry mechanism
        }
    }

    private static UserCategory DetermineUserCategory(string role)
    {
        return role.ToLowerInvariant() switch
        {
            "customer" => UserCategory.Customer,
            "staff" => UserCategory.Staff,
            "admin" => UserCategory.Staff,
            "manager" => UserCategory.Staff,
            _ => UserCategory.Customer // Default to Customer
        };
    }
}
