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

    private void Apply(PlayerAddedEvent e) => _players.Add(new Player(e.PlayerId, e.Name));

    // Throwing on unknown events stops a table loading with silently missing state.
    private void Apply(IDomainEvent @event)
    {
        switch (@event)
        {
            case TableCreatedEvent e: Apply(e); break;
            case ShoeCreatedEvent e: Apply(e); break;
            case ShoeResetEvent e: Apply(e); break;
            case ShoeShuffledEvent e: Apply(e); break;
            case PlayerAddedEvent e: Apply(e); break;
            default: throw new InvalidOperationException($"Table '{Id}' cannot apply event '{@event.GetType().Name}'.");
        }
    }
}
