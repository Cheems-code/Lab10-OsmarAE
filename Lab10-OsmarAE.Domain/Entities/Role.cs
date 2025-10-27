namespace Lab10_OsmarAE.Domain.Entities;

public class Role
{
    public Guid RoleId { get; private set; }
    public string RoleName { get; private set; }

    public ICollection<UserRole> UserRoles { get; private set; } = new List<UserRole>();

    public Role(string roleName)
    {
        if (string.IsNullOrWhiteSpace(roleName))
        {
            throw new ArgumentException("El nombre del rol no puede estar vacío.", nameof(roleName));
        }

        RoleId = Guid.NewGuid();
        RoleName = roleName;
    }

    private Role() { }
}