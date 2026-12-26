# Selection model and compiler preparation — December 3, 2026

Status: bounded engineering preparation for Issue 536/533/534 and proposed ADR-0097.
Candidate 704 is an isolated Application assembly and owning test project. The complete
experimental window remains App 692 with port 690; product main remains unchanged.
Final source ownership, syntax/conformance, test/threat migration, design and physical input
remain prerequisites for adoption. This record does not accept the substantial feature.

## Invariant and canonical mechanism

The existing SelectionSession remains the sole palette/context/picker state owner. A result
or action must retain its exact source, query, result and candidate references, with fresh
pane/settings/input qualification after external enumeration and again before dispatch.
Cancellation retains pending ownership until the host completes drain; Stop is terminal.
The existing PreviewImageLease owns one private RGBA copy and serializes copying/retirement.

## Source changes and compiler evidence

Original 697 copies App 692 Application source into the existing product project shape with
exact Domain source, project/lock files and root compiler/package settings. Its first actual
Release build reports 602 unique diagnostic locations: formatting, missing public XML and
adopted style/argument rules. These are experimental migration gaps, not main regressions.

704 splits candidate, query, result and lifecycle types into their matching files, renames
SelectionSession/State/Closed files to their actual types, supplies meaningful public contracts
and uses private constructors with internal canonical factories for the newly split models.
SelectionResultStatus becomes a closed reference-record hierarchy. Callers state the outcome
explicitly; a limit cannot carry partial candidates. Known status copies preserve value
equality, while equal candidate copies still cannot acquire reference-based authority.

Required public argument guards precede state use. Analyzer-driven expression/collection
forms preserve capture before fresh qualification. The intermediate List is copied again
into the private candidate array; the caller's ICollection.CopyTo cannot retain that final
array. PreviewImageLease uses System.Threading.Lock and ObjectDisposedException.ThrowIf;
its copy-size/disposal precedence and ownership remain explicit. ThrowIf supplies the runtime
type as ObjectName; the contract and tests require the exception kind and no-write behavior,
not the former short ObjectName text.

There are 32 Application source-path differences from 697, including splits and renames.
Unrelated formatter changes to DisplayPreferences and the two pane interaction types are
restored exactly. 704 and 709 build the actual Application/Domain and MSTest projects with
zero warnings/errors, locked dependencies and unchanged analyzer policy. This establishes
compiler acceptance, not complete custom conformance.

## Selected proof

| Proof | Result and boundary |
| --- | --- |
| Actual MSTest 709/717 | 237 current cases accepted, 0 failed/skipped: 236 unchanged cases from709 plus one strengthened case from717; 212 existing directly affected palette/scope cases and25new result/null-argument/image-lifetime cases. Existing consumer changes replace whole type/property identifiers only; original assertions remain. |
| Current compatibility 713 | 21 cases / 98 conditions: four source captures/actions, A-B-A source/query identity, reentrant enumeration/publication, fresh panes, collection aliases, legacy palette/context, pending freeze, final stale/settings refusal, cancellation/Stop and typed/original failures. Caller-driven completion does not prove actual lane drain. |
| External compiler 711 | Exact canonical RecordClosureCompiler/Probe engines inspect the actual DLLs: four roots, 12 expected concrete-derivation rejections and 18 permitted abstract/known-copy compilations. This selected runner is not the canonical four-assembly gate. |
| Preview model 714 | Unchanged external proof programs accept all 2,565 producer content observations, reject all 12 invalid count/display combinations and accept 32 maximal-tail/CR cases against the new DLL. These are model factories, not native I/O provenance. |
| Source/binary audit 715 | All 787 current inputs, 511 original 697 inputs, 950 unchanged App 692 inputs and 1,787 product inputs match. Nine actual DLL consumer pairs match; product diff is 0 and owned worker count is 0. |

Image tests prove exact private copies, untouched wrong-size/disposed destinations, retained
consumer bytes and complete-copy-or-no-write outcomes after a common release barrier. They
do not force a mid-copy interleaving or establish latency/native memory bounds. The preserved
console compatibility source still needs migration into final owning MSTest tests.

## Residual structural findings

The unmodified canonical MetricAnalysis engine measures all 502 isolated Application C#
files. It reports seven findings and 91 unresolved invocation observations, all retained:

- CommanderSession: 365 logical type lines against 300, and HandleAsync cognitive score 13
  against 10.
- SelectionSession: ChangeQuery and Publish have five parameters; CanBegin, Begin and
  CanPreview have six against the four-parameter limit.

The next unit should capture current panes, settings and input ownership in one immutable
selection context, preserving capture order and fresh qualification. Then separate the
Commander selection orchestration by responsibility without a second state owner/dispatcher.
This measurement is not a claim that the remaining source satisfies every custom rule.

