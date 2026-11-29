using Blackjack.Application;
using Blackjack.Domain;
using Marten;

namespace Blackjack.Events;

public class EventStateUnit(IDocumentSession session) : IEventStateUnit
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await session.SaveChangesAsync(cancellationToken);

        return 0;
    }

    public async Task<IReadOnlyList<IDomainEvent>> FetchStreamAsync(Guid streamId, CancellationToken cancellationToken = default)
    {
        var events = await session.Events.FetchStreamAsync(streamId, token: cancellationToken);

        return events.Select(x => (IDomainEvent)x.Data).ToList();
    }

    public void Append(Guid streamId, IDomainEvent @event)
        => session.Events.Append(streamId, @event);

    public void Append(Guid streamId, List<IDomainEvent> events)
        => session.Events.Append(streamId, events);

    public void Start(Guid streamId, IDomainEvent @event)
        => session.Events.StartStream(streamId, @event);

    public void Start(Guid streamId, List<IDomainEvent> events)
        => session.Events.StartStream(streamId, events);
}
