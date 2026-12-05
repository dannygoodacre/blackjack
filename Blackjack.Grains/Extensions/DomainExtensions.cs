using Blackjack.Domain;

namespace Blackjack.Grains;

internal static class DomainExtensions
{
    extension(TableAggregate aggregate)
    {
        public TableView ToView(Guid primaryKey, int version)
            => new(
                primaryKey,
                aggregate.Name!,
                version,
                [.. aggregate.Players.Select(player => player.ToView())]);
    }

    extension(Player player)
    {
        private PlayerView ToView()
            => new(
                player.Id,
                player.Name,
                [.. player.Hands.Select(hand => hand.ToView())]);
    }

    extension(Hand hand)
    {
        private HandView ToView()
            => new(
                hand.Id,
                [.. hand.Cards.Select(card => card.ToString())]);
    }
}
