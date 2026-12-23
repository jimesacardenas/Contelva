using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using static Contelva.Tests.Api.HttpResponses;

namespace Contelva.Tests.Api;

[Collection(ApiCollection.Name)]
public class ExpenseTests(ContelvaApi api)
{
    private const string Url = "/api/app/expenses";

    private static string VoidUrl(string id) => $"{Url}/{id}/void";

    private static JsonObject Expense(string supplier = "Proveedor Ficticio SL") => new()
    {
        ["supplier"] = supplier,
        ["date"] = "2027-02-10",
        ["concept"] = "Material de oficina",
        ["base"] = 100.00m,
        ["vatAmount"] = 21.00m,
        ["vatDeductiblePct"] = 50,
        ["incomeTaxDeductiblePct"] = 0,
    };

    private static async Task<JsonElement> CreateAsync(HttpClient client, JsonObject expense) =>
        await ReadAsync(await client.PostAsJsonAsync(Url, expense));

    private static async Task<JsonElement> ListAsync(HttpClient client, string query = "year=2027") =>
        await ReadAsync(await client.GetAsync($"{Url}?{query}"));

    private static string[] Suppliers(JsonElement list) =>
        [.. list.GetProperty("items").EnumerateArray().Select(x => x.GetProperty("supplier").GetString()!)];

    private static string Id(JsonElement expense) => expense.GetProperty("id").GetString()!;

    [Fact]
    public async Task A_saved_expense_is_listed_as_it_was_typed()
    {
        var client = await api.SignInAsNewUserAsync();
        var expense = Expense("  Proveedor Ficticio SL  ");
        expense["concept"] = "  Material de oficina  ";
        // The origin is set by the server.
        expense["source"] = "ocr";

        var saved = await CreateAsync(client, expense);
        var listed = Assert.Single((await ListAsync(client)).GetProperty("items").EnumerateArray());

        foreach (var actual in new[] { saved, listed })
        {
            Assert.Equal("Proveedor Ficticio SL", actual.GetProperty("supplier").GetString());
            Assert.Equal("2027-02-10", actual.GetProperty("date").GetString());
            Assert.Equal("Material de oficina", actual.GetProperty("concept").GetString());
            Assert.Equal(100m, actual.GetProperty("base").GetDecimal());
            Assert.Equal(21m, actual.GetProperty("vatAmount").GetDecimal());
            Assert.Equal(50m, actual.GetProperty("vatDeductiblePct").GetDecimal());
            Assert.Equal(0m, actual.GetProperty("incomeTaxDeductiblePct").GetDecimal());
            Assert.Equal(0, actual.GetProperty("source").GetInt32());
            Assert.Equal(JsonValueKind.Null, actual.GetProperty("voidedAt").ValueKind);
        }
    }

    [Fact]
    public async Task The_deductible_percentages_are_100_when_they_are_not_sent()
    {
        var client = await api.SignInAsNewUserAsync();
        var expense = Expense();
        expense.Remove("vatDeductiblePct");
        expense["incomeTaxDeductiblePct"] = null;

        var saved = await CreateAsync(client, expense);

        Assert.Equal(100m, saved.GetProperty("vatDeductiblePct").GetDecimal());
        Assert.Equal(100m, saved.GetProperty("incomeTaxDeductiblePct").GetDecimal());
    }

    [Theory]
    [InlineData("vatAmount", "0")] // An insurance, for example.
    [InlineData("vatAmount", "9999999999.99")]
    [InlineData("base", "9999999999.99")]
    [InlineData("vatDeductiblePct", "33.33")]
    [InlineData("incomeTaxDeductiblePct", "100")]
    public async Task A_value_at_the_edge_is_saved_as_it_is(string field, string json)
    {
        var client = await api.SignInAsNewUserAsync();
        var expense = Expense();
        expense[field] = JsonNode.Parse(json);

        await CreateAsync(client, expense);

        var listed = Assert.Single((await ListAsync(client)).GetProperty("items").EnumerateArray());
        Assert.Equal(decimal.Parse(json, System.Globalization.CultureInfo.InvariantCulture), listed.GetProperty(field).GetDecimal());
    }

