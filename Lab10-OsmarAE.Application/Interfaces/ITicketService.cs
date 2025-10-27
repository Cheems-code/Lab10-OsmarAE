using Lab10_OsmarAE.Application.Features.Tickets;
using Lab10_OsmarAE.Application.Features.Tickets.Commands;

namespace Lab10_OsmarAE.Application.Interfaces;

public interface ITicketService
{
    Task<TicketDto> CreateTicketAsync(CreateTicketCommand command, Guid userId);
    Task<TicketDto?> GetTicketByIdAsync(Guid ticketId);
    Task<IEnumerable<TicketDto>> GetTicketsForUserAsync(Guid userId);
}