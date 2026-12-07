using SocialNetwork.Profile.Domain.Common;
using SocialNetwork.Profile.Domain.ValueObjects;

namespace SocialNetwork.Profile.Domain.Entities;

public class UserProfile : AuditColumns
{
    public Guid UserId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? Description { get; set; }

    public string? AvatarUrl { get; set; }

    public DateOnly? DateOfBirth { get; set; }

    public Location Location { get; set; } = new();

    public bool IsActive { get; set; }

    public DateTime RegisteredAt { get; set; }
}
