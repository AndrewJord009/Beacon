# Voice and dictation

Choose **Voice** once. The green microphone changes to a pink **Done** button and a countdown appears. Speak in short phrases, with a brief pause between them. Each result appends to the existing prompt. You can speak again without pressing the button. The countdown resets with accepted input, up to two minutes from the start. After 30 seconds without accepted input the session ends.

Try saying these four phrases separately.

1. "Pack the charger"
2. "comma"
3. "the cable and the adapter"
4. "period"

Expected prompt with those exact transcripts: **Pack the charger, the cable and the adapter.**

| Say | Effect |
| --- | --- |
| Beacon, undo the last phrase | Restore the previous prompt. "Beacon, scratch that" also works. |
| Beacon, clear the prompt | Empty the prompt. You can undo this while still listening. |
| Beacon, dictate comma | Append the literal word comma. |
| Beacon, dictate Beacon, stop | Append the words Beacon, stop. |
| Beacon, add question mark | Attach a question mark. Standalone comma, period, full stop, question mark, exclamation mark, colon and semicolon also work. |
| Beacon, could you please take a screenshot? | End listening and capture the primary display, including visible private content. |
| Beacon, ask about this | End listening and send the prompt to the fixed mock. |
| Beacon, done | End listening and keep completed text. Stop, cancel and finish listening also work after Beacon. |

Use Done, Stop or Esc whenever you want the microphone off. A phrase still in progress may be lost. Undo covers up to 50 edits during the current session. The voice prompt limit is 4,096 characters. Type text remains limited to 80 printable ASCII characters and still requires manual review.

Voice uses an installed Windows System.Speech recognizer. English commands match complete recognized phrases and common polite variants. This is a rule-based vocabulary, not a language model. A single uninterrupted sentence is not split into a sequence of commands. Unknown phrases become text. Recognition may be inaccurate. Except for ending a session, addressed commands require a confidence score of at least 0.80. Ordinary dictation and standalone punctuation do not use this threshold.

There is no always-on wake word. Background speech can be picked up during a session. Voice cannot click, approve, or type into another application. During desktop review and countdown the microphone is off. Use Stop or Esc to cancel those operations.
