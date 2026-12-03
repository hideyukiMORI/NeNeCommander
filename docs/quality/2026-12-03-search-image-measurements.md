# Image preview allocation and latency observations — December 3, 2026

Status: isolated Issue536/proposed ADR0097 measurement. The invariant remains one actual
bounded reader, the accepted no-follow/identity boundary, unchanged strict PNG candidate,
and explicit pixel retirement. No production code, safety check, limit or format policy changes.
Read the [actual image connection](2026-12-03-search-image-connection.md) for behavioral proof.

## Inputs and measurement boundary

Source75 copies ten complete source/configuration files byte-for-byte from image-host64,
including BoundedContentReader, ImageReadValue/PixelLease, PNG validator and native adapter.
It adds only a measurement entry point. Three fresh child processes run sequentially, one
per authored input. Each records one process-first call, three warmups,32 measured calls,
and one separate native-stage memory observation. All37 decoded results per process match
the authored pixels exactly;111 native starts complete333 acquisitions/333 releases.

The file is written before measurement, so first means first invocation in this process,
not a cold disk read. The existing1MiB read buffer is used for every file. Encoded bridge/
private copies, raw decoded pixels and the private PixelLease copy remain unchanged costs.
Input arrays, expected pixels, consumer copies and measurement objects also occupy this
process; no claim treats the pixel-owner field as total memory.

Reader time starts before ReadImageAsync and ends on its completed return, after native/file
release and pixel ownership transfer. Consumer copy timing, exact comparison and retirement
occur afterward. Seven small native checkpoints record timestamps, thread IDs and managed
allocation; they are instrumentation cost. The pre-native interval includes scheduling,
lease/facts, actual file bytes, copies, CRCs and strict compressed validation. All native
checkpoints in an invocation run synchronously on one observed worker thread.

