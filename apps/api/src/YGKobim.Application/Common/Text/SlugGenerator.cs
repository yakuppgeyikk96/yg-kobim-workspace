using System.Globalization;
using System.Text;

namespace YGKobim.Application.Common.Text;

public static class SlugGenerator
{
    /// <summary>
    /// Turns text into a lowercase ASCII slug: "Ayşe'nin Kuaförü" -> "ayse-nin-kuaforu".
    /// Returns <paramref name="fallback"/> when the text has no usable characters.
    /// </summary>
    public static string Generate(string text, int maxLength, string fallback)
    {
        var slug = new StringBuilder(text.Length);

        // FormD splits letters from their marks ("ş" -> "s" + cedilla), so the marks can be dropped.
        foreach (var character in text.Normalize(NormalizationForm.FormD))
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark)
            {
                continue;
            }

            // "ı" has no mark to drop, so it needs its own rule.
            var letter = character == 'ı' ? 'i' : char.ToLowerInvariant(character);

            if (char.IsAsciiLetterOrDigit(letter))
            {
                slug.Append(letter);
            }
            else if (slug.Length > 0 && slug[^1] != '-')
            {
                slug.Append('-');
            }
        }

        if (slug.Length > maxLength)
        {
            slug.Length = maxLength;
        }

        var result = slug.ToString().Trim('-');

        return result.Length > 0 ? result : fallback;
    }
}
