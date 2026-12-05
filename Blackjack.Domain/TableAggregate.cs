using DannyGoodacre.Results;

namespace Blackjack.Domain;

public sealed partial class TableAggregate
{
    private const int MaxPlayerCount = 7;

    public bool IsInRound { get; private set; } = false;

    private Guid Id { get; set; }

    private Shoe Shoe { get; set; } = null!;

    public string? Name { get; private set; }

    private Player _dealer = new(Guid.NewGuid(), "Dealer", Guid.NewGuid());

    private Round? _round;

    public IReadOnlyList<Player> Players => [.. _players.Values];

    private readonly Dictionary<Guid, Player> _players = [];

    public static TableAggregate Rehydrate(Guid id, IEnumerable<IDomainEvent> events)
    {
        TableAggregate aggregate = new TableAggregate();

        foreach (IDomainEvent e in events)
        {
            aggregate.Apply(e);
        }

        return aggregate;
    }

    public static IResult<(TableAggregate aggregate, List<IDomainEvent>)> Create(
        Guid id,
        string name,
        int numberOfDecks,
        Action<List<Card>> shuffle)
    {
        var aggregate = new TableAggregate();

        var tableCreatedEvent = new TableCreatedEvent(id, name);

        aggregate.Apply(tableCreatedEvent);

        IResult<ShoeCreatedEvent> shoeCreatedResult = Shoe.Create(numberOfDecks);

        if (shoeCreatedResult is not Success<ShoeCreatedEvent>(var shoeCreatedEvent))
        {
            return shoeCreatedResult.MapFailure<(TableAggregate, List<IDomainEvent>)>();
        }

        aggregate.Apply(shoeCreatedEvent);

        IResult<ShoeShuffledEvent> shoeShuffledResult = aggregate.Shoe.Shuffle(shuffle);

        if (shoeShuffledResult is not Success<ShoeShuffledEvent>(var shoeShuffledEvent))
        {
            return shoeCreatedResult.MapFailure<(TableAggregate, List<IDomainEvent>)>();
        }

        aggregate.Apply(shoeShuffledEvent);

        return new Success<(TableAggregate, List<IDomainEvent>)>((
            aggregate,
            [tableCreatedEvent, shoeCreatedEvent, shoeShuffledEvent]));
    }

    public IResult<List<IDomainEvent>> ResetShoe(Action<List<Card>> shuffle)
    {
        var shoeResetEvent = Shoe.Reset();

        var shuffleResult = Shoe.Shuffle(shuffle);

        if (shuffleResult is not Success<ShoeShuffledEvent>(var shoeShuffleEvent))
        {
            return shuffleResult.MapFailure<List<IDomainEvent>>();
        }

        Apply(shoeResetEvent);
        Apply(shoeShuffleEvent);

        return Success([shoeResetEvent, shoeShuffleEvent]);
    }

    public IResult<List<IDomainEvent>> AddPlayer(Guid playerId, string name)
    {
        if (_players.Count == MaxPlayerCount)
        {
            return DomainError($"Table '{Id}' is full");
        }

        if (_players.ContainsKey(playerId))
        {
            return DomainError($"Player '{playerId}' is already at table '{Id}'");
        }

        IResult<PlayerName> result = PlayerName.Create(name);

        if (result is not Success<PlayerName>(var playerName))
        {
            return result.MapFailure<List<IDomainEvent>>();
        }

        var @event = new PlayerJoinedEvent(playerId, playerName, Guid.NewGuid());

        Apply(@event);

        return Success(@event);
    }

    private IResult<List<IDomainEvent>> DealCards()
    {
        var events = new List<IDomainEvent>();

        foreach (var (_, player) in _players)
        {
            foreach (var hand in player.Hands)
            {
                var cardDrawnResult = Shoe.DrawCard();

                if (cardDrawnResult is not Success<CardDrawnEvent>(var cardDrawnEvent))
                {
                    return cardDrawnResult.MapFailure<List<IDomainEvent>>();
                }

                events.Add(cardDrawnEvent);

                Apply(cardDrawnEvent);

                var cardDealtEvent = hand.AddCard(cardDrawnEvent.Card);

                events.Add(cardDealtEvent);

                Apply(cardDealtEvent);
            }
        }

        return Success(events);
    }

    public IResult<List<IDomainEvent>> StartRound()
    {
        if (_round is not null)
        {
            return DomainError($"Table '{Id}' is in a round already");
        }

        if (_players.Count == 0)
        {
            return DomainError($"Table '{Id}' is empty");
        }

        var events = new List<IDomainEvent>();

        List<Hand> hands = [.. _players.Values.Select(player => new Hand(Guid.NewGuid(), player.Id))];

        var roundStartedResult = Round.Create(hands);

        if (roundStartedResult is not Success<RoundStartedEvent>(var roundStartedEvent))
        {
            return roundStartedResult.MapFailure<List<IDomainEvent>>();
        }

        events.Add(roundStartedEvent);

        _round = Round.FromEvent(roundStartedEvent);

        var cardsDealtResult = DealCards();

        if (cardsDealtResult is not Success<List<IDomainEvent>>(var cardsDealtEvents))
        {
            return cardsDealtResult;
        }

        events.AddRange(cardsDealtEvents);

        return Success(events);
    }

    private static DomainError<List<IDomainEvent>> DomainError(string message) => new(message);

    private static Success<List<IDomainEvent>> Success(params List<IDomainEvent> events) => new(events);
}
