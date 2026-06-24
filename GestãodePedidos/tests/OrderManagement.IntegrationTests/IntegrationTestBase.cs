using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderManagement.Infrastructure.Persistence;
using Testcontainers.PostgreSql;
using WireMock.Server;
using Xunit;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace OrderManagement.IntegrationTests;

public class IntegrationTestBase : IAsyncLifetime
{
    protected readonly PostgreSqlContainer DbContainer = new PostgreSqlBuilder()
        .WithDatabase("order_management_test")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    protected WireMockServer WireMockServer { get; private set; } = null!;
    protected WebApplicationFactory<Program> Factory { get; private set; } = null!;
    protected HttpClient Client { get; private set; } = null!;

    public async Task InitializeAsync()
    {
        // 1. Start Postgres container
        await DbContainer.StartAsync();

        // 2. Start WireMock server
        WireMockServer = WireMockServer.Start();

        // 3. Setup WebApplicationFactory
        Factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureAppConfiguration((context, config) =>
                {
                    config.AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        { "ConnectionStrings:DefaultConnection", DbContainer.GetConnectionString() },
                        { "ExternalServices:StockApiUrl", WireMockServer.Url },
                        { "ExternalServices:PaymentApiUrl", WireMockServer.Url }
                    });
                });
            });

        Client = Factory.CreateClient();

        // 4. Migrate database to make it ready
        using var scope = Factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        Client.Dispose();
        await Factory.DisposeAsync();
        WireMockServer.Stop();
        WireMockServer.Dispose();
        await DbContainer.StopAsync();
        await DbContainer.DisposeAsync();
    }
}
