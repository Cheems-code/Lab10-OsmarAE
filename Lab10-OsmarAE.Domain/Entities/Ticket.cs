namespace Lab10_OsmarAE.Domain.Entities;

public class Ticket
{
    public Guid TicketId { get; private set; }
    public string Title { get; private set; }
    public string? Description { get; private set; } 
    public string Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? ClosedAt { get; private set; } 
 
    public Guid UserId { get; private set; }
    public User User { get; private set; }

    public ICollection<Response> Responses { get; private set; } = new List<Response>();

    public Ticket(string title, string? description, Guid userId)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("El título del ticket es requerido.", nameof(title));
        if (userId == Guid.Empty)
            throw new ArgumentException("Se requiere el ID del usuario.", nameof(userId));

        TicketId = Guid.NewGuid();
        Title = title;
        Description = description;
        UserId = userId;
        Status = "abierto";
        CreatedAt = DateTime.UtcNow;
    }
    
    public void StartProcessing()
    {
        if (Status != "abierto")
        {
            throw new InvalidOperationException("Solo se puede iniciar el proceso de un ticket que está 'abierto'.");
        }
        Status = "en_proceso";
    }

    public void Close()
    {
        if (Status == "cerrado")
        {
            return; 
        }
        Status = "cerrado";
        ClosedAt = DateTime.UtcNow;
    }
    
    private Ticket() { }
}