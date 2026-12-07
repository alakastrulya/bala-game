using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

// The current language and the way to get a text in it.
//   Loc.T("score")            -> "Очки: {0}"
//   Loc.F("score", 120)       -> "Очки: 120"
//   Loc.Set("kk")             -> saves the choice, every LocalizedText / LocalizedImage updates itself
public static class Loc
{
    public static readonly string[] Codes = { "en", "ru", "kk" };

    public static event Action Changed;

    static Dictionary<string, string> keyByText;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnPlay()
    {
        Changed = null;
    }

    public static string Lang
    {
        get
        {
            string code = SaveSystem.Data.language;
            if (Array.IndexOf(Codes, code) < 0)
            {
                code = Detect();
                SaveSystem.SetLanguage(code);
            }
            return code;
        }
    }

    public static int Index => Mathf.Max(0, Array.IndexOf(Codes, Lang));

    public static void Set(string code)
    {
        if (Array.IndexOf(Codes, code) < 0 || code == SaveSystem.Data.language) return;
        SaveSystem.SetLanguage(code);
        SaveSystem.Save();
        Changed?.Invoke();
    }

    public static string T(string key)
    {
        if (key != null && LocTable.Entries.TryGetValue(key, out LocTable.Entry e)) return e.text[Index];
        return key;
    }

    public static string F(string key, params object[] args)
    {
        return string.Format(T(key), args);
    }

    // Puts a text set from code; switches to the pixel font if the label's font lacks the letters.
    public static void Put(TMP_Text label, string text)
    {
        if (label == null) return;
        LocLibrary lib = LocLibrary.Get;
        if (lib != null && lib.font != null && label.font != null && !label.font.HasCharacters(text))
            label.font = lib.font;
        label.text = text;
    }

    // Finds the key of a text that is written in a scene (in any of the 3 languages or an old spelling).
    public static bool TryFindKey(string text, out string key)
    {
        if (keyByText == null) BuildReverse();
        return keyByText.TryGetValue(Normalize(text), out key);
    }

    // Texts from data assets: "Level 2" -> "Уровень 2", "Reach the yurt" -> "Доберись до юрты"
    public static string Auto(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        Match m = Regex.Match(text.Trim(), @"^Level\s+(\d+)$");
        if (m.Success) return F("level_n", m.Groups[1].Value);
        return TryFindKey(text, out string key) ? T(key) : text;
    }

    static void BuildReverse()
    {
        keyByText = new Dictionary<string, string>();
        foreach (KeyValuePair<string, LocTable.Entry> pair in LocTable.Entries)
        {
            foreach (string t in pair.Value.text) keyByText[Normalize(t)] = pair.Key;
            foreach (string t in pair.Value.aliases) keyByText[Normalize(t)] = pair.Key;
        }
    }

    static string Normalize(string s)
    {
        return Regex.Replace(s ?? "", @"\s+", " ").Trim();
    }

    // First start: Kazakh phone -> kk, Russian phone -> ru, everything else -> en.
    static string Detect()
    {
        try
        {
            if (CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "kk") return "kk";
        }
        catch (Exception) { }

        switch (Application.systemLanguage)
        {
            case SystemLanguage.Russian:
            case SystemLanguage.Belarusian:
            case SystemLanguage.Ukrainian:
                return "ru";
            default:
                return "en";
        }
    }
}
