using Blackjack.Domain;
using DannyGoodacre.Results;

namespace Blackjack.Grains;

public sealed partial class TableGrain
{
    public override async Task OnActivateAsync(CancellationToken cancellationToken)
    {
        try
        {
            Guid tableId = this.GetPrimaryKey();

            IReadOnlyList<IDomainEvent> events = await stateUnit.FetchStreamAsync(tableId, cancellationToken);

            _aggregate = events.Count == 0 ? null : TableAggregate.Rehydrate(tableId, events);

            _version = events.Count;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    private async Task<IResult> ExecuteAsync(Func<TableAggregate, IResult<List<IDomainEvent>>> command)
    {
        if (_faulted)
        {
            return new Conflict("Table state is being reloaded. Retry");
        }

        if (_aggregate is null)
        {
            return new NotFound();
        }

        try
        {
            IResult<List<IDomainEvent>> result = command(_aggregate);

            return result is Success<List<IDomainEvent>>(var events)
                ? await SaveAndPublishAsync(events)
                : result;
        }
        catch
        {
            Fault();

            throw;
        }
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
            Fault();

            return new Conflict($"Table '{this.GetPrimaryKey()}' was changed by another request. Reload and retry.");
        }
        catch
        {
            Fault();

            throw;
        }
    }

    private void Fault()
    {
        _faulted = true;

        DeactivateOnIdle();
    }
}
