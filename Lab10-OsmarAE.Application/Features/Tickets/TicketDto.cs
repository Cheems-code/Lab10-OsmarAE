namespace Lab10_OsmarAE.Application.Features.Tickets;

public class TicketDto
{
    public Guid TicketId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public string Username { get; set; } = string.Empty; 
}