using Blackjack.Domain;
using Blackjack.Grains.Filters;
using Microsoft.Extensions.DependencyInjection;
using Orleans.Serialization.Configuration;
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

                // Grain results can be generic over domain types (e.g. Invalid<List<IDomainEvent>>), and Orleans
                // rejects type names from assemblies it doesn't know when serializing between silos.
                x.Services.Configure<TypeManifestOptions>(o => o.AddAllowedAssembly(typeof(IDomainEvent).Assembly));
            });
        }
    }
}