    [Theory]
    [InlineData("supplier", null)]
    [InlineData("supplier", "\"   \"")]
    [InlineData("supplier", "\"a\\nb\"")]
    [InlineData("concept", null)]
    [InlineData("concept", "\"a\\u0000\"")]
    [InlineData("concept", "\"a\\u200B\"")]
    [InlineData("concept", "\"a\\uDB40\\uDC41\"")] // An invisible character above U+FFFF.
    [InlineData("date", null)]
    [InlineData("base", null)]
    [InlineData("base", "0")]
    [InlineData("base", "-1")]
    [InlineData("base", "0.001")]
    [InlineData("base", "10000000000")]
    [InlineData("vatAmount", null)]
    [InlineData("vatAmount", "-0.01")]
    [InlineData("vatAmount", "0.001")]
    [InlineData("vatAmount", "10000000000")]
    [InlineData("vatDeductiblePct", "-1")]
    [InlineData("vatDeductiblePct", "100.01")]
    [InlineData("vatDeductiblePct", "0.001")]
    [InlineData("incomeTaxDeductiblePct", "-1")]
    [InlineData("incomeTaxDeductiblePct", "101")]
    [InlineData("incomeTaxDeductiblePct", "0.001")]
    public async Task Invalid_data_is_rejected_and_nothing_is_saved(string field, string? json)
    {
        var client = await api.SignInAsNewUserAsync();
        var expense = Expense();
        expense[field] = json is null ? null : JsonNode.Parse(json);

        var response = await client.PostAsJsonAsync(Url, expense);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Contains(field, await response.Content.ReadAsStringAsync(), StringComparison.OrdinalIgnoreCase);
        Assert.Empty(Suppliers(await ListAsync(client)));
    }

