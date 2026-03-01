using UserProfile.Application.Dtos;
using UserProfile.Application.Interfaces;
using UserProfile.Domain.Enums;
using Shared.Common.Dtos;

namespace UserProfile.Application.Services
{
    public sealed class UserProfileService : IUserProfileService
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserProfileService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<UserProfileDto?> GetByIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var entity = await _unitOfWork.UserProfiles.GetByIdAsync(userId, cancellationToken);
            return entity is null ? null : MapToDto(entity);
        }

        public async Task<IReadOnlyList<UserProfileDto>> ListAsync(int skip, int take, CancellationToken cancellationToken = default)
        {
            var entities = await _unitOfWork.UserProfiles.ListAsync(skip, take, cancellationToken);
            return entities.Select(MapToDto).ToList();
        }

        public async Task<PagedResult<UserProfileDto>> SearchAsync(UserProfileSearchRequest request, CancellationToken cancellationToken = default)
        {
            // Validate and adjust pagination parameters
            request.Page = Math.Max(1, request.Page);
            request.PageSize = Math.Clamp(request.PageSize, 1, 100);

            // Get all profiles (for now, we'll use skip/take from repository)
            // In a real scenario, you'd want to push filtering to the repository layer
            var allProfiles = await _unitOfWork.UserProfiles.ListAsync(0, int.MaxValue, cancellationToken);
            var query = allProfiles.AsEnumerable();

            // Apply filters
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var searchLower = request.SearchTerm.ToLower();
                query = query.Where(p =>
                    p.FullName.ToLower().Contains(searchLower) ||
                    (p.PhoneNumber != null && p.PhoneNumber.Contains(request.SearchTerm)));
            }

            if (request.UserCategory.HasValue)
            {
                query = query.Where(p => p.UserCategory == request.UserCategory.Value);
            }

            if (request.Status.HasValue)
            {
                query = query.Where(p => p.Status == request.Status.Value);
            }

            // Get total count before pagination
            var totalCount = query.Count();

            // Apply pagination
            var items = query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(MapToDto)
                .ToList();

            return new PagedResult<UserProfileDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = request.Page,
                PageSize = request.PageSize
            };
        }

        public async Task<UserProfileDto> CreateAsync(CreateUserProfileRequest request, CancellationToken cancellationToken = default)
        {
            var existing = await _unitOfWork.UserProfiles.GetByIdAsync(request.UserId, cancellationToken);
            if (existing is not null)
            {
                throw new InvalidOperationException($"UserProfile with UserId '{request.UserId}' already exists.");
            }

            var entity = new Domain.Entities.Profile
            {
                UserId = request.UserId,
                FullName = request.FullName,
                PhoneNumber = request.PhoneNumber,
                UserCategory = request.UserCategory,
                Status = ProfileStatus.Active,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = null
            };

            await _unitOfWork.UserProfiles.AddAsync(entity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return MapToDto(entity);
        }

        public async Task<UserProfileDto?> UpdateAsync(Guid userId, UpdateUserProfileRequest request, CancellationToken cancellationToken = default)
        {
            var entity = await _unitOfWork.UserProfiles.GetByIdAsync(userId, cancellationToken);
            if (entity is null) return null;

            entity.FullName = request.FullName;
            entity.PhoneNumber = request.PhoneNumber;
            entity.Status = request.Status;
            entity.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return MapToDto(entity);
        }

        public async Task<bool> DeleteAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var entity = await _unitOfWork.UserProfiles.GetByIdAsync(userId, cancellationToken);
            if (entity is null) return false;

            var removed = await _unitOfWork.UserProfiles.DeleteAsync(entity, cancellationToken);
            if (!removed) return false;

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return true;
        }

        private static UserProfileDto MapToDto(Domain.Entities.Profile entity)
        {
            return new UserProfileDto
            {
                UserId = entity.UserId,
                FullName = entity.FullName,
                PhoneNumber = entity.PhoneNumber,
                UserCategory = entity.UserCategory.ToString(),
                Status = entity.Status.ToString(),
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }
    }
}
