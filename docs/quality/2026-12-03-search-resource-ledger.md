# Search pipeline resource ledger — December 3, 2026

Status: isolated Issue536 source investigation. ADR0097 remains proposed; no product or
experimental implementation changes. Frozen app-state-source-408 is the inspected source.
The invariant remains one exact Application selection authority, one ranking lane and one
shared content lane; retiring authority must precede cleanup callbacks. This record explains
what those owners retain. It does not establish a process memory budget or accept defaults.

## Admission and retained source graph

SelectionSource.Capture constructs all source candidates before RankingPipeline checks its
candidate count. SelectionCandidates first grows a List, then copies it into its private
array. UnifiedHost.Open next creates every CapturedCandidate and an immutable reference
array, including label projection, before offering the request. Label/total-text checks
also occur later in the pipeline. Native TextBox/SelectionQuery can hold an over-limit
query before that query is rejected. The current 10000/4194304/128 proposal therefore bounds
admitted ranking preparation/work, not all earlier allocation, input or capture latency.

SelectionSource retains exact Left and Right PaneSnapshots, UserSettings and pane history.
Those are shared immutable references, not copies of all listing data, but they can keep
complete old snapshots reachable. Their reachable graph is larger than matched/visible
candidates alone. Bookmarks and history have their existing independent contracts; this
record does not silently extend a ranking cap into a new provider/listing policy.

UnifiedHost._projectedOwner/_projected keep the last projection after cancellation/Stop
until another projection replaces them or the host is collected. SourcePreparationSlot
retirement clears its own ticket/current fields; it does not clear those host fields or
caller-held old snapshots. The slot owns at most one complete preparation; an active old
calculation can still retain its request/preparation until actual drain. Equal labels or
paths cannot substitute for the exact source object.

## Explicit ranking and view storage

Let C be admitted candidates (<=10000), S total original UTF16 label units (<=4194304),
Q query UTF16 units (<=128), and M matched candidates (<=C). These remain proposed limits.

| Stage/owner | Explicit storage and retirement |
| --- | --- |
| PreparedSource.Builder / retained slot | C PreparedText references plus one int[label.Length+1] per label. Finish transfers the same array and clears mutable builder aliases. Offset payload <=4*(S+C)=16817216 bytes; adding C 8-byte references on x64 gives16897216. Records, headers and source strings are additional. |
| One active RankingPipeline | Two RankedCandidate[C] sorting arrays. Source preparation may be reused; query offsets Q+1, failure table and cursor starts each <=Q integers contribute at most1540 bytes of integer payload, plus tiny initial cursor state. No managed struct size is inferred here. |
| CompletedRanking / Payload | Publication retains the chosen C-capacity result array, even when only M slots match, and its exact QueryRequest. The scratch array/pipeline can remain in an async frame until that frame ceases to retain them; no immediate-GC claim. |
| Application publication | PublishRank creates an M candidate-reference array. SelectionResults captures through a temporary List and another private M array. It shares candidate objects and query/source owners. This is additional to CompletedRanking, not ownership transfer of the ranking array. |
| Native view | PickerProbeView creates M PickerProbeRow objects and an array on changed result identity. Unchanged-result paint reuses ItemsSource. Native containers, binding/text/shaping allocations are outside this ledger. A subsequent current-state Paint clears old items; old callers can still retain immutable results. |
| Read-only observation | Observe creates fact records; Ready shares SelectionResults and Text shares an immutable TextOutcome/string. It performs no provider read/action, but is not allocation-free. Callers retaining observations retain their reachable immutable data. Image facts contain only dimensions, not pixels or native owners. |

A lane has at most one active and one latest pending request. Current/published/await
frames are further references, often to the same request, and must not be counted as
independent buffers without checking identity. New work in that lane waits for old work
to finish. Rank and content lanes can overlap. A content receipt can still retain an old
query/source while a newer ranking request is pending, and external snapshots can outlive
both. The lane-count invariant alone is not a complete generation or heap bound.

## Text, image and native copies

Let B be reader byte capacity (<=1048576), F the filled payload (<=B), D display UTF16
units (<=65536), and P=4*width*height RGBA bytes (<=1048576).

| Stage | Explicit copies and lifetime |
| --- | --- |
| Same-handle reader | Allocates byte[B] even for a tiny/empty file and a one-byte EOF probe when full. The held path chain spans read/decode/revalidation; using closes it before value transfer. I/O/runtime/path buffers are separate. |
| Text | TextDisplay allocates char[D]; final immutable string copies at most D units. At maximum, these are two131072-byte character payloads during materialization, plus reader B and a256-char stack scratch. Strict validation scans the bounded input even after display truncation. Encoding/runtime/native view storage is additional. |
| PNG validation | The bridge copies F bytes; ImageCandidate clones those F bytes. IDAT segments reference the owned copy, with at most512 chunk records under the candidate policy. Decompression uses4096 bytes of stack scratch and internal ZLibStream/native state; it checks at most4*pixels+height raw bytes, max1049600, without allocating that entire raw output here. |
| WIC decode | SHCreateMemStream and decoder/frame own native state until caller FinalRelease. CopyPixels allocates P managed bytes. PixelLease clones those P bytes for explicit immutable ownership. Native stream/codec allocation sizes are not established by these array bounds. |
| Render preparation | Copies the lease into RGBA[P], creates BGRA[P], then SoftwareBitmap.CreateCopyFromBuffer creates a native copy. Array.Clear erases elements but does not release either array. SoftwareBitmap lives through awaited SetBitmapAsync and is then disposed; SoftwareBitmapSource remains until detach/Dispose. Async/JIT/native/GPU retention is unmeasured. |
| Retirement | Payload removes content/presentation references before callbacks, disposes renderer then image lease and attempts all cleanup paths. PixelLease removes its array reference; this is not physical deallocation. Text observations retained elsewhere remain historical strings. |

