using Lab10_OsmarAE.Domain.Entities;

namespace Lab10_OsmarAE.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    
    ITicketRepository Tickets { get; }

    IRoleRepository Roles { get; }

    IResponseRepository Responses { get; }
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}