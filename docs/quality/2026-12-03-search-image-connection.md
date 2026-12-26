# Actual image content and retirable pixel ownership — December 3, 2026

Status: isolated Issue536/proposed ADR0097 candidate. It connects the
[PNG subset](2026-12-03-search-png-boundary.md) to the
[actual content host](2026-12-03-search-content-connection.md). No product activation,
accepted format/provider/default policy, UI, full CI or Preview distribution.

## One read route and explicit ownership

Source64 generalizes the existing bounded reader into one private ReadCore used by both
text and image wrappers. The actual accepted local execution boundary, no-follow NTFS lease,
same-handle reads/facts and EOF probe remain the only filesystem mechanism. Image decoding
runs inside that owned worker and lease, then final facts/revalidation and cancellation are
checked. Ownership transfers only after the lease's disposal completes. A failure after
pixel creation disposes the candidate value before propagating.

The prior PNG source50 ImageCandidate, PngBoundary, Native and Samples files are byte-identical.
The bridge forwards the actual EOF fact and bounded bytes. A valid complete PNG prefix with
a nonzero probe byte is refused before native work; real EOF alone still cannot admit an
incomplete PNG. The same limited format, runtime-sensitive strict compressed termination,
provisional ceilings and source-identity limits apply.

PixelLease clones the decoded array into private storage and exposes only exact-size CopyTo.
A lock serializes copying with retirement. Dispose drops the private array once; later
copies throw ObjectDisposedException, even through a retained reference to the same owner.
A buffer previously copied to a consumer remains that consumer's responsibility and is not
revoked or erased. This is a candidate capability/lifetime rule, not a complete renderer or
a guarantee that no object elsewhere retains bytes.

The reader owns the decoded value until successful return, the adapter owns it until payload
delivery, and Payload owns it through publication/retirement. Each failure path releases its
current ownership. Payload first clears Content, then retires image pixels, then invokes
the existing cleanup callback. Thus callback failure cannot leave the pixel capability live.
The shared pump/selection/action/settings mechanisms are unchanged.

The fixture explicitly selects image interpretation for its authored .png entries and text
for its authored .txt entries. This is injected experimental dispatch, not an accepted
extension-detection policy, provider expansion or fallback decoder. Production source/action/
settings ports remain scripted except for the actual local content reader.

## Focused proof

Current run64 restores/builds/runs successfully with zero warnings/errors. Because the shared
reader/adapter changed, its fourteen existing text-host cases are rerun:81 assertions pass.
Fifteen new image cases pass153 case assertions, followed by one final wrapper-balance guard.
Total:29 cases,234 case assertions plus1 final guard. All80 native starts complete240 wrapper
acquisitions and240 FinalRelease calls.

- Authored2x3 RGBA with varying alpha is read from the exact typed pane path. The native
  wrappers and file lease are closed before published pixels are inspected.
- Picker image-to-text switching uses the same lane and releases the prior pixel capability.
  A complete image prefix plus a real probe byte refuses; exact-cap bytes followed by real
  EOF decode. A truncated file at real EOF refuses without native work and a later valid
  selection recovers on the healthy lane.
- With real stream/decoder/frame/file resources held at a checkpoint before CopyPixels,
  pure movement and ranking proceed and only the latest request waits. Replacement work
  begins after old cancellation and reverse native release; maximum active content work is1.
- Post-read A/B/A holds actual decoded pixels after native/file close, rewrites the owned
  fixture, rejects/disposes the old pixels and publishes fresh A bytes.
- Selected Open waits for the held native stage and file lease; exact target dispatch and
  fresh pane return occur after drain. Stop held immediately after actual CopyPixels drains
  native resources before the actual final settings queue and close completion.
- Actual metadata change after pixel creation, an injected unexpected post-decode fault,
  and a later delivery fault all retire the pixel owner. Exact unexpected faults remain owned.
  A failing cleanup callback still sees retired content/pixels and prevents successful close.
- The exact1024x256 candidate maximum produces1MiB of correct owned RGBA pixels. Across64
  successive image selections, retained PixelLease fields total exactly the current image's
  bytes; every historical capability is retired at Stop.
- Caller mutation cannot alter private pixels; mutation of a returned copy cannot alter
  subsequent copies; repeated retirement releases once and future copies are refused.

The native holds are deliberately between calls, with actual references held. They do not
prove cancellation inside WIC CopyPixels or a kernel read. Fields/counters do not measure
native internal memory, physical heap release, GC timing, leaked codec state or UI buffers.

Five single-feature controls65–69 each build cleanly and fail their intended assertion:
private pixel copying, published-image retirement, reader failure release, adapter delivery
failure release, and actual-EOF forwarding. The original failing logs and source copies stay.
These are causal controls, not a production mutation score or whole acceptance gate.

The intermediate text summary in run64 retains source35's historical wording about
unchanged reader19. That description is stale: reader64 is generalized and the fourteen
text cases ran against it. The final summary, complete source manifests and readback71
record the correct scope. The original log is preserved rather than silently rewritten.

## Commands and bindings

Permanent root: D:/NeNeCommander/evidence/search-preview-20261203.
Current source: image-host-source-64.
Current output: D:/NeNeCommander/outputs/search-preview-20261203/image-host-64.

- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-image-host.ps1 -Attempt 64 -Source image-host-source-64
  — restore/build/run exit0;29 cases and the final guard pass.
- The same runner with Attempt65–69 and corresponding image-host-control sources — clean
  restores/builds, five intended run exit1 failures. Exact edits/assertions are in controls70.
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-image-host-71.ps1
  — six48-input sets match, six clean builds and five exact one-file controls agree.

Readback71 checks the actual result totals, all three accepted reference DLLs and all six
consumer copies, final executable/runtimeconfig and compression-binary hashes.34 original
source35 files remain byte-identical; five original files change only the reader, content
adapter, payload release, entry-point name and project unsafe interop setting. Four PNG files
are unchanged50. Reversing the one payload-release extension exactly reconstructs PumpLane35.
The implementation remains a standalone D experiment; repository src/tests/eng/.github remain
identical to accepted main9ba16ec. Normal document commit hooks apply; no unrelated product
tests, full/deep CI or release are requested.

Independent read-only review72 finds no additional required correction. It independently confirms source/consumer bindings, original/control differences, raw results and the stated limits.

## Remaining work

The bridge currently copies bounded encoded bytes before the unchanged decoder's private
copy, then PixelLease copies the bounded decoded array. Temporary arrays, encoded buffers,
native allocations, already copied consumer buffers and retained test instrumentation are
separate costs. The1MiB owned pixel ceiling is not a whole-operation or process ceiling.

Next measure the native/image path's allocation and latency with explicit warmup, repeated
input classes and a reproducible process boundary, retaining all raw samples and limitations.
Actual renderer/color/alpha/display ownership, production format/provider outcomes, scheduling,
IME/input/design and atomic product selection/private bookmark migration remain unresolved.
Fresh held identity does not certify historical listing identity or an atomic content freeze.

Issue536 stays open and ADR0097 proposed. Preserve all unfinished worktrees, source snapshots,
controls, failed originals, fixtures and outputs. No cleanup is due or rejected. Continue
under hide's ongoing instruction, recording and compacting at good work boundaries.
