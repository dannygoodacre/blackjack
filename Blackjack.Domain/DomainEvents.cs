namespace Blackjack.Domain;

public interface IDomainEvent;

public sealed record TableCreatedEvent(Guid Id, string Name) : IDomainEvent;

public sealed record ShoeCreatedEvent(int NumberOfDecks) : IDomainEvent;

public sealed record ShoeResetEvent : IDomainEvent;

public sealed record ShoeShuffledEvent(List<Card> Cards) : IDomainEvent;

public sealed record PlayerJoinedEvent(Guid PlayerId, string Name, Guid HandId) : IDomainEvent;

public sealed record RoundStartedEvent(List<Hand> Hands) : IDomainEvent;

public sealed record CardDrawnEvent(Card Card) : IDomainEvent;

public sealed record CardDealtEvent(Guid HandId, Guid PlayerId, Card Card) : IDomainEvent;
