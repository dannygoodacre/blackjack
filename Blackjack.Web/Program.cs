using Blackjack.Events;
using Blackjack.Grains;
using Scalar.AspNetCore;

namespace Blackjack.Web;

class Program
{
    public static async Task Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        builder.Services.AddLogging();

        builder.Services.AddEventPersistence(builder.Configuration.GetConnectionString("DefaultConnection")!);

        builder.Services.AddControllers();

        builder.Services.AddOpenApi();

        builder.Services.AddSingleton<ClientNotifier>();

        builder.Services.AddSingleton<IClientNotifier>(sp => sp.GetRequiredService<ClientNotifier>());

        builder.Host.AddGrains();

        WebApplication app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();

            app.MapScalarApiReference();
        }

        app.MapControllers();

        await app.RunAsync();
    }
}
