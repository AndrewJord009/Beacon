# Beacon changes

## 0.3.0 development build

- Borderless, resizable dark player with a draggable orb and local color settings.
- Inline spoken punctuation, sentence capitalization and more natural command wording.
- Settings and orb mode stop listening and pending input before hiding the controls.

## 0.2.0 development build

- Compact dark controls with a visible Voice/Done button and persistent Stop.
- Multi-phrase transcription, session undo, spoken punctuation and polite command variants.
- Automatic listening limits of 30 seconds idle and two minutes total. No voice approval of external actions.

## 0.1.0-preview.1

- Added executable version and product metadata so test reports can identify this preview.
- Updated the startup hint to match the Voice button. A rejected voice command now describes prompt retention more accurately.
- Added a Windows workflow step that checks the built executable version, starts the app, checks for a responsive Beacon window and requests a clean shutdown. The [candidate run](https://github.com/AndrewJord009/Beacon/actions/runs/52564543515) passed.
- Compiled the candidate and test harness locally. Source checks and packaging input checks passed. Neither executable was run locally.

- Added visible form checks for Ask, Stop and invalid input. Scheduled a weekly public Windows build and added a tag-specific tested preview workflow.

## Initial source revision

[Commit aeced34](https://github.com/AndrewJord009/Beacon/commit/aeced34cf5371ff2cd1829c5a693767e38edaf9f) introduced the Windows Forms prompt, voice parser, screen annotation, reviewed input controls and mock planner.

[Windows run 52563473619](https://github.com/AndrewJord009/Beacon/actions/runs/52563473619) passed compilation, source and package-input checks, and the offline harness. The harness constructs an unshown window and tests synthetic inputs. It does not operate another application, capture a desktop or record audio. This was a source commit, not a binary release.
