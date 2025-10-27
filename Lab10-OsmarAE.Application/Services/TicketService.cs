using Lab10_OsmarAE.Application.Features.Tickets;
using Lab10_OsmarAE.Application.Features.Tickets.Commands;
using Lab10_OsmarAE.Application.Interfaces;
using Lab10_OsmarAE.Domain.Entities; 
using Lab10_OsmarAE.Domain.Interfaces;

namespace Lab10_OsmarAE.Application.Services;

public class TicketService : ITicketService
{
    private readonly IUnitOfWork _unitOfWork;

    public TicketService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<TicketDto> CreateTicketAsync(CreateTicketCommand command, Guid userId)
    {
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        if (user is null)
        {
            throw new ApplicationException("Usuario no encontrado.");
        }
        
        var ticket = new Ticket(command.Title, command.Description, userId);

        await _unitOfWork.Tickets.AddAsync(ticket);
        await _unitOfWork.SaveChangesAsync();

        return MapTicketToDto(ticket, user.Username);
    }

    public async Task<TicketDto?> GetTicketByIdAsync(Guid ticketId)
    {
        var ticket = await _unitOfWork.Tickets.GetByIdAsync(ticketId);
        if (ticket is null) return null;
        
        var user = await _unitOfWork.Users.GetByIdAsync(ticket.UserId);
        
        return MapTicketToDto(ticket, user?.Username ?? "N/A");
    }

    public async Task<IEnumerable<TicketDto>> GetTicketsForUserAsync(Guid userId)
    {
        var tickets = await _unitOfWork.Tickets.GetTicketsByUserIdAsync(userId);
        
        var user = await _unitOfWork.Users.GetByIdAsync(userId);
        var username = user?.Username ?? "N/A";
        
        return tickets.Select(t => MapTicketToDto(t, username));
    }
    
    private static TicketDto MapTicketToDto(Ticket ticket, string username)
    {
        return new TicketDto
        {
            TicketId = ticket.TicketId,
            Title = ticket.Title,
            Description = ticket.Description,
            Status = ticket.Status,
            CreatedAt = ticket.CreatedAt,
            ClosedAt = ticket.ClosedAt,
            Username = username
        };
    }
}