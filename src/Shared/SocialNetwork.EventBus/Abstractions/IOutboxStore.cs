using SocialNetwork.EventBus.Outbox;

namespace SocialNetwork.EventBus.Abstractions;

public interface IOutboxStore
{
    Task<IReadOnlyList<OutboxEnvelope>> GetPendingAsync(int take, CancellationToken ct);
    void MarkPublished(Guid id);
    void MarkFailed(Guid id, string error);
    Task SaveChangesAsync(CancellationToken ct);
}
