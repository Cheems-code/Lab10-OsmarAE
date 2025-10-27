using Lab10_OsmarAE.Domain.Entities;
using Lab10_OsmarAE.Domain.Interfaces;
using Lab10_OsmarAE.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Lab10_OsmarAE.Infrastructure.Repositories;

public class RoleRepository : GenericRepository<Role>, IRoleRepository
{
    public RoleRepository(Lab10DbContext context) : base(context)
    {
    }

    public async Task<Role?> GetRoleByNameAsync(string roleName)
    {
        return await _context.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.RoleName == roleName);
    }
}