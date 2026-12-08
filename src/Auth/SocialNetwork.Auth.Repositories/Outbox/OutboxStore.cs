using SocialNetwork.Auth.Entities;
using SocialNetwork.Auth.Entities.Interfaces;
using SocialNetwork.EventBus.Abstractions;
using SocialNetwork.EventBus.Outbox;

namespace SocialNetwork.Auth.Repositories.Outbox;

public sealed class OutboxStore(IUnitOfWork unitOfWork) : IOutboxStore
{
    private readonly Dictionary<Guid, OutboxMessage> _loaded = new();

    public async Task<IReadOnlyList<OutboxEnvelope>> GetPendingAsync(int take, CancellationToken ct)
    {
        var messages = await unitOfWork.OutboxMessages.GetUnprocessedAsync(take, ct);

        foreach (var message in messages)
        {
            _loaded[message.Id] = message;
        }

        return messages.Select(m => new OutboxEnvelope(m.Id, m.Type, m.Payload)).ToList();
    }

    public void MarkPublished(Guid id) => _loaded[id].ProcessedAt = DateTime.UtcNow;

    public void MarkFailed(Guid id, string error)
    {
        var message = _loaded[id];
        message.Attempts++;
        message.LastError = error;
    }

    public Task SaveChangesAsync(CancellationToken ct) => unitOfWork.SaveChangesAsync(ct);
}
