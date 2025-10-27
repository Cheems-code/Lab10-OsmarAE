using Lab10_OsmarAE.Domain.Entities;
using Lab10_OsmarAE.Domain.Interfaces;
using Lab10_OsmarAE.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Lab10_OsmarAE.Infrastructure.Repositories;

public class TicketRepository : GenericRepository<Ticket>, ITicketRepository
{
    public TicketRepository(Lab10DbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Ticket>> GetTicketsByUserIdAsync(Guid userId)
    {
        return await _context.Tickets
            .Where(t => t.UserId == userId)
            .AsNoTracking()
            .ToListAsync();
    }
}