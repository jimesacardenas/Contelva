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
    public async Task The_years_with_tax_rules_are_listed_to_a_signed_in_user_only()
    {
        const string url = "/api/app/profiles/years";
        var client = await api.SignInAsNewUserAsync();

        var years = await ReadAsync(await client.GetAsync(url));

        Assert.Equal([2026, 2027], years.EnumerateArray().Select(x => x.GetInt32()));
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.CreateAnonymousClient().GetAsync(url)).StatusCode);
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
    [InlineData("unsupportedCases", "[99]")]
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

    [Theory]
    [InlineData(0, "módulos")]
    [InlineData(1, "estimación directa simplificada")]
    [InlineData(2, "IVA anual")]
    [InlineData(3, "recargo de equivalencia")]
    [InlineData(4, "REAGP")]
    [InlineData(5, "actividad exenta o prorrata")]
    [InlineData(6, "criterio de caja en IVA")]
    [InlineData(7, "criterio de cobros y pagos en IRPF")]
    [InlineData(8, "operaciones intracomunitarias")]
    [InlineData(9, "clientes de fuera de España")]
    [InlineData(10, "exportaciones")]
    [InlineData(11, "Canarias")]
    [InlineData(12, "Ceuta")]
    [InlineData(13, "Melilla")]
    [InlineData(14, "territorio foral")]
    [InlineData(15, "sociedad")]
    [InlineData(16, "empleados")]
    [InlineData(17, "250.000 € o más de cifra de negocios")]
    [InlineData(18, "deducción por vivienda en el 130")]
    [InlineData(19, "pago fraccionado por cuartas partes o del 25 %")]
    public async Task An_unsupported_case_returns_its_cause_and_saves_nothing(int unsupportedCase, string cause)
    {
        var client = await api.SignInAsNewUserAsync();
        var profile = Profile();
        profile["unsupportedCases"] = new JsonArray(unsupportedCase);

        await AssertUnsupportedAsync(await client.PutAsJsonAsync(Url(2027), profile), cause);

        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(Url(2027))).StatusCode);
    }

    [Theory]
    [InlineData("2020-03-15", 250000, false)]
    [InlineData("2020-03-15", 249999.99, true)]
    // 126,028 in the second half of 2025 are 250,001.20 in a full year; 126,027 are 249,999.21.
    [InlineData("2025-07-01", 126028, false)]
    [InlineData("2025-07-01", 126027, true)]
    public async Task The_turnover_limit_uses_the_turnover_of_a_full_year(string start, double turnover, bool supported)
    {
        var client = await api.SignInAsNewUserAsync();
        var profile = Profile();
        profile["activityStartDate"] = start;
        profile["referenceTurnover"] = (decimal)turnover;

        var response = await client.PutAsJsonAsync(Url(2027), profile);

        if (supported)
        {
            await ReadAsync(response);
        }
        else
        {
            await AssertUnsupportedAsync(response, "250.000 € o más de cifra de negocios");
        }
    }

    [Fact]
    public async Task Every_cause_is_returned_and_the_saved_profile_stays_as_it_was()
    {
        var client = await api.SignInAsNewUserAsync();
        await ReadAsync(await client.PutAsJsonAsync(Url(2027), Profile()));
        var profile = Profile();
        profile["unsupportedCases"] = new JsonArray(11, 16);
        profile["referenceTurnover"] = 300000m;
        profile["openingVatCredit"] = null;

        await AssertUnsupportedAsync(
            await client.PutAsJsonAsync(Url(2027), profile),
            "Canarias; empleados; 250.000 € o más de cifra de negocios",
            "CanaryIslands,Employees,TurnoverLimit");

        AssertSameData(Profile(), await ReadAsync(await client.GetAsync(Url(2027))));
    }

    [Theory]
    [InlineData(Professional, "2020-03-15", 69.99, 0, 0)] // Required
    [InlineData(Professional, "2020-03-15", 70.00, 0, 1)] // Exempt by withholdings
    [InlineData(Business, "2020-03-15", null, -1500, 2)] // Exempt by refund
    [InlineData(Professional, "2027-02-01", 0.0, 0, 3)] // Depends on each quarter
    public async Task The_profile_says_whether_the_model_130_has_to_be_filed(
        int activityType, string start, double? withheldPct, int balance, int expected)
    {
        var client = await api.SignInAsNewUserAsync();
        var profile = Profile();
        profile["activityType"] = activityType;
        profile["activityStartDate"] = start;
        profile["previousYearWithheldPct"] = (decimal?)withheldPct;
        profile["referenceTaxBalance"] = balance;
        profile["referenceInstalments"] = 0;

        var saved = await ReadAsync(await client.PutAsJsonAsync(Url(2027), profile));
        var read = await ReadAsync(await client.GetAsync(Url(2027)));

        Assert.Equal(expected, saved.GetProperty("model130").GetInt32());
        Assert.Equal(expected, read.GetProperty("model130").GetInt32());
    }

    private static async Task AssertUnsupportedAsync(HttpResponseMessage response, string causes, string? names = null)
    {
        var body = await response.Content.ReadAsStringAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var error = JsonDocument.Parse(body).RootElement.GetProperty("error");
        Assert.Equal($"Contelva aún no soporta tu caso: {causes}.", error.GetProperty("message").GetString());
        if (names is not null)
        {
            Assert.Equal(names, error.GetProperty("data").GetProperty("CaseNames").GetString());
        }
    }
}
