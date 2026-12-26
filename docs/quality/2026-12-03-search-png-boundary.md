# Bounded PNG input and explicit decoder ownership — December 3, 2026

Status: isolated candidate for Issue536/proposed ADR0097 and the shared image-preview
boundary. No production activation, accepted format/API choice or native UI. This builds
on the retained [November30 decoder recovery observations](2026-11-30-shared-preview-api.md),
not a replacement result for them. hide requests a daily-report/handoff checkpoint and
periodic context compression at good work boundaries; this unit is that boundary.

## Candidate contract

The sole experimental route requires an actual-EOF fact, caps encoded input before copying,
then validates its private encoded copy before creating any WIC object. It accepts only an
unprofiled RGBA8, noninterlaced PNG subset containing IHDR, consecutive IDAT chunks and IEND.
All other chunks/header variants are unsupported by this candidate, including otherwise valid
PNG metadata, palettes and animation. It is not a general PNG validator or the product policy.

The bounded pass checks signature, chunk length/order/CRC, complete final IEND with no file
suffix, dimensions and checked pixel sizes. The concatenated IDAT input is then fully inflated
through BCL ZLibStream, checking exact expected raw length and a legal filter byte at each
scanline boundary. It consumes at most expected raw bytes plus one overflow observation.
This pass does not implement another pixel decoder or apply PNG filters itself.

The private input stream supplies one compressed byte per read and throws if the inflater
requests bytes beyond the entire known IDAT sequence. All output reads have positive size.
After inflater completion, any unconsumed IDAT bytes are refused. No AppContext flag,
process-global compression setting, reflection or private runtime member is changed.

