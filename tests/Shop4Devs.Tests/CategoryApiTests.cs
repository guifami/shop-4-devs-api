namespace Shop4Devs.Tests;

public sealed class CategoryApiTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();
    private readonly CancellationToken _cancellation = TestContext.Current.CancellationToken;

    [Fact]
    public async Task A_category_can_be_created_renamed_and_removed()
    {
        var created = await _client.PostAsJsonAsync("/api/Category", new { name = "Livros" }, _cancellation);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var address = created.Headers.Location!.PathAndQuery;
        var category = await created.ReadJsonAsync();
        Assert.Equal("Livros", (string?)category["name"]);
        Assert.EndsWith($"/{category["id"]}", address, StringComparison.Ordinal);

        var renamed = await _client.PutAsJsonAsync(address, new { name = "Livros e revistas" }, _cancellation);
        Assert.Equal(HttpStatusCode.NoContent, renamed.StatusCode);
        Assert.Equal("Livros e revistas", (string?)(await _client.GetJsonAsync(address))!["name"]);

        var removed = await _client.DeleteAsync(address, _cancellation);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, await _client.StatusOfAsync(address));
    }

    [Fact]
    public async Task The_list_comes_sorted_by_name()
    {
        var names = (await _client.GetJsonAsync("/api/Category"))!.AsArray()
            .Select(category => (string)category!["name"]!)
            .Where(name => name != "Livros" && name != "Livros e revistas");

        Assert.Equal(["Canecas", "Decoração", "Periféricos", "Vestuário"], names);
    }

    [Fact]
    public async Task A_category_with_products_cannot_be_removed()
    {
        var mugs = (await _client.GetJsonAsync("/api/Category"))![0]!;

        var response = await _client.DeleteAsync($"/api/Category/{mugs["id"]}", _cancellation);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("A categoria ainda tem produtos.", (string?)(await response.ReadJsonAsync())["detail"]);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("ab")]
    public async Task A_bad_name_is_refused_with_the_reason(string? name)
    {
        var response = await _client.PostAsJsonAsync("/api/Category", new { name }, _cancellation);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains("'Name' deve", (string?)(await response.ReadJsonAsync())["errors"]!["Name"]![0]);
    }

    [Fact]
    public async Task An_unknown_category_is_not_found()
    {
        var update = await _client.PutAsJsonAsync("/api/Category/999999", new { name = "Livros" }, _cancellation);
        var removal = await _client.DeleteAsync("/api/Category/999999", _cancellation);

        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, removal.StatusCode);
    }
}
