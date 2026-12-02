using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Blackjack.Grain;
using Blackjack.Domain;
using DannyGoodacre.Results;

namespace Blackjack.Grains;

public sealed class TableGrain(IEventStateUnit stateUnit, IClientNotifier notifier) : Orleans.Grain, ITableGrain
{
    private TableAggregate? _aggregate;

    private int _version;

    public override async Task OnActivateAsync(CancellationToken cancellationToken)
    {
        Guid tableId = this.GetPrimaryKey();

        IReadOnlyList<IDomainEvent> events = await stateUnit.FetchStreamAsync(tableId, cancellationToken);

        _aggregate = events.Count == 0 ? null : TableAggregate.Rehydrate(tableId, events);

        _version = events.Count;
    }

    public Task<IResult<TableView>> GetTableAsync()
        => Task.FromResult<IResult<TableView>>(_aggregate is null
            ? new NotFound<TableView>()
            : new Success<TableView>(_aggregate.ToView(this.GetPrimaryKey(), _version)));

    public async Task<IResult> CreateTableAsync(string name)
    {
        Guid tableId = this.GetPrimaryKey();

        if (_aggregate is not null)
        {
            return new Conflict($"A table with ID '{tableId}' already exists.");
        }

        (TableAggregate aggregate, TableCreatedEvent createdEvent) = TableAggregate.Create(tableId, name);

        stateUnit.Start(tableId, createdEvent);

        IResult saved = await SaveChangesAsync();

        if (saved is not Success)
        {
            return saved;
        }

        _aggregate = aggregate;

        _version = 1;

        _ = notifier.PublishTableAsync(_aggregate.ToView(tableId, _version));

        return new Success();
    }

    public async Task<IResult> CreateShoeAsync(int numberOfDecks)
    {
        if (_aggregate is null)
        {
            return new NotFound();
        }

        List<IDomainEvent> events = [];

        var result = _aggregate.CreateShoe(numberOfDecks);

        if (result is not Success<List<IDomainEvent>>(var shoeCreatedEvents))
        {
            return result;
        }

        events.AddRange(shoeCreatedEvents);

        result = _aggregate.ShuffleShoe(Shuffle);

        if (result is not Success<List<IDomainEvent>>(var shoeShuffledEvents))
        {
            return result;
        }

        events.AddRange(shoeShuffledEvents);

        return await SaveAndPublishAsync(events);
    }

    public async Task<IResult> ShuffleShoeAsync()
    {
        if (_aggregate is null)
        {
            return new NotFound();
        }

        var result = _aggregate.ShuffleShoe(Shuffle);

        if (result is not Success<List<IDomainEvent>>(var events))
        {
            return result;
        }

        return await SaveAndPublishAsync(events);
    }

    public async Task<IResult> AddPlayerAsync(Guid playerId, string name)
    {
        if (_aggregate is null)
        {
            return new NotFound();
        }

        IResult<List<IDomainEvent>> result = _aggregate.AddPlayer(playerId, name);

        if (result is not Success<List<IDomainEvent>>(var events))
        {
            return result;
        }

        return await SaveAndPublishAsync(events);
    }

    private async Task<IResult> SaveAndPublishAsync(List<IDomainEvent> events)
    {
        stateUnit.Append(this.GetPrimaryKey(), _version + events.Count, events);

        IResult saveResult = await SaveChangesAsync();

        if (saveResult is not Success)
        {
            return saveResult;
        }

        _version += events.Count;

        TableView view = _aggregate!.ToView(this.GetPrimaryKey(), _version);

        _ = notifier.PublishTableAsync(view);

        return new Success();
    }

    // The aggregate has already applied the events and the session still holds them, so a failed save leaves this
    // activation out of step with the store; deactivating makes the next call reload from the stream. No cancellation
    // token, because a client disconnecting mid-save shouldn't cause that.
    private async Task<IResult> SaveChangesAsync()
    {
        try
        {
            await stateUnit.SaveChangesAsync();

            return new Success();
        }
        catch (StreamConflictException)
        {
            DeactivateOnIdle();

            return new Conflict($"Table '{this.GetPrimaryKey()}' was changed by another request. Reload and retry.");
        }
        catch
        {
            DeactivateOnIdle();

            throw;
        }
    }

    private static void Shuffle(List<Card> shoe) => RandomNumberGenerator.Shuffle(CollectionsMarshal.AsSpan(shoe));
}
