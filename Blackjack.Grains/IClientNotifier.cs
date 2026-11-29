namespace Blackjack.Grains;

public interface IClientNotifier
{
    Task PublishTableAsync(TableView view);
}
