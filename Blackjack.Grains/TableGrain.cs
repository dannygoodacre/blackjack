using Blackjack.Application;
using Blackjack.Domain;
using DannyGoodacre.Results;

namespace Blackjack.Grains;

public sealed class TableGrain(IEventStateUnit stateUnit, IClientNotifier notifier) : Grain, ITableGrain
{
    private TableAggregate? _aggregate;

    private int _version;

    public override async Task OnActivateAsync(CancellationToken cancellationToken)
    {
        Guid tableId = this.GetPrimaryKey();

        var events = await stateUnit.FetchStreamAsync(tableId, cancellationToken);

        _aggregate = events.Count == 0 ? null : TableAggregate.Rehydrate(tableId, events);

        _version = events.Count;
    }

    public Task<IResult<TableView>> GetTableAsync(CancellationToken cancellationToken = default)
        => Task.FromResult<IResult<TableView>>(_aggregate is null
            ? new NotFound<TableView>()
            : new Success<TableView>(ToView(_aggregate)));

    public async Task<IResult> CreateTableAsync(string name, CancellationToken cancellationToken = default)
    {
        Guid tableId = this.GetPrimaryKey();

        if (_aggregate is not null)
        {
            return new Conflict($"A table with ID '{tableId}' already exists.");
        }

        var (aggregate, createdEvent) = TableAggregate.Create(tableId, name);

        stateUnit.Start(tableId, createdEvent);

        await stateUnit.SaveChangesAsync(cancellationToken);

        _aggregate = aggregate;

        _version = 1;

        _ = notifier.PublishTableAsync(ToView(aggregate));

        return new Success();
    }

    public async Task<IResult> AddPlayerAsync(Guid playerId, string name, Guid streamId, CancellationToken cancellationToken = default)
    {
        Guid tableId = this.GetPrimaryKey();

        if (_aggregate is null)
        {
            return new DomainError($"Table '{tableId} does not exist");
        }

        var result = _aggregate.AddPlayer(playerId, name);

        if (result is not Success<List<IDomainEvent>>(var events))
        {
            return result;
        }

        stateUnit.Append(tableId, events);

        await stateUnit.SaveChangesAsync(cancellationToken);

        _version += events.Count;

        _ = notifier.PublishTableAsync(ToView(_aggregate));

        return new Success();
    }

    private TableView ToView(TableAggregate aggregate)
        => new(
            this.GetPrimaryKey(),
            aggregate.Name!,
            _version,
            aggregate.Players.Select(x => new PlayerView(x.Id, x.Name)).ToList());
}
