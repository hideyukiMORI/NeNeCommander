# Shared selection host migration — December 4, 2026

Status: selected preparation proof completed locally at00:02JST for Issue536/533/534.
At00:04JST hide requests stopping at this completed unit and saving the report/handoff.
Source unit874e2d7 is saved/published in existing Draft PR613, confirmed by readback798.
Normal hook797 passes112conformance rules/security24. Main8f1c0f5 and proposed ADR0097 are unchanged.

## Invariant and concrete change

25 sources in Presentation/Selection now connect the actual ranking session and content port
through one serialized latest-request lane mechanism. AsyncWorkOwner retains every pump task;
SelectionSession alone owns selection authority. Ranking/source projection, content preparation,
publication retirement, ordinary/action coordination and shutdown have separate named owners.
There is no experimental source path, test dependency, diagnostic counter or new package.

The lane owns one active request and one replaceable pending request. Exact request identity
qualifies publication; stale/foreign results retire. The publication owns pixels and prepared
native presentation before attachment may reenter. Invalidation revokes references first.
Both lane Stop operations begin before awaiting either. Final dispatch still uses the existing
CommanderSession.CompleteSelectionAsync after real drain. Escape can revoke pending dispatch.
Host Stop reserves one shared task, drains pane/both lanes, then attempts finalization even on
fault. The App-supplied finalization callback retains window/settings policy at composition.

Root source review found that ordinary await wrappers would collapse a Task's multiple original
exceptions. Lane producer/publication, preview read/preparation, notification and render joins
now retain complete faulted-task sets, preserve unexpected cancellation identities, deduplicate
original exception references and attempt all owned retirements. Expected producer cancellation
remains the closed completion case. This is an exception ownership boundary, not refusal mapping.

CommanderRenderWork now accepts Func<Task> so initial/deferred rendering stays joined with the
already-started coordinator. Its two existing CommanderWindow callers return completed tasks
after their current synchronous render. No search entry or new visual surface is activated.
IPreviewImageRenderer is the actual App boundary; the concrete image adapter/view follows.

## Selected proof and unchanged guarantees

794 builds the real owning test project with0warnings/errors and passes34cases/0skips:
6lane cases,7real-host cases,3new deferred-render cases and18existing rendering ownership cases
adapted to the changed callback signature. It proves latest pending replacement, retirement
reentry, held-publication Stop, exact foreign rejection, complete producer/cancellation/terminal
fault sets, query A-B-A authority, held image preparation, attachment/movement retirement,
drain-before-one-dispatch, Escape-before-dispatch, finalization on failure and provisional pixels.
Test cleanup assertions occur before final test-double cleanup and still count product duplicates.
No physical input, real native rendering, subjective responsiveness or memory/time bound follows.

The real App795 builds with0warnings/errors in31.02s. Record796 binds1975engineering inputs,
all39selected input hashes, all180metric sources and7normal test/App consumer pairs.
The unchanged canonical CS-013 engine finds no new-source violations; one existing Help nesting
finding and one unresolved invocation observation remain explicit. Its process exit1 represents
that existing finding, not a clean whole-project result or a suppressed gate.

Real source placement, new fault ownership and the async render signature invalidate the old
experimental source/binary guarantee, which is why these owning cases run. Application/Domain/
native-preview sources and preview tests match774 except the already-recorded whitespace776.
Their accepted ranking/text/PNG/native/model guarantees are reused. No additional independent
review, broad regression, coverage, mutation, full gate, UI matrix or performance test is run.
The final substantial shared-contract/security adoption still requires its planned proof.

## Exact commands, failures and retention

Permanent evidence: D:/NeNeCommander/evidence/search-preview-20261203.
Outputs: D:/NeNeCommander/outputs/search-preview-20261203.
The actual arguments, start/end, duration and exits are in selection-migration-stages-789/790/
793/794.json and selection-migration-app-795.json. Representative owning commands are:

~~~powershell
dotnet restore tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj --locked-mode -nr:false
dotnet build tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -nr:false
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
~~~

UseArtifactsOutput=true, ArtifactsPath=.../product-migration-733 and UseSharedCompilation=false.
794 contains the exact five-class filter and TRX destination. Current product/test source copies,
metric source and all preparation scripts are retained. Formatter calls name actual changed files.

782's initial lane build passed.784 stopped after host/source creation because its broad callback
count expected2but found3;785 changes only the exact two join callers.785/789 retain original style
build failures. Directory-only formatter includes786/789 did not fix the selected source;790 uses
exact filenames.790 records two new Escape complexity findings and the next style failure.
791/792 correct complexity/fault ownership before tests.793 builds production but fails test-only
CA2000 ownership diagnostics and retains one new nesting finding.794 resolves both and performs
the first successful34-case run. No product test failure is erased or silently retried here.

App795 and source/result readback796 complete this coherent preparation unit. The first796
readback stopped before writing records because lowercase byte hashes were compared to uppercase
UTF-8 text hashes.796b matches the engine's exact UTF-8 text convention and preserves the original
attempt; no product input or test changes. Normal hooks797 and publication798 succeed without another test.
At hide's00:04JST Stop, no further implementation unit starts. All unfinished work, experimentalApp692/port690, previous
source/result controls and unique failures remain. No cleanup or release/ADR/design acceptance.

796b wrote the valid bound record and three new documents, then stopped on the Windows default
text decoding of PROJECT_STATE.796c completes only the remaining document updates using explicit
UTF-8; no engineering input, test or acceptance result changes. Both original attempts remain.
