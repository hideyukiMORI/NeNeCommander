# Microsoft Store preparation — Issue #640

Updated 2026-12-26. This is the current release preparation record.
**Submission blocked.** hide confirmed the product reservation and supplied
the Partner Center identity on December 26. Store ID 9NVCD1269MQR.
Both [search and preview](https://github.com/hideyukiMORI/NeNeCommander/pull/613)
and [file clipboard](https://github.com/hideyukiMORI/NeNeCommander/pull/633)
are required in the first Store release. Neither is in this trial. The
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
   preview switching and design. Prove Explorer Copy and Cut both ways,
   source recreation, cancellation, conflicts, replacement and safe close
   on an isolated system. Require file-list input ownership before connecting
   shortcuts. Reconcile PROJECT_STATE and SECURITY_MODEL at integration.
2. Review packaged startup and Windows App SDK dependencies on a clean
   Windows 11 x64 system. Verify ordinary permissions, desktop activation,
   local files, UNC reads, WSL, Shell and file association behavior. Test
   install, launch, update and uninstall under a dedicated test account.
   Compare actual Explorer and in-app paths, bytes and identities for
   AppData writes, overwrites, settings, bookmarks and recovery files,
   including visibility after exit, update and uninstall. Do not enable
   a virtualization exception without a decision and proof. Microsoft
   describes the [virtualization boundary](https://learn.microsoft.com/en-us/windows/msix/desktop/flexible-virtualization).
3. Confirm the exact reserved display name, approved icon and listing
   languages. Use final screenshots of the accepted build with synthetic
   files. Supply at least one desktop PNG at 1366×768 or larger for each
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
