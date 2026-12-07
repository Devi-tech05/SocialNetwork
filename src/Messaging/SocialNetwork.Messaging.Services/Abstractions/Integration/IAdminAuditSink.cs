namespace SocialNetwork.Messaging.Services.Abstractions.Integration;

public interface IAdminAuditSink
{
    Task RecordAsync(AdminAuditEntry entry, CancellationToken cancellationToken = default);
}
