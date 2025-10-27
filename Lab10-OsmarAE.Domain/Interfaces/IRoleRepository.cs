using Lab10_OsmarAE.Domain.Entities;

namespace Lab10_OsmarAE.Domain.Interfaces;

public interface IRoleRepository : IGenericRepository<Role>
{
    Task<Role?> GetRoleByNameAsync(string roleName);
}