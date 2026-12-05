namespace Blackjack.Domain;

public interface IDomainEvent;

public sealed record TableCreatedEvent(Guid Id, string Name) : IDomainEvent;

public sealed record ShoeCreatedEvent(int NumberOfDecks) : IDomainEvent;

public sealed record ShoeResetEvent : IDomainEvent;

public sealed record ShoeShuffledEvent(List<Card> Cards) : IDomainEvent;

public sealed record PlayerAddedEvent(Guid PlayerId, string Name, int Position) : IDomainEvent;

public sealed record RoundStartedEvent : IDomainEvent;
