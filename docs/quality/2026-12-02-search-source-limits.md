# Search source limits and complete-pipeline costs — December 2, 2026

Issue536; ADR0097 remains proposed. These are candidate numerical policies and isolated
measurements, not accepted product limits or a responsiveness guarantee.

## Actual source contracts and original mismatch

Current accepted source and normal Application/Domain DLLs establish:
- FileSystemPath permits at most32767canonical UTF16 units.
- PaneNavigationHistory retains at most100locations, but its list remains internal;
  the proposed public read projection is not implemented by this experiment.
- DirectoryListing admits10000entries. DirectoryEntry.Name has no explicit numeric
  length limit; a valid typed entry can therefore exceed a proposed search-label bound.
- BookmarkCatalog permits128entries, display names128units and categories64units.
- The current canonical CommandCatalog has33intents. Localized label lengths and
  proposed composite bookmark/category labels are not measured here.

Source-limit-facts116 records all eight accepted source hashes. A synthetic segmented
32767unit path is accepted by the actual Domain parser. The unchanged old full ranking
pipeline rejects it at tick2 with LabelLengthLimit because its helper cap is4096.
Original116 source/build/run logs remain. This is a proposal incompatibility, not a
product search defect: search is not enabled.

117 changes only the helper maximum from4096to32767 and adds read-only buffer diagnostics
plus focused test/measurement entry points. The pipeline's execution code and rank cursor
remain exact originals. Existing short-input oracle proof is not rerun for this bound
extension. Actual paths and canonical command count use the accepted DLLs; source strings
are synthetic and no filesystem/history enumeration is performed.

## Proposed numerical inputs and boundary proof

| Quantity | Candidate value | Meaning |
| --- | ---: | --- |
| Source candidates |10000|Absolute shared helper ceiling; source-specific catalog/history limits remain separate|
| Label UTF16 units |32767|Covers admitted path text; larger valid DirectoryEntry names produce an explicit whole-query limit|
| Query UTF16 units |128|Unchanged provisional query ceiling|
| Total candidate UTF16 units |4194304|4Mi units; not4MiB and not a whole-process memory cap|
| Total pipeline ticks |50000000|Preparation/ranking/sort work cap; incomplete query cannot publish a result|
| Scheduling slice |2048 and8192 measured|No slice default or elapsed deadline accepted|

Eight cases/22assertions pass with0warnings/errors: actual maximum path and one-over path,
candidate-count exact/over, explicit oversized typed entry name, total text exact/over,
maximum gapped query rank and one-over query, exact/one-short work, cancellation during
long preparation and lossless UTF16 at the maximum label boundary. Full maximum path
matches retain exact candidate identity and a closed-form known minimum-window rank.
No source candidate is silently discarded to make a partial result look complete.

##31measurements and observed costs

117's verified binary is reused without rebuilding.118 runs three synchronous observations
per dataset and slice budget after a warmup, in fixed dataset/budget order. One additional
expanded-budget diagnostic completes the pathological100history case. Tiered compilation/
PGO are disabled only in the child environment. Ordinary machine contention and GC remain.

Below are2048tick slices; times are medians of three observations except the final row.
Allocation is cumulative on the executing managed thread, excluding input string creation;
source capture is measured separately in raw rows. It is not peak/live/native memory.

| Synthetic dataset | Outcome / ticks | Total median ms | Largest observed slice ms | Largest observed pipeline allocation B |
| --- | --- | ---: | ---: | ---: |
|10000representative names, prefix|Complete /690050|7.2054|1.3062|2960784|
|10000representative names, gapped query|Complete /3830048|51.5000|6.4133|2960768|
|100maximum-length history paths, empty query|Complete /3278124|25.8619|0.4218|13136216|
|100maximum-length paths,128unit gapped query|WorkLimitReached /50000000;10candidates finished, no result|595.2891|0.5674|13137672|
|Exact4194304total units, empty query|Complete /4196272|29.6005|3.0224|16810232|
|Same100path pathological query,500million diagnostic cap|Complete /429275305; one observation|5302.8747|0.7246|13129592|

