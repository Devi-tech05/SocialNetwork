using SocialNetwork.Messaging.Services.Abstractions.Integration;
using SocialNetwork.Messaging.Services.Exceptions;

namespace SocialNetwork.Messaging.Api.Integration;

public sealed class UnavailableAdminAuditSink : IAdminAuditSink
{
    public Task RecordAsync(AdminAuditEntry entry, CancellationToken cancellationToken = default)
    {
        throw new DependencyUnavailableException("The Audit service is not connected yet.");
    }
}
