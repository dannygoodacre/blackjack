using Blackjack.Grains.Filters;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Blackjack.Grains;

public static class ServiceCollectionExtensions
{
    extension(IHostBuilder hostBuilder)
    {
        public void AddGrains()
        {
            hostBuilder.UseOrleans(x =>
            {
                x.UseLocalhostClustering();

                x.AddIncomingGrainCallFilter<GrainExceptionFilter>();
            });
        }
    }
}
