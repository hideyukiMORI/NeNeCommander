# Microsoft Store preparation — Issue #640

Updated 2026-12-30. This is the current release preparation record.
**Submission blocked.** hide confirmed the product reservation and supplied
the Partner Center identity on December 26. Store ID 9NVCD1269MQR.
Both [search and preview](https://github.com/hideyukiMORI/NeNeCommander/pull/613)
and [file clipboard](https://github.com/hideyukiMORI/NeNeCommander/pull/633)
are required in the first Store release. The original trial included neither feature. See the later
[connected rehearsal](#december-29--connected-packaging-rehearsal). The
[product checklist](https://github.com/hideyukiMORI/NeNeCommander/issues/564)
has six other items integrated within their documented scope. NAS writes
are conditional. A packaging test does not accept either feature.

## Decision and local result

[Proposed ADR-0106](../adr/0106-store-package-trial.md) uses the existing
[publisher](../release/PUBLISHING.md#microsoft-store-local-trial). The
invariant is one clean source and publish output for the ZIP and trial.
No product code, new package, signature, installation, service upload,
CI dispatch, live clipboard or user desktop input. Keep the trial outputs,
temporary artwork and logs under D:/NeNeCommander/outputs/issue-640-store-msix
while the work remains open. Keep real identity inputs outside Git.

~~~powershell
$r = 'D:/NeNeCommander/outputs/issue-640-store-msix'
$license = 'D:/NeNeCommander/releases/0.1.0-beta.3/candidate-20261122-01/NeNeCommander-0.1.0-beta.3-win-x64/licenses/Windows-SDK-license.rtf'
$env:TEMP = "$r/temp"
$env:TMP = $env:TEMP
# At clean 28bd793, before edits
pwsh -NoProfile -File ./eng/publish-release.ps1 -OutputDirectory "$r/baseline" -WindowsSdkLicensePath $license
# First helper trial against that folder, before adding file logs
. ./eng/store-trial.ps1
$store = Read-StoreTrialInputs "$r/inputs"
$files = (Get-Content "$r/baseline/release-manifest.json" -Raw | ConvertFrom-Json -AsHashtable).files
$dest = (New-Item -ItemType Directory -Path "$r/trial-01").FullName
New-StoreTrialPackage -Trial $store -Destination $dest -Payload "$r/baseline/NeNeCommander-0.1.0-beta.6-win-x64" -Files $files -Name NeNeCommander
# Fixture and committed publisher
pwsh -NoProfile -File ./eng/prove-store-trial.ps1 -OutputDirectory "$r/proof-01"
git diff --cached --check
git commit -m "build(release): 既存の配布処理からストア用MSIXを試作して内容を照合する (#640)"
pwsh -NoProfile -File ./eng/publish-release.ps1 -OutputDirectory "$r/candidate-01" -StoreTrialDirectory "$r/inputs" -WindowsSdkLicensePath $license
$c = "$r/candidate-01"
Get-Content "$c/SHA256SUMS.txt" | ForEach-Object {
    $hash, $file = $_ -split '  ', 2
    if ((Get-FileHash -LiteralPath "$c/$file").Hash -ne $hash) { throw 'checksum mismatch' }
}
& 'C:/Program Files (x86)/Windows Kits/10/bin/10.0.26100.0/x64/makeappx.exe' unpack /no /pfn /p "$c/NeNeCommander-0.1.0-beta.6-win-x64-trial.msix" /d "$r/family"
~~~

- Baseline 18:34:47–18:35:58 JST (71 s by transcript), 588 files.
  First pack 18:37:54–18:38:10 (16.074 s) verified 591 files. The
  first attempt at redirecting host output left an empty makeappx.log.
  The committed helper captures SDK stdout in separate pack and unpack logs.
- The isolated fixture passed its input and content controls and 12
  refusals on December 26 (proof-01.log). These include a duplicate field,
  bad identities, wrong-size or false PNG, missing, extra and changed
  content, and preservation of an existing destination. Initial commit
  checks passed 112 rules, 24 registered threat cases and message checks.
- 6067467, 18:40:24–18:41:24 (59.766 s). The end-to-end run produced
  an unsigned 112,999,702-byte MSIX. SHA-256
  4dad07b8d02da4de4fc2418d7746bb76c24b00427925fd4742db783e1c9d1503.
  All 591 expected files matched on extraction. All three recorded
  checksums matched. A second SDK extraction with /pfn at 18:41:46–18:42:01
  (15.447 s) returned the expected x64 full name including the supplied
  family suffix. Both manifest display-name fields, name, publisher and
  publisher display name matched the input. The display name NeNe Commander
  is inferred from the project and still needs comparison with the reservation.
  Temporary two-pane test PNGs and trial version 1.0.0.0 are not approved assets.
- Hyper-V inventory returned access denied, including outside the sandbox.
  No dedicated VM is established by this observation. No signed package
  install or WACK run took place. Existing #94 evidence stays scoped to #94.

## Remaining work before submission

1. Finish the two Draft features above. Cover physical keys, focus, IME,
   preview switching and design. Prove Explorer Copy both ways and
   single-use Cut within the originating session. Verify refusal of
   external Cut, source recreation, cancellation, conflicts, replacement
   and safe close on an isolated system. Require file-list input ownership
   before connecting shortcuts. Reconcile PROJECT_STATE and SECURITY_MODEL
   at integration.
2. Review packaged startup and Windows App SDK dependencies on a clean
   Windows 11 x64 system. Verify ordinary permissions, desktop activation,
   local files, UNC reads, WSL, Shell and file association behavior. Test
   install, launch, update and uninstall under a dedicated test account.
   Compare actual Explorer and in-app paths, bytes and identities for
   AppData writes, overwrites, settings, bookmarks and recovery files,
   including visibility after exit, update and uninstall. Do not enable
   a virtualization exception without a decision and proof. Microsoft
   describes the [virtualization boundary](https://learn.microsoft.com/en-us/windows/msix/desktop/flexible-virtualization).
3. Confirm the exact reserved display name and listing languages.
   Verify the approved icon in the installed app and on the taskbar.
   Use final screenshots of the accepted build with synthetic files.
   Supply at least one desktop PNG at 1366×768 or larger for each
   prepared listing. Review [asset requirements](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/screenshots-and-images).
   Review the [draft text](../release/STORE_COPY.md), confirm private
   contact and retention practices, publish an accurate policy at a
   public URL and test the link. Select markets, price, audience, age
   rating, support URL, terms and availability with the publisher.
4. Select a stable App version and confirm Store version ordering.
   Update the ZIP README for the actual candidate, including supported
   folder merging. Build from the accepted source, recheck licenses,
   package metadata, logos, executable and source checksums and minimum OS.
   Obtain applicable deep-review evidence within 96 hours, dependency
   audit, CodeQL analysis/readback and reviewed dispositions per SEC-008/009,
   ADR-0102 and QLT-013. No old Preview exception is inherited.
5. Validate the installable candidate and Windows App Certification Kit
   report on an isolated device, explain runFullTrust, record reviewer
   steps and resolve failures. Follow the [Store readiness checklist](https://learn.microsoft.com/en-us/windows/apps/publish/store-readiness-checklist).
   Keep submission and publication under hide's control. A successful
   local pack is not certification. Verify the actual Store install after
   publication and separately check any published GitHub ZIP.

## December 26 — icon and dedicated PC preparation

hide requested a family icon and named a separate test PC. The design
references were the Nib and Folio app-icon.svg originals and Ledger's
packaging/msix/icon.svg. Its older candidate EXE yielded no embedded
icon. NeNe Commanderリナ ran in an interactive background terminal in
the existing dedicated design folder with only the Skill tool and the
installed design plugin. Both design:design-system and design:design-handoff
returned a local SVG proposal. Only the family geometry, palette and design
brief were provided. No source upload, browser input or Canvas publication.

The D output above retains icon/design-brief.txt, design-receipt.txt,
NeNeCommander.svg, render-verified.cjs, family-verified.png and twelve
PNG sizes in icon/. The SVG SHA-256 is
2189FA6312333482ADA79B43875F368F8C72E5E10860EF70DC2539804AA91C29.
The first rendering stopped at a provisional corner alpha check (134/255
at 16 px). A 24/256 corner radius spans 1.5 px at that size. Verify
partial transparency at small sizes and transparent corner pixels at 44
and above. No art change. Both comparison sheets have the same hash.
At 16 and 24 px the light and amber panes remain visible against both
backgrounds. The dark tile boundary blends into a dark surface.
hide approved the design. Installed icon and taskbar review remain open.

Use the existing Node runtime and sharp outside the repository. The
icon-only repack reused the unchanged 6067467 payload and switched just
the three PNGs. 18:52:57–18:53:18 JST (20.630 s), 591 files matched.
The icon-trial report records MSIX SHA-256
38efd4647d3750c4f36a24f17d750c6e797fac054befce08de828a7666d62d62.
Keep this unsigned trial outside the submission workflow.

~~~powershell
# Exact preparation commands in the D output, including SDK and fixture paths
Get-Content "$r/icon-trial-command.txt"
Get-Content "$r/icon-trial/report.json"
Get-Content D:/NeNeCommander/outputs/issue-561-explorer-read-20261226/preparation.txt
~~~

The separate PC can use the refreshed Read561-06.zip at the last
directory above. Rebuilt the existing Read561-05 read-only probe from
the #561 source at c3685ff. The revision, kit ID, sample and version
changed. The admission rules remain. dotnet publish and both direct
and extracted Read561.exe --self-test runs passed 8/8 private COM and
128/128 admission cases. ZIP creation, 198 file comparisons and extracted
self-test took 10.763 s (18:52:29–18:52:39 JST). No PDBs or XML docs.
44,334,001 bytes, SHA-256
B249D5665F3668F30F20886B1D5761BE8FBC37982AA67F8CB16B0BD31A4979B9.
Read561-06 observed the first Explorer Copy read only. It did not
test Cut, transfers, persistence, activation or the production UI. No transfer of the kit to the other PC was performed.

## December 27 — Initial clipboard scope

Follow [ADR-0107 in the clipboard draft](https://github.com/hideyukiMORI/NeNeCommander/blob/d84a99a0b69eb5a1ff4d747e41da886c0ba38169/docs/adr/0107-session-local-cut.md).
The [clipboard record](https://github.com/hideyukiMORI/NeNeCommander/blob/d84a99a0b69eb5a1ff4d747e41da886c0ba38169/docs/quality/2026-11-30-file-clipboard.md)
covers FAMICOM trials through Move561-15. These include single-file
Copy in each direction, refusal of Explorer Cut, replacement and
one local move with replay refusal and marker loss at worker exit.
The session ownership check followed the live trial. These probes
do not establish packaged UI, keyboard or IME behavior. Keep the
three listing additions conditional. The privacy drafts distinguish
Copy paths from the path-free marker that replaces the clipboard
on Cut. Review the drafts against the final build before publication.
No package inputs changed. Review local links, terminology and
`git diff --check` for this documentation update.

## December 29 — four-Draft packaging rehearsal

Submission remains blocked. The December 26 baseline above is historical.
The local detached worktree at D:/NeNeCommander/worktrees/issue-640-combined-20261229
contains 9576849, with parents 90f136e (#640), 682ebde (#536), 866a3ee
(#561) and 9afc50e (#642). Keep it with the corresponding D output for
the unfinished installation and packaging investigation. No integration
branch or published product was changed by the rehearsal.

The original three conflicts were limited to the checkpoint, ADR index
and publishing guide. Separating the proposed Store decision from the
reserved identifiers resolved the last overlap with search. Both shared
input checks retain the non-closed selection guard. The ZIP guide now
covers qualified local NTFS folder merging and skipped items on Move.
Reuse the unchanged December 26 packer rejection cases and December 29
input proof. New packaging evidence is needed because this is the first
joint payload with the approved artwork.

- 19:33:14–19:34:50 JST (96 seconds). The existing publisher restored
  locked dependencies, published Release x64 and checked all 591 MSIX
  entries. Unsigned trial only, 113,573,814 bytes, SHA-256
  523621847452f549846b8bdcbcadd2c1f0d7f1417b598d38cf6443747297cf17.
- 19:35:19–19:35:26 JST (7 seconds). All three checksums and all 588 ZIP
  entries matched. The unpacked name, publisher, publisher display name
  and SDK-derived family matched hide's December 29 identity. Both app
  display names say NeNe Commander. Confirm this spelling on the reservation
  page. The three package logos matched the joint build. Windows extracted
  ten matching sizes each from its EXE and DLL. Four invalid SVG tests passed.
- Static inspection of 281 top-level binaries showed no direct VC runtime
  matches for the listed import names. This cannot establish activation,
  dynamically loaded dependencies or a clean-machine launch.
  The first PRI query counted only 709 top-level keys. Including nested
  XAML properties resolved all 78 differences per language. The app PRI
  matches all 787 source values in each of en-US, ja-JP and zh-Hans.
  The ZIP-style NeNeCommander.App.pri name and zh-CN manifest language
  require an installed check. Verify the default ResourceManager, XAML,
  theme load and live language switch before accepting packaging.
  See [MRT Core](https://learn.microsoft.com/en-us/windows/apps/windows-app-sdk/mrtcore/mrtcore-overview).

The file clipboard implementation is compiled but its product bindings and
host remain inactive. Preview536-01 has not been run on FAMICOM, per hide.
The earlier 16–22 results retain their original limits. Use dedicated
input and clipboard environments. No signature, installation, account
change, WACK run, upload, release workflow or publication took place.
The test version and prerelease executable cannot serve as the submission.

[Listing review](../release/STORE_COPY.md) follows the family approach.
All nine plain-text fields matched on export. Description / feature count /
short description lengths were 720 / 8 / 71 (Japanese), 1237 / 8 / 126
(English) and 552 / 8 / 52 (Simplified Chinese). The three policy drafts
explain automatic preview and public support. Confirm the remaining
publisher practices and actual packaged storage before making them public
as an approved policy. Use the [remaining work](#remaining-work-before-submission)
above and the listing's current decision table for final acceptance.

~~~powershell
$r = 'D:/NeNeCommander/outputs/issue-640-combined-20261229'
Get-Content "$r/commands.txt","$r/publish-01.log","$r/icon-proof.log"
Get-Content "$r/candidate-01/SHA256SUMS.txt","$r/listing-review/fields.json"
~~~

## December 29 — connected packaging rehearsal

The later local combination cc7fab4 included the list shortcuts from
4ed1281, the search window and the approved icon. This supersedes the
earlier rehearsal only for packaging the connected code. The two feature
Drafts still require acceptance and integration. The twelve changed
product files matched the joint test sources after newline normalization.

The existing publisher ran from 22:57:33 to 22:59:45 JST. At 23:00:03
readback confirmed the source, three checksums, package identity and
family, three logos and file inventory. Both formats shared 587 files.
The ZIP also contained extraction instructions (588 files). The MSIX
included its own manifest and three logos (591 checked files excluding
SDK metadata). The 113,578,273-byte package had SHA-256
f75cc14afc5b2c1b3efde92cd1c965b76ac581520b09534643671a3ccec62098.

The executable was 0.1.0-beta.6 and the unsigned trial manifest was
1.0.0.0. Never install, distribute or submit this trial. Keep the
[Store candidate proposal](https://github.com/hideyukiMORI/NeNeCommander/pull/645)
separate from this opt-in tool. No release version is approved here.

[Connected561-23](https://github.com/hideyukiMORI/NeNeCommander/blob/1441deab978fb8c8fc14f8c8d9c8a25d9b67ceb7/docs/quality/2026-11-30-file-clipboard.md#december-29--connected561-23-first-manual-receipt)
and [Host561-24](https://github.com/hideyukiMORI/NeNeCommander/blob/1441deab978fb8c8fc14f8c8d9c8a25d9b67ceb7/docs/quality/2026-11-30-file-clipboard.md#december-30--host561-24-first-manual-receipt)
passed in separate test windows. Their keyboard, IME, cancellation and
real clipboard close results do not establish packaged activation.
The [submission requirements](#remaining-work-before-submission) remain open.

~~~powershell
$r = 'D:/NeNeCommander/outputs/issue-640-connected-20261229'
Get-Content "$r/commands.txt","$r/publish-01.log","$r/TRIAL.md"
Get-Content "$r/candidate-01/SHA256SUMS.txt"
~~~
