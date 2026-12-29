# Beacon | Reviewer brief

## Proposed runFullTrust justification

Beacon is an interactive x64 Windows Forms desktop utility. The existing executable uses desktop APIs to copy the primary screen into a local annotation preview, check window and control identity across applications, register a temporary Escape hotkey and send a single reviewed click or text batch to the foreground application. These operations depend on desktop window handles and user input APIs. The requested capability allows the packaged desktop executable to use those APIs under the signed-in user's permissions. Beacon does not request administrator elevation, install a service, start at login or use a remote operator.

The user selects every operation. Input requires an explicit low-risk confirmation, approval and countdown. The app checks focus and the selected native Edit control for typing or a small screen region for clicks. It cancels on detected mismatches. Cancellation depends on UI responsiveness and does not undo input. The tool cannot determine the consequences of an action. The AI prompt returns fixed mock text and has no control path to input execution.

## Microphone and screen disclosure

Voice requests the default microphone for a multi-phrase session (30 seconds idle, 120 seconds maximum) via the installed System.Speech recognizer. Ordinary dictation goes to an editable prompt and is never automatically sent as input. The app does not save audio. Recognizer behavior is separately dependent on the installed system. Voice commands can also trigger a screen preview, clear the prompt, invoke the mock or cancel listening. Misrecognition may expose the screen or discard prompt text. View screen and Pick click can capture visible personal information. Screen images and comparison patches are kept in memory. See the privacy draft for retention and recipient risks.

## Evidence matrix

All rows are pending. Use synthetic content only, with existing policy intact. Record build version, OS build, scaling, recognizer, date, expected versus actual result and reviewer for each run. Repeat applicable checks for a permitted packaged build.

| Check | Expected outcome |
| --- | --- |
| Launch and Ask | Visible panel and mock response. No input sent. |
| Voice, cancel, timeout, missing recognizer | Confirm multiple phrases append, undo works, Done closes the microphone and voice cannot approve. |
| Snapshot and annotate | Marks appear on preview only. Stop discards image. |
| Unchecked review | Approval unavailable. |
| Stop and Escape during countdown | Pending input cancelled. Test early and near dispatch. |
| Escape already registered | Protected operation cancels. |
| Switch native Edit fields in one window | Wrong focus cancels typing. |
| Password-style, read-only or disabled test field | Rejected without typing. |
| Change pixels at selected point | Cancel before click. Pointer may already have moved. |
| Stable blank area and harmless text field | Exactly one approved action per review. |
| Scaling, long title and long text | Review remains legible. Block release if misleading. |
| Close while listening or pending | No later input or lingering microphone activity. |

## Release decision record

Pending evidence: verified SDK and package checks, completed runtime matrix, actual publisher and support contact, privacy URL, accurate listing images, identity match, zero-cost eligibility, private group and access confirmation. Keep release on hold until each is independently verified. Do not include account secrets, personal screenshots or audience member details in this record.

