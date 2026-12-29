using System;
using System.Collections.Generic;
using System.Text;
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
            "finish dictation", "stop dictating", "that's all", "end dictation",
            "stop recording", "turn off the microphone");
        Aliases("undo", "undo", "undo last phrase", "undo the last phrase",
            "remove the last phrase", "scratch that", "undo that", "undo my last phrase");
        Aliases("snapshot", "snapshot", "screenshot", "view screen", "show my screen",
            "capture the screen", "take a screenshot", "take a screen shot", "take a snapshot",
            "capture my screen", "show me my screen");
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
            Commands.Add("can you please " + phrase, action);
            Commands.Add("would you " + phrase, action);
            Commands.Add("would you please " + phrase, action);
            Commands.Add("could you " + phrase + " please", action);
            Commands.Add("can you " + phrase + " please", action);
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
            Commands.Add("please add " + name, mark);
            Commands.Add("please insert " + name, mark);
            string article = name.StartsWith("exclamation", StringComparison.Ordinal) ? "an " : "a ";
            Commands.Add("add " + article + name, mark);
            Commands.Add("insert " + article + name, mark);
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

    // Common contexts where a punctuation name is likely part of the sentence.
    static readonly HashSet<string> Mention = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
        "a", "an", "the", "this", "that", "my", "your", "his", "her", "its", "our", "their",
        "each", "every", "another", "word", "called", "named", "say", "spell", "type",
        "Oxford", "decimal", "time", "trial", "grace", "class", "school", "menstrual"
    };

    static bool ReadMark(string[] words, int start, out string mark, out int count)
    {
        count = 2;
        if (start + 1 < words.Length && Marks.TryGetValue(
            words[start] + " " + words[start + 1].TrimEnd('.', '?', '!', ','), out mark))
            return true;
        count = 1;
        return Marks.TryGetValue(words[start].TrimEnd('.', '?', '!', ','), out mark);
    }

    static void Join(StringBuilder text, string part, bool capitalize)
    {
        if (part.Length == 0) return;
        bool tight = ",.!?:;)]}".IndexOf(part[0]) >= 0;
        int end = text.Length;
        while (end > 0 && Char.IsWhiteSpace(text[end - 1])) end--;
        if (tight) text.Length = end;
        else if (end > 0)
        {
            char last = text[end - 1];
            if (capitalize && ".?!".IndexOf(last) >= 0 && Char.IsLower(part[0]))
                part = Char.ToUpperInvariant(part[0]) + part.Substring(1);
            if (end == text.Length && "([{".IndexOf(last) < 0) text.Append(' ');
        }
        text.Append(part);
    }

    // Always pass the raw phrase. A literal override skips formatting and parsing.
    public static string Append(string prior, string phrase)
    {
        prior = prior ?? String.Empty;
        if (String.IsNullOrWhiteSpace(phrase)) return prior;
        var text = new StringBuilder(prior);
        if (Dictation.IsMatch(phrase))
        {
            Join(text, Transcript(phrase).Trim(), false);
            return text.ToString();
        }
        string[] words = Spaces.Split(phrase.Trim());
        for (int i = 0; i < words.Length; i++)
        {
            string mark;
            int count;
            if (ReadMark(words, i, out mark, out count) &&
                (i == 0 ? count == words.Length || prior.Trim().Length > 0 :
                 !Mention.Contains(words[i - 1])) &&
                !(i + count < words.Length && words[i + count].Equals("of", StringComparison.OrdinalIgnoreCase)))
            {
                Join(text, mark, false);
                i += count - 1;
            }
            else Join(text, words[i], true);
        }
        return text.ToString();
    }
}
