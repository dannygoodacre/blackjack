namespace Blackjack.Domain;

public sealed partial class TableAggregate
{
    private void Apply(TableCreatedEvent @event)
    {
        Id = @event.Id;
        Name = @event.Name;
    }

    private void Apply(ShoeCreatedEvent e) => Shoe = Shoe.CreateFromEvent(e);

    private void Apply(ShoeResetEvent e) => Shoe.Apply(e);

    private void Apply(ShoeShuffledEvent e) => Shoe.Apply(e);

    private void Apply(PlayerJoinedEvent e) => _players[e.PlayerId] = new Player(e.PlayerId, e.Name, e.HandId);

    private void Apply(RoundStartedEvent e) => IsInRound = true;

    private void Apply(CardDrawnEvent e) => Shoe.Apply(e);

    private void Apply(CardDealtEvent e)
        => _players[e.PlayerId]
            .Hands.First(h => h.Id == e.HandId)
            .Apply(e);

    // Throwing on unknown events stops a table loading with silently missing state.
    private void Apply(IDomainEvent @event)
    {
        switch (@event)
        {
            case TableCreatedEvent e: Apply(e); break;
            case ShoeCreatedEvent e: Apply(e); break;
            case ShoeResetEvent e: Apply(e); break;
            case ShoeShuffledEvent e: Apply(e); break;
            case PlayerJoinedEvent e: Apply(e); break;
            case RoundStartedEvent e: Apply(e); break;
            case CardDrawnEvent e: Apply(e); break;
            case CardDealtEvent e: Apply(e); break;
            default: throw new InvalidOperationException($"Table '{Id}' cannot apply event '{@event.GetType().Name}'.");
        }
    }
}
