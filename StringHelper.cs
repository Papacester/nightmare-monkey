using System;
using System.Globalization;
using System.Text;

namespace Narcopelago
{
    /// <summary>
    /// Helper class for string operations, particularly for handling special characters
    /// like accented letters that may have different encodings.
    /// </summary>
    public static class StringHelper
    {
        /// <summary>
        /// Normalizes a string by removing diacritical marks (accents) and converting to lowercase.
        /// This allows matching "Pérez" with "Perez" or "PeÌrez" (corrupted encoding).
        /// </summary>
        /// <param name="text">The string to normalize.</param>
        /// <returns>A normalized string without accents, in lowercase.</returns>
        public static string NormalizeForComparison(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            // Almost every name is plain ASCII, where only the case can differ
            if (IsAscii(text))
                return text.ToLowerInvariant();

            // Normalize to FormD (decomposed form) - separates base characters from diacritical marks
            string normalizedString = text.Normalize(NormalizationForm.FormD);
            
            // Build a new string without diacritical marks
            var stringBuilder = new StringBuilder();
            foreach (char c in normalizedString)
            {
                // UnicodeCategory.NonSpacingMark includes diacritical marks
                UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(RemoveAccent(c));
                }
            }

            // Return normalized string in lowercase
            return stringBuilder.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
        }

        /// <summary>
        /// Maps a single accented Latin letter to its lowercase base letter.
        /// MelonLoader 0.7.3+ runs .NET in invariant globalization mode, where string.Normalize()
        /// returns non-ASCII text unchanged. Without this, a one-character e-acute never matches
        /// "e" + combining accent, which made Javier impossible to sample.
        /// </summary>
        private static char RemoveAccent(char c)
        {
            // Uppercase Latin-1 letters sit 0x20 below their lowercase forms (0xD7 is a multiply sign)
            if (c >= '\u00C0' && c <= '\u00DE' && c != '\u00D7') c = (char)(c + 0x20);

            if (c >= '\u00E0' && c <= '\u00E5') return 'a';
            if (c == '\u00E7') return 'c';
            if (c >= '\u00E8' && c <= '\u00EB') return 'e';
            if (c >= '\u00EC' && c <= '\u00EF') return 'i';
            if (c == '\u00F1') return 'n';
            if (c >= '\u00F2' && c <= '\u00F6') return 'o';
            if (c >= '\u00F9' && c <= '\u00FC') return 'u';
            if (c == '\u00FD' || c == '\u00FF') return 'y';
            return c;
        }

        /// <summary>
        /// Compares two strings for equality, ignoring accents and case.
        /// This handles cases like "Javier Pérez" == "Javier Perez" == "Javier PeÌrez".
        /// </summary>
        /// <param name="a">First string to compare.</param>
        /// <param name="b">Second string to compare.</param>
        /// <returns>True if the strings are equal after normalization.</returns>
        public static bool EqualsNormalized(string a, string b)
        {
            if (a == null && b == null) return true;
            if (a == null || b == null) return false;

            if (IsAscii(a) && IsAscii(b))
                return string.Equals(a, b, StringComparison.OrdinalIgnoreCase);

            return NormalizeForComparison(a) == NormalizeForComparison(b);
        }

        private static bool IsAscii(string text)
        {
            foreach (char c in text)
            {
                if (c > '\u007F') return false;
            }
            return true;
        }

        /// <summary>
        /// Creates a normalized key for dictionary lookups.
        /// </summary>
        /// <param name="text">The string to create a key from.</param>
        /// <returns>A normalized key string.</returns>
        public static string GetNormalizedKey(string text)
        {
            return NormalizeForComparison(text);
        }
    }

    /// <summary>
    /// A string comparer that ignores diacritical marks (accents).
    /// Use this for Dictionary keys that may have accented characters.
    /// </summary>
    public class NormalizedStringComparer : StringComparer
    {
        public static readonly NormalizedStringComparer Instance = new NormalizedStringComparer();

        public override int Compare(string x, string y)
        {
            return string.Compare(
                StringHelper.NormalizeForComparison(x),
                StringHelper.NormalizeForComparison(y),
                StringComparison.Ordinal);
        }

        public override bool Equals(string x, string y)
        {
            return StringHelper.EqualsNormalized(x, y);
        }

        public override int GetHashCode(string obj)
        {
            if (obj == null) return 0;
            return StringHelper.NormalizeForComparison(obj).GetHashCode();
        }
    }
}
