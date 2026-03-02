using IAM.Application.Dtos.PermissionDtos;
using IAM.Application.Exceptions;
using IAM.Application.Interfaces.Repositories;
using IAM.Application.Interfaces.Services;
using IAM.Domain.Entities;

namespace IAM.Application.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PermissionService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PermissionResponseDto> CreatePermissionAsync(CreatePermissionRequestDto request)
        {
            var existingPermission = await _unitOfWork.Permissions.GetPermissionByCodeAsync(request.Code);
            if (existingPermission != null)
            {
                throw new ApiException(ResponseError.PermissionAlreadyExists);
            }

            var permission = new Permission
            {
                Id = Guid.NewGuid(),
                Code = request.Code,
                Description = request.Description,
                CreatedAt = DateTime.UtcNow
            };

            await _unitOfWork.Permissions.AddPermissionAsync(permission);
            await _unitOfWork.SaveChangesAsync();

            return new PermissionResponseDto
            {
                Id = permission.Id,
                Code = permission.Code,
                Description = permission.Description,
                CreatedAt = permission.CreatedAt
            };
        }

        public async Task<PermissionResponseDto> GetPermissionByIdAsync(Guid id)
        {
            var permission = await _unitOfWork.Permissions.GetPermissionByIdAsync(id);
            if (permission == null)
            {
                throw new ApiException(ResponseError.NotFoundPermission);
            }

            return new PermissionResponseDto
            {
                Id = permission.Id,
                Code = permission.Code,
                Description = permission.Description,
                CreatedAt = permission.CreatedAt
            };
        }

        public async Task<IReadOnlyList<PermissionResponseDto>> GetAllPermissionsAsync()
        {
            var permissions = await _unitOfWork.Permissions.GetAllPermissionsAsync();
            
            return permissions.Select(p => new PermissionResponseDto
            {
                Id = p.Id,
                Code = p.Code,
                Description = p.Description,
                CreatedAt = p.CreatedAt
            }).ToList();
        }

        public async Task<PermissionResponseDto> UpdatePermissionAsync(Guid id, UpdatePermissionRequestDto request)
        {
            var permission = await _unitOfWork.Permissions.GetPermissionByIdAsync(id);
            if (permission == null)
            {
                throw new ApiException(ResponseError.NotFoundPermission);
            }

            var existingPermissionWithCode = await _unitOfWork.Permissions.GetPermissionByCodeAsync(request.Code);
            if (existingPermissionWithCode != null && existingPermissionWithCode.Id != id)
            {
                throw new ApiException(ResponseError.PermissionAlreadyExists);
            }

            permission.Code = request.Code;
            permission.Description = request.Description;

            _unitOfWork.Permissions.UpdatePermission(permission);
            await _unitOfWork.SaveChangesAsync();

            return new PermissionResponseDto
            {
                Id = permission.Id,
                Code = permission.Code,
                Description = permission.Description,
                CreatedAt = permission.CreatedAt
            };
        }

        public async Task DeletePermissionAsync(Guid id)
        {
            var permission = await _unitOfWork.Permissions.GetPermissionByIdAsync(id);
            if (permission == null)
            {
                throw new ApiException(ResponseError.NotFoundPermission);
            }

            _unitOfWork.Permissions.DeletePermission(permission);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
