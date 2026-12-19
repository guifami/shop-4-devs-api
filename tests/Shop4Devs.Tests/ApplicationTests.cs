using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;
using Shop4Devs.Domain;
using Shop4Devs.Infrastructure;

namespace Shop4Devs.Tests;

public sealed class ApplicationTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task It_is_healthy_and_documented()
    {
        Assert.Equal(HttpStatusCode.OK, await _client.StatusOfAsync("/health"));
        Assert.Equal(HttpStatusCode.OK, await _client.StatusOfAsync("/"));

        var document = (await _client.GetJsonAsync("/swagger/v1/swagger.json"))!;
        Assert.Equal("Apaga um produto", (string?)document["paths"]!["/api/Product/{id}"]!["delete"]!["summary"]);
    }

    [Theory]
    [InlineData("http://localhost:4200", true)]
    [InlineData("http://example.com", false)]
    public async Task Only_the_shop_front_can_call_it_from_a_browser(string origin, bool allowed)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/Category");
        request.Headers.Add("Origin", origin);

        var response = await _client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(allowed, response.Headers.Contains("Access-Control-Allow-Origin"));
    }

    [Fact]
    public async Task An_unexpected_failure_does_not_show_the_cause()
    {
        await using var broken = factory.WithWebHostBuilder(builder => builder.ConfigureTestServices(
            services => services.AddScoped<ICategoryRepository, BrokenCategoryRepository>()));

        var response = await broken.CreateClient()
            .GetAsync("/api/Category", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.DoesNotContain(
            "secret", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken), StringComparison.Ordinal);
    }

    [Fact]
    public void It_does_not_start_without_a_connection_string()
    {
        using var incomplete = new WebApplicationFactory<Program>().WithWebHostBuilder(
            builder => builder.UseEnvironment("Production"));

        var failure = Assert.Throws<InvalidOperationException>(incomplete.CreateClient);
        Assert.Contains("'Shop'", failure.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void A_migration_that_fails_stops_the_start()
    {
        using var database = factory.OpenDatabase();
        var other = new SqlConnectionStringBuilder(database.ConnectionString) { InitialCatalog = "Broken" };
        DatabaseMigrator.Run(other.ConnectionString);
        using var connection = new SqlConnection(other.ConnectionString);
        connection.Open();
        using var forget = new SqlCommand("DELETE FROM SchemaVersions", connection);
        forget.ExecuteNonQuery();

        Assert.Throws<InvalidOperationException>(() => DatabaseMigrator.Run(other.ConnectionString));
    }

    private sealed class BrokenCategoryRepository : ICategoryRepository
    {
        public Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken) =>
            throw new InvalidOperationException("a secret of the database");

        public Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<int> CreateAsync(Category category, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<bool> UpdateAsync(Category category, CancellationToken cancellationToken) =>
            throw new NotSupportedException();

        public Task<bool> RemoveAsync(int id, CancellationToken cancellationToken) =>
            throw new NotSupportedException();
    }
}
