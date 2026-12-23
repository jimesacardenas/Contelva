using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using static Contelva.Tests.Api.HttpResponses;

namespace Contelva.Tests.Api;

[Collection(ApiCollection.Name)]
public class EstimateTests(ContelvaApi api)
{
    private const int ExemptByWithholdings = 0;
    private const int ExemptByRefund = 1;
    private const int ActivityNotStarted = 2;

    private static string Url(int year, int quarter, int model) => $"/api/app/estimates/{year}/{quarter}/{model}";

    /// <summary>The profile of the reference cases: obliged to the model 130 and without reduction.</summary>
    private static JsonObject Profile() => new()
    {
        ["activityType"] = 0, // Professional.
        ["activityStartDate"] = "2020-03-15",
        ["previousYearNetIncome"] = 20000m,
        ["previousYearWithheldPct"] = 0m,
        ["openingVatCredit"] = 0m,
        ["referenceTurnover"] = 100000m,
        ["referenceTaxBalance"] = 0m,
        ["referenceInstalments"] = 0m,
    };

    private async Task<HttpClient> SignInWithProfileAsync(int year = 2027, Action<JsonObject>? change = null)
    {
        var client = await api.SignInAsNewUserAsync();
        await SaveProfileAsync(client, year, change);
        return client;
    }

    private static async Task SaveProfileAsync(HttpClient client, int year, Action<JsonObject>? change = null)
    {
        var profile = Profile();
        change?.Invoke(profile);
        await ReadAsync(await client.PutAsJsonAsync($"/api/app/profiles/{year}", profile));
    }

    private static async Task<string> AddIncomeAsync(
        HttpClient client, string date, decimal @base, int vatRate = 21, int withholdingRate = 0)
    {
        var income = await ReadAsync(await client.PostAsJsonAsync("/api/app/incomes", new JsonObject
        {
            ["number"] = Guid.NewGuid().ToString("N"),
            ["customer"] = "Cliente Ficticio SL",
            ["issueDate"] = date,
            ["base"] = @base,
            ["vatRate"] = vatRate,
            ["withholdingRate"] = withholdingRate,
        }));
        return income.GetProperty("id").GetString()!;
    }

    private static async Task<string> AddExpenseAsync(
        HttpClient client, string date, decimal @base, decimal vatAmount, int vatPct = 100, int incomeTaxPct = 100)
    {
        var expense = await ReadAsync(await client.PostAsJsonAsync("/api/app/expenses", new JsonObject
        {
            ["supplier"] = "Proveedor Ficticio SL",
            ["date"] = date,
            ["concept"] = "Material de oficina",
            ["base"] = @base,
            ["vatAmount"] = vatAmount,
            ["vatDeductiblePct"] = vatPct,
            ["incomeTaxDeductiblePct"] = incomeTaxPct,
        }));
        return expense.GetProperty("id").GetString()!;
    }

    /// <summary>The records of CP-01. Returns the income of CP-12: base 1,000 and no withholding.</summary>
    private static async Task<string> AddFirstQuarterAsync(HttpClient client, int year = 2027)
    {
        await AddIncomeAsync(client, $"{year}-01-15", 2_000m, withholdingRate: 15);
        await AddIncomeAsync(client, $"{year}-02-15", 2_000m);
        await AddExpenseAsync(client, $"{year}-03-31", 1_000m, 210m);
        return await AddIncomeAsync(client, $"{year}-03-31", 1_000m);
    }

    private static async Task<JsonElement> EstimateAsync(HttpClient client, int year, int quarter, int model) =>
        await ReadAsync(await client.GetAsync(Url(year, quarter, model)));

    private static async Task<JsonElement> Model303Async(HttpClient client, int year, int quarter) =>
        (await EstimateAsync(client, year, quarter, 303)).GetProperty("model303");

    private static async Task<JsonElement> Model130Async(HttpClient client, int year, int quarter) =>
        (await EstimateAsync(client, year, quarter, 130)).GetProperty("model130");

    private static decimal Amount(JsonElement element, string name) => element.GetProperty(name).GetDecimal();

