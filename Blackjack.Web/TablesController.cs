using Blackjack.Grains;
using Blackjack.Requests;
using Blackjack.Web.Requests;
using DannyGoodacre.Results;
using Microsoft.AspNetCore.Mvc;

using IHttpResult = Microsoft.AspNetCore.Http.IResult;
using IResult = DannyGoodacre.Results.IResult;

namespace Blackjack.Web;

[ApiController]
[Route("tables")]
public sealed class TablesController(IGrainFactory factory, ClientNotifier notifier) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> CreateTableAsync(CreateTableRequest request, CancellationToken cancellationToken = default)
    {
        ValidationState state = new ValidationState();

        state.IsNotNullEmptyOrWhitespace(request.Name, nameof(request.Name));

        if (state.HasErrors)
        {
            return state.ToHttpResponse();
        }

        Guid tableId = Guid.NewGuid();

        ITableGrain grain = factory.GetGrain<ITableGrain>(tableId);

        IResult result = await grain.CreateTableAsync(request.Name, request.NumberOfDecks);

        return result is Success
            ? Ok(new { tableId })
            : result.ToHttpResponse();
    }

    [HttpPost("{tableId:guid}/shuffle-shoe")]
    public async Task<IActionResult> ResetShoeAsync(Guid tableId, CancellationToken cancellationToken = default)
    {
        ITableGrain grain = factory.GetGrain<ITableGrain>(tableId);

        IResult result = await grain.ResetShoeAsync();

        return result.ToHttpResponse();
    }

    [HttpPost("{tableId:guid}/players")]
    public async Task<IActionResult> AddPlayerAsync(Guid tableId, AddPlayerRequest request, CancellationToken cancellationToken = default)
    {
        ValidationState state = new ValidationState();

        state.IsNonEmptyGuid(tableId, nameof(tableId));

        state.IsNonEmptyGuid(request.PlayerId, nameof(request.PlayerId));

        state.IsNotNullEmptyOrWhitespace(request.Name, nameof(request.Name));

        if (state.HasErrors)
        {
            return state.ToHttpResponse();
        }

        ITableGrain grain = factory.GetGrain<ITableGrain>(tableId);

        IResult result = await grain.AddPlayerAsync(request.PlayerId, request.Name);

        return result.ToHttpResponse();
    }

    [HttpPost("{tableId:guid}/start-round")]
    public async Task<IActionResult> StartRoundAsync(Guid tableId, CancellationToken cancellationToken = default)
    {
        ITableGrain grain = factory.GetGrain<ITableGrain>(tableId);

        IResult result = await grain.StartRoundAsync();

        return result.ToHttpResponse();
    }

    [HttpGet("{tableId:guid}")]
    public async Task<IActionResult> GetTableAsync(Guid tableId, CancellationToken cancellationToken = default)
    {
        ITableGrain grain = factory.GetGrain<ITableGrain>(tableId);

        IResult<TableView> result = await grain.GetTableAsync();

        return result.ToHttpResponse();
    }

    [HttpGet("{tableId:guid}/events")]
    [Produces("text/event-stream")]
    public async Task<IHttpResult> EventsAsync(Guid tableId, CancellationToken cancellationToken)
    {
        ITableGrain grain = factory.GetGrain<ITableGrain>(tableId);

        // Checked up front so an unknown table gets a 404 instead of an empty stream.
        IResult<TableView> result = await grain.GetTableAsync();

        if (result is not Success<TableView>)
        {
            return result is NotFound ? TypedResults.NotFound() : TypedResults.StatusCode(StatusCodes.Status500InternalServerError);
        }

        return TypedResults.ServerSentEvents(notifier.StreamAsync(
            tableId,
            async _ => await grain.GetTableAsync() is Success<TableView>(var view) ? view : null,
            cancellationToken));
    }
}
