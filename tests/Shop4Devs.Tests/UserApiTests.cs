using Dapper;

namespace Shop4Devs.Tests;

public sealed class UserApiTests(ApiFactory factory)
{
    private readonly HttpClient _client = factory.CreateClient();
    private readonly CancellationToken _cancellation = TestContext.Current.CancellationToken;

    private Task<HttpResponseMessage> Register(string name, string? email, string? password) =>
        _client.PostAsJsonAsync("/api/User", new { name, email, password }, _cancellation);

    [Fact]
    public async Task A_user_is_found_by_id_and_by_name_without_the_password()
    {
        var created = await Register("ana", "ana@example.com", "a long password");

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var user = await created.ReadJsonAsync();
        Assert.Equal(["id", "name", "email"], user.AsObject().Select(field => field.Key));
        Assert.True(JsonNode.DeepEquals(user, await _client.GetJsonAsync($"/api/User/{user["id"]}")));
        Assert.True(JsonNode.DeepEquals(user, await _client.GetJsonAsync("/api/User/ana")));
    }

    [Fact]
    public async Task Only_the_hash_of_the_password_is_stored()
    {
        await Register("bia", "bia@example.com", "a long password");

        await using var database = factory.OpenDatabase();
        var stored = await database.QuerySingleAsync<string>(
            "SELECT Password FROM TB_USUARIOS WHERE Name = 'bia'");

        Assert.True(BCrypt.Net.BCrypt.Verify("a long password", stored));
    }

    [Theory]
    [InlineData("carla", "other@example.com")]
    [InlineData("other", "carla@example.com")]
    public async Task The_name_and_the_email_are_unique(string name, string email)
    {
        await Register("carla", "carla@example.com", "a long password");

        var response = await Register(name, email, "a long password");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal("Usuário já existe!", (string?)(await response.ReadJsonAsync())["detail"]);
    }

    [Fact]
    public async Task Sql_inside_the_name_is_only_text()
    {
        await Register("duda", "duda@example.com", "a long password");

        Assert.Equal(HttpStatusCode.NotFound, await _client.StatusOfAsync("/api/User/' OR '1'='1"));
        Assert.Equal(HttpStatusCode.NotFound, await _client.StatusOfAsync($"/api/User/{Guid.NewGuid()}"));
    }

    [Theory]
    [InlineData("not an e-mail", "a long password", "Email")]
    [InlineData(null, "a long password", "Email")]
    [InlineData("eva@example.com", "short", "Password")]
    [InlineData("eva@example.com", null, "Password")]
    [InlineData("eva@example.com", "çççççççççççççççççççççççççççççççççççççç", "Password")]
    public async Task Bad_data_is_refused_with_the_name_of_the_field(string? email, string? password, string field)
    {
        var response = await Register("eva", email, password);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal([field], (await response.ReadJsonAsync())["errors"]!.AsObject().Select(error => error.Key));
    }
}
