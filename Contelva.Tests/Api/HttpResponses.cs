using System.Text.Json;

namespace Contelva.Tests.Api;

internal static class HttpResponses
{
    /// <summary>The body of a successful response. A failed one is shown with its body.</summary>
    public static async Task<JsonElement> ReadAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.IsSuccessStatusCode, $"{(int)response.StatusCode} {body}");
        return JsonDocument.Parse(body).RootElement;
    }
}
