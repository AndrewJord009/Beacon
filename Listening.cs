using System;
using System.Collections.Generic;

// The UI owns the recognizer. Keep edits and undo history local to one session.
internal sealed class Listening
{
    public const int MaxCharacters = 4096;
    public const int MaxHistory = 50;
    public const int IdleMilliseconds = 30000;
    public const int TotalMilliseconds = 120000;
    readonly List<string> history = new List<string>(MaxHistory);

    public string Text { get; private set; }

    public Listening(string initialPrompt)
    {
        Text = initialPrompt ?? String.Empty;
    }

    public static bool TimedOut(long elapsedMs, long idleMs)
    {
        return elapsedMs >= TotalMilliseconds || idleMs >= IdleMilliseconds;
    }

    public string Accept(string phrase, float confidence)
    {
        if (String.IsNullOrWhiteSpace(phrase)) return "empty";
        string command = Voice.Command(phrase);
        if (command == "stop" || command == "finish") return command;
        if (command != null && !(confidence >= 0.80f && confidence <= 1f))
            return "uncertain";

        switch (command)
        {
            case "ask":
            case "snapshot":
                return command;
            case "undo":
                if (history.Count == 0) return "empty";
                Text = history[history.Count - 1];
                history.RemoveAt(history.Count - 1);
                return "undo";
            case "clear":
                return Edit(String.Empty, "clear");
            case null:
            case ",":
            case ".":
            case "?":
            case "!":
            case ":":
            case ";":
                // Append handles the literal dictation prefix without re-parsing commands.
                return Edit(Voice.Append(Text, command ?? phrase), "dictated");
            default:
                // Never forward an unrecognized command to the host.
                return "uncertain";
        }
    }

    string Edit(string next, string result)
    {
        if (next == Text) return "empty";
        if (next.Length > MaxCharacters) return "limit";
        if (history.Count == MaxHistory) history.RemoveAt(0);
        history.Add(Text);
        Text = next;
        return result;
    }
}
