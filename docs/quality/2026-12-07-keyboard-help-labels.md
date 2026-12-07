# Keyboard help label classification — December 7, 2026

Status: Issue #614 is integrated through PR #615 as main cc72e25. Selected proof was
accepted at 08:51 JST from base 8f1c0f5. This is a one-method behavior-preserving refactor.

## Problem, invariant and change

The existing KeyboardHelpPresenter.HelpLabelOf used four nested conditional expressions,
exceeding the active CS-013 nesting ceiling of three. The finding was retained during
Issue #536's work rather than suppressed or folded into that unrelated feature. The exact
main source hash matches that earlier observation.

The method now uses one guarded switch with the same ordered comparisons for MoveNext,
MovePrevious, MoveHalfPageDown and MoveHalfPageUp and the same close fallback. It returns
the same resource keys. KeyboardIntentMapper remains the sole binding definition and the
existing help presenter still owns grouping, labels, order and aliases. No key, resource,
public signature, state owner, dependency, XAML or App behavior is changed.

Rules: CS-013/014, ARC-001, ADR-0076, QLT-015/ADR-0061 and GIT-001/004. No waiver or threshold
change. The root agent reviewed the exact diff and evidence. No independent review was
added for this small syntactic change.

## Verification chosen from the actual impact

The existing PresentWhenScopesAreProjectedMatchesTheirCanonicalDeclarations case verifies
the five help labels, canonical help key set and both Escape/F1 close aliases. It passes:
one case, zero failures/skips. No test mirroring the syntax rewrite was added. The owning
Presentation test build has zero warnings/errors.

The unmodified canonical CS-013 engine compares the same 155 Presentation sources twice.
The original pass substitutes only the retained original help source in memory; the final
pass reads the changed source. Domain/Application metadata comes from the actual normal
test output. The exact fully qualified method in accepted record 05 has:

| Metric | Original | Final | Ceiling |
| --- | ---: | ---: | ---: |
| Nesting | 4 | 1 | 3 |
| Cognitive complexity | 10 | 1 | 10 |
| Logical lines | 6 | 8 | 40 |
| Parameters | 1 | 1 | 4 |

The original source has the one expected nesting finding; the final measured source set
has zero findings. Both analyses retain one unresolved invocation observation. This is
bounded source analysis, not a whole-repository gate or proof that every symbol resolved.
All copied engine source hashes match the repository engine.

Record 05 verifies all 1,774 engineering inputs, with exactly the one intended source
change, three identical normal producer/test-consumer DLL pairs, the TRX and all 155 metric
source hashes. Accepted source, the unchanged owning test and normal binaries are retained.
No input changed after the selected successful proof.

App/XAML/native rendering and key handling are not changed by a resource-key classification
rewrite. No additional App build, physical-input experiment, broad regression, coverage,
mutation or full/deep CI is selected. Publication, review or a commit alone does not
invalidate this successful evidence. Normal Commit-mode conformance/security checks remain.

## Commands, attempts and retained evidence

Permanent evidence: D:/NeNeCommander/evidence/help-labels-20261207.
Temporary build output: D:/NeNeCommander/outputs/help-labels-20261207.
Dedicated worktree: D:/NeNeCommander/worktrees/issue-614, refactor/614-help-labels.

help-labels-stages-04.json preserves exact arguments, environment, start/end, duration and
exits for the following selected commands:

~~~powershell
dotnet restore tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj --locked-mode -p:Configuration=Release -nr:false
dotnet format NeNeCommander.Presentation.WinUI.csproj --no-restore --include Help/KeyboardHelpPresenter.cs --verbosity minimal
dotnet build tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -nr:false
~~~

The actual test-DLL invocation filters
FullyQualifiedName~KeyboardHelpTests.PresentWhenScopesAreProjectedMatchesTheirCanonicalDeclarations
and writes help-labels-04.trx. UseArtifactsOutput=true, ArtifactsPath=.../product,
UseSharedCompilation=false and task-owned D temp paths are recorded. The diagnostic metric
wrapper builds from copied unmodified engine sources, then runs the two in-memory source
analyses in one invocation. No baseline product build or extra behavior run is made.

Restore, format, owning build, test process, metric-wrapper build and metric run take
11.81, 42.66, 108.17, 19.41, 36.88 and 16.45 seconds respectively, all exit 0. These are
engineering command times and are not product performance evidence. Original source and
the original finding remain. No failed behavior or build attempt occurred for this change.

The connected GitHub Issue-creation operation returned API 403. The same prepared Issue
payload was created through normal gh under the standing repository-publication authority,
yielding #614. This was an integration permission failure, not an automatic approval
rejection. Existing source/work/output for unfinished #536/#561/#514 and the native F6
series were only inspected and remain preserved.

Technical acceptance does not itself claim main integration or cleanup. After normal
squash integration, preserve all raw/generated evidence and remove only the verified
completed task worktree/output. Keep branches/commits and unrelated unfinished work.

## Publication, integration and preservation

Normal save07 passed Commit-mode conformance112/security24 and the commit-message rule,
producing 2641e0a. Draft [PR #615](https://github.com/hideyukiMORI/NeNeCommander/pull/615)
was created with that exact five-file diff. Publication08 verifies its body, base, head and
Draft state. Root review09 found no additional correction. Ready and ordinary squash
completed at 09:00:52 JST; main cc72e25beb910b873e6d9827acacf1edc3083d5c has exactly the
accepted candidate tree 10d4bdee70456dfc06e19a16243642b06119a543. Local main was fast-forwarded
and verified clean. No CI or unchanged product proof was repeated.

Retention10 checks the absolute D targets, clean tracked/untracked state, zero ignored
files, zero links, zero active task executables and zero external build references before
one same-volume directory rename. All 442 raw/generated files (134,830,391 bytes) remain
under D:/NeNeCommander/evidence/help-labels-20261207/completed-raw-10/output. Every retained
relative entry, size and last-write time matches the saved inventory. The original output
root is absent. The previously accepted source/TRX/DLL hashes and all source/log records
remain; rename verification is not described as a new hash pass. An earlier sandboxed
process-reference read was denied by the OS; the permitted read succeeded before any move.
No automatic cleanup rejection occurred.

Only this closing-document PR and removal of the clean completed worktree remain.
Keep source branches/commits, permanent evidence and all unfinished search/clipboard/native
work. The directory relocation map is retention-result-10.json; older recorded output paths
resolve through it. No release, search design or ADR0097 acceptance follows from this unit.
