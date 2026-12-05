using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Blackjack.Grain;
using Blackjack.Domain;
using DannyGoodacre.Results;

namespace Blackjack.Grains;

public sealed partial class TableGrain(IEventStateUnit stateUnit, IClientNotifier notifier)
    : Orleans.Grain, ITableGrain
{
    private TableAggregate? _aggregate;

    private int _version;

    private bool _faulted;

    public Task<IResult<TableView>> GetTableAsync()
        => Task.FromResult<IResult<TableView>>(_aggregate is null
            ? new NotFound<TableView>()
            : new Success<TableView>(_aggregate.ToView(this.GetPrimaryKey(), _version)));

    public async Task<IResult> CreateTableAsync(string name, int numberOfDecks)
    {
        Guid tableId = this.GetPrimaryKey();

        if (_aggregate is not null)
        {
            return new Conflict($"A table with ID '{tableId}' already exists.");
        }

        IResult<(TableAggregate aggregate, List<IDomainEvent> events)> result
            = TableAggregate.Create(tableId, name, numberOfDecks, Shuffle);

        if (result is not Success<(TableAggregate aggregate, List<IDomainEvent> events)>(var createTableResult))
        {
            return result;
        }

        stateUnit.Start(tableId, createTableResult.events);

        IResult saveResult = await SaveChangesAsync();

        if (saveResult is not Success)
        {
            return saveResult;
        }

        _aggregate = createTableResult.aggregate;

        _version = createTableResult.events.Count;

        _ = notifier.PublishTableAsync(_aggregate.ToView(tableId, _version));

        return new Success();
    }

    public Task<IResult> ResetShoeAsync()
        => ExecuteAsync(aggregate => aggregate.ResetShoe(Shuffle));

    public Task<IResult> AddPlayerAsync(Guid playerId, string name)
        => ExecuteAsync(aggregate => aggregate.AddPlayer(playerId, name));

    public Task<IResult> StartRoundAsync()
        => ExecuteAsync(aggregate => aggregate.StartRound());

    private static void Shuffle(List<Card> shoe)
        => RandomNumberGenerator.Shuffle(CollectionsMarshal.AsSpan(shoe));
}
