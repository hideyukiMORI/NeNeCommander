# Neutral preview native port — December 3, 2026

Issue #536 / proposed ADR-0097. Isolated source593 connects the proposed public
IContentPreviewPort to the existing held-chain reader and text/PNG/native decoder.
Its implementation is byte-identical to588;593 only selects the final image tests.
All491Application files remain identical to accepted API574. Product code and all884
inputs of composed App537 remain unchanged; that App has not adopted this port.

## Invariant and canonical route

One request policy now reaches the sole BoundedContentReader, strict text interpreter,
PNG validator, native image decoder and public observation factory. The old private
TextLimits and PixelLease are absent from this isolated source. There is no alternate
path-based read or decoder. ContentFileBoundary still translates expected filesystem
errors only around the fixed native calls. Native handles, COM wrappers, HRESULTs and
diagnostic mismatch details stay private.

The reader keeps its decoded PreviewImageLease through native facts/path revalidation
and held-chain disposal. The port then owns that same provisional lease through neutral
mapping and Observed compatibility construction. Success transfers it at task return;
cancellation, revalidation refusal, mapper failure and constructor failure retire it.
Public record copies alias the same lifetime. Completed caller pixel copies stay theirs.

The same immutable request policy is retained in every observation. Prototype constants
no longer silently constrain a different requested policy. Actual tests exercise smaller
caps and values above the former input, text, dimension, pixel and chunk maxima. Tiny
input with maximum structurally admitted limits does not preallocate maximum storage.
Reader capacity growth and PNG scanline totals use wide arithmetic. This is structural
correctness, not an allocation guarantee or acceptance of those values as product defaults.

## Findings and corrections

Original581 does not compile because the positive Int32 pixel policy is compared with
UInt64 without an explicit conversion.582 corrects that expression; the original error
remains.582 completes the fifteen text units and nine image units, then fails a separate
large-scanline fixture: Samples.Compress of an empty array produces zero compressed bytes
in the pinned runtime, so CompressedInvalid is correct.583 uses a real compressed one-byte
stream;584 reaches RawTruncated for a scanline total above Int32 without allocating the
huge image. The zero-byte original fixture observation is retained. Runner583's missing
Python import fails before any build;584 fixes only the runner imports.

Additional585 detects that a valid drive-root request escapes as an ArgumentException
from the file-only lease.586 refuses a root before reader admission, using the candidate's
existing ProviderUnavailable classification. The public request remains a validated
FileSystemPath. Distinguishing no-file-content targets from unsupported providers remains
a final policy/API decision; this narrow correction does not settle that richer taxonomy.

Root and independent review then identify a diagnostic ownership defect. Original587
holds two real native image reads at their acquired frames, releases the first while the
second is held, and then releases the second. Both falsely fail because the old global
acquisition/release difference includes the other call. All six wrappers actually retire.
588 counts each call's acquisitions and completed releases locally. Static totals use
Interlocked for diagnostics only; the unused shared mutable release-event list is removed.
The exact two-call witness now returns both correct, independent images. Retiring one
does not retire the other. This is a controlled overlap, not proof of every schedule.

## Selected units and reuse

| Unit | Accepted evidence |
| --- | --- |
| Text/policy | Fifteen completed units in original582, including strict encodings/refusals, byte cap, scalar-safe character/line ends, former text maxima, maximum-policy tiny input and growth arithmetic. The exact TextCases body and relevant text/reader/policy code remain unchanged. The failed overall582 process is not called passed. |
| Wide PNG arithmetic | Corrected584 scanline unit, with the actual empty-compression premise saved separately. The exact method/parser source is unchanged. |
| Public ownership/native lifetime |588:24cases/64conditions, including provisional lease retirement at three boundaries, same/foreign/default-token callback OCE identity, original body plus release faults, seven native cancellation checkpoints, actual held metadata mismatch and513-chunk decode.55actual acquisitions/55releases. |
| Final image policy/pixels |593:9cases/74conditions, through the final native ownership code. Actual RGBA bytes, image cap/invalid/unadmitted/dimension/pixel/chunk refusals,1025-wide and262656-pixel successes;9actual acquisitions/9releases. |
| Native overlap |588:one controlled two-port case/9conditions;6actual acquisitions/6releases and both exact images. |
| Additional unchanged boundaries | Six completed585 cases: actual native-read pre-cancel, four injected read callback faults, and one constructed private mismatch mapped to the neutral case. Only the root case failed in that original process. |
| Root admission |586:one case/3conditions, no native read. |
| Targeted positive controls |589:three separate processes establish the exact small-policy, provisional-retirement and callback-origin expectations before the corresponding omissions. |

