using UserProfile.Application.Dtos;

namespace UserProfile.Application.Interfaces
{
    public interface IAddressService
    {
        Task<IReadOnlyList<AddressDto>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<AddressDto> CreateAsync(CreateAddressRequest request, CancellationToken cancellationToken = default);
        Task<AddressDto?> UpdateAsync(Guid id, UpdateAddressRequest request, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<bool> SetDefaultAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default);
    }
}
