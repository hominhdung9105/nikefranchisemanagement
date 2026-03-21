using IAM.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace IAM.Application.Common.Interfaces.Repositories
{
    public interface IRoleRepository
    {
        Task AddRoleAsync(Role role);
        Task<Role?> GetRoleByIdAsync(Guid id);
        Task<IReadOnlyList<Role>> GetRolesByIdsAsync(IEnumerable<Guid> ids);
        Task<Role?> GetRoleByNameAsync(string name);
        Task<IReadOnlyList<Role>> GetAllRolesAsync();
    }
}
