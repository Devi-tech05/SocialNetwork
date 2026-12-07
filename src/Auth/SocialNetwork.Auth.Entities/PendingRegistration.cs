namespace SocialNetwork.Auth.Entities;

/// <summary>A registration waiting for email confirmation; the User is created only after the code is confirmed.</summary>
public class PendingRegistration
{
    public Guid Id { get; set; }

    public string Email { get; set; } = null!;

    public string NormalizedEmail { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public DateOnly DateOfBirth { get; set; }

    public byte[] CodeHash { get; set; } = null!;

    public DateTime CodeSentAt { get; set; }

    public DateTime CodeExpiresAt { get; set; }

    public int Attempts { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime ExpiresAt { get; set; }
}
