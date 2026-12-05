using Blackjack.Domain;

namespace Blackjack.Grains;

/// <summary>
/// Everything a client is allowed to see about a table. Sent whole on every change, so clients only render it.
/// </summary>
/// <param name="Version">Number of events in the table's stream; clients ignore views older than the one they hold.</param>
[GenerateSerializer]
[Alias("Blackjack.Grains.TableView")]
public sealed record TableView(
    [property: Id(0)] Guid TableId,
    [property: Id(1)] string Name,
    [property: Id(2)] int Version,
    [property: Id(3)] List<PlayerView> Players);

[GenerateSerializer]
[Alias("Blackjack.Grains.PlayerView")]
public sealed record PlayerView(
    [property: Id(0)] Guid PlayerId,
    [property: Id(1)] string Name,
    [property: Id(2)] List<HandView> Hands);

public sealed record HandView(
    [property: Id(0)] Guid HandId,
    [property: Id(1)] List<string> Cards);
