# Search ranking investigations — November 30, 2026

Issue: [#536](https://github.com/hideyukiMORI/NeNeCommander/issues/536).
Status: independent synthetic prototypes, not product implementation or acceptance.
The [engineering proposal](../design/2026-11-30-search-picker-proposal.md) owns scope.
No accepted ADR, final key binding or visual handoff is implied by these observations.

## Exact scope and originals

Sources, scripts, input SHA-256, stage arguments/exits/stdout/stderr and all original
outcomes remain under D:/NeNeCommander/evidence/search-design-20261130.
Generated binaries/intermediates/temp remain under the matching outputs directory.
Every helper uses the pinned SDK, BCL only, an empty NuGet source list and its own
D output. There is no product build/test, provider scan, real file-content read,
Clipboard access, Shell launch, user-input injection or remote publication.

| Unit | Purpose and actual result |
| --- | --- |
| source03 / run05 | Text-element minimum-window DP:15,837 checks including7,905 exhaustive short binary-alphabet candidate/query pairs. Three native-independent Unicode examples and explicit UTF-16/size/culture/tie controls remain limited examples, not universal Unicode proof. |
| preparation03 /04 | The original file-hash pipeline supplied a hashtable instead of a scriptblock and failed on null LiteralPath.04 uses an explicit foreach and records all4 unchanged source/config files. Original failed/incomplete03 remains. |
| source07 /08 | Factor the unchanged DP into reusable prepared candidate/query inputs.15,837 correctness checks plus55,600 exact baseline/prepared comparisons pass:71,437 total. Observe16 dataset/query groups with3 alternating rounds after one warmup. |
| controlled09 | Reuse the already-built07 DLL; disable tiered compilation/PGO only in its child environment and restore prior values. Original08 showed size-order/runtime-optimization variation;09 is an explicitly different controlled observation, not a retry concealing failure.71,437 checks pass. No rebuild. |
| source11 /12 | Replace allocated grapheme-token strings with scalar offsets and OrdinalIgnoreCase span comparisons.22,800 mixed-Unicode candidate/query pairs agree with BCL Contains and StartsWith (45,600 checks), plus the independent7,905 binary oracle pairs and hand cases.117,038 total checks pass,16 timing groups. |
| source13 /14 | Add a once-per-query KMP table for earliest contiguous matching and greedy no-match admission before the original minimum-window DP. The same independent/BCL checks plus maximum contiguous/gapped controls pass:117,140 total,17 timing groups. DP cells and fast comparisons are separate counts. |

Every restore/build in05/08/12/14 succeeds with0warnings/errors; every listed helper
execution exits0. Current source hashes match their respective prepared manifests.
The helpers remain separate immutable candidates, not competing production routes.
All product code and protected dependencies are unchanged. A read-only discovery
encountered guessed/glob paths before the actual DirectoryListing/DirectoryReadRequest
were read; the canonical listing maximum is10,000 entries, not an unlimited corpus.

## Observed timing and allocation

These are original three-round medians on the local x64 .NET runtime with20logical
processors.09/12/14 disable tiered compilation/PGO for comparison. Warmup, GC and
ordinary machine contention remain; these are not isolated hardware benchmarks or
UI latency requirements. Allocation is current-thread cumulative bytes, not retained
or peak memory. Sorting, top-result projection, cancellation and native rendering
are not timed. Empty-query work still has candidate iteration even when DP is zero.

| Controlled case |09 prepared grapheme strings |12 prepared scalar offsets |14 scalar offsets + fast paths |
| --- | ---: | ---: | ---: |
|10,000 candidates, prefix catalog |13.0825ms /880,000B |15.5067ms /880,000B |0.4614ms /0B |
|10,000 candidates, substring report |12.3761ms /800,000B |13.1339ms /800,000B |1.3479ms /0B |
|10,000 candidates, subsequence catrpt |10.8729ms /800,000B |13.1383ms /800,000B |16.7072ms /800,000B |
|100 maximum-length contiguous candidates/query |212.4677ms /56,800B |286.4004ms /56,800B |4.2753ms /0B |
|100 maximum-length gapped candidates/query |not measured |not measured |269.9859ms /56,800B |

For the representative10,000-candidate/report case, candidate/query preparation
allocates25,440,512B in09 and4,640,248B in12;14 is4,640,336B including the query table.
These preparation costs are separate from query execution; caching has a lifetime
cost and is not free. The scalar change improves storage and literal matching
semantics, not every CPU case. Fast-path overhead makes the recorded real gapped
10,000-candidate case slower than12; this tradeoff remains visible.

The14 long contiguous case uses806,400 fast comparisons and no DP cells. Its new
long gapped control still uses52,428,800 DP cells plus831,900 fast comparisons.
Per-name4096/query128 UTF-16 bounds are provisional helper inputs, not product
limits. A candidate count alone does not bound total work adequately. Limit and
cancel total text/comparison work, keep a bounded latest-request lifetime, and
measure the eventual complete pipeline before setting any responsiveness claim.

## Semantic decision supported, not yet accepted

Prefer scalar-position ownership and ordinal span comparison for further design:
it preserves base-character lookup inside a combining sequence while leaving the
original text/path unchanged. The seven-token mixed-Unicode enumeration covers
Latin case, e, combining acute, a supplementary emoji, I and dotless i; lengths are
at most3 candidate tokens and2 query tokens. It is deliberately not all Unicode.
No accent normalization, transliteration, expanded case fold or path normalization
is introduced. Precomposed/decomposed accents can remain distinct like the existing
ordinal string matching contract.

The initial grapheme-only candidate intentionally refused e inside e+combining
acute; that is now an observed compatibility drawback, not selected product behavior.
Matching scalars and displaying highlights are different concerns: highlights must
expand to grapheme boundaries without changing which candidate or path is executed.
No actual highlight alignment/projection has been implemented. Returned start/gap
is only an enclosing match window. Stable candidate IDs remain an explicit assumption.

Fast paths preserve the exact minimum-window rank on the tested inputs; they do not
silently shrink search scope or drop difficult candidates to improve timing. Real
gapped matches retain DP. Query-generation ownership, cancellation granularity,
bounded retained work and resource release are the next engineering proof, before
an accepted owner/entry/provider/preview ADR or production integration.

## Commands and evidence

Exact wrapper commands use pwsh -NoProfile -File with run-ranking-05.ps1,
run-ranking-08.ps1, run-ranking-12.ps1 and run-ranking-14.ps1 under the evidence root.
ranking-stages05/08/12/14 record every expanded restore/build/dotnet invocation.
Controlled09 is a direct dotnet invocation of the07 DLL; ranking-run09 records its
arguments/hash/child environment. No non-existent wrapper is implied.
ranking-comparison10/15 retain original medians and check each measurement's digest,
match and work counts are identical across its six rounds. Their percentages are
not mutation scores. The original helper03/07/11/13 and failures are retained.

Directory-merge560 is separately accepted and clean at83eaaab. Its public push was
rejected before execution; the explicit approval question remains pending. This
investigation neither changes that payload nor bypasses the publication hold.

## Subsequent directly related evidence

The [scheduling/budget investigation](2026-11-30-search-scheduling.md) adds cursor44/45
and total-work47/48 without changing these original runs. Their exact operation bounds,
observed overhead and omitted preparation/UI stages remain distinct from ranking14.
[Lossless UTF-16 label proof51/52](2026-11-30-search-highlights.md) revises the earlier
prototype's blanket malformed-surrogate refusal, because the existing pure path parser
can preserve those units. Valid scalar matching remains; isolated original units become
opaque tokens without replacement. Earlier well-formed comparisons/performance are
historical inputs, not a fresh measurement of this revised policy.
