using Lab10_OsmarAE.Domain.Entities;

namespace Lab10_OsmarAE.Domain.Interfaces;

public interface IUserRepository : IGenericRepository<User>
{
    Task<User?> GetUserByUsernameAsync(string username);

    Task<User?> GetUserByEmailAsync(string email);
    
    Task<User?> GetUserWithRolesAsync(string username);
}