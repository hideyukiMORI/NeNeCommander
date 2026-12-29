# Publish the Windows x64 beta

Issue #434 introduces one local packaging entry point:

```powershell
pwsh -NoProfile -File ./eng/publish-release.ps1 -OutputDirectory <absolute-new-output-directory>
```

Use a clean, committed checkout and the SDK pinned in `global.json`. The output
must be outside the checkout and must not already exist. The script never removes
or overwrites an earlier candidate. Task output and worktrees follow the project's
drive/location policy. The publishing command starts no application or CI, creates
no tag or GitHub release, and changes no display or security settings.

`Version` in `src/NeNeCommander.App/NeNeCommander.App.csproj` is the sole product
version. The .NET SDK derives `AssemblyVersion` and `FileVersion` from its numeric
part and adds the source commit to `ProductVersion`. The existing `app.manifest`
assembly identity is a stable Win32 side-by-side identity, separate from product
version metadata; publishing records both rather than adding a manifest generator.
The App project's copyright is retained in executable metadata and `RELEASE.txt`.
Internal library versions are not independently released.

The entry point first evaluates the App project's existing runtime declaration and
requires `win-x64`, then performs one locked restore and one official `dotnet publish`
of that project. Both evaluate `Release`, `SelfContained=true` and
`ContinuousIntegrationBuild=true`. The runtime is not a global command-line
override: referenced libraries keep their existing RID-independent locks. The
existing project already sets
`WindowsAppSDKSelfContained=true`, unpackaged output, untrimmed publishing and
Release ReadyToRun. `EnableMsixTooling=true` enables the pinned SDK's existing PRI
publish target; `WindowsPackageType=None` still disables MSIX generation. The
SDK-generated `NeNeCommander.App.pri` includes the compiled XAML resources and is
published by the standard .NET item pipeline. No separate resource-copy target is
added. By default no installer, MSIX, single-file extraction, new package,
certificate or signature is added. Publish uses at most four MSBuild workers.

The package contains the full publish folder, the distribution README, build
identity, and original license/notice files from resolved NuGet packages and
framework packs. `eng/release-notices.ps1` is called only by this publishing entry;
it also retains package manifests and license URLs when a package has no local
license text. `docs/release/licenses/windows-sdk-license.json` fixes the Windows
SDK document's official resolved URL, length and expected SHA-256. Publishing
downloads that one original and refuses unavailable or changed content. An explicit
`-WindowsSdkLicensePath <cached-original-rtf>` avoids that download only when its
hash matches; a mismatched explicit cache fails instead of silently falling back.
The original stays outside the repository. No license is invented for the app.
NuGet restore and the uncached license retrieval require network access. Preserve
the publisher-provided .NET/Windows notices and recheck terms when inputs change.

Outputs are the named application folder, its ZIP, `publish.log`,
`release-manifest.json` and `SHA256SUMS.txt`. Manifest schema version 1 records:

- product/source/platform/toolchain identity and exact argument arrays;
- every tracked source input's SHA-256 and its unchanged comparison;
- copied license metadata, every payload file's size/SHA-256, and the ZIP's hash;
- the unsigned application status and explicit unperformed launch/release checks.

The checksum file covers the ZIP and manifest; the manifest does not hash itself.
The ZIP is a folder distribution and all its files must remain together. A failure
leaves its output/log for diagnosis and does not produce a success claim. Record
any candidate retry separately; do not remove evidence to hide the failed attempt.

Packaging is not release approval. Before creating the tag and GitHub prerelease,
the release owner verifies the final source and assets, the extracted payload,
applicable deep-review evidence within 96 hours (QLT-013/SEC-009), successful CodeQL
analysis plus complete API readback and zero unresolved/actionable owned findings
(SEC-008/[ADR-0102](../adr/0102-evidence-based-codeql-disposition.md)), dependency audit
and the one-time hide-owned screen check in #94/ADR-0054. Account for every retained
raw alert with its applicable reviewed disposition; pending fixes, incomplete
analysis/readback and unknown findings block release. Candidate and default-branch
evidence stay distinct, and the 96-hour freshness requirement remains.
ADR-0079 permits the first Preview
to be published before that screen check, with its unperformed status disclosed;
this does not change the automatic release requirements. Record every unrun environmental
tier honestly. Reuse unchanged applicable evidence under ADR-0061 and do not run
a second full quality workflow when deep review already includes it. The #94 confirmation
was reported on 2026-11-19 with the limits in its
[manual record](../quality/2026-11-19-manual-screen-and-f6-check.md); it is not a repeated
every-release matrix. Select later affected UI proof by actual changes. ADR-0099's
lighter ordinary-task provenance does not remove this publisher's artifact manifest,
accepted-source binding, freshness or public-download verification requirements.

The published ZIP must be downloaded again and checked against its recorded hash.
The shipping candidate is generated from the accepted source, never copied from
the ordinary development application's existing `bin` directory.

