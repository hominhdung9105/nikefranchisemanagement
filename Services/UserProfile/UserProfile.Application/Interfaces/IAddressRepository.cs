using UserProfile.Domain.Entities;

namespace UserProfile.Application.Interfaces
{
    public interface IAddressRepository
    {
        Task<Address?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<IReadOnlyList<Address>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task AddAsync(Address address, CancellationToken cancellationToken = default);
        void Delete(Address address);
    }
}
