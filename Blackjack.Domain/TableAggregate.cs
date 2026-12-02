using DannyGoodacre.Results;

namespace Blackjack.Domain;

public sealed class TableAggregate(Guid id)
{
    private const int MaxPlayerCount = 7;

    private Guid Id { get; } = id;

    public string? Name { get; private set; }

    public IReadOnlyList<Player> Players => _players;

    public List<Card> Shoe { get; private set; }= [];

    private readonly List<Player> _players = [];

    public static (TableAggregate aggregate, TableCreatedEvent @event) Create(Guid id, string name)
    {
        TableCreatedEvent @event = new TableCreatedEvent(name);

        TableAggregate aggregate = new TableAggregate(id);

        aggregate.Apply(@event);

        return (aggregate, @event);
    }

    public static TableAggregate Rehydrate(Guid id, IEnumerable<IDomainEvent> events)
    {
        TableAggregate aggregate = new TableAggregate(id);

        foreach (IDomainEvent @event in events)
        {
            aggregate.Apply(@event);
        }

        return aggregate;
    }

    public IResult<List<IDomainEvent>> CreateShoe(int numberOfDecks)
    {
        if (Shoe.Count > 0)
        {
            return DomainError("Shoe already created");
        }

        if (numberOfDecks <= 0)
        {
            return DomainError($"Number of decks must be greater than zero.");
        }

        List<Card> deck =
        [
            .. from rank in Enum.GetValues<Rank>()
            from suit in Enum.GetValues<Suit>()
            select new Card
            {
                Rank = rank,
                Suit = suit
            }
        ];

        List<Card> shoe = [];

        for (int i = 0; i < numberOfDecks; i++)
        {
            shoe.AddRange(deck);
        }

        var @event = new ShoeCreatedEvent(shoe);

        Apply(@event);

        return Success(@event);
    }

    public IResult<List<IDomainEvent>> ShuffleShoe(Action<List<Card>> shuffle)
    {
        if (Shoe.Count == 0)
        {
            return DomainError("Shoe not created");
        }

        var shoe = Shoe.ToList();

        shuffle(shoe);

        var @event = new ShoeShuffledEvent(shoe);

        Apply(@event);

        return Success(@event);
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

        var @event = new PlayerAddedEvent(playerId, playerName);

        Apply(@event);

        return Success(@event);
    }

    // Throwing on unknown events stops a table loading with silently missing state.
    private void Apply(IDomainEvent @event)
    {
        switch (@event)
        {
            case TableCreatedEvent e: Apply(e); break;
            case PlayerAddedEvent e: Apply(e); break;
            default: throw new InvalidOperationException($"Table '{Id}' cannot apply event '{@event.GetType().Name}'.");
        }
    }

    private void Apply(TableCreatedEvent @event) => Name = @event.Name;

    private void Apply(ShoeCreatedEvent createdEvent) => Shoe = createdEvent.shoe;

    private void Apply(ShoeShuffledEvent shuffledEvent) => Shoe = shuffledEvent.shoe;

    private void Apply(PlayerAddedEvent @event) => _players.Add(new Player(@event.PlayerId, @event.Name));

    private static DomainError<List<IDomainEvent>> DomainError(string message) => new(message);

    private static Success<List<IDomainEvent>> Success(params List<IDomainEvent> events) => new(events);
}