## Retained failures and corrections

- 697 retains the original compiler failures. 698 removes the public XML gaps but its
  formatter include selected no files; 700's per-file command exceeded Windows command
  length before formatting started; 701's directory include also changed no files.
- 702 formats the isolated project and exposes the remaining lease ThrowIf rule and nine
  whitespace diagnostics. 703 fixes ThrowIf; 704 completes whitespace and builds cleanly.
- 705's attempted test rename collides with the existing pane SelectionSessionTests. 706
  retains the legacy palette test class name and replaces whole type identifiers only.
- 708 retains new-test compile failures from treating Assert.IsNotNull as a returned value
  and style diagnostics. 709 uses typed assertions and valid byte-array forms; test intent
  is unchanged.
- 710's project-reference regex consumed two XML reference elements. 712 fixes references
  structurally but exposes obsolete 230 caller cancellation semantics. 713 imports the
  exact current 692 checks/fakes and CancelAndComplete helper before the mandatory status/
  factory adaptation. No assertion is removed to make that failure pass.

All source attempts, logs, original failures and outputs remain under the existing D evidence
and output roots. Unfinished Issue 536 work is retained; no cleanup is selected.

## Commands and permanent evidence

Permanent root: D:/NeNeCommander/evidence/search-preview-20261203.
Generated root: D:/NeNeCommander/outputs/search-preview-20261203.
The source/preparation/run scripts and JSON stages 697–715 retain exact arguments, timestamps,
exit codes and paths. Representative owning commands, run in application-shape-source-704:

```powershell
dotnet restore src/NeNeCommander.Application/NeNeCommander.Application.csproj --locked-mode
dotnet build src/NeNeCommander.Application/NeNeCommander.Application.csproj -c Release --no-restore -nr:false
dotnet build tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -nr:false
```

These use UseArtifactsOutput=true, the recorded D ArtifactsPath and
UseSharedCompilation=false. The selected test DLL runs with the exact class filter in
application-tests-selection-709.json and a retained TRX. Selected external compiler and model
commands are in selection-closure-stages-711.json and application-shape-extra-stages-714.json.
The latter intentionally contains metrics exit 1 for retained findings; it is not all-green.
Final correspondence is application-shape-readback-715.json plus the single-test supplements718/718b. Independent read-only review720 verifies the source/binary/result bindings and717correction, finding no additional mandatory correction within this bounded preparation.
No builds or successful unchanged tests are repeated for review.

## Root test-strength correction

Root review found that the new cancellation/Stop MSTest observed directory reads without
observing the file launcher, and reused an already-consumed pending action for Stop.713 already
proved the stronger behavior, but the migrated owning test also needs it.717 retains the
ScriptedFileLauncher and independently creates a fresh admitted action for each cancellation
and Stop branch, asserting zero launcher targets as well as unchanged read counts.

Only that method is rerun: one case passes with no skip; normal build has zero warnings/errors.
718 proves exactly one changed source among787inputs, retains the original709file by hash and
rechecks all nine unchanged production DLL consumer pairs.236unchanged709cases plus this one
717case support the same237current-case total. The original weaker709execution remains;
this is a test-strength correction, not a production fix or a repeat of the entire suite.

## Current selection context — 21:03 JST

Isolated candidate723 captures panes, immutable settings and input ownership in one internal
SelectionContext. Three source files change from704; all tests and other sources remain
exact. Capture stays after external result enumeration and immediately before the same
state qualification. The context is not cached and adds no owner or dispatcher.

723 restores/formats/builds with zero warnings/errors and passes18 directly affected owning
MSTests with0skips.724 reuses the exact713 compatibility executable against723's actual DLLs:
21cases/98conditions pass, including reentrant publication, fresh panes and final stale action
refusal. Canonical MetricAnalysis now reports two findings in503sources: CommanderSession
373/300logical lines and HandleAsync13/10cognitive. The five argument-count findings are
resolved;91unresolved invocation observations remain. Metrics exit1 is retained, not green.

Readback725 binds every788current input, the exact three-file delta, five consumer DLL pairs,
950unchangedApp692 inputs and1787unchanged product inputs. Current full window remains692.
The next work is a coherent source migration, separating named coordination responsibilities
while retaining one SelectionSession and the existing action routes. No native/image matrix,
full gate or product execution was repeated for this context-only preparation. Exact commands
and exits remain in selection-context-stages-723/724.json under the existing evidence root.

## Product-project foundation migration — 21:26 JST

The current Draft source now contains the proved selection and58Preview files in the actual
Application project, plus the owning tests. Original Application friendship is retained; the
experimental Infrastructure.Tests friendship is not imported. Existing App/Presentation/test
consumers migrate atomically to SelectionSession/SelectionState/SelectionClosed and the single
Scopes.Selection property. No legacy alias, extra project or package is introduced.