There are60unique logical cases across these selected units. Conditions are reported per
process; duplicates and bootstrap checks are not combined into a synthetic suite or score.
Native ownership changes invalidate the affected native units, which588/593 rerun. Unchanged
text, arithmetic and read-normalizer/mismatch units are reused by source/method correspondence.
No unrelated product suite, App window, benchmark, full gate, coverage or mutation score runs.

Three independent omission copies compile and fail:590 ignores the requested dimension
limit, producing a downstream extent fault instead of the expected pre-native typed refusal;
591 omits provisional retirement and the still-readable lease fails its lifetime assertion;
592 broadly catches callback OCE and loses the original failure. These are targeted controls,
not a mutation score. Original581/582/583/585/587 failures remain unchanged.

## Evidence, commands and limits

Readback594 checks6156source observations across12isolated source sets, all491unchanged
API files,11clean builds plus the original failed build,44actual consumer DLL comparisons,
all884unchanged App537inputs and1787unchanged product inputs. Product diff is0. Hashes in
this audit are explicitly readback observations; source preparation and build timing are in
the original scripts/logs, with no claim of a new pre-build input manifest. The initial581
preparation manifest predates its scripted proof-body write and is not used as that claim.

Independent595 reviews the588implementation and saved native results with no further
mandatory correction.593has exactly the same implementation. Readback594 is root-reviewed;
the independent reviewer did not execute the audit or any builds/tests.

Roots: D:/NeNeCommander/evidence/search-preview-20261203 and
D:/NeNeCommander/outputs/search-preview-20261203.
Current connected source: preview-port-source-593.
Current composed App: app-cancellation-source-537, unchanged and unadopted.

Exact arguments, start/end/duration and exits are in preview-port-stages-581/582/584–589/593.json
and preview-port-control-stages-590-592.json. The executed command families are:

- dotnet build Proof.csproj -c Release -p:EvidenceOutput=<recorded per-unit D output> -p:UseSharedCompilation=false -nr:false
- dotnet <recorded NeNeCommander.Infrastructure.Windows.Tests.dll> <recorded result JSON> <fresh recorded fixture root> [remaining|additional|root|concurrent|native|control-policy|control-ownership|control-origin|images]
- python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/readback-preview-port-594.py

Real File.SetLastWriteTimeUtc during the held read supplies the before/after mismatch
witness; no arbitrary generic IOException is relabeled IdentityChanged. PNG mismatch
projection uses a constructed private case, not an actual codec disagreement. Cancellation
at explicit checkpoints and immediately before native read does not establish interruption
inside a native call. Wrapper retirement does not prove native/GPU peak memory, leaks or
whole-process bounds. The narrow PNG format policy is unchanged; arbitrary structural limits
do not promise practical memory or latency. The experiment still contains proof hooks and
has not passed production layout/complexity/conformance gates.

Next settle supported target/provider semantics, practical image formats and final defaults,
then compose the same neutral port/lease atomically into the experimental owner/host.
Final product migration must remove old private content/result owners and proof hooks.
Claude /design Canvas, physical input/IME, accessibility/localization and final ADR/gate
acceptance remain open. Issue536 stays unfinished; preserve all sources, raw failures and
outputs. No new Preview or cleanup acceptance is implied.