The async call's allocation delta uses process-total managed allocation. Synchronous component
passes use current-thread allocation; these measure allocated bytes, not surviving/live bytes,
and exclude native allocations. Precise process counting has overhead, so these are instrumented
observations, not a production benchmark SLA. See Microsoft's [process allocation](https://learn.microsoft.com/en-us/dotnet/api/system.gc.gettotalallocatedbytes?view=net-10.0)
and [thread allocation](https://learn.microsoft.com/en-us/dotnet/api/system.gc.getallocatedbytesforcurrentthread?view=net-10.0) definitions.

Process metrics use Refresh outside the timed calls. A separate final decode samples native
checkpoints with metrics overhead. PrivateMemorySize64 describes process-private allocation;
PeakWorkingSet64 is the lifetime maximum physical working set, including runtime/fixture/JIT
and shared code costs. Neither isolates native decoder allocation, and sampled current values
can miss transient peaks. See [private memory](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.process.privatememorysize64?view=net-10.0)
and [peak working set](https://learn.microsoft.com/en-us/dotnet/api/system.diagnostics.process.peakworkingset64?view=net-10.0).

The final forced-GC observation is diagnostic only. Expected input and consumer arrays can
remain live; it does not prove reclamation of every temporary, absence of leaks or a GC policy.
The old release-event instrumentation list is cleared between calls; native totals remain.

## Actual reader results

All times below are milliseconds. Each warm distribution has32 observations; p95 is nearest
rank31. First calls are reported separately. Allocation is the median process-managed bytes
allocated during the reader call, excluding the following consumer copy and JSON/Process read.

| Authored input | Encoded bytes | RGBA bytes | First | Median | p95 | Maximum | Managed allocation |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
|2x3 varying RGBA |82 |24 |92.6363 |3.3975 |5.1241 |5.5533 |5,446,696 |
|1024x256 zero RGBA |1,096 |1,048,576 |56.5029 |6.5842 |9.2669 |10.4749 |7,553,416 |
|512x510 deterministic xorshift RGBA |1,045,373 |1,044,480 |357.5063 |181.14235 |212.3590 |212.7880 |9,630,788 |

The corresponding process lifetime peak working sets are52,326,400/67,010,560/66,072,576bytes.
These are entire process observations, not incremental/native peaks or an enforceable bound.
Measured private-byte ranges are22,908,928–27,086,848;26,378,240–43,204,608; and
32,067,584–35,614,720. Do not infer that every operation needs or is bounded by these numbers.

For the incompressible case, pre-native median is179.04395ms; native-through-CopyPixels median
is0.7738ms. This locates the major elapsed interval but does not alone attribute all of it to
one function. Source76 therefore separately measures the unchanged strict inspector and
accepted lease/facts/revalidate/dispose on the same authored files, without reading bytes or
invoking the native decoder. This is component diagnosis, not an alternative product reader.

| Component input | Strict PNG median | Strict PNG maximum | Lease boundary median | Lease boundary maximum | Lease allocated median |
| --- | ---: | ---: | ---: | ---: | ---: |
|Tiny |0.02625 |0.0477 |2.5951 |4.1120 |4,391,736 |
|Compressible |2.1968 |3.3359 |2.5519 |3.3117 |4,392,512 |
|Incompressible |166.42295 |176.3100 |2.4208 |361.0882 |4,392,696 |

The inspector allocates448 managed bytes in every measured component call; its one-byte
compressed-input traversal still consumes substantial CPU/elapsed work. The361.0882ms lease
outlier at index34 is retained without trimming. Its cause is not established by these samples;
no fixed latency guarantee follows from the medians or from the prior cancellation seams.

## Path ancestry is a separate resource dimension

The tiny-input allocation is mostly reproduced by the canonical held-path boundary alone.
Source inspection shows WindowsTransferPathObservation allocates two32772-character buffers
per Require call; opening and revalidating the full ancestor chain repeats that observation.
This explains a path-depth-dependent allocation mechanism without removing any safety check.
It is a source-based attribution, not a measured exact byte accounting of every allocation.

Source78 adds only fixture nesting to source76's instrumentation. Three new processes measure
the same82-byte PNG/24-byte pixels at0,8 and32 additional directory levels. Each has one first,
three warmup and32 measured observations, with the existing lease/facts checks unchanged.

| Additional levels | Path characters | Lease median ms | Lease maximum ms | Managed allocation median |
| --- | ---: | ---: | ---: | ---: |
|0 |90 |2.5952 |3.2642 |4,391,832 |
|8 |114 |5.2355 |6.6549 |8,659,080 |
|32 |209 |13.84245 |16.4568 |21,504,768 |

Pixel/input byte caps therefore cannot be described as a complete per-operation allocation
bound. The design must account for path ancestry/admission, all managed copies, native work,
consumer buffers and scheduling. These finite paths do not establish worst-case Windows path
costs. No new depth rejection, identity shortcut, pooling or native resource policy is accepted.

## Commands, source binding and retained failures

Permanent root: D:/NeNeCommander/evidence/search-preview-20261203.
Generated root: D:/NeNeCommander/outputs/search-preview-20261203.

- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-image-measure.ps1 -Attempt 75 -Source image-measure-source-75
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-image-components.ps1 -Attempt 76 -Source image-measure-source-76
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-image-depth.ps1 -Attempt 78 -Source image-measure-source-78

Exact argv arrays are retained in measure-stages files.
Each restore/build/three processes exits0; all three builds have zero warnings/errors.
No earlier successful behavioral suite is repeated by this measurement-only entry point.

- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-image-measure-79.ps1
  — passes three14-input manifests, all ten unchanged64 files per source, accepted three DLLs
  and all consumers, nine distinct process IDs, fixture hashes,108 reader samples and216
  component samples. Summary79 retains all distributions; readback79 binds outputs/runtime/
  compression/WindowsCodecs and four inspected current accepted Infrastructure sources.

Preparation77 originally failed an exact string-match assertion because the script expected
CRLF while generated C# used LF. Its copied source remains byte-identical76; no build/run or
source mutation occurred. The failure record and77source are kept.78 corrects the preparation
in a new snapshot. Original logs, including the361ms observation, are never rewritten.

Source76/78 changes affect only measurement/fixture code. The actual reader, PNG and pixel
implementation, current accepted product and previous behavioral evidence remain unchanged.
Repository src/tests/eng/.github match main9ba16ec. Selected repository checks are document
links/diff and normal commit hooks; no full/deep CI, product regression or Preview runs.

## Decision and next boundary

Keep the one owned worker/shared lane, strict integrity checks and complete resource drain.
Do not describe1MiB pixels as native/process boundedness or promise a latency SLA. The PNG
subset/byte cap, input preparation, ancestor costs and native allocations remain design inputs,
not accepted defaults. This measurement does not establish arbitrary PNG/NTFS concurrency,
in-call cancellation, renderer/color/alpha behavior, an upper native-memory bound or UI proof.

Next inspect the actual WinUI pixel presentation API, premultiplication/color contract and
caller/render-buffer ownership using an isolated synthetic payload. Source adapters, numeric
preparation reuse, actual SelectionSession/private bookmark migration and input/IME/design
acceptance remain separate prerequisites. ADR0097 stays proposed; Issue536 remains open.
Retain every unfinished worktree/output and all original evidence. No cleanup or approval hold.
