namespace Shop4Devs.Tests;

internal static class HttpExtensions
{
    public static async Task<JsonNode> ReadJsonAsync(this HttpResponseMessage response) =>
        (await response.Content.ReadFromJsonAsync<JsonNode>(TestContext.Current.CancellationToken))!;

    public static Task<JsonNode?> GetJsonAsync(this HttpClient client, string address) =>
        client.GetFromJsonAsync<JsonNode>(address, TestContext.Current.CancellationToken);

    public static async Task<HttpStatusCode> StatusOfAsync(this HttpClient client, string address) =>
        (await client.GetAsync(address, TestContext.Current.CancellationToken)).StatusCode;
}
