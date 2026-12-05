namespace Blackjack.Domain;

public readonly record struct Card(Rank Rank, Suit Suit)
{
    public override string ToString()
    {
        string rank = Rank switch
        {
            Rank.Ace => "A",
            Rank.Two => "2",
            Rank.Three => "3",
            Rank.Four => "4",
            Rank.Five => "5",
            Rank.Six => "6",
            Rank.Seven => "7",
            Rank.Eight => "8",
            Rank.Nine => "9",
            Rank.Ten => "10",
            Rank.Jack => "J",
            Rank.Queen => "Q",
            Rank.King => "K",
            _ => throw new ArgumentException($"Unknown rank: {Rank}")
        };

        string suit = Suit switch
        {
            Suit.Spades => "s",
            Suit.Hearts => "h",
            Suit.Diamonds => "d",
            Suit.Clubs => "c",
            _ => throw new ArgumentException($"Unknown suit: {Suit}")
        };

        return $"{rank}{suit}";
    }
}
