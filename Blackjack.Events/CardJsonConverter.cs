using System.Text.Json;
using System.Text.Json.Serialization;
using Blackjack.Domain;

namespace Blackjack.Events;

public sealed class CardJsonConverter : JsonConverter<Card>
{
    public override Card Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        string? text = reader.GetString();

        if (text is null || text.Length < 2)
        {
            throw new JsonException($"Invalid card: '{text}'");
        }

        var rank = text[..^1] switch
        {
            "A" => Rank.Ace,
            "2" => Rank.Two,
            "3" => Rank.Three,
            "4" => Rank.Four,
            "5" => Rank.Five,
            "6" => Rank.Six,
            "7" => Rank.Seven,
            "8" => Rank.Eight,
            "9" => Rank.Nine,
            "10" => Rank.Ten,
            "J" => Rank.Jack,
            "Q" => Rank.Queen,
            "K" => Rank.King,
            _ => throw new JsonException($"Invalid rank in card: '{text}'")
        };

        var suit = text[^1] switch
        {
            's' => Suit.Spades,
            'h' => Suit.Hearts,
            'd' => Suit.Diamonds,
            'c' => Suit.Clubs,
            _ => throw new JsonException($"Invalid suit in card: '{text}'")
        };

        return new Card { Rank = rank, Suit = suit };
    }

    public override void Write(Utf8JsonWriter writer, Card value, JsonSerializerOptions options)
    {
        string rank = value.Rank switch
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
            _ => throw new JsonException($"Unknown rank: {value.Rank}")
        };

        string suit = value.Suit switch
        {
            Suit.Spades => "s",
            Suit.Hearts => "h",
            Suit.Diamonds => "d",
            Suit.Clubs => "c",
            _ => throw new JsonException($"Unknown suit: {value.Suit}")
        };

        writer.WriteStringValue(rank + suit);
    }
}
