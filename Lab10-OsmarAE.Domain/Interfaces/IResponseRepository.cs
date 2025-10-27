using Lab10_OsmarAE.Domain.Entities;

namespace Lab10_OsmarAE.Domain.Interfaces;


public interface IResponseRepository : IGenericRepository<Response>
{
    Task<IEnumerable<Response>> GetResponsesByTicketIdAsync(Guid ticketId);
}