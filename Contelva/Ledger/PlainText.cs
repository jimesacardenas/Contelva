using System.Globalization;
using System.Text;

namespace Contelva.Ledger;

/// <summary>A text typed by the user that must fit in one line and be fully visible.</summary>
public static class PlainText
{
    // PostgreSQL cannot store a null character. An invisible one would make two equal texts look different.
    // Runes, not chars: above U+FFFF a character takes two chars, and neither has its category.
    public static bool IsValid(string? text) => text?.EnumerateRunes().Any(IsNotPlainText) != true;

    private static bool IsNotPlainText(Rune character) =>
        Rune.GetUnicodeCategory(character) is UnicodeCategory.Control or UnicodeCategory.Format
            or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator;
}