For one successful image request, the named explicit managed byte-array payloads allocated
across these stages sum to B+2F+4P (<=7340032 bytes), plus the optional one-byte probe. This is
neither simultaneous peak nor total managed allocation: runtime objects, compression,
headers, path buffers, temporary collection backing, retained previous data and native/GPU
copies are omitted. Earlier-stage arrays may cease to be live before later allocation;
async frames/JIT can also retain them longer. No benchmark or GC measurement was run here.

ContentDriver.Runs, RenderDriver.Renders and ImageCandidate.ReleaseEvents deliberately
retain fixture histories. Runs retain exact request/state/payload records, including old
text strings and candidate graphs; disposed images drop owned pixel/native references.
These histories are useful assertions, not production retention policy. A long-running
measurement with them cannot demonstrate the final product's bounded retained memory.

## Decisions and next proof

Keep the existing mechanism while closing two now-explicit resource gaps before product
migration: bound new source/projection materialization before allocating all candidates,
and clear closed host projection roots through the current owner after authority retires.
Reject an over-limit whole source explicitly; do not silently take the first C candidates
or add another source owner. Preserve actual active-work drain and exact stale-result checks.
Prove these changes independently of synthetic history retention and prior immutable callers.

The current fresh read-only content observation certifies the newly opened held handle and
its before/after/path checks within their documented limits. It does not certify that the
file is the same object observed by an earlier listing, freeze concurrent writers, or revoke
already copied immutable text. Final API/outcomes must state that promise explicitly; no
new captured-file guarantee or generic changed/denied classification follows from this ledger.

After closing admission/retention, choose representative complete-path measurements with
fixture histories separately accounted for. Numeric defaults, format/encoding/provider
contracts, expected outcomes, native resource policy, final view/physical input and the
Claude /design Canvas handoff remain unaccepted. No pooling/cache/API replacement is selected.

## Evidence and selected verification

Source/file/line/hash anchors for21 inspected files and arithmetic are retained in
D:/NeNeCommander/evidence/search-preview-20261203/resource-ledger-415.json.
Readback checks all864 current experiment inputs and1787 accepted product/test/tool inputs;
product diff against main8f1c0f5 remains zero. The ordered-dictionary console projection in415
prints null fields; the saved JSON is complete and was separately read back successfully.
This output formatting mistake does not constitute a failed source comparison or a test run.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-resource-415.ps1
~~~

Exit0; source inspection/arithmetic only. Documentation changes receive text/link/diff
review and ordinary commit hooks under ADR0061. No build, product/native test, mutation,
heap snapshot, timing rerun or CI is selected. Existing semantic/native results remain reused
on unchanged inputs. All unfinished536 evidence/output and original failures remain retained.

## Current source-bound reconciliation — 11:44 JST

Source review425 supersedes the early-admission implementation proposed above for the
current four sources. That proposal had not yet reconciled their canonical collection
factories. All four are already count-bounded before the search route:

| Source | Existing bound and mechanism |
| --- | --- |
|Visible items|DirectoryListing.Create rejects more than10000 entries; PaneState.SelectVisible only filters that immutable collection.|
|Bookmarks|BookmarkCatalog.Create rejects more than128 registrations. Display names also have128 UTF16-unit validation.|
|Recent locations|PaneNavigationHistory.Create requires1–100 locations, and the canonical reducer owns transitions.|
|Commands|The current immutable CommandCatalog declares33 definitions; Capture filters that finite catalog. This is current source inventory, not a permanent33-command contract.|

SelectionSource/CapturedSource arrays are still allocated before ranking admission, as the
baseline ledger states, but their element counts are bounded by those source contracts.
The current experimental candidate policy10000 is not a smaller cap. Visible entry names,
bookmark names and history CanonicalText are shared immutable strings; wrapping a candidate
does not copy their characters. The default capture path therefore does not allocate a new
unbounded text payload before the pipeline's total-text/label admission. Command projection
creates display/feedback strings and search-label concatenations over the finite catalog
and shipped PRI; arbitrary injected localizers/future resources are not a global bound.

This does not bound all reachable memory. DirectoryEntry.Create validates a nonempty name
but does not itself impose a name-length maximum, and existing pane graphs can retain large
strings. A later lower accepted search cap would still be checked after initial capture.
Current ranking count/query/label/total-text checks precede prepared offsets and ranking/
scratch array allocation; their explicit whole-query limits remain necessary.

Decision: keep these canonical source bounds and the existing ranking admission; select no
duplicate count policy, new owner, silent truncation or speculative early-capture change.
If a lower product budget or new recursive/provider source is accepted, reconsider admission
at that concrete boundary. Projection421 separately resolves the proven closed-host field
retention. Final numeric policy, actual composed measurements and native/view limits remain.

Evidence source-caps-425.json binds15 frozen421 source files and inventories33 commands.
Three existing test sources are inspected: DirectoryListingTests exact/over10000 boundary,
BookmarkCatalogTests exact/next collection limits, and PaneNavigationHistoryTests invalid
count cases. They are source references, not a claim of fresh execution or a new acceptance
run. No implementation, build, product/native test, benchmark or CI was added for this review.
