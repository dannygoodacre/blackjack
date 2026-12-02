using System.Collections.Concurrent;
using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using Blackjack.Grains;

namespace Blackjack.Web;

public sealed class ClientNotifier : IClientNotifier
{
    // shortcut: per-table entries are never removed and channels are unbounded; fine for a few tables/clients, add cleanup and bounded channels before real load.
    private readonly ConcurrentDictionary<Guid, ConcurrentDictionary<Channel<TableView>, byte>> _subscribers = new();

    public Task PublishTableAsync(TableView view)
    {
        if (_subscribers.TryGetValue(view.TableId, out ConcurrentDictionary<Channel<TableView>, byte>? channels))
        {
            foreach (Channel<TableView> channel in channels.Keys)
            {
                channel.Writer.TryWrite(view);
            }
        }

        return Task.CompletedTask;
    }

    /// <summary>
    /// Streams the table's current view first, then every newer view. Subscribes before reading the current
    /// view so no change can fall between the two, and drops queued views that are not newer than the last one sent.
    /// </summary>
    public async IAsyncEnumerable<SseItem<TableView>> StreamAsync(
        Guid tableId,
        Func<CancellationToken, Task<TableView?>> getCurrentView,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        ConcurrentDictionary<Channel<TableView>, byte> channels = _subscribers.GetOrAdd(
            tableId,
            _ => new ConcurrentDictionary<Channel<TableView>, byte>());

        Channel<TableView> channel = Channel.CreateUnbounded<TableView>();

        channels.TryAdd(channel, 0);

        try
        {
            TableView? current = await getCurrentView(cancellationToken);

            if (current is null)
            {
                yield break;
            }

            yield return ToItem(current);

            await foreach (TableView view in channel.Reader.ReadAllAsync(cancellationToken))
            {
                if (view.Version <= current.Version)
                {
                    continue;
                }

                current = view;

                yield return ToItem(view);
            }
        }
        finally
        {
            channels.TryRemove(channel, out _);
        }
    }

    private static SseItem<TableView> ToItem(TableView view)
        => new(view, "TableState") { EventId = view.Version.ToString() };
}
