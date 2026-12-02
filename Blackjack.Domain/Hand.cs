namespace Blackjack.Domain;

public sealed record Hand(Guid Id)
{
    public List<Card> Cards { get; init; } = [];
}
