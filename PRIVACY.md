# Beacon privacy notes for review

Scope: current local source only. This draft is not a published privacy policy. Hosted startup tests do not verify microphone, screen capture or recipient app behavior.

- Prompt text and transcripts are visible in the topmost window. Ask echoes text in the task label and passes it to a fixed mock. Stop resets that label but retains the prompt. Select and delete the text manually to clear the field. This does not guarantee secure memory erasure.
- Voice requests default microphone input through System.Speech for one phrase. Beacon does not write an audio file. Installed recognizer and operating-system processing, permissions and retention have not been independently audited. Do not assume every recognizer is offline.
- Voice commands can also trigger a screen preview, clear the prompt, invoke the mock or cancel listening. Misrecognition may expose the screen or discard prompt text. View screen and Pick click can capture the entire primary display, including notifications, other apps and Beacon itself. An original bitmap and a marked preview are held in memory. Click review keeps a small unmarked patch and recaptures that area for comparison. Beacon disposes of the bitmaps on cancellation or completion. A preview can remain visible until dismissed.
- Input review reads pointer position, window handles, title, process ID, foreground state and, for typing, control class, styles and focus. It inspects selected modifier, Escape and mouse-button states and checks the UI queue for pending hotkeys and mouse presses. Global Escape can intercept another app's Escape during an operation. No general keystroke history is recorded by the source.
- Approved input goes to another application. That application may save, transmit or act on it. Beacon cannot control the recipient's data practices. Do not use confidential material.
- The reviewed application source has no explicit telemetry, network client, credential lookup, clipboard use, screenshot export or persistent activity log. This observation does not cover Windows diagnostics, speech providers, recipient applications, distribution services or future code. Full-trust desktop packaging does not isolate those components.

Before any distribution, verify actual packaged behavior, identify the responsible publisher and support contact, review applicable disclosures and update this draft. No publisher or contact has been assigned here.

## Distribution draft

Beacon uses the above information to display requests, transcribe a phrase, let the user mark a preview, confirm the intended destination and apply a reviewed action. The reviewed code has no user account, advertising integration, analytics provider or backend deletion service. To dismiss visible data, stop pending activity, clear the prompt and close Beacon. Copies already entered into another application must be managed there. Screen content may include information about other people. Use only content you have permission to view and process.

Publication fields still pending: verified publisher identity, privacy contact, effective date and accessible notice URL. Review operating-system and recognizer behavior, support practices and any distribution-platform processing before publishing. This document describes the local app only.