## Microsoft Store local trial

[Issue #640](https://github.com/hideyukiMORI/NeNeCommander/issues/640) and
[proposed ADR-0106](../adr/0106-store-package-trial.md) cover an opt-in,
unsigned **local trial** using the same clean checkout, locked restore,
publish, notices and ZIP as above. The option requires the Windows SDK
10.0.26100.0 x64 packaging tools. It adds no solution project, CI
trigger, signing, installation, upload or release permission.

Use a separate fixed local directory with four ordinary files. Keep
Partner Center input and artwork outside the checkout. Save identity.json
as UTF-8 without BOM with these four unique string fields. Copy Name,
Publisher (the CN with GUID) and PublisherDisplayName from Product identity
and DisplayName from the reserved name. Do not include a SID, credential
or certificate. Example values are fixtures only.

~~~json
{
  "Name": "Example.Trial",
  "Publisher": "CN=00000000-0000-0000-0000-000000000000",
  "PublisherDisplayName": "Example",
  "DisplayName": "Example Trial"
}
~~~

Supply StoreLogo.png (50×50), Square44x44Logo.png (44×44) and
Square150x150Logo.png (150×150). This local tool accepts up to 1 MiB
per file. These unscaled package assets are separate from Store listing
artwork. Trial artwork is not approved branding.

~~~powershell
pwsh -NoProfile -File ./eng/prove-store-trial.ps1 -OutputDirectory D:/NeNeCommander/outputs/<task-id>/proof
pwsh -NoProfile -File ./eng/publish-release.ps1 -OutputDirectory D:/NeNeCommander/outputs/<task-id>/candidate -StoreTrialDirectory D:/NeNeCommander/outputs/<task-id>/inputs
~~~

The trial maps every published file except the ZIP extraction README,
adds AppxManifest.xml and the three assets, and uses MakeAppx pack and
unpack without overwriting. It compares each expected path and SHA-256,
apart from SDK package metadata. Check storeTrial in release-manifest.json,
the additional checksum, and store-trial/pack.log and unpack.log. Ignore
partial outputs on failure and keep them for diagnosis. Without the
option, the ZIP manifest and checksum format are unchanged.

The trial package always uses 1.0.0.0 for SDK validation. This value
does not change the application version or reserve a production version.
Never distribute, install or submit this unsigned trial. In particular,
the package can use the real identity while containing a prerelease
executable and test artwork. Before release, verify the exact reserved
identity and family name, derive a valid increasing four-part version
from the accepted App version with revision zero, and review the actual
brand assets and languages. See the [Store checklist](https://learn.microsoft.com/en-us/windows/apps/publish/store-readiness-checklist)
and [package rules](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/app-package-requirements).

## Deployment references

- [Unpackaged WinUI distribution](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/unpackage-winui-app)
- [Windows App SDK self-contained deployment](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/self-contained-deploy/deploy-self-contained-apps)
- [.NET runtime-specific publishing defaults](https://learn.microsoft.com/en-us/dotnet/core/compatibility/sdk/8.0/runtimespecific-app-default)

## Application icon

The source is [app-icon.svg](../design/app-icon.svg), the family artwork
selected by hide on December 26 for #642. The two filled paths describe
the active and opposite pane. The dark tile and transparent corners
are part of the mark. This static product identity is independent of
the selected UI color scheme and Windows contrast settings. It does not
convey live pane state. No external image, font or licensed icon pack is
included. The drawing was proposed by NeNe Commanderリナ from the shared
family design brief. Existing licensing rules for the app apply.

The App project runs eng/render-app-icon.ps1 with PowerShell 7 on Windows
(pwsh in STA mode with desktop drawing assemblies) before WinUI compiles
the application. The tool reads only this narrow SVG shape vocabulary.
The compiler's ApplicationIcon input is an ICO with PNG frames at 16,
20, 24, 32, 40, 48, 64, 96, 128 and 256 pixels. The same render produces
Square44x44Logo.png, StoreLogo.png (50) and Square150x150Logo.png. Use
these three outputs with the matching publish in the #640 trial. Keep
all generated images under the App project's obj folder or in dedicated
release outputs. Never commit them or edit individual sizes.

After building, run the following check with a new output directory.
For published-file verification set ApplicationDirectory to the unpacked
product directory. The check inspects resources without launching the app.
Appearance on the taskbar, in Alt+Tab, under high contrast and after
Store installation remains a separate shell observation.

~~~powershell
$build = 'Release/net10.0-windows10.0.26100.0/win-x64'
pwsh -NoProfile -NonInteractive -STA -File ./eng/prove-app-icon.ps1 -ApplicationDirectory "./src/NeNeCommander.App/bin/$build" -IconDirectory "./src/NeNeCommander.App/obj/$build/app-icon" -OutputDirectory D:/NeNeCommander/outputs/<task-id>/proof
~~~