    [Theory]
    [InlineData("supplier")]
    [InlineData("concept")]
    public async Task A_text_has_200_characters_at_most(string field)
    {
        var client = await api.SignInAsNewUserAsync();
        var expense = Expense();
        expense[field] = new string('a', 201);

        Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync(Url, expense)).StatusCode);

        expense[field] = new string('a', 200);
        await CreateAsync(client, expense);
    }

    [Theory]
    [InlineData("2025-12-31")]
    [InlineData("2028-01-01")]
    public async Task An_expense_of_a_year_without_tax_rules_is_rejected(string date)
    {
        var client = await api.SignInAsNewUserAsync();
        var expense = Expense();
        expense["date"] = date;

        var response = await client.PostAsJsonAsync(Url, expense);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("Contelva no tiene reglas fiscales", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task The_same_expense_can_be_saved_twice()
    {
        var client = await api.SignInAsNewUserAsync();

        await CreateAsync(client, Expense());
        await CreateAsync(client, Expense());

        Assert.Equal(2, (await ListAsync(client)).GetProperty("totalCount").GetInt32());
    }

    [Fact]
    public async Task The_list_is_filtered_by_year_and_quarter_and_paged_from_the_newest()
    {
        var client = await api.SignInAsNewUserAsync();
        foreach (var (supplier, date) in new[]
                 {
                     ("A", "2026-12-31"), ("B", "2027-01-01"), ("C", "2027-03-31"),
                     ("D", "2027-04-01"), ("F", "2027-12-31"), ("E", "2027-12-31"),
                 })
        {
            var expense = Expense(supplier);
            expense["date"] = date;
            await CreateAsync(client, expense);
        }

        Assert.Equal(["E", "F", "D", "C", "B"], Suppliers(await ListAsync(client)));
        Assert.Equal(["C", "B"], Suppliers(await ListAsync(client, "year=2027&quarter=1")));
        Assert.Equal(["D"], Suppliers(await ListAsync(client, "year=2027&quarter=2")));
        Assert.Equal(["E", "F"], Suppliers(await ListAsync(client, "year=2027&quarter=4")));
        Assert.Equal(["A"], Suppliers(await ListAsync(client, "year=2026")));

        var page = await ListAsync(client, "year=2027&skipCount=2&maxResultCount=2");

        Assert.Equal(["D", "C"], Suppliers(page));
        Assert.Equal(5, page.GetProperty("totalCount").GetInt32());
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
    public async Task A_voided_expense_stays_in_the_list_and_keeps_its_first_date()
    {
        var client = await api.SignInAsNewUserAsync();
        var id = Id(await CreateAsync(client, Expense()));

        var voided = await ReadAsync(await client.PostAsync(VoidUrl(id), null));
        var again = await ReadAsync(await client.PostAsync(VoidUrl(id), null));

        var voidedAt = voided.GetProperty("voidedAt").GetDateTime();
        Assert.Equal(voidedAt, again.GetProperty("voidedAt").GetDateTime(), TimeSpan.FromMilliseconds(1));
        var listed = Assert.Single((await ListAsync(client)).GetProperty("items").EnumerateArray());
        Assert.Equal(voidedAt, listed.GetProperty("voidedAt").GetDateTime(), TimeSpan.FromMilliseconds(1));
    }

    [Fact]
    public async Task Simultaneous_voids_all_succeed_and_keep_one_date()
    {
        var client = await api.SignInAsNewUserAsync();
        var url = VoidUrl(Id(await CreateAsync(client, Expense())));

        var responses = await Task.WhenAll(Enumerable.Range(0, 5).Select(_ => client.PostAsync(url, null)));

        var dates = new List<DateTime>();
        foreach (var response in responses)
        {
            dates.Add((await ReadAsync(response)).GetProperty("voidedAt").GetDateTime());
        }

        Assert.Single(dates.Distinct());
    }

    [Fact]
    public async Task An_expense_cannot_be_edited_or_deleted()
    {
        var client = await api.SignInAsNewUserAsync();
        var url = $"{Url}/{Id(await CreateAsync(client, Expense()))}";

        var responses = new[]
        {
            await client.PutAsJsonAsync(url, Expense("Otro")),
            await client.DeleteAsync(url),
        };

        Assert.All(responses, response => Assert.False(response.IsSuccessStatusCode));
        Assert.Equal(["Proveedor Ficticio SL"], Suppliers(await ListAsync(client)));
    }

    [Fact]
    public async Task Nobody_sees_or_voids_the_expense_of_another_user()
    {
        var ana = await api.SignInAsNewUserAsync();
        var luis = await api.SignInAsNewUserAsync();
        var anaExpense = Id(await CreateAsync(ana, Expense()));

        Assert.Equal(0, (await ListAsync(luis)).GetProperty("totalCount").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, (await luis.PostAsync(VoidUrl(anaExpense), null)).StatusCode);

        // The owner sent by the client is ignored.
        var luisExpense = Expense();
        luisExpense["userId"] = await ContelvaApi.UserIdAsync(ana);
        await CreateAsync(luis, luisExpense);

        var anaList = Assert.Single((await ListAsync(ana)).GetProperty("items").EnumerateArray());
        Assert.Equal(anaExpense, Id(anaList));
        Assert.Equal(JsonValueKind.Null, anaList.GetProperty("voidedAt").ValueKind);
        Assert.Equal(1, (await ListAsync(luis)).GetProperty("totalCount").GetInt32());
    }

    [Fact]
    public async Task Expenses_need_a_session()
    {
        var client = api.CreateAnonymousClient();

        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync($"{Url}?year=2027")).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync(Url, Expense())).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsync(VoidUrl(Guid.NewGuid().ToString()), null)).StatusCode);
    }
}
