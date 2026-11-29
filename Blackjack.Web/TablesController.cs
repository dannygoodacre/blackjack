using Blackjack.Grains;
using Blackjack.Requests;
using Blackjack.Web.Requests;
using DannyGoodacre.Results;
using Microsoft.AspNetCore.Mvc;

using IHttpResult = Microsoft.AspNetCore.Http.IResult;

namespace Blackjack.Web;

[ApiController]
[Route("tables")]
public sealed class TablesController(IGrainFactory factory, ClientNotifier notifier) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateTableAsync(CreateTableRequest request, CancellationToken cancellationToken = default)
    {
        var state = new ValidationState();

        state.IsNotNullEmptyOrWhitespace(request.Name, nameof(request.Name));

        if (state.HasErrors)
        {
            return state.ToHttpResponse();
        }

        var tableId = Guid.NewGuid();

        var grain = factory.GetGrain<ITableGrain>(tableId);

        var result = await grain.CreateTableAsync(request.Name, cancellationToken);

        return result is Success
            ? Ok(new { tableId })
            : result.ToHttpResponse();
    }

    [HttpPost("{tableId:guid}/players")]
    public async Task<IActionResult> AddPlayerAsync(Guid tableId, AddPlayerRequest request, CancellationToken cancellationToken = default)
    {
        var state = new ValidationState();

        state.IsNonEmptyGuid(tableId, nameof(tableId));

        state.IsNonEmptyGuid(request.PlayerId, nameof(request.PlayerId));

        state.IsNotNullEmptyOrWhitespace(request.Name, nameof(request.Name));

        if (state.HasErrors)
        {
            return state.ToHttpResponse();
        }

        var grain = factory.GetGrain<ITableGrain>(tableId);

        var result = await grain.AddPlayerAsync(request.PlayerId, request.Name, tableId, cancellationToken);

        return result.ToHttpResponse();
    }

    [HttpGet("{tableId:guid}")]
    public async Task<IActionResult> GetTableAsync(Guid tableId, CancellationToken cancellationToken = default)
    {
        var grain = factory.GetGrain<ITableGrain>(tableId);

        var result = await grain.GetTableAsync(cancellationToken);

        return result.ToHttpResponse();
    }

    [HttpGet("{tableId:guid}/events")]
    [Produces("text/event-stream")]
    public async Task<IHttpResult> EventsAsync(Guid tableId, CancellationToken cancellationToken)
    {
        var grain = factory.GetGrain<ITableGrain>(tableId);

        // Checked up front so an unknown table gets a 404 instead of an empty stream.
        var result = await grain.GetTableAsync(cancellationToken);

        if (result is not Success<TableView>)
        {
            return result is NotFound ? TypedResults.NotFound() : TypedResults.StatusCode(StatusCodes.Status500InternalServerError);
        }

        return TypedResults.ServerSentEvents(notifier.StreamAsync(
            tableId,
            async token => await grain.GetTableAsync(token) is Success<TableView>(var view) ? view : null,
            cancellationToken));
    }
}
