# Contributing to Beacon

Start from the Beacon folder as the repository root. Keep changes focused. Describe the problem, the Windows version and what you tested. Use synthetic text and images. Never attach private screen captures, credentials or identity documents.

Run `.\build.ps1 -IncludeChecks` and `.\MSIX\Preflight.ps1`. Run Checks.exe only where allowed. It briefly shows a test form and uses synthetic data. It does not exercise live input or recording. Record any missing tests. The allowlist in .gitignore requires review when adding paths.

Preserve visible controls, explicit approval, cancellation, and local processing. Document changes to data handling or dependencies. Include only work you have permission to contribute under the MIT license and identify third-party material. The initial source was developed with AI assistance. Windows and .NET Framework are external system dependencies.
