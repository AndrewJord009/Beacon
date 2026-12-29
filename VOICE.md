# Voice and dictation

Start one listening session using the microphone control. Speak one English phrase. The installed Windows recognizer supplies the text. There is no background wake word. If recognition is unavailable, type instead.

| Say | Result |
| --- | --- |
| Beacon, stop | End this listening session |
| Beacon, take a screenshot | Request a primary-screen preview, which may include private content |
| Beacon, ask | Use the current prompt with the mock planner |
| Beacon, clear the prompt | Clear the current prompt |
| Beacon, dictate Beacon, stop | Enter “Beacon, stop” as text |

Commands require the complete phrase. “Beacon, cancel” also ends listening. “Beacon, snapshot”, “Beacon, view screen” and “Beacon, take a snapshot” also request a preview. “Beacon, ask about this” uses the current prompt. “Beacon, clear prompt” also clears it.

Except for stop and cancel, a matched command needs a recognition confidence score of at least 0.80. A lower score skips that command. This threshold cannot prevent all misrecognition.

Other recognized phrases are dictation. Review the transcript for recognition errors. The parser preserves casing and punctuation in dictated text. Voice cannot approve, click or type into another app. Use the visible Stop button or Escape during a countdown, when the microphone is off.
