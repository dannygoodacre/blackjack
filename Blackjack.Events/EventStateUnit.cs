using Blackjack.Grain;
using Blackjack.Domain;
using Blackjack.Grains;
using JasperFx;
using JasperFx.Events;
using Marten;
using ExistingStreamIdCollisionException = Marten.Exceptions.ExistingStreamIdCollisionException;

namespace Blackjack.Events;

public class EventStateUnit(IDocumentSession session) : IEventStateUnit
{
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await session.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is ConcurrencyException or ExistingStreamIdCollisionException)
        {
            throw new StreamConflictException(ex);
        }

        return 0;
    }

    public async Task<IReadOnlyList<IDomainEvent>> FetchStreamAsync(Guid streamId, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<IEvent> events = await session.Events.FetchStreamAsync(streamId, token: cancellationToken);

        return events.Select(x => (IDomainEvent)x.Data).ToList();
    }

    public void Append(Guid streamId, IDomainEvent @event)
        => session.Events.Append(streamId, @event);

    public void Append(Guid streamId, long expectedVersion, List<IDomainEvent> events)
        => session.Events.Append(streamId, expectedVersion, events);

    public void Start(Guid streamId, IDomainEvent @event)
        => session.Events.StartStream(streamId, @event);

    public void Start(Guid streamId, List<IDomainEvent> events)
        => session.Events.StartStream(streamId, events);
}
