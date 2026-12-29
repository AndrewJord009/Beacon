# Beacon

Standalone x64 Windows Forms desktop tool. Ask is a display-only mock. There is no model, agent, remote service or automatic interpretation of screen content. The IPlanner.Describe interface currently returns a fixed message. Adding a real provider would require new consent and privacy review.

## Local verification

Windows x64 with the .NET Framework 4.x compiler, Windows Forms and System.Speech is assumed. From PowerShell in this folder, `.\build.ps1` compiles Beacon.exe and `.\Inspect.ps1` checks source patterns and template XML. Neither launches Beacon or Checks. The build overwrites Beacon.exe. Use `.\build.ps1 -IncludeChecks` to also compile the limited test harness. Neither executable is included in the source distribution.

A previous Beacon build opened normally after an earlier block. Checks.exe was blocked. Leave protections enabled. Windows blocked the earlier unsigned application on the development machine. The preview opened and closed on a hosted Windows runner. Hosted checks for the initial revision do not verify interactive input, speech, packaging or Smart App Control acceptance. See [privacy notes](PRIVACY.md) and [MSIX template instructions](MSIX/README.md).

## Intended behavior

- Drag the dots at the top to move the borderless player. Drag the lower-right grip to resize. Double-click the grip to reset. Close any snapshot or review with Stop before resizing.
- Choose Orb to end listening, cancel pending actions, discard the preview and shrink Beacon to a floating waveform. Drag it to move, click it to return. With the orb focused, Enter, Space or Esc restores the player.
- Settings previews seven orb colors and a custom picker. The selection is saved locally. Settings also stops any live session. Return with Player or Esc. High contrast mode uses system colors.
- Ask displays a mock response. Press the round Voice button to append multiple phrases. The button turns pink and changes to Done while the microphone is active. Pause briefly between phrases. Finish with Done, Escape or "Beacon, done". Listening ends after 30 seconds without accepted input or two minutes total. See [Voice commands](VOICE.md).
- View screen takes one primary-screen snapshot. Drag on the preview to annotate it. Refresh or Stop discards the image and marks. Pick click takes a snapshot if needed. Select one point away from the edges. Keep Beacon clear of the destination, including when the review panel expands.
- Click review compares a 49 by 49 pixel area around the point with the unmarked image. Beacon compares it again before moving the pointer and before clicking. A mismatch cancels. Hover effects or animation may cause cancellation. The pointer can move even if a click is cancelled.
- Type text accepts 1-80 printable ASCII characters with some non-space content. Hover over a standard native Edit field within four seconds. Beacon rejects unsupported classes and fields marked password, disabled or read-only. Browser fields, rich editors and many modern controls will be unavailable. The selected field must have keyboard focus at dispatch.
- Review the action, title prefix and process ID. Only proceed for harmless operations. Check the confirmation box and choose Approve. Within five seconds Alt+Tab to the target and hover over it without holding modifiers or mouse buttons. Beacon checks the window, original target and foreground before sending one batch. If anything looks wrong, stop and start over.
- STOP cancels pending work. Global Escape is requested for dictation, timed field selection, review and countdown. If registration fails those operations cancel. Snapshot point selection uses local Escape while Beacon has focus. Stop keeps the prompt text.

## Limits

Approval relies on human judgment. Beacon cannot identify a purchase, submission, deletion or other consequence. Identical pixels can represent changed actions. A field can change meaning, selection or caret position. Some controls hide sensitive content without standard password styles. Ordinary letters can trigger commands. Titles and long text may be clipped. Cancel if you cannot verify the full action. Never use with secrets, consequential actions or sensitive workflows.

The UI timer, stop button and hotkey depend on message processing. Beacon checks queued hotkeys and mouse presses, current modifiers and a late-dispatch cutoff. Input and desktop state can still change between checks and dispatch. Stop cannot recall a sent batch or undo changes. Input may be blocked or partial. No guarantee of immediate interruption, accurate DPI mapping or correct delivery.

## Future manual checks only where execution is permitted

Use synthetic data and a disposable standard Edit field. Verify unchecked approval is disabled. Cancel by button and Escape during selection, review and countdown. Change focus between fields in the same window, switch windows, and try a password-style test field with dummy text. Expect no typing. Verify one harmless insertion with the intended field focused. Change pixels at a proposed click point and expect cancellation. Check a stable blank target, display scaling, pointer movement, preview disposal, unavailable microphone, speech cancellation and busy Escape registration. Repeat on a validated packaged build before considering distribution.


## Open source and build status

Beacon is available under the [MIT license](LICENSE). See [contribution guidelines](CONTRIBUTING.md) and [security reporting](SECURITY.md). See [preview releases](https://github.com/AndrewJord009/Beacon/releases) and [known limitations](RELEASE.md). Builds are unsigned.

The read-only Windows workflow checks main, pull requests and the public repository on Tuesdays at 15:23 UTC. Review failures under [Actions](https://github.com/AndrewJord009/Beacon/actions) and report reproducible regressions using dummy data. New fixes should include a regression test and a [changelog entry](CHANGELOG.md). Scheduled checks do not imply a human review.

The separate preview workflow is limited to the v0.1.0-preview.1 tag in the original public repository. It rebuilds and tests the app before publishing that same unsigned executable, its SHA-256 checksum and the MIT license. There is no signing service.

## Code signing policy

**All Beacon builds are unsigned.** No signing service or certificate has been approved. Windows may block these executables. Keep your device protections enabled. A matching checksum checks file integrity only.

The [repository owner](https://github.com/AndrewJord009) maintains the source and is responsible for reviewing outside contributions, build scripts and workflow changes. External contributors do not have signing authority. Before signing can begin, the owner must confirm account eligibility, multifactor authentication on both services for all team members, and the named human release approver. Every request will require manual review and approval. Automation may build and test but cannot grant approval.

Only Beacon.exe built from this repository at an identified, reviewed revision is eligible for future signing. Verify the workflow, commit, test result, product name, version and artifact digest together. Reject local replacements, test binaries, third-party binaries and pull-request builds. A future provider must independently validate the build origin and enforce file metadata restrictions. The existing workflow does not submit signing requests.

See [privacy and data handling](PRIVACY.md), [reporting concerns](SECURITY.md) and [release history](CHANGELOG.md). The installed Windows speech recognizer is a system dependency. Its data handling depends on the recognizer and Windows settings.

## Removal

Exit Beacon using the close button. If minimized, first click the orb. The portable app has no uninstaller. Remove only the downloaded executable and any shortcut you created. To remove the saved orb color, delete the optional file `%LOCALAPPDATA%\BeaconDesktop\orb-color.txt`. No service or startup registration is required.
