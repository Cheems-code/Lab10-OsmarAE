using Lab10_OsmarAE.Domain.Entities;
using Lab10_OsmarAE.Domain.Interfaces;
using Lab10_OsmarAE.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Lab10_OsmarAE.Infrastructure.Repositories;

public class ResponseRepository : GenericRepository<Response>, IResponseRepository
{
    public ResponseRepository(Lab10DbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Response>> GetResponsesByTicketIdAsync(Guid ticketId)
    {
        return await _context.Responses
            .Where(r => r.TicketId == ticketId)
            .AsNoTracking()
            .ToListAsync();
    }
}