    private static string[] Ids(JsonElement estimate, string list) =>
        [.. estimate.GetProperty(list).EnumerateArray().Select(x => x.GetProperty("id").GetString()!)];

    [Fact] // CP-01
    public async Task The_model_303_is_the_vat_charged_less_the_deductible_one()
    {
        var client = await SignInWithProfileAsync();
        await AddFirstQuarterAsync(client);

        var estimate = await EstimateAsync(client, 2027, 1, 303);

        Assert.Equal(2027, estimate.GetProperty("year").GetInt32());
        Assert.Equal(1, estimate.GetProperty("quarter").GetInt32());
        Assert.Equal(303, estimate.GetProperty("model").GetInt32());
        Assert.Equal(JsonValueKind.Null, estimate.GetProperty("model130").ValueKind);
        var model = estimate.GetProperty("model303");
        Assert.Equal(1_050m, Amount(model, "vatCharged"));
        Assert.Equal(210m, Amount(model, "vatDeductible"));
        Assert.Equal(0m, Amount(model, "creditApplied"));
        Assert.Equal(840m, Amount(model, "result"));
        Assert.Equal(840m, Amount(model, "toSetAside"));
    }

    [Theory]
    [InlineData(2027, 760, 460)] // CP-01
    [InlineData(2026, 800, 500)] // CP-02
    public async Task The_model_130_applies_the_rate_of_its_year(int year, int box04, int payment)
    {
        var client = await SignInWithProfileAsync(year);
        await AddFirstQuarterAsync(client, year);

        var estimate = await EstimateAsync(client, year, 1, 130);

        Assert.Equal(JsonValueKind.Null, estimate.GetProperty("model303").ValueKind);
        var model = estimate.GetProperty("model130");
        Assert.True(model.GetProperty("required").GetBoolean());
        Assert.Equal(JsonValueKind.Null, model.GetProperty("reason").ValueKind);
        Assert.Equal(payment, Amount(model, "payment"));
        var boxes = model.GetProperty("boxes");
        Assert.Equal(4_000m, Amount(boxes, "box03"));
        Assert.Equal(box04, Amount(boxes, "box04"));
        Assert.Equal(300m, Amount(boxes, "box06"));
    }

    [Fact] // CP-06
    public async Task The_303_takes_the_records_of_the_quarter_and_the_130_those_since_January()
    {
        var client = await SignInWithProfileAsync();
        await AddFirstQuarterAsync(client);
        var withheld = await AddIncomeAsync(client, "2027-04-01", 2_000m, withholdingRate: 15);
        var income = await AddIncomeAsync(client, "2027-06-30", 2_000m);
        var expense = await AddExpenseAsync(client, "2027-05-10", 500m, 105m);

        var model303 = await EstimateAsync(client, 2027, 2, 303);
        var model130 = await EstimateAsync(client, 2027, 2, 130);

        Assert.Equal(735m, Amount(model303.GetProperty("model303"), "result"));
        Assert.Equal([income, withheld], Ids(model303, "incomes"));
        Assert.Equal([expense], Ids(model303, "expenses"));

        var boxes = model130.GetProperty("model130").GetProperty("boxes");
        Assert.Equal(1_425m, Amount(boxes, "box04"));
        Assert.Equal(460m, Amount(boxes, "box05"));
        Assert.Equal(600m, Amount(boxes, "box06"));
        Assert.Equal(365m, Amount(model130.GetProperty("model130"), "payment"));
        Assert.Equal(5, Ids(model130, "incomes").Length);
        Assert.Equal(2, Ids(model130, "expenses").Length);
        Assert.Equal(3, Ids(await EstimateAsync(client, 2027, 1, 130), "incomes").Length);
    }