8192tick slices and all31raw observations remain. Their largest observed slice is8.7207ms
for the representative gapped case; changing tick budget does not establish a time SLA.
The total-text dataset allocates about16.8million managed bytes per full preparation
despite an empty query. Source reuse/preparation retention policy therefore needs a
separate decision; one-active/latest-pending bounds alone do not prove acceptable GC load.

The pathological expanded diagnostic is not a new default or an accepted way to omit the
normal work-limit state. The50000000cap completes only10of100candidates here and publishes
none. UI must distinguish this from a successful zero-match query and cannot present an old
query result as current. Native host scheduling/rendering delay is not included.

## Structural accounting and limits

InspectBuffers deduplicates the main prepared/query/cursor integer arrays and reports their
element counts, prepared-reference slots and both rank arrays. At measured nonempty source
completion it describes the still-owned pipeline buffers; it excludes object/array headers,
records, source strings/capture, the initial zero-candidate cursor placeholder and all
native/UI allocations. The reported rank element size in this runtime is24bytes.

For candidate count C, total candidate units S and query units Q, prepared offsets use at
most S+C integers, query offsets Q+1, failure table Q and cursor scratch Q. A further one
integer covers the cursor's initial empty placeholder. With the candidate caps above,
these element payloads plus two C-length24byte rank arrays and C8byte prepared references
are bounded by17378760bytes. This is an element-payload accounting bound, not a managed
heap, retained-source or process-memory limit. Arrays allocate their full capacity in one
pipeline phase; a tick is a bounded algorithm step, not constant machine work or wall time.

CompletedRanking retains its result array at source capacity and references the complete
source; source strings may already be retained upstream by actual panes. The pipeline
itself also owns preparation/scratch until released. This experiment does not bind UI/native
references or prove release after async host completion. Keep the existing owner proof and
these allocation observations distinct. No pool/cache/dependency was introduced here.

## Exact commands and evidence

Permanent root: D:/NeNeCommander/evidence/search-design-20261202.
Generated binaries: D:/NeNeCommander/outputs/search-design-20261202/preview-selection-116/117.

116 and117 use pwsh -NoProfile -File
D:/NeNeCommander/evidence/search-design-20261202/run-preview-selection-72.ps1
with -Attempt116or117 -Source ROOT/source-limits-116or117.
116 additionally passes -ExpectedExit1.117 inherits DOTNET_TieredCompilation=0 and
DOTNET_TieredPGO=0 from its calling shell. Restore/build/run exact arguments/times/exits
are in stages116/117; source manifests contain37/38inputs.

118 runs dotnet
D:/NeNeCommander/outputs/search-design-20261202/preview-selection-117/bin/Release/net10.0/SearchPreviewSelection.dll
measure, with the same two environment values. stages118 retains binary SHA256, source/
build reuse, timestamps, environment and exit0. Every original stdout/stderr is retained.
source-limit-summary119 is derived from31rows; source-limit-readback120 validates source/
consumer/fact hashes, exact-only execution changes, all slice/work limits, complete source
coverage for Complete rows and absent complete results for WorkLimitReached.

No additional independent review was added for the constant/diagnostic-only extension.
Repository changes are documentation only, with links/diff/normal commit-hook verification.
No product suite, broad gate, CI, native UI or new Preview distribution ran.

## Next boundary

Carry these values as measured candidates, not accepted defaults. Actual source projection/
admission must enforce its own complete snapshot limits and expose every bounded outcome.
The host currently still uses its earlier small fixture policy;117is a separate numeric
experiment, not a silent change to109's accepted scoped evidence.

Next reconcile actual preview byte/format/identity and native allocation/lifetime policy
with this shared owner. Preparation reuse and actual scheduler/UI response remain open.
Keep0097proposed and536open, and retain all unfinished evidence/output/worktree.
