using Lab10_OsmarAE.Domain.Interfaces;
using Lab10_OsmarAE.Infrastructure.Persistence;

namespace Lab10_OsmarAE.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly Lab10DbContext _context;
    
    private IUserRepository? _users;
    private ITicketRepository? _tickets;
    private IRoleRepository? _roles;
    private IResponseRepository? _responses;

    public IUserRepository Users => _users ??= new UserRepository(_context);
    public ITicketRepository Tickets => _tickets ??= new TicketRepository(_context);
    public IRoleRepository Roles => _roles ??= new RoleRepository(_context);
    public IResponseRepository Responses => _responses ??= new ResponseRepository(_context);

    public UnitOfWork(Lab10DbContext context)
    {
        _context = context;
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}