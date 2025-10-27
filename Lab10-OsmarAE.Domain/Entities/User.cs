namespace Lab10_OsmarAE.Domain.Entities;

public class User
{
    public Guid UserId { get; private set; }
    public string Username { get; private set; }
    public string PasswordHash { get; private set; }
    public string Email { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    public ICollection<UserRole> UserRoles { get; private set; } = new List<UserRole>();
    public ICollection<Ticket> Tickets { get; private set; } = new List<Ticket>();
    public ICollection<Response> Responses { get; private set; } = new List<Response>();

    
    public User(string username, string email, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(username))
            throw new ArgumentException("El nombre de usuario es requerido.", nameof(username));
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("El email es requerido.", nameof(email));
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new ArgumentException("El hash de la contraseña es requerido.", nameof(passwordHash));

        UserId = Guid.NewGuid();
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
        CreatedAt = DateTime.UtcNow;
    }
    
    private User() { }
}