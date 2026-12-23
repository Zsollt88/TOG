using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TownsOfGyul.Api.Games;

namespace TownsOfGyul.Api.IntegrationTests.Support;

// The real app in memory, with a fixed shuffle seed so runs are repeatable.
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<ISeedSource>();
            services.AddSingleton<ISeedSource>(new FixedSeedSource(42));
        });
    }

    private sealed class FixedSeedSource : ISeedSource
    {
        private readonly int _seed;

        public FixedSeedSource(int seed)
        {
            _seed = seed;
        }

        public int NextSeed()
        {
            return _seed;
        }
    }
}