    [Fact] // CP-07
    public async Task All_the_boxes_of_the_model_130_are_returned()
    {
        var client = await SignInWithProfileAsync(change: profile => profile["previousYearNetIncome"] = 8000m);
        await AddIncomeAsync(client, "2027-01-15", 1_000m);
        await AddExpenseAsync(client, "2027-01-15", 600m, 0m);
        await AddIncomeAsync(client, "2027-04-15", 2_000m);
        await AddExpenseAsync(client, "2027-04-15", 600m, 0m);

        var first = await Model130Async(client, 2027, 1);
        var second = await Model130Async(client, 2027, 2);

        Assert.Equal(-24m, Amount(first.GetProperty("boxes"), "box19"));
        Assert.Equal(0m, Amount(first, "payment"));
        var expected = new Dictionary<string, decimal>
        {
            ["box03"] = 1_800m, ["box04"] = 342m, ["box05"] = 76m, ["box06"] = 0m, ["box07"] = 266m,
            ["box13"] = 100m, ["box14"] = 166m, ["box15"] = 24m, ["box19"] = 142m,
        };
        Assert.All(expected, box => Assert.Equal(box.Value, Amount(second.GetProperty("boxes"), box.Key)));
        Assert.Equal(142m, Amount(second, "payment"));
    }

    [Fact] // CP-04
    public async Task Each_record_says_what_it_adds_to_the_model()
    {
        var client = await SignInWithProfileAsync();
        var incomeId = await AddIncomeAsync(client, "2027-02-15", 1_000m, withholdingRate: 15);
        var expenseId = await AddExpenseAsync(client, "2027-02-10", 100m, 21m, vatPct: 50, incomeTaxPct: 0);
        await AddExpenseAsync(client, "2027-02-09", 100m, 21m, vatPct: 50);

        var model303 = await EstimateAsync(client, 2027, 1, 303);
        var model130 = await EstimateAsync(client, 2027, 1, 130);

        Assert.Equal(21m, Amount(model303.GetProperty("model303"), "vatDeductible"));
        Assert.Equal(889.50m, Amount(model130.GetProperty("model130").GetProperty("boxes"), "box03"));
        foreach (var estimate in new[] { model303, model130 })
        {
            var income = Assert.Single(estimate.GetProperty("incomes").EnumerateArray());
            Assert.Equal(incomeId, income.GetProperty("id").GetString());
            Assert.Equal("Cliente Ficticio SL", income.GetProperty("customer").GetString());
            Assert.Equal(32, income.GetProperty("number").GetString()!.Length);
            Assert.Equal("2027-02-15", income.GetProperty("accrualDate").GetString());
            Assert.Equal(1_000m, Amount(income, "base"));
            Assert.Equal(210m, Amount(income, "vatAmount"));
            Assert.Equal(150m, Amount(income, "withholdingAmount"));

            var expenses = estimate.GetProperty("expenses").EnumerateArray().ToList();
            Assert.Equal(2, expenses.Count);
            Assert.Equal(expenseId, expenses[0].GetProperty("id").GetString());
            Assert.Equal("Proveedor Ficticio SL", expenses[0].GetProperty("supplier").GetString());
            Assert.Equal("Material de oficina", expenses[0].GetProperty("concept").GetString());
            Assert.Equal("2027-02-10", expenses[0].GetProperty("date").GetString());
            Assert.Equal(100m, Amount(expenses[0], "base"));
            Assert.Equal(21m, Amount(expenses[0], "vatAmount"));
            Assert.Equal(10.50m, Amount(expenses[0], "deductibleVat"));
            Assert.Equal(0m, Amount(expenses[0], "incomeTaxExpense"));
            Assert.Equal(110.50m, Amount(expenses[1], "incomeTaxExpense"));
        }
    }

    [Fact] // CP-12
    public async Task Voided_records_do_not_count()
    {
        var client = await SignInWithProfileAsync();
        var income = await AddFirstQuarterAsync(client);
        var expense = await AddExpenseAsync(client, "2027-01-10", 50m, 10.50m);
        await ReadAsync(await client.PostAsync($"/api/app/incomes/{income}/void", null));
        await ReadAsync(await client.PostAsync($"/api/app/expenses/{expense}/void", null));

        var model303 = await EstimateAsync(client, 2027, 1, 303);
        var model130 = await Model130Async(client, 2027, 1);

        Assert.Equal(630m, Amount(model303.GetProperty("model303"), "result"));
        Assert.Equal(570m, Amount(model130.GetProperty("boxes"), "box04"));
        Assert.Equal(270m, Amount(model130, "payment"));
        Assert.DoesNotContain(income, Ids(model303, "incomes"));
        Assert.DoesNotContain(expense, Ids(model303, "expenses"));
    }

