using DannyGoodacre.Results;

namespace Blackjack.Domain;

public sealed record Hand(Guid Id, Guid PlayerId)
{
    private List<Card> _cards { get; } = [];

    public IReadOnlyList<Card> Cards => _cards;

    public CardDealtEvent AddCard(Card card) => new(Id, PlayerId, card);

    public void Apply(CardDealtEvent e) => _cards.Add(e.Card);
}
