# Publish NeNe Commander for Windows x64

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

Before publishing a ZIP or submitting a Store candidate, verify the accepted
source, assets and payload. Under [ADR-0110](../adr/0110-optional-review-evidence.md)
Deep Review, CodeQL and separate dependency audit reports are optional.
There is no age limit. Missing reports alone do not prevent release.
Record which checks ran, the inputs they covered and remaining limitations.
Preserve actual failures and resolve outstanding findings under SEC-013 and
[ADR-0102](../adr/0102-evidence-based-codeql-disposition.md). Keep candidate
and default-branch evidence distinct.

The one-time screen check belongs to #94/ADR-0054.
ADR-0079 permits the first Preview
to be published before that screen check, with its unperformed status disclosed;
this does not change the automatic release requirements. Record every unrun environmental
tier honestly. Reuse unchanged applicable evidence under ADR-0061 and do not run
a second full quality workflow when deep review already includes it. The #94 confirmation
was reported on 2026-11-19 with the limits in its
[manual record](../quality/2026-11-19-manual-screen-and-f6-check.md); it is not a repeated
every-release matrix. Select later affected UI proof by actual changes. ADR-0099's
lighter ordinary-task provenance does not remove this publisher's artifact manifest,
accepted-source binding or public-download verification requirements.

The published ZIP must be downloaded again and checked against its recorded hash.
The shipping candidate is generated from the accepted source, never copied from
the ordinary development application's existing `bin` directory.

## Store candidate

[ADR-0109](../adr/0109-store-release-candidate.md) replaces the #640 trial
switch and fixed version. The default ZIP still supports prereleases. An
explicit candidate uses the same publish and Windows SDK 10.0.26100.0 x64
MakeAppx. [Version 1.0.0](../PROJECT_STATE.md#current-checkpoint) shipped with
#536 and #561 as package 1.0.0.0. For an update, check the actual highest package
version in Partner Center. The first-submission marker no longer applies to this
product. The published GitHub beta remains ZIP-only.

Prepare five ordinary files outside the checkout on a fixed local drive
(up to 1 MiB each). Keep the inputs and resulting evidence private.
Use UTF-8 without BOM for the JSON records. Each field occurs once with
the exact spelling below and a string value.

1. In `identity.json` copy `Name`, `Publisher` (CN with GUID) and
   `PublisherDisplayName` from Partner Center Product identity. Set
   `DisplayName` to the exact reserved name, including internal spaces.
2. Include the approved StoreLogo.png (50), Square44x44Logo.png (44)
   and Square150x150Logo.png (150) from the accepted icon render. The
   publisher checks each against the corresponding build output.
3. In `approval.json` record these eight fields after release review.

| Field | Reviewed value |
| --- | --- |
| sourceCommit | Full lowercase Git commit of the accepted release |
| approvedVersion | Approved stable App version, three decimal components |
| highestPrevious | Highest verified four-part package version for this identity, or `verified-first` only after confirming no prior packages |
| packageFamilyName | Exact reserved package family name from Product identity |
| identity.json | SHA-256 of the reviewed identity file |
| StoreLogo.png | SHA-256 of the 50 pixel asset |
| Square44x44Logo.png | SHA-256 of the 44 pixel asset |
| Square150x150Logo.png | SHA-256 of the 150 pixel asset |

Record the SHA-256 of the reviewed approval file separately in release
evidence. Supply that recorded value to the publisher. A digest binds
bytes to the review. It cannot establish human approval or consult
Partner Center. Missing history blocks candidate creation. No credential,
certificate or signing key belongs in these files. The App project alone
supplies the product version. The publisher appends revision zero and
requires a numeric increase over the prior maximum.

Run the offline proof with a new output directory. It uses an inert
fixture and a fictitious identity, including a deliberately wrong family.

~~~powershell
pwsh -NoProfile -File ./eng/prove-store-candidate.ps1 -OutputDirectory D:/NeNeCommander/outputs/<task-id>/proof
~~~

Only for an accepted release with a separately reviewed digest:

~~~powershell
pwsh -NoProfile -File ./eng/publish-release.ps1 -OutputDirectory D:/NeNeCommander/outputs/<task-id>/candidate -StoreCandidateDirectory D:/NeNeCommander/outputs/<task-id>/inputs -StoreApprovalSha256 $reviewedDigest
~~~

The tool reads back the ZIP against the publish inventory. It excludes
only its extraction README from the package and adds the manifest and
three logos. MakeAppx unpack with /pfn supplies the full name used to
verify family, version and x64. Each unpacked file must match the inventory
apart from SDK metadata. Inspect `storeCandidate` in release-manifest.json,
SHA256SUMS.txt and the store-candidate logs. The unsigned MSIX moves from
staging to the output root after verification. Ignore incomplete output
on any failure. No launch, installation, certification, signing or submission
is performed. Retain the [remaining submission checks](../quality/2026-12-26-store-trial.md#remaining-work-before-submission).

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
these three outputs with the matching Store candidate publish. Keep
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
