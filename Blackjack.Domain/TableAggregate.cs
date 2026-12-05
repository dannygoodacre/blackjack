using DannyGoodacre.Results;

namespace Blackjack.Domain;

public sealed partial class TableAggregate
{
    private const int MaxPlayerCount = 7;

    private Guid Id { get; set; }

    private Shoe Shoe { get; set; } = null!;

    public string? Name { get; private set; }

    public IReadOnlyList<Player> Players => _players;

    private readonly List<Player> _players = [];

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
        var shoeResetEvent = new ShoeResetEvent();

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

        if (_players.Any(x => x.Id == playerId))
        {
            return DomainError($"Player '{playerId}' is already at table '{Id}'");
        }

        IResult<PlayerName> result = PlayerName.Create(name);

        if (result is not Success<PlayerName>(var playerName))
        {
            return result.MapFailure<List<IDomainEvent>>();
        }

        var @event = new PlayerAddedEvent(playerId, playerName, _players.Count + 1);

        Apply(@event);

        return Success(@event);
    }

    public IResult<List<IDomainEvent>> StartRound()
    {
        if (_players.Count == 0)
        {
            return DomainError($"Table '{Id}' is empty");
        }

        var roundStartedEvent = new RoundStartedEvent();

        Apply(roundStartedEvent);


    }

    private static DomainError<List<IDomainEvent>> DomainError(string message) => new(message);

    private static Success<List<IDomainEvent>> Success(params List<IDomainEvent> events) => new(events);
}
