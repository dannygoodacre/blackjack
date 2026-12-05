using DannyGoodacre.Results;

namespace Blackjack.Grains;

[Alias("Blackjack.Grains.ITableGrain")]
public interface ITableGrain : IGrainWithGuidKey
{
    [Alias("GetTableAsync")]
    Task<IResult<TableView>> GetTableAsync();

    [Alias("CreateTableAsync")]
    Task<IResult> CreateTableAsync(string name, int numberOfDecks);

    [Alias("ResetShoeAsync")]
    Task<IResult> ResetShoeAsync();

    [Alias("AddPlayerAsync")]
    Task<IResult> AddPlayerAsync(Guid playerId, string name);

    [Alias("StartRoundAsync")]
    Task<IResult> StartRoundAsync();
}
