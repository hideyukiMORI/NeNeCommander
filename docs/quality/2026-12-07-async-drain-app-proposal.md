# Actual App compilation of the typed drain proposal — December 7, 2026

Issue: #536 lifecycle design review.
Status: isolated proposal evidence. Normal product sources and accepted ADRs are unchanged.

## Decision supported by this trial

The bounded proposal can reach the actual App and window callers without a second owner
or a new scheduler. CommanderWindow.StopAsync returns the pane drain state inside its
existing session/settings finally. CommanderApplication.ShutdownAsync combines the
window and startup states after the existing nested cleanup and gateway disposal.
WindowShutdownOwner consumes that state before requesting final close.

This supports [proposed ADR-0098](../adr/0098-terminal-drain-state-and-run-ownership.md).
It is a deliberate public return/delegate contract change. It does not prove native
close behavior, process survival after the fatal observer, or new exception aggregation
across every App cleanup stage. The existing nested-finally exception precedence is
unchanged; preservation of every independent App cleanup exception is not claimed.

## Compilation and selected evidence

The normal App project was compiled into a D-drive research output, using exact source
substitutions. It contains one candidate AsyncWorkOwner. It does not compile the original
and candidate owners together. The actual two App files were copied before editing;
only their terminal return/result composition changed. Seven Presentation files were
replaced and WorkDrainState was added, using the already-tested consumer candidate.

| Record | Observed result |
| --- | --- |
| 124/125 | Original App sources and transformations retained. Evaluated Compile sets are 202 Presentation sources and 52 App sources. All evaluated output paths are under the research artifacts directory |
| 126 | Locked restore succeeds in 4.852s. Actual App project build succeeds in 79.765s, zero warnings/errors, including its normal project references |
| 127 | Architecture project build succeeds in 36.944s, zero warnings/errors. The unchanged AsyncLifecycleOwnershipTests case passes, zero failures/skips; test process 9.254s, runner 3.516s |
| 128 | Unchanged canonical record-closure probe/compiler checks the new root in the actual candidate Presentation DLL. Abstract-copy and known-copy compile; external concrete copy/ordinary/override attempts reject; exactly two known concrete cases are sealed |
| 131 | Domain/Application correspondence covers 11/530 PDB documents, 268/13,490 method definitions and 27/1,726 field definitions. Each generated AssemblyInfo differs only in AssemblyInformationalVersion; compared method bodies/signatures/handlers/field definitions match |
| 133 | All 254 evaluated handwritten sources match portable-PDB checksums; all 224 prior consumer sources and 2,024 repository engineering inputs remain unchanged. Four normal producer DLLs match both App and Architecture consumers, and the Architecture App DLL matches the built App. 289 source/configuration/DLL/PDB/TRX files are retained |

The dependency comparison is source and selected compiled-structure correspondence,
not whole-PE identity. It does not inspect every metadata table or execute the dependencies
again. The old and new binary hashes differ and remain recorded as different artifacts.
This explains reuse of unchanged consumer/owner evidence; it does not relabel the earlier
37 consumer cases or 79 owner/shutdown cases as executions against this App build.

The 254-source PDB assertion is for the evaluated handwritten Compile inputs. Additional
generated/XAML PDB document paths and checksums are retained in the record, but not all
are asserted to exist as physical source files. App XAML inputs are separately retained.
The closure proof applies only to the newly proposed WorkDrainState root, not all records.

## Preparation corrections and retained limits

The original 130 helper uses an instance-style call to a metadata extension method;
131 uses the static PEReaderExtensions form. No successful 130 comparison is claimed.
132's binder stopped before creating a snapshot: the automatic PowerShell variable
$input shadowed the local source-path variable inside Where-Object. A direct read verified
the source/PDB hashes were equal. 133 changes that variable name and completes binding.
Original scripts and failure132 remain. No behavior test was repeated for these helpers.

133's closure label is corrected by annotation134: the two positive probes are abstract
inheritance through the record copy constructor and copying a known case with an empty
with expression. They are not two ways to create an external concrete subtype. The raw
128 result already names both probes correctly; no compiler proof was repeated.

The build and one architecture case do not execute CommanderApplication.ShutdownAsync,
CommanderWindow.StopAsync, the dispatcher or native close. Earlier controlled observers
prove their stated consumer boundaries only. Actual App shutdown continuation/refusal,
settings/gateway ordering in the host and ordinary system-close behavior still need
selected evidence before adoption. No native input, new coverage/mutation, full gate,
CI, release proof or production replacement occurred in this trial.

## Exact commands and retained inputs

Evidence root: D:/NeNeCommander/evidence/search-preview-20261207.
Research output: D:/NeNeCommander/outputs/search-preview-20261207/lifetime-app-124.
Snapshot: lifetime-app-accepted-133 under the evidence root.

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/evaluate-lifetime-app-125.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-app-126.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-app-127.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-record-closure-128.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/compare-lifetime-app-dependencies-131.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/record-lifetime-app-133.ps1
```

Each succeeds in its selected scope. Expanded commands, cwd, timestamps, results and
hashes are in the numbered JSON/logs. No repository publication was attempted; the
separate publication55 hold remains unresolved. Keep all unfinished source/output and
original failures. No cleanup approval hold or due completed-task deletion exists.

## Subsequent actual host proof

The later [native candidate trial](2026-12-07-async-drain-native-proposal.md) now verifies
six scoped actual App/window shutdown cases and124facts. It does not change what build126
or architecture127 established. Source-level consumer inventory140 and native binding145
supply additional, separately labelled evidence. Product adoption remains unaccepted.