The inspected [runtime10.0.15 ReadCore implementation](https://raw.githubusercontent.com/dotnet/runtime/v10.0.15/src/libraries/System.IO.Compression/src/System/IO/Compression/DeflateZLib/DeflateStream.cs)
can otherwise return zero on underlying EOF before completion. Engineering inference: with
positive output size, source-exhaustion throwing and this non-gzip inflater, successful zero
output identifies its Finished path. One-byte supply prevents read-ahead from hiding bytes
beyond the zlib stream. This deliberately runtime-sensitive mechanism and its cost require
review before any production decision; it is not a new public ZLibStream API guarantee.

The [PNG specification](https://www.w3.org/TR/png-3/) separately defines chunk CRCs, one zlib
stream formed from IDAT contents and the filtered scanline representation. A complete outer
container alone therefore does not establish complete compressed image data. Source51's
four ordinary-ZLibStream observations confirm that missing one through four Adler trailer
bytes still return all27 authored raw bytes on the installed runtime. These are API
observations; the candidate refuses each complete-container/incomplete-zlib fixture.

Provisional experiment bounds:1MiB encoded bytes,512 chunks,1024 per dimension and262,144
pixels. A fixed4096-byte raw scratch buffer checks at most4*pixels+height raw bytes plus one;
the WIC pixel array is at most1MiB. These are caller bounds, not accepted defaults or native
internal allocation/peak bounds. One-byte decompression feeding is deliberately conservative
and has no measured production latency/allocation acceptance.

After validation, the existing generated unique-COM-wrapper mechanism creates an in-memory
stream and the explicit built-in PNG2 decoder. Frame count, native dimensions and known32-bit
RGBA/BGRA format are checked before the bounded CopyPixels buffer. BGRA is normalized into
unpremultiplied RGBA for comparison; no profile, orientation or visual rendering is claimed.
[CopyPixels documentation](https://learn.microsoft.com/en-us/windows/win32/api/wincodec/nf-wincodec-iwicbitmapsource-copypixels)
distinguishes the caller-supplied output buffer from codec-dependent processing. Frame,
decoder and stream wrappers complete FinalRelease in reverse order before return.

## Focused evidence

Source50/run51 passes9groups/632conditions; restore/build/run exit0,0warnings/errors.
There are66 native starts and193 acquisitions/193 completed FinalRelease calls:

- Twenty authored valid images cover five PNG scanline filters across1x1,2x3,4x2 and17x19,
  with exact RGBA and nonconstant alpha. Every split of the sample IDAT, empty IDAT and
  one-byte-per-IDAT partition preserve the exact authored pixels.
- Every prefix of the complete92-byte sample refuses before native work. A complete byte
  array with reader-cap status also refuses. All signature bytes and each CRC byte are
  independently altered; extra file data and a second PNG are refused.
- Missing/duplicate/out-of-order chunks, nonempty IEND, unsupported chunks/header variants,
  uint chunk-length overflow, encoded-limit-plus-one, too many chunks, zero/oversized
  dimensions and pixel-limit overflow refuse before native allocation. Exact1024x256
  pixels pass with correct RGBA; this does not claim every numerical boundary combination.
- Every incomplete prefix of IDAT's zlib data is rewrapped with valid outer CRC/IEND and
  refused. Adler corruption, invalid zlib header, appended byte/second compressed stream,
  short/extra raw output, invalid row filter and a1MiB expansion behind a tiny header refuse.
- Mutating the caller's original array after the copy cannot change this operation. This
  does not promise an atomic copy under simultaneous mutation during that copy itself.
- Precancellation starts no native work. Seven controlled cancellation checkpoints prove
  exact token propagation and reverse wrapper release between calls. An actual invalid
  GetFrame index produces a native HRESULT rejection and releases decoder/stream. No
  cancellation of an already-running synchronous native call is claimed.

Six independently compiled controls52–57 remove actual-EOF admission, CRC checking, complete
IEND admission, exhaustion throwing, trailing-IDAT checking and input copying. Each fails
its intended assertion after clean restore/build. Original negative run exits are retained;
these controls are not scored as production mutation acceptance. Control55 reproduces native
pixel return from a valid outer PNG with an incomplete compressed stream when EOF is ordinary.

Original source48/run49 fails the fixture's nullable dereference (CS8602). Source50 changes
only that fixture to explicitly require its decoded pixels. All seven other source/config
files are byte-identical. No candidate behavior or threshold was changed to make it pass.

Independent read-only review60 finds no additional required correction. It confirms the
limited runtime termination inference, validation/allocation order, snapshot and wrapper
ownership, original counts and the explicit native-memory/cancellation limits.

## Commands and bindings

Permanent root: D:/NeNeCommander/evidence/search-preview-20261203.
Current source png-source-50; build output D:/NeNeCommander/outputs/search-preview-20261203/png-51.

- `pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-png.ps1 -Attempt 51 -Source png-source-50` — success.
- The same runner with Attempt52–57 and corresponding png-control sources — six intended
  assertion failures, after clean builds; exact failures are in png-controls58 and raw logs.
- `pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-png-59.ps1`
  — all8 input sets/64files match,7clean builds, original49failure retained, current result
  and6controls agree. Original Native.cs from November30source39 is byte-identical. Final
  DLL/runtimeconfig and installed10.0.15 compression binaries have recorded hashes.

Stages preserve exact dotnet arguments, timestamps and exits. Current run stderr is empty;
negative controls intentionally emit assertion diagnostics. Empty current stderr is not a
universal codec privacy guarantee. The repository delta remains documents only; product
src/tests/eng/.github match accepted main9ba16ec. Normal document commit hooks apply, with
no product rebuild/test, full/deep CI, release or Preview distribution.

## Remaining work and checkpoint

This uses authored in-memory inputs, test instrumentation and direct native calls. It is not
connected to the actual reader/shared host yet. Mutable pixel arrays in test results are not
an accepted immutable/retirable product payload. Native internal peak/retention, repeated
selection memory, real blocking-call ownership/host drain, format/color/alpha display policy,
diagnostic behavior, provider/identity binding, UI and final input/design remain unproved.

ADR0097 remains proposed and Issue536 remains open. Preserve all source/control/failure/output
artifacts and unfinished worktrees. No cleanup is due or rejected. At the next work interval,
continue the native allocation/lifetime and shared-host image ownership investigation before
choosing a product format/API or activating the proposal. Successful unchanged units are reused.
