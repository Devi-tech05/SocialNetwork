namespace SocialNetwork.Profile.Entities;

public class UserProfile : AuditColumns
{
    /// <summary>Auth-ის User.Id; აქ არ გენერირდება.</summary>
    public Guid UserId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Description { get; set; }

    /// <summary>Auth-ის IsActive-ის ასლი; ახლდება user.deactivated / user.activated event-ებით.</summary>
    public bool IsActive { get; set; }

    /// <summary>Auth-ში რეგისტრაციის დრო (UserRegisteredEvent.RegisteredAt).</summary>
    public DateTime RegisteredAt { get; set; }
}
