using UserProfile.Application.Dtos;
using UserProfile.Application.Interfaces;
using UserProfile.Domain.Entities;

namespace UserProfile.Application.Services
{
    public sealed class AddressService : IAddressService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AddressService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<AddressDto>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var addresses = await _unitOfWork.Addresses.GetByUserIdAsync(userId, cancellationToken);
            return addresses.Select(MapToDto).ToList();
        }

        public async Task<AddressDto> CreateAsync(CreateAddressRequest request, CancellationToken cancellationToken = default)
        {
            var profile = await _unitOfWork.UserProfiles.GetByIdAsync(request.UserId, cancellationToken)
                ?? throw new InvalidOperationException($"UserProfile '{request.UserId}' not found.");

            if (request.IsDefault)
            {
                var existing = await _unitOfWork.Addresses.GetByUserIdAsync(request.UserId, cancellationToken);
                foreach (var addr in existing.Where(a => a.IsDefault))
                    addr.IsDefault = false;
            }

            var address = new Address
            {
                Id = Guid.NewGuid(),
                UserId = request.UserId,
                Label = request.Label,
                AddressLine = request.AddressLine,
                Ward = request.Ward,
                District = request.District,
                City = request.City,
                Province = request.Province,
                PostalCode = request.PostalCode,
                Country = request.Country,
                IsDefault = request.IsDefault,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Addresses.AddAsync(address, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return MapToDto(address);
        }

        public async Task<AddressDto?> UpdateAsync(Guid id, UpdateAddressRequest request, CancellationToken cancellationToken = default)
        {
            var address = await _unitOfWork.Addresses.GetByIdAsync(id, cancellationToken);
            if (address is null) return null;

            if (request.IsDefault)
            {
                var existing = await _unitOfWork.Addresses.GetByUserIdAsync(address.UserId, cancellationToken);
                foreach (var addr in existing.Where(a => a.IsDefault && a.Id != id))
                    addr.IsDefault = false;
            }

            address.Label = request.Label;
            address.AddressLine = request.AddressLine;
            address.Ward = request.Ward;
            address.District = request.District;
            address.City = request.City;
            address.Province = request.Province;
            address.PostalCode = request.PostalCode;
            address.Country = request.Country;
            address.IsDefault = request.IsDefault;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return MapToDto(address);
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var address = await _unitOfWork.Addresses.GetByIdAsync(id, cancellationToken);
            if (address is null) return false;

            _unitOfWork.Addresses.Delete(address);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<bool> SetDefaultAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default)
        {
            var addresses = await _unitOfWork.Addresses.GetByUserIdAsync(userId, cancellationToken);
            var target = addresses.FirstOrDefault(a => a.Id == addressId);
            if (target is null) return false;

            foreach (var addr in addresses)
                addr.IsDefault = addr.Id == addressId;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }

        private static AddressDto MapToDto(Address address) => new()
        {
            Id = address.Id,
            UserId = address.UserId,
            Label = address.Label,
            AddressLine = address.AddressLine,
            Ward = address.Ward,
            District = address.District,
            City = address.City,
            Province = address.Province,
            PostalCode = address.PostalCode,
            Country = address.Country,
            IsDefault = address.IsDefault,
            CreatedAt = address.CreatedAt
        };
    }
}
