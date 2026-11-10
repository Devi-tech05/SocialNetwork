namespace SocialNetwork.Profile.Contracts.Events
{
    // მხოლოდ ის ველები, რომლებსაც სხვა სერვისები ასლად ინახავენ: სახელი, გვარი, ავატარი.
    public sealed record ProfileUpdatedEvent(
        Guid UserId,
        string FirstName,
        string LastName,
        string? AvatarUrl,
        DateTime UpdatedAt
    );
}
