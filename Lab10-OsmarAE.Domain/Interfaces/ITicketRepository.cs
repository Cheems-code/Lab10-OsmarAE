using Lab10_OsmarAE.Domain.Entities;

namespace Lab10_OsmarAE.Domain.Interfaces;

public interface ITicketRepository : IGenericRepository<Ticket>
{
    Task<IEnumerable<Ticket>> GetTicketsByUserIdAsync(Guid userId);
}