    [Fact] // CP-05
    public async Task A_negative_303_is_carried_to_the_next_quarter()
    {
        var client = await SignInWithProfileAsync();
        await AddIncomeAsync(client, "2027-01-15", 1_000m, vatRate: 10);
        await AddExpenseAsync(client, "2027-01-15", 3_000m, 300m);
        await AddIncomeAsync(client, "2027-04-15", 5_000m, vatRate: 10);

        var first = await Model303Async(client, 2027, 1);
        var second = await Model303Async(client, 2027, 2);

        Assert.Equal(-200m, Amount(first, "result"));
        Assert.Equal(0m, Amount(first, "toSetAside"));
        Assert.Equal(200m, Amount(second, "creditApplied"));
        Assert.Equal(300m, Amount(second, "toSetAside"));
    }

    [Fact]
    public async Task Without_the_year_before_the_303_starts_from_the_credit_of_the_profile()
    {
        var client = await SignInWithProfileAsync(change: profile => profile["openingVatCredit"] = 120.25m);
        await AddIncomeAsync(client, "2027-01-15", 1_000m);
        // Records of a year without profile do not make that year count.
        await AddExpenseAsync(client, "2026-12-15", 1_000m, 210m);

        var first = await Model303Async(client, 2027, 1);

        Assert.Equal(120.25m, Amount(first, "creditApplied"));
        Assert.Equal(89.75m, Amount(first, "result"));
    }

    [Fact] // CP-09, compensated
    public async Task With_the_year_before_the_303_starts_from_its_last_quarter()
    {
        // The credit saved in 2027 no longer counts once 2026 is here, and that of 2026 does.
        var client = await SignInWithProfileAsync(change: profile => profile["openingVatCredit"] = 5000m);
        await SaveProfileAsync(client, 2026, profile => profile["openingVatCredit"] = 100m);
        await AddIncomeAsync(client, "2026-01-15", 1_000m, vatRate: 10);
        await AddIncomeAsync(client, "2026-11-15", 2_000m, vatRate: 10);
        await AddExpenseAsync(client, "2026-11-15", 5_000m, 1_000m);
        await AddIncomeAsync(client, "2027-01-15", 10_000m, vatRate: 10);
        await AddExpenseAsync(client, "2027-01-15", 1_000m, 200m);

        var last = await Model303Async(client, 2026, 4);
        var next = await EstimateAsync(client, 2027, 1, 303);

        Assert.Equal(-800m, Amount(last, "result"));
        Assert.Equal(800m, Amount(next.GetProperty("model303"), "creditApplied"));
        Assert.Equal(0m, Amount(next.GetProperty("model303"), "result"));
        Assert.Single(Ids(next, "incomes"));
        Assert.Single(Ids(next, "expenses"));
    }

    private static void AssertNotRequired(JsonElement estimate, int reason)
    {
        var model = estimate.GetProperty("model130");
        Assert.False(model.GetProperty("required").GetBoolean());
        Assert.Equal(reason, model.GetProperty("reason").GetInt32());
        Assert.Equal(0m, Amount(model, "payment"));
        Assert.Equal(JsonValueKind.Null, model.GetProperty("boxes").ValueKind);
        Assert.Empty(Ids(estimate, "incomes"));
        Assert.Empty(Ids(estimate, "expenses"));
    }

    [Fact] // CP-13a
    public async Task A_professional_with_70_percent_withheld_does_not_file_the_130()
    {
        var client = await SignInWithProfileAsync(change: profile => profile["previousYearWithheldPct"] = 70m);
        await AddFirstQuarterAsync(client);

        AssertNotRequired(await EstimateAsync(client, 2027, 1, 130), ExemptByWithholdings);
        // The model 303 does not depend on it.
        Assert.Equal(840m, Amount(await Model303Async(client, 2027, 1), "result"));
    }

