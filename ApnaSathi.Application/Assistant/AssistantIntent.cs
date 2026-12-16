using System.Globalization;
using System.Text.RegularExpressions;

namespace ApnaSathi.Application.Assistant;

public enum AssistantIntentKind
{
    Unknown,
    CreateIncome,
    CreateExpense,
    CreateLending,
    CreateBorrowing,
    RecordRepayment,
    CreateReminder,
    QueryMonthlyExpense,
    QueryPendingLoans,
    QueryTodayTasks,
    CancelAction
}

public sealed record AssistantIntent(
    AssistantIntentKind Kind,
    decimal? Amount = null,
    string? Person = null,
    string? Category = null,
    DateTimeOffset? DueAt = null,
    string? ReminderTitle = null,
    Guid? ActionRequestId = null,
    DateTimeOffset? OccurredAt = null);

public interface ILanguageModelProvider
{
    ValueTask<AssistantIntent> UnderstandAsync(string text, string language, DateTimeOffset now,
        CancellationToken cancellationToken = default);
}

public sealed class RuleBasedLanguageModelProvider : ILanguageModelProvider
{
    private static readonly Regex AmountPattern = new(
        @"(?:₹|rs\.?|rupees?|rupaye|रुपए|रुपये)?\s*([0-9][0-9,]*(?:\.[0-9]{1,2})?)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
    private static readonly Regex PersonPattern = new(
        @"(?:maine|मैंने|मैं)?\s*(?<person>[\p{L}][\p{L}\s]{0,39}?)\s+ko(?:\s+(?:(?:₹|rs\.?|rupees?|rupaye|रुपए|रुपये)\s*)?[0-9][0-9,]*)?",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
    private static readonly Regex NamedActionPersonPattern = new(
        @"(?:repaid|repay|borrowed|borrow|lent|lend|from|to|से)\s+(?<person>[\p{L}][\p{L}\s]{0,39}?)\s+(?:(?:₹|rs\.?|rupees?|rupaye|रुपए|रुपये)\s*)?[0-9]",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
    private static readonly Regex HindiBorrowerPattern = new(
        @"(?:maine|मैंने|मैं)?\s*(?<person>[\p{L}][\p{L}\s]{0,39}?)\s+se\s+(?:(?:₹|rs\.?|rupees?|rupaye|रुपए|रुपये)\s*)?[0-9]",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
    private static readonly Regex ActionIdPattern = new(
        @"(?<id>[0-9a-f]{8}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{4}-[0-9a-f]{12})",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);

    public ValueTask<AssistantIntent> UnderstandAsync(string text, string language, DateTimeOffset now,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var normalized = text.Trim().ToLowerInvariant();
        var amount = ExtractAmount(normalized);
        var person = ExtractPerson(text);
        var category = ExtractCategory(normalized);

        AssistantIntent result;
        if (Contains(normalized, "cancel", "रद्द", "हटाओ") && ActionIdPattern.Match(normalized) is { Success: true } cancelMatch)
        {
            result = new AssistantIntent(AssistantIntentKind.CancelAction,
                ActionRequestId: Guid.TryParse(cancelMatch.Groups["id"].Value, out var actionId) ? actionId : null);
        }
        else if (Contains(normalized, "my expenses", "my spending", "how much did i spend", "इस महीने का खर्च", "मेरे खर्च", "कितना खर्च"))
            result = new AssistantIntent(AssistantIntentKind.QueryMonthlyExpense);
        else if (Contains(normalized, "pending loan", "money do i owe", "who owes me", "who have i lent",
            "how much do i owe", "kisko kitna udhaar", "kisko kitna udhar",
            "किसको कितना उधार", "कितना उधार", "उधार बाकी", "किसको कितना उधार दिया"))
            result = new AssistantIntent(AssistantIntentKind.QueryPendingLoans);
        else if (Contains(normalized, "today's tasks", "today tasks", "what do i have to do today",
            "aaj mujhe kya", "aaj kya", "aaj ke kaam", "आज क्या करना", "आज के काम"))
            result = new AssistantIntent(AssistantIntentKind.QueryTodayTasks);
        else if (Contains(normalized, "repay", "repaid", "repayment", "paid back", "returned",
            "wapas kiye", "वापस किए", "चुका दिया", "किस्त दी"))
            result = new AssistantIntent(AssistantIntentKind.RecordRepayment, amount, person, category,
                OccurredAt: now);
        else if (Contains(normalized, "udhaar diya", "udhaar diye", "lent", "lend", "उधार दिया", "उधार दिए"))
            result = new AssistantIntent(AssistantIntentKind.CreateLending, amount, person, category,
                OccurredAt: now);
        else if (Contains(normalized, "udhaar liya", "udhaar liye", "borrowed", "borrow", "उधार लिया", "उधार लिए"))
            result = new AssistantIntent(AssistantIntentKind.CreateBorrowing, amount, person, category,
                OccurredAt: now);
        else if (Contains(normalized, "remind", "reminder", "yaad dilana", "याद दिलाना", "bill bharna hai", "bill due"))
        {
            var dueAt = ExtractDueAt(text, now);
            result = new AssistantIntent(AssistantIntentKind.CreateReminder, DueAt: dueAt,
                ReminderTitle: ExtractReminderTitle(text));
        }
        else if (Contains(normalized, "earned", "earned", "income", "kamaya", "kamaye", "kamai", "कमाए", "कमाया", "कमाई"))
            result = new AssistantIntent(AssistantIntentKind.CreateIncome, amount, Category: "Income",
                OccurredAt: now);
        else if (Contains(normalized, "spent", "expense", "paid", "kharch", "खर्च", "भुगतान किया"))
            result = new AssistantIntent(AssistantIntentKind.CreateExpense, amount, Category: category ?? "Other",
                OccurredAt: now);
        else
            result = new AssistantIntent(AssistantIntentKind.Unknown);

        return ValueTask.FromResult(result);
    }

    private static decimal? ExtractAmount(string text)
    {
        var normalized = NormalizeDigits(text);
        var match = AmountPattern.Match(normalized);
        if (!match.Success) return null;
        var numeric = match.Groups[1].Value.Replace(",", "", StringComparison.Ordinal);
        return decimal.TryParse(numeric, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount)
            ? amount
            : null;
    }

    private static string NormalizeDigits(string text)
    {
        var chars = text.ToCharArray();
        for (var index = 0; index < chars.Length; index++)
            if (chars[index] is >= '\u0966' and <= '\u096F')
                chars[index] = (char)('0' + chars[index] - '\u0966');
        return new string(chars);
    }

    private static string? ExtractPerson(string text)
    {
        var match = PersonPattern.Match(text);
        if (!match.Success) match = HindiBorrowerPattern.Match(text);
        if (!match.Success) match = NamedActionPersonPattern.Match(text);
        if (!match.Success) return null;
        var person = match.Groups["person"].Value.Trim();
        person = Regex.Replace(person, @"^(?:maine|मैंने|main|मैं)\s+", "", RegexOptions.IgnoreCase);
        return person.Length is > 0 and <= 40 ? person : null;
    }

    private static string? ExtractCategory(string text)
    {
        if (Contains(text, "khaad", "fertilizer", "खाद")) return "Agriculture";
        if (Contains(text, "diesel", "fuel", "डीजल")) return "Agriculture";
        if (Contains(text, "electricity", "bijli", "बिजली")) return "Electricity";
        if (Contains(text, "ration", "food", "khana", "राशन", "खाना")) return "Food";
        if (Contains(text, "rent", "kiraya", "किराया")) return "Rent";
        if (Contains(text, "medical", "medicine", "dawai", "दवाई")) return "Medical";
        return null;
    }

    private static DateTimeOffset? ExtractDueAt(string text, DateTimeOffset now)
    {
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById(
            OperatingSystem.IsWindows() ? "India Standard Time" : "Asia/Kolkata");
        var localNow = TimeZoneInfo.ConvertTime(now, timeZone);
        var date = localNow.Date;
        var lower = text.ToLowerInvariant();
        if (Contains(lower, "tomorrow", "kal", "कल"))
            date = date.AddDays(1);
        else if (!Contains(lower, "today", "aaj", "आज"))
            return null;

        var timeMatch = Regex.Match(lower, @"(?:at|baje|@)\s*(?<hour>\d{1,2})(?::(?<minute>\d{2}))?\s*(?<ampm>am|pm)?|(?<hour2>\d{1,2}):(?<minute2>\d{2})\s*(?<ampm2>am|pm)?",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        if (!timeMatch.Success) return AtLocalTime(date.AddHours(9), timeZone);
        var hourText = timeMatch.Groups["hour"].Success ? timeMatch.Groups["hour"].Value : timeMatch.Groups["hour2"].Value;
        var minuteText = timeMatch.Groups["minute"].Success ? timeMatch.Groups["minute"].Value :
            timeMatch.Groups["minute2"].Success ? timeMatch.Groups["minute2"].Value : "0";
        var ampm = timeMatch.Groups["ampm"].Success ? timeMatch.Groups["ampm"].Value :
            timeMatch.Groups["ampm2"].Value;
        if (!int.TryParse(hourText, out var hour) || !int.TryParse(minuteText, out var minute) || minute > 59)
            return null;
        if (ampm.Equals("pm", StringComparison.OrdinalIgnoreCase) && hour is >= 1 and <= 11) hour += 12;
        if (ampm.Equals("am", StringComparison.OrdinalIgnoreCase) && hour == 12) hour = 0;
        if (hour > 23) return null;
        return AtLocalTime(date.AddHours(hour).AddMinutes(minute), timeZone);
    }

    private static DateTimeOffset AtLocalTime(DateTime localDateTime, TimeZoneInfo timeZone)
    {
        var unspecified = DateTime.SpecifyKind(localDateTime, DateTimeKind.Unspecified);
        return new DateTimeOffset(unspecified, timeZone.GetUtcOffset(unspecified));
    }

    private static string ExtractReminderTitle(string text)
    {
        var title = Regex.Replace(text.Trim(),
            @"^(?:kal|tomorrow|aaj|today|मुझे|mujhe|please|remind me to|remind me|yaad dilana ki|याद दिलाना कि)\s*",
            "", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        title = Regex.Replace(title, @"\s*(?:kal|tomorrow|aaj|today)\s*", " ", RegexOptions.IgnoreCase);
        title = Regex.Replace(title, @"^(?:ki|कि)\s*", "", RegexOptions.IgnoreCase).Trim(' ', '.', ',', '!');
        if (title.Length == 0) title = text.Trim();
        return title.Length <= 200 ? title : title[..200];
    }

    private static bool Contains(string text, params string[] terms) =>
        terms.Any(term => text.Contains(term, StringComparison.OrdinalIgnoreCase));
}

public interface ISpeechToTextProvider
{
    string ProviderName { get; }
    bool IsConfigured { get; }
    Task<string> TranscribeAsync(Stream audio, string contentType, string language, CancellationToken cancellationToken);
}

public interface ITextToSpeechProvider
{
    string ProviderName { get; }
    bool IsConfigured { get; }
    Task<Stream> SynthesizeAsync(string text, string language, CancellationToken cancellationToken);
}

public sealed class UnavailableSpeechProvider : ISpeechToTextProvider, ITextToSpeechProvider
{
    public string ProviderName => "NotConfigured";
    public bool IsConfigured => false;

    public Task<string> TranscribeAsync(Stream audio, string contentType, string language, CancellationToken cancellationToken) =>
        Task.FromException<string>(new NotSupportedException("No server speech-to-text provider is configured. Browser speech recognition may be used where supported."));

    public Task<Stream> SynthesizeAsync(string text, string language, CancellationToken cancellationToken) =>
        Task.FromException<Stream>(new NotSupportedException("No server text-to-speech provider is configured. Browser speech synthesis may be used where supported."));
}
