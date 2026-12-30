# Bounded query outcomes through the existing host — December 3, 2026

Status: isolated Issue #536 experiment; ADR-0097 remains proposed. No product source changes.
The invariant is one existing ranking lane and exact request generation: only a complete
ranking grants selectable result authority. A whole-query limit is an ordinary terminal
outcome, cancellation publishes nothing, and an unexpected defect remains a worker failure.

## Connection and corrections

Final render-host-source-168 connects the separately measured117 candidate policy through
RankWithPolicyAsync:10000candidates,32767label UTF16 units,128query units,4194304total units
and50000000pipeline ticks.2048tick scheduling is an experiment input. None is an accepted
product default, elapsed deadline or process-memory limit. Original pipeline/rank execution
is unchanged; Pipeline.cs adds only its request read projection and the former4096helper
ceiling becomes32767. Candidate preparation still repeats per query.

RankingOutcome contains exactly a complete ranking or one of five explicit limit reasons:
source count, label length, total text, query length and work. Payload retains it through
the existing PumpLane. CurrentRankingOutcome exposes only the current qualified publication;
SelectionHost.View continues to require a complete ranking. A successful empty ranking has
a complete zero-count view, while limits have no selectable view. Query replacement retires
old preview authority immediately. No new dispatcher, lane or product selection owner is added.

162 reproduces the old adapter treating an oversized query as terminal worker failure.
163 fixes that connection. Independent review then identifies a construction hole: a limit
computed for one request can be wrapped with another request, even with equal source/query.
166 reproduces it;167 adds the exact pipeline-request guard before every outcome branch.
168 has identical implementation plus further tests and one existing fixture correction.
Final read-only review finds no further required correction.

164's existing IndependentReplacementAsync waits for a preview that its old fixture tried
to offer before a completed query view existed.165 repeats the same failure on unchanged145
implementation.168 fixes only the fixture order: wait for complete ranking, then require
successful preview admission. Both failures remain; the current host is not loosened.

## Selected proof and reuse

| Evidence | Result |
| --- | --- |
|163 new host boundaries|14cases/121conditions, including suite guard|
|167 identical generation-forgery reproduction|1case/4conditions, including guard|
|168 all-six-state binding and pending preparation cancellation|2cases/32conditions, including guard|
|164 eight cases completed before the later fixture failure|8cases/45case conditions, explicitly reused partial results|
|169 remaining/corrected existing tests, reusing168binary|10cases/59conditions, including two guards|
|Selected total|35cases/261conditions, including five suite guards|

163's14successes map to the final implementation except for the stricter all-state request
guard proved by167/168.164's eight passed cases remain individually reusable; its overall
run remains failed.169 executes only the remaining ten, including the corrected fixture.
Successes are not rerun merely for a new source copy or local save.

Coverage includes all five limit reasons, successful zero results, exact source/count/text
limits,32767/32768valid typed label boundaries,128/129query boundaries and exact/one-short
work. The too-short work case has finished ranking but cannot publish before the terminal
publication tick. Other cases cover late A/B/A limit completion, coalescing, terminal drain,
cancellation after calculation and during real multi-slice preparation, same-lane recovery,
foreign result construction and exact unexpected-failure retention.

The real image case proves immediate detachment on a new bounded query, rejection of an old
view's action/preview, and fresh image preparation after correction. Two native decodes
acquire/release six tracked wrappers; both prepared renderer sources retire once after
actual detachment. No screenshot, peak/GPU/free-time or leak proof is added here.

Three final controls170–172, all based on168, build cleanly and fail the intended assertion:
turn limits into successful empty results; omit final cancellation observation; allow an
unranked selectable view after a limit. Original166 also detects the missing identity guard.
No warnings are suppressed, thresholds changed or original data overwritten.

## Commands and source binding

Permanent root: D:/NeNeCommander/evidence/search-preview-20261203.
Generated output root: D:/NeNeCommander/outputs/search-preview-20261203.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 163 -Source render-host-source-163 -Mode bounded
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 167 -Source render-host-source-167 -Mode case:bounded-foreign-outcome
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 168 -Source render-host-source-168 -Mode binding
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-bounded-controls-173.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-bounded-174.ps1
~~~

162/164/165/166 use the same runner; exact modes, arguments, times and exits remain in each
stages record.169 directly executes the verified168executable with ranking-regression mode;
its stages record binds the reused executable hash and complete arguments. All original
stdout/stderr/results remain. Review175 records the finding and final read-only correction.

Readback174 binds10input sets/563file observations,10clean builds,30accepted DLL consumers,
450unchanged145file comparisons, exact control transformations and reused binary/results.
Previous157artifact/current145source hashes remain verified. Pipeline execution and ranking
algorithm text are unchanged after reversing the single projection/constant edits.
Current src/tests/eng/.github remain identical to main9ba16ec; no renderer process remains.
These are source/consumer bindings, not runtime module-load tracing. Repository verification
is document links/diff and normal commit hooks; no product gate or CI is started.

## Limits and next boundary

Long labels use actual accepted DirectoryEntry/Application snapshots with synthetic short
paths; no32768character NTFS filename exists in this fixture. Lower injected policies
exercise exact source-count/total-text host boundaries;117's separate full numerical
measurements remain the basis for proposed maximum values. The host status is programmatic;
no user-facing rank-limit wording, input/IME behavior or visual design is accepted.

Next examine source-preparation ownership and reuse within the same source generation.
The existing complete-pipeline measurement allocates about16.8million managed bytes for the
maximum proposed total text, including an empty query. Reuse must have explicit retirement
and resource policy, preserve whole-source qualification and retain cancellation/drain.
Other source adapters, private-bookmark/atomic SelectionSession migration, native path-depth
costs and actual input/design remain open.0097stays proposed and536open. All unfinished D
sources/output and original failures remain; no publication or cleanup is claimed.
