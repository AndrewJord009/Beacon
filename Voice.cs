using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

// Parsing only. The host owns the microphone, consent and all UI actions.
internal static class Voice
{
    const RegexOptions Options = RegexOptions.IgnoreCase | RegexOptions.CultureInvariant;
    const string Prefix = @"\A\s*beacon(?:\s*[:,]\s*|\s+)";
    static readonly Regex Address = new Regex(Prefix, Options);
    static readonly Regex Dictation = new Regex(
        Prefix + @"dictate(?:\s*[:,]\s*|\s+)(?=\S)", Options);
    static readonly Regex Spaces = new Regex(@"\s+");
    static readonly Dictionary<string, string> Commands =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) {
            { "stop", "stop" },
            { "cancel", "stop" },
            { "snapshot", "snapshot" },
            { "view screen", "snapshot" },
            { "take a screenshot", "snapshot" },
            { "take a snapshot", "snapshot" },
            { "ask", "ask" },
            { "ask about this", "ask" },
            { "clear prompt", "clear" },
            { "clear the prompt", "clear" }
        };

    public static string[] Phrases()
    {
        string[] phrases = new string[Commands.Count];
        int index = 0;
        foreach (string alias in Commands.Keys)
            phrases[index++] = "Beacon " + alias;
        return phrases;
    }

    public static string Command(string phrase)
    {
        if (String.IsNullOrWhiteSpace(phrase)) return null;
        Match prefix = Address.Match(phrase);
        if (!prefix.Success) return null;

        // Match the whole request. Never execute the first half of a sentence.
        string body = phrase.Substring(prefix.Length).TrimEnd().TrimEnd('.', '!', '?').TrimEnd();
        string command;
        return Commands.TryGetValue(Spaces.Replace(body, " "), out command) ? command : null;
    }

    public static string Transcript(string phrase)
    {
        if (phrase == null) return String.Empty;
        Match prefix = Dictation.Match(phrase);
        return prefix.Success ? phrase.Substring(prefix.Length) : phrase;
    }
}
