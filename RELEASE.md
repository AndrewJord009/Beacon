# Beacon 0.1.0-preview.1

A Windows x64 desktop preview with one-phrase dictation, annotated primary-screen snapshots, and individually reviewed click and text actions. Ask is a fixed mock. There is no connected AI service.

**Unsigned preview.** Windows may block this executable. Keep security protections enabled. The SHA-256 checksum lets you compare the download with the published build. It does not establish publisher trust.

Requires Windows x64 and .NET Framework with System.Speech. Voice also requires an installed recognizer and microphone. See the [privacy notes](https://github.com/AndrewJord009/Beacon/blob/v0.1.0-preview.1/PRIVACY.md) and [instructions](https://github.com/AndrewJord009/Beacon/blob/v0.1.0-preview.1/README.md).

The Windows runner checks startup, responsiveness, shutdown, the mock prompt, Stop in idle state, invalid text rejection, command parsing, synthetic pixels and input consent logic. Live microphone, screen capture, global hotkey timing, cross-application input and Windows trust are unverified. Use only harmless test data. Stop cannot undo delivered input.
