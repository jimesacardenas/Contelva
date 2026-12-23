using System.Globalization;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using static Contelva.Tests.Api.HttpResponses;

namespace Contelva.Tests.Api;

[Collection(ApiCollection.Name)]
public class IncomeTests(ContelvaApi api)
{
    private const string Url = "/api/app/incomes";

    private static string VoidUrl(string id) => $"{Url}/{id}/void";

    private static JsonObject Income(string number = "F-001") => new()
    {
        ["number"] = number,
        ["customer"] = "Cliente Ficticio SL",
        ["issueDate"] = "2027-02-10",
        ["operationDate"] = null,
        ["base"] = 1000.00m,
        ["vatRate"] = 21,
        ["withholdingRate"] = 15,
    };

    private static async Task<JsonElement> CreateAsync(HttpClient client, JsonObject income) =>
        await ReadAsync(await client.PostAsJsonAsync(Url, income));

    private static async Task<JsonElement> ListAsync(HttpClient client, string query = "year=2027") =>
        await ReadAsync(await client.GetAsync($"{Url}?{query}"));

    private static string[] Numbers(JsonElement list) =>
        [.. list.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("number").GetString()!)];

    private static string Id(JsonElement income) => income.GetProperty("id").GetString()!;

    [Fact]
    public async Task A_saved_income_is_listed_with_the_amounts_calculated_by_the_server()
    {
        var client = await api.SignInAsNewUserAsync();
        var income = Income();
        income["operationDate"] = "2027-02-01";
        // Amounts and origin sent by the client are ignored.
        income["vatAmount"] = 1m;
        income["withholdingAmount"] = 1m;
        income["source"] = "ocr";

        var saved = await CreateAsync(client, income);
        var listed = Assert.Single((await ListAsync(client)).GetProperty("items").EnumerateArray());

        foreach (var actual in new[] { saved, listed })
        {
            Assert.Equal("F-001", actual.GetProperty("number").GetString());
            Assert.Equal("Cliente Ficticio SL", actual.GetProperty("customer").GetString());
            Assert.Equal("2027-02-10", actual.GetProperty("issueDate").GetString());
            Assert.Equal("2027-02-01", actual.GetProperty("operationDate").GetString());
            Assert.Equal("2027-02-01", actual.GetProperty("accrualDate").GetString());
            Assert.Equal(1000m, actual.GetProperty("base").GetDecimal());
            Assert.Equal(21m, actual.GetProperty("vatRate").GetDecimal());
            Assert.Equal(210m, actual.GetProperty("vatAmount").GetDecimal());
            Assert.Equal(15m, actual.GetProperty("withholdingRate").GetDecimal());
            Assert.Equal(150m, actual.GetProperty("withholdingAmount").GetDecimal());
            Assert.Equal(0, actual.GetProperty("source").GetInt32());
            Assert.Equal(JsonValueKind.Null, actual.GetProperty("voidedAt").ValueKind);
        }
    }

    [Theory]
    [InlineData("0.50", 21, 0, "0.11", "0")] // CP-11
    [InlineData("100", 10, 7, "10", "7")]
    [InlineData("100", 4, 19, "4", "19")]
    [InlineData("0.50", 21, 19, "0.11", "0.10")]
    [InlineData("9999999999.99", 21, 19, "2100000000.00", "1900000000.00")]
    public async Task Each_amount_is_rounded_away_from_zero(string @base, int vatRate, int withholdingRate, string vat, string withheld)
    {
        var client = await api.SignInAsNewUserAsync();
        var income = Income();
        income["base"] = JsonNode.Parse(@base);
        income["vatRate"] = vatRate;
        income["withholdingRate"] = withholdingRate;

        var saved = await CreateAsync(client, income);

        Assert.Equal(decimal.Parse(vat, CultureInfo.InvariantCulture), saved.GetProperty("vatAmount").GetDecimal());
        Assert.Equal(decimal.Parse(withheld, CultureInfo.InvariantCulture), saved.GetProperty("withholdingAmount").GetDecimal());
    }

    [Fact]
    public async Task An_income_without_vat_is_rejected_with_the_reason()
    {
        var client = await api.SignInAsNewUserAsync();
        var income = Income();
        income["vatRate"] = 0;

        var response = await client.PostAsJsonAsync(Url, income);
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var message = JsonDocument.Parse(body).RootElement.GetProperty("error").GetProperty("message").GetString()!;
        foreach (var kind in new[] { "exento", "no sujeto", "exportación", "tipo 0 %" })
        {
            Assert.Contains(kind, message);
        }

        Assert.Empty(Numbers(await ListAsync(client)));
    }

    [Theory]
    [InlineData("number", null)]
    [InlineData("number", "\"   \"")]
    [InlineData("number", "\"123456789012345678901234567890123456789012345678901\"")]
    [InlineData("number", "\"F\\u0000\"")]
    [InlineData("number", "\"F-001\\u200B\"")]
    [InlineData("number", "\"F\\u2028001\"")]
    [InlineData("number", "\"F-001\\uDB40\\uDC41\"")] // An invisible character above U+FFFF.
    [InlineData("customer", null)]
    [InlineData("customer", "\"a\\nb\"")]
    [InlineData("issueDate", null)]
    [InlineData("base", null)]
    [InlineData("base", "0")]
    [InlineData("base", "-1")]
    [InlineData("base", "0.001")]
    [InlineData("base", "10000000000")]
    [InlineData("vatRate", null)]
    [InlineData("vatRate", "5")]
    [InlineData("withholdingRate", null)]
    [InlineData("withholdingRate", "1")]
    public async Task Invalid_data_is_rejected_and_nothing_is_saved(string field, string? json)
    {
        var client = await api.SignInAsNewUserAsync();
        var income = Income();
        income[field] = json is null ? null : JsonNode.Parse(json);

        var response = await client.PostAsJsonAsync(Url, income);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(field, await response.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
        Assert.Empty(Numbers(await ListAsync(client)));
    }

    [Theory]
    [InlineData("2025-12-31", null)]
    [InlineData("2027-01-05", "2028-01-01")]
    public async Task An_income_accrued_in_a_year_without_tax_rules_is_rejected(string issueDate, string? operationDate)
    {
        var client = await api.SignInAsNewUserAsync();
        var income = Income();
        income["issueDate"] = issueDate;
        income["operationDate"] = operationDate;

        var response = await client.PostAsJsonAsync(Url, income);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("Contelva no tiene reglas fiscales", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task The_operation_date_decides_the_quarter()
    {
        var client = await api.SignInAsNewUserAsync();
        var income = Income();
        income["operationDate"] = "2027-09-28";
        income["issueDate"] = "2027-10-05";

        await CreateAsync(client, income);

        Assert.Equal(["F-001"], Numbers(await ListAsync(client, "year=2027&quarter=3")));
        Assert.Empty(Numbers(await ListAsync(client, "year=2027&quarter=4")));
    }

    [Fact]
    public async Task The_list_is_filtered_by_year_and_quarter_and_paged_from_the_newest()
    {
        var client = await api.SignInAsNewUserAsync();
        foreach (var (number, date) in new[]
                 {
                     ("A", "2026-12-31"), ("B", "2027-01-01"), ("C", "2027-03-31"),
                     ("D", "2027-04-01"), ("E", "2027-12-31"),
                 })
        {
            var income = Income(number);
            income["issueDate"] = date;
            await CreateAsync(client, income);
        }

        Assert.Equal(["E", "D", "C", "B"], Numbers(await ListAsync(client)));
        Assert.Equal(["C", "B"], Numbers(await ListAsync(client, "year=2027&quarter=1")));
        Assert.Equal(["E"], Numbers(await ListAsync(client, "year=2027&quarter=4")));
        Assert.Equal(["A"], Numbers(await ListAsync(client, "year=2026")));

        var page = await ListAsync(client, "year=2027&skipCount=1&maxResultCount=2");

        Assert.Equal(["D", "C"], Numbers(page));
        Assert.Equal(4, page.GetProperty("totalCount").GetInt32());
    }

    [Theory]
    [InlineData("", HttpStatusCode.BadRequest)]
    [InlineData("year=2027&quarter=0", HttpStatusCode.BadRequest)]
    [InlineData("year=2027&quarter=5", HttpStatusCode.BadRequest)]
    [InlineData("year=2027&skipCount=-1", HttpStatusCode.BadRequest)]
    [InlineData("year=2028", HttpStatusCode.UnprocessableEntity)]
    public async Task An_invalid_filter_is_rejected(string query, HttpStatusCode expected)
    {
        var client = await api.SignInAsNewUserAsync();

        Assert.Equal(expected, (await client.GetAsync($"{Url}?{query}")).StatusCode);
    }

    [Fact]
    public async Task A_number_cannot_be_repeated_within_the_issue_year()
    {
        var client = await api.SignInAsNewUserAsync();
        await CreateAsync(client, Income());

        var response = await client.PostAsJsonAsync(Url, Income("  F-001  "));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains("F-001", await response.Content.ReadAsStringAsync());
        // Another case is another number, and so is the same one in another year.
        await CreateAsync(client, Income("f-001"));
        var previousYear = Income();
        previousYear["issueDate"] = "2026-12-20";
        previousYear["operationDate"] = "2027-01-02";
        await CreateAsync(client, previousYear);
        Assert.Equal(3, Numbers(await ListAsync(client)).Length);
    }

    [Fact]
    public async Task Simultaneous_saves_of_a_number_keep_a_single_income()
    {
        var client = await api.SignInAsNewUserAsync();

        var responses = await Task.WhenAll(
            Enumerable.Range(0, 5).Select(_ => client.PostAsJsonAsync(Url, Income())));

        Assert.Single(responses, response => response.StatusCode == HttpStatusCode.OK);
        Assert.Equal(4, responses.Count(response => response.StatusCode == HttpStatusCode.Conflict));
        Assert.Single(Numbers(await ListAsync(client)));
    }

    [Fact]
    public async Task The_database_rejects_a_repeated_number()
    {
        var client = await api.SignInAsNewUserAsync();
        await CreateAsync(client, Income());

        var error = await Assert.ThrowsAsync<Npgsql.PostgresException>(async () => await api.DuplicateRowAsync("AppIncomes", await ContelvaApi.UserIdAsync(client)));

        Assert.Equal(Npgsql.PostgresErrorCodes.UniqueViolation, error.SqlState);
    }

    [Fact]
    public async Task A_voided_income_stays_in_the_list_and_frees_its_number()
    {
        var client = await api.SignInAsNewUserAsync();
        var id = Id(await CreateAsync(client, Income()));

        var voided = await ReadAsync(await client.PostAsync(VoidUrl(id), null));
        var again = await ReadAsync(await client.PostAsync(VoidUrl(id), null));
        await CreateAsync(client, Income());

        var voidedAt = voided.GetProperty("voidedAt").GetDateTime();
        Assert.Equal(voidedAt, again.GetProperty("voidedAt").GetDateTime(), TimeSpan.FromMilliseconds(1));
        var items = (await ListAsync(client)).GetProperty("items").EnumerateArray().ToList();
        Assert.Equal(2, items.Count);
        var listed = Assert.Single(items, x => Id(x) == id);
        Assert.Equal(voidedAt, listed.GetProperty("voidedAt").GetDateTime(), TimeSpan.FromMilliseconds(1));
    }

    [Fact]
    public async Task Simultaneous_voids_all_succeed_and_keep_one_date()
    {
        var client = await api.SignInAsNewUserAsync();
        var url = VoidUrl(Id(await CreateAsync(client, Income())));

        var responses = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => client.PostAsync(url, null)));

        var dates = new List<DateTime>();
        foreach (var response in responses)
        {
            dates.Add((await ReadAsync(response)).GetProperty("voidedAt").GetDateTime());
        }

        Assert.Single(dates.Distinct());
    }

    [Fact]
    public async Task An_income_cannot_be_edited_or_deleted()
    {
        var client = await api.SignInAsNewUserAsync();
        var url = $"{Url}/{Id(await CreateAsync(client, Income()))}";

        var responses = new[]
        {
            await client.PutAsJsonAsync(url, Income("F-002")),
            await client.DeleteAsync(url),
        };

        Assert.All(responses, response => Assert.False(response.IsSuccessStatusCode));
        Assert.Equal(["F-001"], Numbers(await ListAsync(client)));
    }

    [Fact]
    public async Task Nobody_sees_or_voids_the_income_of_another_user()
    {
        var ana = await api.SignInAsNewUserAsync();
        var luis = await api.SignInAsNewUserAsync();
        var anaIncome = Id(await CreateAsync(ana, Income()));

        Assert.Equal(0, (await ListAsync(luis)).GetProperty("totalCount").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, (await luis.PostAsync(VoidUrl(anaIncome), null)).StatusCode);

        // The owner sent by the client is ignored, and each user has their own numbers.
        var luisIncome = Income();
        luisIncome["userId"] = await ContelvaApi.UserIdAsync(ana);
        await CreateAsync(luis, luisIncome);

        var anaList = Assert.Single((await ListAsync(ana)).GetProperty("items").EnumerateArray());
        Assert.Equal(anaIncome, Id(anaList));
        Assert.Equal(JsonValueKind.Null, anaList.GetProperty("voidedAt").ValueKind);
        Assert.Equal(1, (await ListAsync(luis)).GetProperty("totalCount").GetInt32());
    }

    [Fact]
    public async Task Incomes_need_a_session()
    {
        var client = api.CreateAnonymousClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync($"{Url}?year=2027")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync(Url, Income())).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsync(VoidUrl(Guid.NewGuid().ToString()), null)).StatusCode);
    }
}
