using Blackjack.Domain;
using DannyGoodacre.Cqrs;

namespace Blackjack.Grain;

public interface IEventStateUnit : IStateUnit
{
    Task<IReadOnlyList<IDomainEvent>> FetchStreamAsync(Guid streamId, CancellationToken cancellationToken = default);

    void Append(Guid streamId, IDomainEvent @event);

    /// <param name="expectedVersion">Stream version after appending; the save fails if another writer got there first.</param>
    void Append(Guid streamId, long expectedVersion, List<IDomainEvent> events);

    void Start(Guid streamId, IDomainEvent @event);

    void Start(Guid streamId, List<IDomainEvent> events);
}
