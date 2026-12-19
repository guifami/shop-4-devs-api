namespace Shop4Devs.Tests;

public sealed class ProductApiTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();
    private readonly CancellationToken _cancellation = TestContext.Current.CancellationToken;

    private static JsonObject Keyboard(int categoryId = 1) => new()
    {
        ["categoryId"] = categoryId,
        ["name"] = "Teclado mecânico",
        ["description"] = "Teclado mecânico com luz e switches silenciosos.",
        ["price"] = 349.90m,
        ["stock"] = 5,
        ["image"] = Convert.ToBase64String([1, 2, 3]),
    };

    [Fact]
    public async Task A_product_can_be_created_changed_and_removed()
    {
        var created = await _client.PostAsJsonAsync("/api/Product", Keyboard(), _cancellation);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var address = created.Headers.Location!.PathAndQuery;
        var product = (await created.ReadJsonAsync()).AsObject();
        Assert.True(JsonNode.DeepEquals(product, await _client.GetJsonAsync(address)));
        product.Remove("id");
        Assert.True(JsonNode.DeepEquals(Keyboard(), product));

        var cheaper = Keyboard();
        cheaper["price"] = 299.90m;
        cheaper["image"] = null;
        var changed = await _client.PutAsJsonAsync(address, cheaper, _cancellation);
        Assert.Equal(HttpStatusCode.NoContent, changed.StatusCode);
        var stored = (await _client.GetJsonAsync(address))!;
        Assert.Equal(299.90m, (decimal?)stored["price"]);
        Assert.Null(stored["image"]);

        var removed = await _client.DeleteAsync(address, _cancellation);
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, await _client.StatusOfAsync(address));
    }

    [Fact]
    public async Task The_shop_starts_with_products()
    {
        var names = (await _client.GetJsonAsync("/api/Product"))!.AsArray()
            .Select(product => (string)product!["name"]!);

        Assert.Contains("Caneca VS Code", names);
        Assert.Contains("Teclado Keychron Q1 Pro", names);
    }

    [Theory]
    [InlineData("categoryId", "0", "CategoryId")]
    [InlineData("name", "\"ab\"", "Name")]
    [InlineData("description", "\"curta demais\"", "Description")]
    [InlineData("description", "null", "Description")]
    [InlineData("price", "-0.01", "Price")]
    [InlineData("price", "1.999", "Price")]
    [InlineData("stock", "-1", "Stock")]
    public async Task A_bad_value_is_refused_with_the_name_of_the_field(string field, string value, string expected)
    {
        var product = Keyboard();
        product[field] = JsonNode.Parse(value);

        var response = await _client.PostAsJsonAsync("/api/Product", product, _cancellation);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal([expected], (await response.ReadJsonAsync())["errors"]!.AsObject().Select(error => error.Key));
    }

    [Fact]
    public async Task An_image_above_the_limit_is_refused()
    {
        var product = Keyboard();
        product["image"] = Convert.ToBase64String(new byte[(2 * 1024 * 1024) + 1]);

        var response = await _client.PostAsJsonAsync("/api/Product", product, _cancellation);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("'Image' deve ter no máximo 2 MB.", (string?)(await response.ReadJsonAsync())["errors"]!["Image"]![0]);
    }

    [Fact]
    public async Task A_product_needs_a_category_that_exists()
    {
        var response = await _client.PostAsJsonAsync("/api/Product", Keyboard(categoryId: 999999), _cancellation);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("A categoria do produto não existe.", (string?)(await response.ReadJsonAsync())["detail"]);
    }

    [Fact]
    public async Task An_unknown_product_is_not_found()
    {
        var address = $"/api/Product/{Guid.NewGuid()}";

        var update = await _client.PutAsJsonAsync(address, Keyboard(), _cancellation);
        var removal = await _client.DeleteAsync(address, _cancellation);

        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, removal.StatusCode);
    }
}
