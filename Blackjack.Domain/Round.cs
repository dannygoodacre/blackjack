using DannyGoodacre.Results;

namespace Blackjack.Domain;

internal sealed class Round
{
    private List<Hand> _hands;

    private Round(List<Hand> hands)
    {
        _hands = hands;
    }

    public static IResult<RoundStartedEvent> Create(List<Hand> hands)
    {
        if (hands.Count == 0)
        {
            return new DomainError<RoundStartedEvent>("No hands provided");
        }

        return new Success<RoundStartedEvent>(new RoundStartedEvent(hands));
    }

    public static Round FromEvent(RoundStartedEvent e) => new(e.Hands);
}