    [Fact] // CP-13b
    public async Task Who_got_a_refund_in_the_reference_year_does_not_file_the_130()
    {
        var client = await SignInWithProfileAsync(change: profile =>
        {
            profile["referenceTurnover"] = 84999.99m;
            profile["referenceTaxBalance"] = -1500m;
            profile["referenceInstalments"] = 1500m;
        });

        AssertNotRequired(await EstimateAsync(client, 2027, 1, 130), ExemptByRefund);
    }

    [Fact] // CP-13c
    public async Task In_the_first_year_each_quarter_decides_whether_the_130_is_filed()
    {
        var client = await SignInWithProfileAsync(change: profile =>
        {
            profile["activityStartDate"] = "2027-04-01";
            profile["referenceTurnover"] = 0m;
        });
        await AddIncomeAsync(client, "2027-04-15", 700m, withholdingRate: 15);
        await AddIncomeAsync(client, "2027-04-15", 300m);
        await AddIncomeAsync(client, "2027-07-15", 5_000m);

        AssertNotRequired(await EstimateAsync(client, 2027, 1, 130), ActivityNotStarted);
        AssertNotRequired(await EstimateAsync(client, 2027, 2, 130), ExemptByWithholdings);
        Assert.True((await Model130Async(client, 2027, 3)).GetProperty("required").GetBoolean());
    }

    [Theory]
    [InlineData(303)]
    [InlineData(130)]
    public async Task A_year_without_records_is_estimated_at_zero(int model)
    {
        var client = await SignInWithProfileAsync();

        var estimate = await EstimateAsync(client, 2027, 4, model);

        Assert.Empty(Ids(estimate, "incomes"));
        Assert.Equal(0m, Amount(estimate.GetProperty($"model{model}"), model == 303 ? "toSetAside" : "payment"));
    }

    [Theory]
    [InlineData("2025/1/303", HttpStatusCode.UnprocessableEntity)]
    [InlineData("2028/1/130", HttpStatusCode.UnprocessableEntity)]
    [InlineData("2026/1/303", HttpStatusCode.NotFound)] // There is only a profile for 2027.
    [InlineData("2026/1/130", HttpStatusCode.NotFound)]
    [InlineData("2027/0/303", HttpStatusCode.BadRequest)]
    [InlineData("2027/5/130", HttpStatusCode.BadRequest)]
    [InlineData("2027/1/390", HttpStatusCode.BadRequest)]
    [InlineData("2027/1/abc", HttpStatusCode.BadRequest)]
    public async Task What_cannot_be_estimated_is_rejected_without_figures(string path, HttpStatusCode expected)
    {
        var client = await SignInWithProfileAsync();
        await AddFirstQuarterAsync(client);

        var response = await client.GetAsync($"/api/app/estimates/{path}");

        Assert.Equal(expected, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("error", body);
        Assert.DoesNotContain("model303", body);
        Assert.DoesNotContain("model130", body);
    }

    [Theory]
    [InlineData(303)]
    [InlineData(130)]
    public async Task Nobody_gets_estimates_with_the_data_of_another_user(int model)
    {
        var ana = await SignInWithProfileAsync();
        await SaveProfileAsync(ana, 2026);
        await AddFirstQuarterAsync(ana);
        await AddExpenseAsync(ana, "2026-12-15", 1_000m, 210m);
        var luis = await api.SignInAsNewUserAsync();

        Assert.Equal(HttpStatusCode.NotFound, (await luis.GetAsync(Url(2027, 1, model))).StatusCode);

        await SaveProfileAsync(luis, 2027);
        var own = await AddIncomeAsync(luis, "2027-01-15", 100m);

        var estimate = await EstimateAsync(luis, 2027, 1, model);

        Assert.Equal([own], Ids(estimate, "incomes"));
        Assert.Empty(Ids(estimate, "expenses"));
        var result = estimate.GetProperty($"model{model}");
        Assert.Equal(model == 303 ? 21m : 19m, Amount(result, model == 303 ? "result" : "payment"));
    }

    [Fact]
    public async Task Estimates_need_a_session() =>
        Assert.Equal(
            HttpStatusCode.Unauthorized,
            (await api.CreateAnonymousClient().GetAsync(Url(2027, 1, 303))).StatusCode);
}
