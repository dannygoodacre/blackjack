using System.Collections;
using DannyGoodacre.Results;

namespace Blackjack.Domain;

public sealed class Shoe
{
    public int NumberOfDecks { get; private set; }

    public int CardCount => _cards.Count;

    private Stack<Card> _cards;

    private Shoe(List<Card> cards, int numberOfDecks)
    {
        _cards = new Stack<Card>(cards);

        NumberOfDecks = numberOfDecks;
    }

    public static IResult<ShoeCreatedEvent> Create(int numberOfDecks)
        => numberOfDecks <= 0
            ? new DomainError<ShoeCreatedEvent>("numberOfDecks must be strictly positive")
            : new Success<ShoeCreatedEvent>(new ShoeCreatedEvent(numberOfDecks));

    public IResult<ShoeShuffledEvent> Shuffle(Action<List<Card>> shuffle)
    {
        List<Card> cards = [.. _cards];

        shuffle(cards);

        return IsSameCards([.. _cards], cards)
            ? new Success<ShoeShuffledEvent>(new ShoeShuffledEvent(cards))
            : new DomainError<ShoeShuffledEvent>("A shuffle must only reorder the cards");
    }

    public ShoeResetEvent Reset() => new();

    public IResult<CardDrawnEvent> DrawCard()
        => _cards.Count == 0
            ? new DomainError<CardDrawnEvent>("Shoe is empty")
            : new Success<CardDrawnEvent>(new CardDrawnEvent(_cards.Peek()));

    public static Shoe CreateFromEvent(ShoeCreatedEvent e) => new(BuildCards(e.NumberOfDecks), e.NumberOfDecks);

    public void Apply(ShoeShuffledEvent e) => _cards = new Stack<Card>(e.Cards);

    public void Apply(ShoeResetEvent _) => _cards = new Stack<Card>(BuildCards(NumberOfDecks));

    public Card Apply(CardDrawnEvent _) => _cards.Pop();

    private static List<Card> BuildCards(int numberOfDecks)
    {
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

        List<Card> cards = [];

        for (int i = 0; i < numberOfDecks; i++)
        {
            cards.AddRange(deck);
        }

        return cards;
    }

    private static bool IsSameCards(List<Card> before, List<Card> after)
        => before.Count == after.Count
           && before.CountBy(c => c).ToHashSet().SetEquals(after.CountBy(c => c));
}