CommanderSelectionCommands owns current qualification/observation/transition coordination over
the exact existing owners. CommanderSession.Selection is its single public access; the former
experimental forwarding methods are removed. SelectionSession remains the sole mutable state
owner. CompleteSelectionAsync remains on CommanderSession and preserves immediate final
qualification and the existing four action routes. No new search entry or view is activated.

Actual App, Application.Tests and Presentation.WinUI.Tests build with0warnings/errors (735).
The existing compatibility assertions are adapted only at the moved receiver and run against
that actual Application DLL:21cases/98conditions pass. The two changed menu-consumer test
classes pass10cases/0skips.736measures504Application sources with0CS-013findings;91unresolved
invocation observations remain. No new test case, independent review, decoder/image/ranking
run or full gate is added. Earlier unchanged model/native/ranking guarantees are reused.

733retains the compiler-required default-branch failure.734retains one missed scope-property
pattern in CommanderWindow and its downstream XAML cascade;735corrects that single reference.
Metrics730–732retain intermediate type-size findings. Successful restores are reused through
the build corrections. No environment failure, suppression or threshold change is inferred.

Exact commands/times/exits are in product-migration-stages-733/734/735/736.json. Build output is
D:/NeNeCommander/outputs/search-preview-20261203/product-migration-733, test output ends736.
This is a coherent Draft foundation, not feature completion: ranking, native preview adapter,
lane/view composition, design/input and final acceptance still follow. Main remains8f1c0f5.

## Product ranking migration — 22:08 JST

Search now contains the actual Application ranking pipeline, scalar cursor, closed rank/work
outcomes, exact captured label source and one retained preparation slot. SelectionRankingSession
returns only a complete whole-query result or explicit cancellation; publication remains owned
by the existing SelectionSession. No product search entry or new dispatcher is activated.
The phase methods retain one logical tick per original transition; cached source work charges
the original budget and cannot replace a retired exact ticket. Private completed preparation
keeps its arrays inaccessible and its producer closed.

The new project placement, reference-type model and phase responsibility split invalidate the
old compiler/source binding for this unit. Existing ranking/preparation cases are therefore
migrated into the owning MSTest project: 33 cases pass, zero failures/skips (747), including
rank/order, scalar/lossless UTF16 reuse, all five limits, exact publication tick, cancellation,
maximum label, empty source, cold/warm equality and closed/retired preparation. Application and
its test project build with zero warnings/errors. The unchanged canonical CS-013 engine finds
zero findings across 528 Application sources, with 94 unresolved invocation observations.
Its output retains the filename ranking-migration-metrics-745.json; stages747 records the
actual successful invocation. This is not a whole-repository conformance claim.

Original740–743compiler/style failures,744cognitive finding,745UTF8-runner setup failure and
745/746test-style compile failures remain.747 is the first successful owning test execution.
The full-project formatter also shortened equivalent type qualifiers in three unrelated files;
748 records their restoration to HEAD. They resolve to the same members and do not change
ranking behavior, so successful cases are not repeated. Existing native/image/host/performance
proof is not rerun; the old experimental allocation measurements are not claimed for the new
reference-type ranking representation. No extra independent review or CI is requested.

Commands are retained in ranking-migration-stages-741 through747.json under the existing D
permanent root. The selected executable command is:

```powershell
dotnet build tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -nr:false
dotnet D:/NeNeCommander/outputs/search-preview-20261203/product-migration-733/bin/NeNeCommander.Application.Tests/release/NeNeCommander.Application.Tests.dll --filter 'FullyQualifiedName~NeNeCommander.Application.Tests.SelectionRankingPipelineTests.|FullyQualifiedName~NeNeCommander.Application.Tests.SelectionSourcePreparationTests.' --report-trx --report-trx-filename ranking-migration-747.trx --results-directory D:/NeNeCommander/outputs/search-preview-20261203/ranking-migration-747/results
```

UseArtifactsOutput=true, ArtifactsPath=the existing product-migration-733 D output and
UseSharedCompilation=false match the retained stages.748 binds every new ranking/test source,
the result and three actual DLLs. Product source/test integration continues in Draft613;
native adapter, lane/view/public ranking integration, design/input and final acceptance remain.

The first normal commit hook749 rejects the typed pipeline `.Result` property through its
existing CS-016 textual blocking-result rule.750 renames only that member and its consumers
to CompletedRanking; no rules or thresholds change. The owning project builds cleanly again.
The 33 successful cases and complexity findings are reused because control flow, data and
assertions are unchanged.750 retains exact before/after hashes for the identifier-only change;
748 remains the historical pre-rename source/result binding. No new behavior run is added.
