using Blackjack.Domain;

namespace Blackjack.Grains;

internal static class TableAggregateExtensions
{
    extension(TableAggregate aggregate)
    {
        public TableView ToView(Guid primaryKey, int version)
            => new(
                primaryKey,
                aggregate.Name!,
                version,
                [.. aggregate.Players.Select(x => new PlayerView(x.Id, x.Name))]);
    }
}
