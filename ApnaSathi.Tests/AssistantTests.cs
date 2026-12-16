using ApnaSathi.Application.Assistant;

namespace ApnaSathi.Tests;

public sealed class AssistantTests
{
    private readonly MockLifeAssistantService _assistant = new();
    private readonly ILanguageModelProvider _intentProvider = new RuleBasedLanguageModelProvider();

    [Theory]
    [InlineData("I spent 500 rupees today", "ledger_entry", "/household")]
    [InlineData("My expenses this month", "finance_summary", "/household")]
    [InlineData("Mandi prices for wheat", "mandi", "/farmer")]
    [InlineData("Find a job near me", "jobs", "/jobs")]
    public void Detects_supported_intents_and_routes(string prompt, string intent, string route)
    {
        var draft = _assistant.CreateDraft(prompt, "en");

        Assert.Equal(intent, draft.Intent);
        Assert.Equal(route, draft.SuggestedRoute);
    }

    [Fact]
    public void Transaction_request_is_never_saved_or_reported_as_saved()
    {
        var draft = _assistant.CreateDraft("I earned 700 rupees today", "en");

        Assert.Equal("ledger_entry", draft.Intent);
        Assert.Contains("Nothing has been saved", draft.Response);
    }

    [Fact]
    public void Hindi_requests_receive_Hindi_guidance()
    {
        var draft = _assistant.CreateDraft("मौसम कैसा रहेगा", "hi");

        Assert.Equal("weather", draft.Intent);
        Assert.Contains("सत्यापित मौसम सेवा", draft.Response);
    }

    [Theory]
    [InlineData("Aaj maine 600 rupaye kamaye", AssistantIntentKind.CreateIncome, 600, "Income")]
    [InlineData("Maine 300 rupaye bijli par kharch kiye", AssistantIntentKind.CreateExpense, 300, "Electricity")]
    [InlineData("Maine Ramesh ko ₹2,000 udhaar diye", AssistantIntentKind.CreateLending, 2000, null)]
    [InlineData("Maine Sita se 1500 rupaye udhaar liye", AssistantIntentKind.CreateBorrowing, 1500, null)]
    [InlineData("I repaid Ramesh 500 rupees", AssistantIntentKind.RecordRepayment, 500, null)]
    public async Task Understands_supported_Hindi_and_Hinglish_financial_intents(
        string text, AssistantIntentKind expectedKind, decimal expectedAmount, string? expectedCategory)
    {
        var result = await _intentProvider.UnderstandAsync(text, "hi",
            new DateTimeOffset(2026, 12, 15, 10, 0, 0, TimeSpan.Zero));

        Assert.Equal(expectedKind, result.Kind);
        Assert.Equal(expectedAmount, result.Amount);
        Assert.Equal(expectedCategory, result.Category);
    }

    [Fact]
    public async Task Reminder_extracts_tomorrow_and_defaults_to_india_local_morning()
    {
        var now = new DateTimeOffset(2026, 12, 15, 10, 0, 0, TimeSpan.Zero);
        var result = await _intentProvider.UnderstandAsync(
            "Kal mujhe bijli ka bill bharna hai", "hi", now);

        Assert.Equal(AssistantIntentKind.CreateReminder, result.Kind);
        Assert.NotNull(result.DueAt);
        Assert.Equal(new DateTimeOffset(2026, 12, 16, 9, 0, 0, TimeSpan.FromHours(5.5)), result.DueAt);
        Assert.Contains("bijli ka bill", result.ReminderTitle!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Queries_and_cancellation_are_recognized_without_proposing_writes()
    {
        var summary = await _intentProvider.UnderstandAsync("Aaj mujhe kya kya kaam karna hai?", "hi", DateTimeOffset.UtcNow);
        var loans = await _intentProvider.UnderstandAsync("Maine kisko kitna udhaar diya?", "hi", DateTimeOffset.UtcNow);
        var id = Guid.NewGuid();
        var cancel = await _intentProvider.UnderstandAsync($"cancel {id}", "en", DateTimeOffset.UtcNow);

        Assert.Equal(AssistantIntentKind.QueryTodayTasks, summary.Kind);
        Assert.Equal(AssistantIntentKind.QueryPendingLoans, loans.Kind);
        Assert.Equal(AssistantIntentKind.CancelAction, cancel.Kind);
        Assert.Equal(id, cancel.ActionRequestId);
    }

    [Fact]
    public async Task Extracts_a_named_contact_and_Devanagari_amount()
    {
        var fixedNow = new DateTimeOffset(2026, 12, 15, 10, 0, 0, TimeSpan.Zero);
        var loan = await _intentProvider.UnderstandAsync(
            "Maine Ramesh ko ₹2,000 udhaar diye", "hi", fixedNow);
        var income = await _intentProvider.UnderstandAsync(
            "आज मैंने ₹५०० कमाए", "hi", fixedNow);

        Assert.Equal("Ramesh", loan.Person);
        Assert.Equal(2000m, loan.Amount);
        Assert.Equal(500m, income.Amount);
    }

    [Fact]
    public async Task Leaves_ambiguous_or_missing_amount_as_unresolved_data()
    {
        var result = await _intentProvider.UnderstandAsync(
            "Maine Ramesh ko udhaar diye", "hi", DateTimeOffset.UtcNow);

        Assert.Equal(AssistantIntentKind.CreateLending, result.Kind);
        Assert.Null(result.Amount);
        Assert.Equal("Ramesh", result.Person);
    }
}
