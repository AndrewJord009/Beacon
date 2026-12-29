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

    // Only whole, explicitly addressed phrases can select an action. Generate
    // the recognizer vocabulary from exactly the same aliases as the parser.
    static readonly Dictionary<string, string> Commands =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
    static readonly Dictionary<string, string> Marks =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

    static Voice()
    {
        Aliases("stop", "stop", "cancel", "cancel listening");
        Aliases("finish", "finish", "done", "finish listening", "stop listening",
            "finish dictation", "stop dictating", "that's all");
        Aliases("undo", "undo", "undo last phrase", "undo the last phrase",
            "remove the last phrase", "scratch that");
        Aliases("snapshot", "snapshot", "screenshot", "view screen", "show my screen",
            "capture the screen", "take a screenshot", "take a screen shot", "take a snapshot");
        Aliases("ask", "ask", "ask about this", "ask this");
        Aliases("clear", "clear prompt", "clear the prompt", "clear my prompt");
        Punctuation(",", "comma");
        Punctuation(".", "period", "full stop");
        Punctuation("?", "question mark");
        Punctuation("!", "exclamation point", "exclamation mark");
        Punctuation(":", "colon");
        Punctuation(";", "semicolon", "semi colon");
    }

    static void Aliases(string action, params string[] phrases)
    {
        foreach (string phrase in phrases)
        {
            Commands.Add(phrase, action);
            Commands.Add("please " + phrase, action);
            Commands.Add(phrase + " please", action);
            Commands.Add("can you " + phrase, action);
            Commands.Add("could you " + phrase, action);
            Commands.Add("could you please " + phrase, action);
        }
    }

    static void Punctuation(string mark, params string[] names)
    {
        foreach (string name in names)
        {
            Marks.Add(name, mark);
            Commands.Add(name, mark);
            Commands.Add("add " + name, mark);
            Commands.Add("insert " + name, mark);
        }
    }

    public static string[] Phrases()
    {
        string[] phrases = new string[Commands.Count];
        int index = 0;
        foreach (string alias in Commands.Keys)
            phrases[index++] = "Beacon " + alias;
        return phrases;
    }

    static string Normalize(string text)
    {
        // Tolerate pauses transcribed as commas and trailing sentence marks.
        text = text.TrimEnd().TrimEnd('.', '!', '?').TrimEnd();
        return Spaces.Replace(text.Replace(',', ' ').Replace('\u2019', '\''), " ").Trim();
    }

    public static string Command(string phrase)
    {
        if (String.IsNullOrWhiteSpace(phrase)) return null;
        Match prefix = Address.Match(phrase);
        if (!prefix.Success) return null;
        string command;
        return Commands.TryGetValue(Normalize(phrase.Substring(prefix.Length)), out command)
            ? command : null;
    }

    public static string Transcript(string phrase)
    {
        if (phrase == null) return String.Empty;
        Match prefix = Dictation.Match(phrase);
        return prefix.Success ? phrase.Substring(prefix.Length) : phrase;
    }

    // Pass the raw phrase here, not a previously stripped transcript. Literal
    // dictation must never be parsed a second time as an addressed command.
    public static string Append(string prior, string phrase)
    {
        prior = prior ?? String.Empty;
        if (String.IsNullOrWhiteSpace(phrase)) return prior;
        string part = Transcript(phrase).Trim();
        string mark;
        // Keep ordinary mentions like "the period of the wave" unchanged.
        if (!Dictation.IsMatch(phrase) && Marks.TryGetValue(Normalize(part), out mark))
            part = mark;
        if (part.Length == 0) return prior;
        if (",.!?:;)]}".IndexOf(part[0]) >= 0)
            return prior.TrimEnd() + part;
        if (prior.Length == 0 || Char.IsWhiteSpace(prior[prior.Length - 1]) ||
            "([{".IndexOf(prior[prior.Length - 1]) >= 0)
            return prior + part;
        return prior + " " + part;
    }
}
