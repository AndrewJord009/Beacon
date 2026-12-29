# Beacon | Private Store preparation

Local files only. No Store access, package, SDK validation or runtime result. Microsoft service terms, account eligibility, cost and private availability have not been checked. Free and private are required for this plan.

## Local checks

Run `.\Preflight.ps1` from this directory for read-only source, XML, logo and binary-header checks. This does not launch Beacon. Missing identity and packaging tools are reported separately. The script checks PATH only for MakeAppx. The Windows packaging runtime DLL alone does not provide that command.

The artwork is an original geometric lighthouse drawn in Artwork.ps1 using Windows drawing primitives. No third-party fonts, logos, images or downloads are inputs. Three base PNGs are for the manifest. Preview.png is for review only. Regenerating the artwork replaces those four files. No trademark search, exclusivity determination or Store artwork validation was performed.

## Future staging after authorization

1. Obtain actual assigned Store values through an eligible, authorized account owner. Keep credentials out of this project. Copy Identity.example.json to Identity.local.json here. Enter exact assigned identity name, full publisher string, publisher display name and reserved display name. Do not use the computer name, a local certificate or an invented identity. Only non-secret manifest fields belong here. Git exclusions do not prevent cloud folder sync.
2. Complete the runtime matrix in REVIEW.md on a system where normal policy permits testing. Enter the actual tested four-part Windows version and planned four-part numeric package version ending in zero. The proposed minimum Windows version 10.0.19041.0 is unverified. Check .NET Framework and System.Speech availability. Keep the template unchanged.
3. Run the parent build.ps1 only for an authorized build. From MSIX run `.\Preflight.ps1` again. Format checks cannot authenticate identity or test evidence. After review, `.\Preflight.ps1 -Stage` is designed to create a new Stage folder containing only Beacon.exe, AppxManifest.xml and three PNGs. It refuses an existing Stage. This branch has not been run with real inputs.
4. Review the five files and exact values. With an approved Windows SDK available later, the proposed unsigned command from MSIX is `MakeAppx.exe pack /d Stage /p Beacon-x64.msix`. Keep SDK validation enabled. Verify the resulting file inventory, schema, assets, architecture, capabilities and certification results. No signing or installation is automated.
5. Before any separate submission decision, verify eligibility and zero cost, restricted capability review, privacy notice URL and support contact. Confirm private audience is actually available for the assigned product and intended accounts. Record the selected group, access restrictions, discoverability and release controls. Do not proceed if public exposure is possible or privacy cannot be confirmed. The manifest cannot enforce distribution restrictions.

See [review notes](REVIEW.md) and [privacy draft](../PRIVACY.md). No signing, certification or Smart App Control outcome is assured.
