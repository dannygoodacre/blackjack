using DannyGoodacre.Results;

namespace Blackjack.Grains;

[Alias("Blackjack.Grains.ITableGrain")]
public interface ITableGrain : IGrainWithGuidKey
{
    [Alias("CreateTableAsync")]
    Task<IResult> CreateTableAsync(string name);

    [Alias("GetTableAsync")]
    Task<IResult<TableView>> GetTableAsync();

    [Alias("AddPlayerAsync")]
    Task<IResult> AddPlayerAsync(Guid playerId, string name);
}
