using System.Globalization;
using System.Text.RegularExpressions;

namespace ApnaSathi.Application.Assistant;

public sealed record AssistantDraft(
    string Intent,
    string Response,
    string? SuggestedRoute,
    bool RequiresConfirmation = false,
    string? PayloadJson = null);

public interface ILifeAssistantService
{
    AssistantDraft CreateDraft(string prompt, string language);
}

public sealed class MockLifeAssistantService : ILifeAssistantService
{
    public AssistantDraft CreateDraft(string prompt, string language)
    {
        var text = prompt.Trim().ToLowerInvariant();
        var hindi = language == "hi";

        if (IsTransactionCommand(text))
        {
            var amount = ExtractAmount(text);
            var type = ContainsAny(text, "earned", "earned", "kamaya", "kamaye", "कमाए", "कमाया") ? "Income" : "Expense";
            var payload = amount.HasValue
                ? $"{{\"type\":\"{type}\",\"amount\":{amount.Value.ToString(CultureInfo.InvariantCulture)},\"source\":\"VoiceOrTextAssistant\"}}"
                : $"{{\"type\":\"{type}\",\"amount\":null,\"source\":\"VoiceOrTextAssistant\"}}";
            return new AssistantDraft("ledger_entry", hindi
                ? "मैंने लेन-देन का अनुरोध समझा। अभी कोई रिकॉर्ड सेव नहीं हुआ है। रिकॉर्ड होने से पहले राशि और प्रकार की पुष्टि करें।"
                : "I understood a transaction request. Nothing has been saved. Please confirm the amount and type before it is saved.",
                "/household", true, payload);
        }

        if (ContainsAny(text, "my expenses", "my spending", "how much did i spend", "मेरे खर्च", "कितना खर्च", "खर्च कितना"))
            return new AssistantDraft("finance_summary", "", "/household");
        if (ContainsAny(text, "mandi", "market price", "मंडी", "भाव"))
            return new AssistantDraft("mandi", hindi
                ? "मंडी भाव के लिए किसान सहायता खोलें। अभी सत्यापित लाइव मंडी स्रोत जुड़ा नहीं है, इसलिए डेमो भाव को वास्तविक न मानें।"
                : "Open Farmer Support for mandi information. No verified live market feed is connected yet, so do not treat demo prices as current.",
                "/farmer");
        if (ContainsAny(text, "weather", "rain", "मौसम", "बारिश"))
            return new AssistantDraft("weather", hindi
                ? "मौसम की जानकारी डैशबोर्ड पर देखें। अभी कोई सत्यापित मौसम सेवा जुड़ी नहीं है।"
                : "Check the dashboard for weather information. A verified weather provider is not configured yet.",
                "/dashboard");
        if (ContainsAny(text, "job", "work", "employment", "नौकरी", "काम"))
            return new AssistantDraft("jobs", hindi
                ? "रोजगार सहायता में उपलब्ध काम देखें। आवेदन से पहले सूची और स्रोत की पुष्टि करें; नौकरी के लिए कभी शुल्क न दें।"
                : "Open Jobs to review work listings. Verify the listing and its source before applying, and never pay a fee to get a job.",
                "/jobs");
        if (ContainsAny(text, "scheme", "yojana", "योजना", "सरकारी"))
            return new AssistantDraft("government_schemes", hindi
                ? "सरकारी योजनाएं खोलें और आवेदन से पहले आधिकारिक पोर्टल पर जानकारी की पुष्टि करें।"
                : "Open Government Schemes and verify details on the official portal before applying.",
                "/government-schemes");

        return new AssistantDraft("general", hindi
            ? "मैं खर्च का सार, मंडी, मौसम, नौकरी और सरकारी योजनाओं में मदद कर सकता हूं। बताएं कि आपको किस जानकारी की जरूरत है।"
            : "I can help with your expense summary, mandi information, weather, jobs, and government schemes. What would you like to know?",
            null);
    }

    private static bool IsTransactionCommand(string text) =>
        ContainsAny(text, "i earned", "i made", "i spent", "i paid", "record this", "add transaction",
            "आज कमाए", "आज कमाया", "मैंने कमाए", "मैंने खर्च किया", "दर्ज करो", "लेन-देन जोड़")
        || (text.Contains("मैंने") && ContainsAny(text, "कमाए", "कमाया", "खर्च", "उधार"));

    private static bool ContainsAny(string text, params string[] phrases) =>
        phrases.Any(text.Contains);

    private static decimal? ExtractAmount(string text)
    {
        var match = Regex.Match(text, @"(?:rs\.?|₹|rupaye|रुपए|रुपये)?\s*([0-9][0-9,]*(?:\.[0-9]+)?)",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        if (!match.Success) return null;
        var value = match.Groups[1].Value.Replace(",", "");
        return decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var amount) ? amount : null;
    }
}
