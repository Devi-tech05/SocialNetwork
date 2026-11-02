namespace SocialNetwork.Auth.Entities;

public class User : AuditColumns
{
    public Guid Id { get; set; }

    public string Email { get; set; } = null!;

    public string NormalizedEmail { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public bool IsActive { get; set; }

    public bool MustChangePassword { get; set; }

    public int AccessFailedCount { get; set; }

    public DateTime? LockoutEnd { get; set; }

    public ICollection<Session> Sessions { get; set; } = new List<Session>();

    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
