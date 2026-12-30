# Search managed painting cost and queued text — December 3, 2026

Status: isolated prototype383 verified within the scope below. Issue536 stays open and
ADR0097 proposed. No production search, accepted numerical defaults/design or Preview release.

## Invariant and canonical mechanism

The exact Application SelectionPickerOpen remains query authority; the native view retains
only its last rendered receipt. A query already painted by retirement notification needs no
second explicit paint. A newer owner not yet painted still requires the existing painter.
Rendering the same owner must not overwrite a newer native edit before TextChanged delivers it.
All work/publication/drain continues through the existing shared host and owned lanes.

Two narrow changes in the neutral PickerProbeView satisfy this. CommitText skips its explicit
render only when the current painted receipt is reference-identical to the returned current
query owner. Paint synchronizes native text only when that owner changes, while preserving
the existing composition guard. The view adds no model copy, cache, timer, task or dispatcher.
A new query/source/closed owner still synchronizes normally. Runtime, ranking and native
content implementations are unchanged by these corrections.

## Trials and causal evidence

| Attempt | Result |
| --- | --- |
|379|Adds passive value-type timing/allocation scopes around actual PaintSession, RenderPanes and the neutral picker, two read-only ranking counters, and synthetic datasets. Three native processes complete at100/1000/10000entries per pane. Every observed query uses3managed painting frames.|
|380|Adds only exact-query paint reuse plus focused tests. The first5conditions prove one pending paint and explicit fallback for a newer held query. Deliberate native text replacement during painting then times out; this remains a failed case. Existing notice/input12conditions and publication reentry7pass but are not final acceptance.|
|381|Restores the original explicit-render line and adds a separate exact event trace. The same reentry failure remains. Native text becomes beta while Application still owns alpha; the next paint restores alpha before the queued native TextChanged callback runs. Thus it predates the performance change.|
|382|Changes only owner-sensitive text synchronization, retaining original explicit render. The exact native-event case passes2conditions and records beta reaching the current owner/result, followed by owned close.|
|383|Combines both narrow corrections. Final three affected cases pass11groups/26conditions. Three measurement processes complete with60validation conditions each. All45observed query updates now use2frames; initial open remains2and identical-state render remains1.|

All five builds379–383 have zero warnings/errors. All sources, original failures and event
traces remain. The original379 Python preparation emitted an invalid-escape warning in two
literal match strings; exact replacements succeeded and final C# retains the intended path.
An initial read-only summary command lacked python on the sandbox PATH; the PowerShell read
and later recorded385analysis succeed without replacing any measurement. No test threshold
was lowered and no partial failure is counted as success.379's generic result-scope wording
omitted the attached paint panel;380 corrects wording. Each metrics file already states its
actual offscreen native-control scope.

The failed callback deliberately assigns Text during painting. It is finite native ordering
proof in this isolated view, not evidence of a reachable main-product bug or physical IME.
Final383 covers current-query reuse, newer-query fallback while old ranking is held, no stale
completed publication, queued native edit, existing text/image publication, stale-read
retirement, composition-handler completion, callback query replacement and owned shutdown.
Earlier successful380/382cases remain diagnostic comparisons outside final26.

## Complete-path observations

Each fresh process loads both actual pane controls with100,1000or10000synthetic names through
the existing Application/presenter route. Names contain Japanese, a combining accent and an
emoji. No per-row disk files are created or selected; source opening/querying reads no content.
Application source capture is inside timed open; fixture/string construction and initial pane
load are outside. Existing pane projections reuse exact unchanged snapshots.

The clock starts before Open, native Text assignment or explicit same-state render and ends
at managed PaintSession completion. This includes native TextChanged scheduling, owned
2048tick ranking slices, result publication and managed painting; it excludes later native
layout/compositor/pixel delivery. Synchronous substage wall times are nested, not additive.
Current-thread stage allocation and process-wide managed allocation are cumulative allocation,
not live/peak/native memory. Instrument sample storage is preallocated. No forced GC or tiering
setting change is made; environment/framework/architecture are retained in each raw record.

