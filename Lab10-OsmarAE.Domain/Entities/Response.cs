namespace Lab10_OsmarAE.Domain.Entities;

public class Response
{
    public Guid ResponseId { get; private set; }
    public string Message { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public Guid TicketId { get; private set; }
    public Ticket Ticket { get; private set; }
    
    public Guid ResponderId { get; private set; }
    public User Responder { get; private set; }


    public Response(string message, Guid ticketId, Guid responderId)
    {
        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("El mensaje no puede estar vacío.", nameof(message));
        if (ticketId == Guid.Empty)
            throw new ArgumentException("Se requiere el ID del ticket.", nameof(ticketId));
        if (responderId == Guid.Empty)
            throw new ArgumentException("Se requiere el ID del usuario que responde.", nameof(responderId));

        ResponseId = Guid.NewGuid();
        Message = message;
        TicketId = ticketId;
        ResponderId = responderId;
        CreatedAt = DateTime.UtcNow;
    }
    
    private Response() { }
}