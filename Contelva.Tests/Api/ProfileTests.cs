using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Contelva.Tests.Api;

[Collection(ApiCollection.Name)]
public class ProfileTests(ContelvaApi api)
{
    private const int Professional = 0;
    private const int Business = 1;

    private static string Url(int year) => $"/api/app/profiles/{year}";

    private static JsonObject Profile() => new()
    {
        ["activityType"] = Professional,
        ["activityStartDate"] = "2020-03-15",
        ["previousYearNetIncome"] = 18000.50m,
        ["previousYearWithheldPct"] = 69.99m,
        ["openingVatCredit"] = 120.25m,
        ["referenceTurnover"] = 42000.00m,
        ["referenceTaxBalance"] = -1500.75m,
        ["referenceInstalments"] = 1600.00m,
    };

    private static async Task<JsonElement> ReadAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.IsSuccessStatusCode, $"{(int)response.StatusCode} {body}");
        return JsonDocument.Parse(body).RootElement;
    }

    private static void AssertSameData(JsonObject expected, JsonElement actual)
    {
        foreach (var (name, value) in expected)
        {
            Assert.True(
                JsonNode.DeepEquals(value, JsonNode.Parse(actual.GetProperty(name).GetRawText())),
                $"{name}: expected {value?.ToJsonString() ?? "null"}, got {actual.GetProperty(name).GetRawText()}");
        }
    }

    [Fact]
    public async Task A_saved_profile_is_read_back_with_all_its_data()
    {
        var client = await api.SignInAsNewUserAsync();
        var profile = Profile();

        var saved = await ReadAsync(await client.PutAsJsonAsync(Url(2027), profile));
        var read = await ReadAsync(await client.GetAsync(Url(2027)));

        Assert.Equal(2027, read.GetProperty("year").GetInt32());
        AssertSameData(profile, saved);
        AssertSameData(profile, read);
    }

    [Fact]
    public async Task Saving_again_replaces_the_profile_of_that_year_only()
    {
        var client = await api.SignInAsNewUserAsync();
        await ReadAsync(await client.PutAsJsonAsync(Url(2027), Profile()));
        var changed = Profile();
        changed["activityType"] = Business;
        changed["previousYearWithheldPct"] = null;
        changed["referenceTurnover"] = 1000m;

        await ReadAsync(await client.PutAsJsonAsync(Url(2027), changed));

        AssertSameData(changed, await ReadAsync(await client.GetAsync(Url(2027))));
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(Url(2026))).StatusCode);
    }

    [Fact]
    public async Task Simultaneous_saves_keep_a_single_profile()
    {
        var client = await api.SignInAsNewUserAsync();

        var responses = await Task.WhenAll(
            Enumerable.Range(0, 5).Select(_ => client.PutAsJsonAsync(Url(2027), Profile())));

        Assert.All(responses, response => Assert.Contains(response.StatusCode, new[] { HttpStatusCode.OK, HttpStatusCode.Conflict }));
        Assert.Equal(1L, await api.ScalarAsync("""SELECT count(*) FROM "AppTaxProfiles" WHERE "UserId" = @user""", await ContelvaApi.UserIdAsync(client)));
    }

    [Fact]
    public async Task The_database_rejects_a_second_profile_for_the_same_user_and_year()
    {
        var client = await api.SignInAsNewUserAsync();
        await ReadAsync(await client.PutAsJsonAsync(Url(2027), Profile()));

        var error = await Assert.ThrowsAsync<Npgsql.PostgresException>(async () => await api.ScalarAsync(
            """
            INSERT INTO "AppTaxProfiles"
            SELECT (jsonb_populate_record(p, jsonb_build_object('Id', gen_random_uuid()))).*
            FROM "AppTaxProfiles" p WHERE "UserId" = @user
            """,
            await ContelvaApi.UserIdAsync(client)));

        Assert.Equal(Npgsql.PostgresErrorCodes.UniqueViolation, error.SqlState);
    }

    [Fact]
    public async Task Nobody_reads_or_changes_the_profile_of_another_user()
    {
        var ana = await api.SignInAsNewUserAsync();
        var luis = await api.SignInAsNewUserAsync();
        var anaProfile = Profile();
        await ReadAsync(await ana.PutAsJsonAsync(Url(2027), anaProfile));

        Assert.Equal(HttpStatusCode.NotFound, (await luis.GetAsync(Url(2027))).StatusCode);

        // The owner sent by the client is ignored.
        var luisProfile = Profile();
        luisProfile["referenceTurnover"] = 1m;
        luisProfile["userId"] = await ContelvaApi.UserIdAsync(ana);
        await ReadAsync(await luis.PutAsJsonAsync(Url(2027), luisProfile));
        luisProfile.Remove("userId");

        AssertSameData(anaProfile, await ReadAsync(await ana.GetAsync(Url(2027))));
        AssertSameData(luisProfile, await ReadAsync(await luis.GetAsync(Url(2027))));
    }

    [Fact]
    public async Task Profiles_need_a_session()
    {
        var client = api.CreateAnonymousClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(Url(2027))).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PutAsJsonAsync(Url(2027), Profile())).StatusCode);
    }

    [Theory]
    [InlineData(2025)]
    [InlineData(2028)]
    public async Task A_year_without_tax_rules_is_rejected(int year)
    {
        var client = await api.SignInAsNewUserAsync();

        var saved = await client.PutAsJsonAsync(Url(year), Profile());
        var read = await client.GetAsync(Url(year));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, saved.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, read.StatusCode);
        Assert.Contains($"Contelva no tiene reglas fiscales para {year}", await saved.Content.ReadAsStringAsync());
    }

    [Theory]
    [InlineData("activityType", null)]
    [InlineData("activityType", "7")]
    [InlineData("activityStartDate", null)]
    [InlineData("activityStartDate", "\"2028-01-01\"")]
    [InlineData("previousYearNetIncome", null)]
    [InlineData("previousYearNetIncome", "10000000000")]
    [InlineData("previousYearNetIncome", "0.001")]
    [InlineData("previousYearWithheldPct", null)]
    [InlineData("previousYearWithheldPct", "-0.01")]
    [InlineData("previousYearWithheldPct", "100.01")]
    [InlineData("previousYearWithheldPct", "69.999")]
    [InlineData("openingVatCredit", null)]
    [InlineData("openingVatCredit", "-1")]
    [InlineData("referenceTurnover", null)]
    [InlineData("referenceTurnover", "-1")]
    [InlineData("referenceTaxBalance", null)]
    [InlineData("referenceInstalments", null)]
    [InlineData("referenceInstalments", "-1")]
    public async Task Invalid_data_is_rejected_and_nothing_is_saved(string field, string? json)
    {
        var client = await api.SignInAsNewUserAsync();
        var profile = Profile();
        profile[field] = json is null ? null : JsonNode.Parse(json);

        var response = await client.PutAsJsonAsync(Url(2027), profile);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(field, await response.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(Url(2027))).StatusCode);
    }

    [Fact]
    public async Task A_business_has_no_withheld_percentage()
    {
        var client = await api.SignInAsNewUserAsync();
        var profile = Profile();
        profile["activityType"] = Business;

        var saved = await ReadAsync(await client.PutAsJsonAsync(Url(2027), profile));

        Assert.Equal(JsonValueKind.Null, saved.GetProperty("previousYearWithheldPct").ValueKind);
    }

    [Fact]
    public async Task A_saved_opening_vat_credit_survives_adding_the_previous_year()
    {
        var client = await api.SignInAsNewUserAsync();
        await ReadAsync(await client.PutAsJsonAsync(Url(2027), Profile()));
        await ReadAsync(await client.PutAsJsonAsync(Url(2026), Profile()));
        var changed = Profile();
        changed["openingVatCredit"] = null;
        changed["referenceTurnover"] = 1m;

        var saved = await ReadAsync(await client.PutAsJsonAsync(Url(2027), changed));

        Assert.Equal(Profile()["openingVatCredit"]!.GetValue<decimal>(), saved.GetProperty("openingVatCredit").GetDecimal());
    }

    [Fact]
    public async Task The_opening_vat_credit_is_ignored_when_the_previous_year_is_in_Contelva()
    {
        var client = await api.SignInAsNewUserAsync();
        await ReadAsync(await client.PutAsJsonAsync(Url(2026), Profile()));
        var profile = Profile();
        profile["openingVatCredit"] = null;

        var withoutIt = await ReadAsync(await client.PutAsJsonAsync(Url(2027), profile));
        var withIt = await ReadAsync(await client.PutAsJsonAsync(Url(2027), Profile()));

        Assert.Equal(JsonValueKind.Null, withoutIt.GetProperty("openingVatCredit").ValueKind);
        Assert.Equal(JsonValueKind.Null, withIt.GetProperty("openingVatCredit").ValueKind);
    }
}
