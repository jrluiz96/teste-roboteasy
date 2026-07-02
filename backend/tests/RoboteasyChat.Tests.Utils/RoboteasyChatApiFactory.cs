using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Refit;
using RoboteasyChat.Tests.Utils.Api;
using Testcontainers.MsSql;
using Xunit;

namespace RoboteasyChat.Tests.Utils;

/// <summary>
/// Boots the real API host (Program.cs, migrations, seed) against a disposable SQL
/// Server instance running in a container, instead of mocking the database.
/// </summary>
public sealed class RoboteasyChatApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _sqlContainer = new MsSqlBuilder().Build();

    public async Task InitializeAsync()
    {
        await _sqlContainer.StartAsync();

        // Force the host to boot now (applies migrations + seed) instead of lazily
        // on the first request, so failures surface immediately in test setup.
        _ = CreateClient();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        await _sqlContainer.DisposeAsync();
        await base.DisposeAsync();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Default"] = _sqlContainer.GetConnectionString(),
            });
        });
    }

    public IRoboteasyChatApiClient CreateApiClient() => RestService.For<IRoboteasyChatApiClient>(CreateClient());
}