Per dataset there is1open,1warmup round plus3observed rounds of5queries, and1warmup plus5
observed same-state renders:27records/process,162records total. Baseline counts run ascending;
final counts run descending. Warm query aggregate medians below mix the same five queries
with equal weight, not a statistical latency guarantee. Exact per-query rows remain in385.

| Entries per pane | Query frames, old → final | Managed paint median ms, old → final | Managed paint allocation median B, old → final | Request-to-managed-paint median ms, old → final |
| --- | --- | --- | --- | --- |
|100|3 →2|8.7645 →6.5483|167384 →112984|18.0334 →12.5127|
|1000|3 →2|10.1243 →7.6283|203480 →149048|24.7780 →21.4203|
|10000|3 →2|9.4902 →8.3954|563384 →507696|51.6593 →35.8198|

The reliable structural finding is one fewer paint for all45observed updates and preservation
of one exact source preparation. Observed synchronous allocation medians fall54400–55688B.
Every paired query has the same result count, exact candidate ownership and logical work ticks.
Timing is noisy: at10000entries, prefix median rises30.4657→35.8198ms; the gapped query maximum
rises122.0049→134.3129ms even though its median falls120.6222→59.5371ms. Do not infer uniform
speedup or accept a response-time/default-limit contract from these observations.

Final10000entry query medians by query are: report35.8198ms/10000results/610049ticks,
Japanese substring44.9501ms/10000/790040, rp3 59.5371ms/4380/1556522,
unmatched-zzzz28.5570ms/0/1090040, empty12.1209ms/10000/550037. The gapped-query maximum
is134.3129ms. Same-state render medians remain2.4090–2.9179ms and53664–54336stage bytes.
Whole-process managed allocation median for10000entry updates remains2201240B. This records
remaining cost; it does not justify a new row cache/pool before the final visual projection.

Point observations after final queries reach148.60/143.71/170.80MiB process private bytes and
6.22/9.22/32.05MiB estimated managed memory for100/1000/10000entries respectively. These include
fixture, runtime, application and instrumentation and are neither maxima between observations
nor component retained-memory/native-resource bounds. Long paths, total-text extremes, hostile
queries, concurrent content decode, real-input bursts, release layout/DPI/accessibility and
whole-process environmental proof remain separate prerequisites.

## Commands, binding and review

Evidence: D:/NeNeCommander/evidence/search-preview-20261203.
Output: D:/NeNeCommander/outputs/search-preview-20261203.
Current immutable source: app-paint-source-383.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 383 -Source app-paint-source-383
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 383 -Attempt 383-paintproof-ownership
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 383 -Attempt 383-notice-input
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 383 -Attempt 383-notice-callback-reentry
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 383 -Attempt 383-paint-10000-second
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-app-paint-384.ps1
python D:/NeNeCommander/evidence/search-preview-20261203/summarize-app-paint-385.py
~~~

The same build entry runs379–382 with matching source folders. Runs379-paint-100/1000/10000-first,
380-paintproof-ownership/notice-input/notice-callback-reentry,381-paintreentry-original,
382-paintreentry-corrected and383-paint-1000/100-second retain exact arguments/times/exits in
stage JSON. All14executions are binary-bound. No shared-desktop input injection occurs.

Readback384 verifies5141input observations/6sets, all5complete source deltas,60nonself DLL
consumer pairs and14runs. No owned executable remains; repo product/test/tooling diff is0.
Summary385 hashes all6metric files and verifies162records, phase counts, nested timing ranges,
clock conversion, allocation containment, one source preparation and exact paired work/results.
Root direct review386 finds no further required correction in this finite unit; no independent
verdict, mutation score or product/full-gate acceptance is claimed. Normal document hooks only.

Keep every unfinished536source/output/failure. Canvas consultation still awaits its actual
account endpoint; native resource policy, complete numerical bounds and final input/design
remain open. Continue milestone work without accepting ADR0097 or activating production search.
