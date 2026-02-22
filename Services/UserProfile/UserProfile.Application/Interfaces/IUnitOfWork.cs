using System;

namespace UserProfile.Application.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUserProfileRepository UserProfiles { get; }
        IAddressRepository Addresses { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
