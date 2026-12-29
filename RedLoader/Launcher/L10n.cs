using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace RedLoader.Launcher;

public static partial class LauncherWindow
{
    // ---------------------------------------------------------------------------
    // Chinese localization (L10n).
    //
    // The launcher composes its UI text from inline literals, interpolations and
    // helper-method returns, so a render-time dictionary is the only place where
    // every user-visible string flows through. `Tr` is applied in the text choke
    // points (Txt / TextWidth / Trim / FitText) and `HasCjk` switches to a
    // CJK-capable system font, because the embedded Roboto has no CJK glyphs.
    //
    // Translation is two-phase to avoid corrupting unrelated text:
    //   1. exact whole-string lookup (case-insensitive — labels are often
    //      .ToUpperInvariant()'d before drawing);
    //   2. greedy longest-first fragment replacement, restricted to keys that
    //      contain a non-letter (space / punctuation / digit). Pure-word keys
    //      like "Save" or "On" only ever match a whole string, never a fragment
    //      of another word ("Options" stays intact).
    // ---------------------------------------------------------------------------

    static Dictionary<string, string> _zh;
    static Dictionary<string, string> _zhExact; // case-sensitive whole-string lookup
    static Dictionary<string, string> _zhFold;  // case-insensitive fallback (prefers uppercase spellings)
    static string[] _zhFragKeys;                // fragment keys (contain a non-letter), longest first
    static bool _l10nInit;
    static readonly Dictionary<string, string> _trCache = new();

    static void L10nInit()
    {
        if (_l10nInit) return;
        _l10nInit = true;
        try
        {
            using var stream = typeof(LauncherWindow).Assembly.GetManifestResourceStream("RedLoader.Launcher.zh.json");
            if (stream == null) return;
            using var reader = new StreamReader(stream);
            var dict = JsonSerializer.Deserialize<Dictionary<string, string>>(reader.ReadToEnd());
            if (dict == null || dict.Count == 0) return;
            _zh = dict;
            _zhExact = new Dictionary<string, string>(StringComparer.Ordinal);
            _zhFold = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var frags = new List<string>();
            foreach (var kv in dict)
            {
                _zhExact[kv.Key] = kv.Value;
                if (!IsWord(kv.Key)) frags.Add(kv.Key);
            }
            // Case-insensitive fallback: a key that carries capitalisation ("Profiles") wins over an
            // all-lowercase variant ("profiles") so letter-case noise cannot pick the wrong reading.
            foreach (var kv in dict)
                if (HasUpper(kv.Key)) _zhFold[kv.Key] = kv.Value;
            foreach (var kv in dict)
                if (!HasUpper(kv.Key) && !_zhFold.ContainsKey(kv.Key)) _zhFold[kv.Key] = kv.Value;
            frags.Sort(static (a, b) => b.Length.CompareTo(a.Length));
            _zhFragKeys = frags.ToArray();
        }
        catch
        {
            // Localization is best-effort: on any failure just render English.
            _zh = null;
        }
    }

    static bool IsWord(string s)
    {
        foreach (var c in s)
            if (!char.IsLetter(c)) return false;
        return true;
    }

    static bool HasUpper(string s)
    {
        foreach (var c in s)
            if (c >= 'A' && c <= 'Z') return true;
        return false;
    }

    static bool IsAsciiLetter(char c) => (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');

    /// <summary>A fragment touching a word character on either side must not cut into a larger English word
    /// (" s" matches "10 s" but not the "s" of "sentence").</summary>
    static bool AtBoundary(string s, int index, string key)
    {
        if (IsAsciiLetter(key[0]) && index > 0 && IsAsciiLetter(s[index - 1])) return false;
        var end = index + key.Length;
        if (IsAsciiLetter(key[key.Length - 1]) && end < s.Length && IsAsciiLetter(s[end])) return false;
        return true;
    }

    /// <summary>Translate a UI string (exact match, then safe fragment replacement).</summary>
    static string Tr(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        if (_trCache.TryGetValue(text, out var cached)) return cached;

        L10nInit();
        var result = text;
        if (_zh != null)
        {
            if (_zhExact.TryGetValue(text, out var exact))
            {
                result = exact;
            }
            else if (_zhFold.TryGetValue(text, out var fold))
            {
                result = fold;
            }
            else
            {
                // Skip pure-CJK/symbol/digit text: it carries no English fragment to match.
                var hasAscii = false;
                foreach (var c in text)
                {
                    if ((c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z')) { hasAscii = true; break; }
                }
                if (hasAscii)
                {
                    foreach (var k in _zhFragKeys)
                    {
                        int i = 0;
                        while (i <= result.Length - k.Length && (i = result.IndexOf(k, i, StringComparison.OrdinalIgnoreCase)) >= 0)
                        {
                            if (!AtBoundary(result, i, k)) { i = i + 1; continue; }
                            var zh = _zh[k];
                            result = result.Substring(0, i) + zh + result.Substring(i + k.Length);
                            i += zh.Length; // skip past the replacement
                        }
                    }
                }
            }
        }
        _trCache[text] = result;
        return result;
    }

    // ---- CJK font fallback (embedded Roboto has no CJK glyphs) ----------------------

    static IntPtr yaheiFamily;
    static readonly Dictionary<(int style, int px), IntPtr> CjkFonts = new();

    static void EnsureYahei()
    {
        if (yaheiFamily != IntPtr.Zero) return;
        // Windows ships Microsoft YaHei; fall back to other CJK faces, then to the Latin family.
        foreach (var name in new[] { "Microsoft YaHei UI", "Microsoft YaHei", "SimHei", "SimSun", "Noto Sans CJK SC" })
        {
            if (GdipCreateFontFamilyFromName(name, IntPtr.Zero, out var fam) == 0 && fam != IntPtr.Zero)
            {
                yaheiFamily = fam;
                return;
            }
        }
        yaheiFamily = montFamily;
    }

    static bool HasCjk(string text)
    {
        if (string.IsNullOrEmpty(text)) return false;
        foreach (var c in text)
            if (c >= 0x2E80 && c <= 0x9FFF) return true;
        return false;
    }

    static IntPtr CjkFont(float size, int style)
    {
        EnsureYahei();
        var px = (int)Math.Round(size * 4);
        if (!CjkFonts.TryGetValue((style, px), out var font))
        {
            GdipCreateFont(yaheiFamily, px / 4f, style, 2, out font);
            CjkFonts[(style, px)] = font;
        }
        return font;
    }

    /// <summary>Pick the font for a (possibly translated) string: CJK face for CJK text, else the Latin face.</summary>
    static IntPtr PickFont(Face face, float size, string text)
    {
        if (!HasCjk(text)) return Font(face, size);
        var style = face is Face.Bold or Face.BoldItalic ? 1 : 0;
        return CjkFont(size, style);
    }
}
