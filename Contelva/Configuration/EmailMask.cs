using System.Text.RegularExpressions;
using Serilog.Events;
using Serilog.Formatting;
using Serilog.Formatting.Display;

namespace Contelva.Configuration;

public static class EmailMask
{
    // Also matches the "@" of addresses that were URL-encoded one or more times.
    private const string Part = """[^\s"'<>=&?/\\,;:()\[\]{}]+""";
    private static readonly Regex Email = new($"{Part}(?:@|%(?:25)*40){Part}", RegexOptions.NonBacktracking);

    public static string Apply(string text) => Email.Replace(text, "***");
}

/// <summary>
/// RNF-02: writes the technical log without emails, whatever the library that logs them. appsettings.json
/// must use it in every destination.
/// </summary>
public class EmailMaskingFormatter : ITextFormatter
{
    private readonly MessageTemplateTextFormatter _formatter =
        new("{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}");

    public void Format(LogEvent logEvent, TextWriter output)
    {
        var text = new StringWriter();
        _formatter.Format(logEvent, text);
        output.Write(EmailMask.Apply(text.ToString()));
    }
}
