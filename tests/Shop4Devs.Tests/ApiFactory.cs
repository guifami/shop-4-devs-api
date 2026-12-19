using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Shop4Devs.Tests;
using Testcontainers.MsSql;

[assembly: AssemblyFixture(typeof(ApiFactory))]

namespace Shop4Devs.Tests;

/// <summary>The whole API with a real SQL Server. Every test class shares the same one.</summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _database =
        new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest").Build();

    private string ConnectionString =>
        new SqlConnectionStringBuilder(_database.GetConnectionString()) { InitialCatalog = "Shop4Devs" }
            .ConnectionString;

    /// <summary>Also starts the API, so the migrations finish before the first test.</summary>
    public async ValueTask InitializeAsync()
    {
        await _database.StartAsync();
        _ = Server;
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _database.DisposeAsync();
        GC.SuppressFinalize(this);
    }

    public SqlConnection OpenDatabase() => new(ConnectionString);

    protected override void ConfigureWebHost(IWebHostBuilder builder) =>
        builder.UseSetting("ConnectionStrings:Shop", ConnectionString);
}
