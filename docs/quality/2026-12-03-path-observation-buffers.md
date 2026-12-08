# Bounded path observation buffers — December 3, 2026

Status: Issue610 is integrated through PR611 as main8e2a9c8. Selected proof and independent
review are accepted; all raw/generated evidence is permanently retained. Closing-document
integration and removal of the clean completed worktree follow separately.
Search536/ADR0097 and release/design acceptance are unchanged.

## Invariant and one mechanism

WindowsTransferPathObservation.Require remains the only exact held-entry path observer.
Its Read uses the same GetFinalPathNameByHandleW import, handle and native flags. Exact
ordinal extended DOS-path equality and valid local-volume GUID remain mandatory. The
existing held-entry, ancestor chain, identity facts, drive admission and no-follow behavior
are unchanged; no caller, transfer consent, privilege, provider or gateway is added.

Initial capacity is canonical UTF16 length+47 capped at32772. The GUID root has49 characters
in place of the3-character drive root, plus termination. This only prepares storage.
[Microsoft's API contract](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-getfinalpathnamebyhandlew)
defines success length without the terminator, insufficient capacity as the required size
including it, and other failure as zero with the native error. A strictly larger required
capacity within32772 permits one replacement buffer and one retry. A second insufficient
result, excessive length, missing terminator or native failure refuses. No partial string
qualifies. The native error and the distinct existing diagnostic messages are retained.

Read has one internal native-delegate seam; production and tests execute that same method.
Its handle/path/delegate validation precedes native access. Duplicate Require guards are
removed without changing refusal order. Domain caps canonical length at32767, so adding47
cannot overflow. Retry casts follow length<=32772; final casts follow length<buffer.Length.
Redundant checked wrappers are removed after those bounds, with no bound or policy removed.

Changed files: the one Infrastructure observer and four tests:
TransferPathReadProbe, WindowsTransferPathObservationBufferTests,
WindowsTransferPathObservationLongTests and WindowsTransferPathReadArgumentTests.

## Selected proof and original failures

This is an ordinary internal allocation change with unchanged trust/transfer contracts.
ADR0061 selects the observer and its direct held-entry, path-lease, native-argument,
artifact and overwrite-preparation admission consumers. It does not select unrelated
settings, WSL/UNC, UI interaction, all-layer mutation or the full/deep gate. No threshold,
baseline, exclusion, dependency or import changes.

- Original03 adds only the test seam to the fixed-capacity algorithm: clean build,
  20tests with15 expected failures and5 passes. These expose the new sizing/retry contract,
  not15 vulnerabilities in the old production behavior.
- 04 preserves an unused-using compiler failure in the added long-path test.05 corrects
  that test/whitespace; the direct48cases pass with0skips and0build warnings/errors.
- 07 proves169 related cases and25/26 observer branches, then original Complete mutation09
  fails39/46=84.7826% at90. Seven survivors and five standard block-filter records remain.
- 10 removes the two duplicate guards and three mathematically redundant checked wrappers,
  and asserts the two diagnostic messages. Final11 passes169cases/0skips and25/26=96.1538%
  changed-file branches, with all source lines covered. The single uncovered reported
  branch is at the second native method-group call; no project-wide score is claimed.
- Final Complete mutation14 passes42/42=100% at the original90 threshold in46.8143seconds.
  All42 are killed; zero survivors, timeouts or compile errors. Four records are the
  runner's existing block-already-covered filter. Normal producer/test DLLs are restored
  and all1787inputs remain unchanged afterward.
- Final15 conformance112/security24 pass. Complexity retains only the existing unrelated
  KeyboardHelpPresenter nesting4/3 finding. Format06/15 used the previous task's include
  list and is explicitly invalid for this change.18 verifies the actual production file
  in its own project and the four test files in their own project, both exit0.
- Normal App17 restore/build passes with0warnings/errors. All four layer consumers match;
  its Infrastructure DLL is the exact accepted normal mutation/test producer.
- 63 directly selected adversarial cases pass three times.19 runs only passes2/3;21b
  verifies exact class and case names and reuses pass1 from final169-case11. No other
  successful suite is repeated for review, save or publication.

Readback21 initially rejects five configuration byte differences between main and the
fresh worktree.21b proves those five explicit files differ only in CRLF spelling, preserving
BOM/content comparison; the sole actual baseline product delta is the observer. The failed
record and original script remain. A21b preparation quoting error occurred before any write.
The five configurations are .editorconfig, Directory.Build.props, NuGet.Config, and the
Application/Domain project files. No broad whitespace exception or source omission is used.

## Actual complete-lease measurement

13 builds the unchanged accepted main d628c61 Infrastructure and inward dependencies into
D output, retaining clean main.16 builds two identical probe programs against original and
final normal DLLs. Six fresh background processes use equal-length authored fixtures, at
0/8/32 additional ancestors. Baseline depth order is ascending; final order is descending.
Each process has one first call, three warmups and32 measured calls,216 total observations.

The clock includes the actual canonical lease Open, two held-file facts reads, complete
Revalidate and Dispose. Fixture creation, path parsing, result construction and later
exclusive-writer/parent-rename/content checks are outside it. Every call retains equal
facts and releases its terminal handle. Each process passes75 composite assertion groups:
36facts groups plus36terminal-release groups and writer/rename/content checks. This is
not75 independent safety guarantees or a replacement for the169 behavioral cases.

| Additional depth | Path UTF16 length | Original allocated bytes | Final allocated bytes | Original median ms | Final median ms |
| --- | ---: | ---: | ---: | ---: | ---: |
|0 |96 |4392384 |79248 |2.5732 |2.22615 |
|8 |120 |8660832 |171888 |5.0784 |5.07025 |
|32 |214 |21509080 |515720 |14.359 |14.61065 |

Allocations are32-sample current-thread managed medians, reductions98.20/98.02/97.60%.
Depth32 time is slightly higher; this is not uniform speedup or a latency SLA. Summary20
retains first-call, p95, maximum and allocation distributions, with hashes of all six raw
JSON files. First means process-first invocation over prewritten fixtures, not cold storage.
There is no forced GC, UI input, image decoding or production content-preview activation.

32772 remains each buffer's cap. A retry can allocate both initial and replacement arrays;
this does not establish a whole-operation/live/native-memory bound or uniform worst-case
allocation reduction. Ancestor objects, strings and handles still scale with path shape.
Existing residual observation-to-effect races are not converted into atomic guarantees.

## Binding, commands and review

Final21b verifies1787current source/test/tool inputs,612baseline inputs with the one declared
product delta and five individually proved line-ending equivalents,13non-self DLL consumer
pairs, eight probe source/configuration files, six binary-bound measurement processes,
exact adversarial reuse, and zero active task executables.

Permanent evidence: D:/NeNeCommander/evidence/path-observation-20261203.
Generated output: D:/NeNeCommander/outputs/path-observation-20261203.
Working copy: D:/NeNeCommander/worktrees/issue-610-path-observation.

Exact argv, start/end times and exits are in the stage JSON beside these runners:

- pwsh -NoProfile -File D:/NeNeCommander/evidence/path-observation-20261203/run-focused.ps1 -Attempt 03
- pwsh -NoProfile -File D:/NeNeCommander/evidence/path-observation-20261203/run-coverage-11.ps1
- pwsh -NoProfile -File D:/NeNeCommander/evidence/path-observation-20261203/run-mutation-14.ps1
- pwsh -NoProfile -File D:/NeNeCommander/evidence/path-observation-20261203/run-baseline-13.ps1
- pwsh -NoProfile -File D:/NeNeCommander/evidence/path-observation-20261203/run-lease-16.ps1
- pwsh -NoProfile -File D:/NeNeCommander/evidence/path-observation-20261203/run-static-15.ps1
- pwsh -NoProfile -File D:/NeNeCommander/evidence/path-observation-20261203/run-app-17.ps1
- pwsh -NoProfile -File D:/NeNeCommander/evidence/path-observation-20261203/run-final-static-and-adversarial-18-19.ps1
- pwsh -NoProfile -File D:/NeNeCommander/evidence/path-observation-20261203/readback-final-21b.ps1

Root directly reviews final source, bounds, error precedence, ownership and complete deltas.
Independent read-only source and final evidence review22 find no required correction or
additional execution, including the survivor simplifications and all raw-result reuse.
All originals03/04/09, invalid format stages and failed readback21 remain preserved.

## Publication and completion boundary

The initial detailed Issue payload is automatically rejected for unconfirmed specific
public-data approval. Existing public workflow authorization and repository administration
are checked. A reduced same-tool payload containing no local evidence paths/measurements
passes approval but receives GitHub integration403. The existing CLI creates
[Issue610](https://github.com/hideyukiMORI/NeNeCommander/issues/610) using that exact reduced
body. No rejected detailed payload is retried or unresolved publication rejection retained.

Normal same-repository save/publication/reviewed squash integration remains authorized.
After final acceptance, retain unique raw outputs/build artifacts before exact-path,
integration, clean/untracked/ignored/link/live-reference checks and completed610cleanup.
Keep all source branches/commits and unfinished536 work. No new Preview, final design,
production search, full environmental gate or physical-input/IME result is claimed.

## Observed integration and raw retention

Normal-hook save23 produces cfdee5b, with conformance112/security24 passing. Publication24
creates Draft [PR611](https://github.com/hideyukiMORI/NeNeCommander/pull/611).
Preflight25 verifies the exact accepted head, nine changed files, clean working tree,
unchanged proof inputs, actual remote review/check state and mergeability. Ordinary Ready
and squash merge complete without admin override or branch deletion. Issue610 is closed;
main8e2a9c8 is clean and synchronized, exactly tree-equal to accepted cfdee5b
(tree19431af473dd84d00336c808043d063e5d328318). No unchanged product tests or CI are rerun.

Retention26 checks exact absolute D paths, saved work, all13ignored directories, links,
active processes and unfinished536 build references. There are zero links, active task
executables or536build references. Fourteen same-volume directory renames preserve all
6959files/2434893286bytes under evidence/completed-raw-26, including every original failure,
raw result, generated binary and fixture. The original output and ignored roots are absent.
raw-inventory-26.json, raw-relocation-26.json and retention-result-26.json retain the exact
mapping. Historical logs keep their original paths; use that map to locate archived files.

The clean worktree now carries docs/610-completion from accepted main. Only these four
closing documents change; text/link/diff review and normal commit hooks apply. Its ordinary
document PR and checked worktree removal remain subsequent operations; external
completion-cleanup-30.json records confirmed absence after successful removal. Keep both
source branches, all commits, permanent evidence and unfinished536. No cleanup rejection
or unresolved publication approval remains.
