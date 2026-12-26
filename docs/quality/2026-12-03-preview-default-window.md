# Selected preview limits in the actual window — December 3, 2026

Issue536 / proposed ADR0097. Experimental App669 adopts the exact659 API/native port and
selected8MiB input,65536text units/4096lines,4096dimension/4194304pixels/512chunks policy.
One reader, content owner, renderer and observation route remain. No product source changes,
final visual design or ADR acceptance accompanies this composition.

## Implementation and proof

All493 Application and18 native/check files are byte-identical to659. Compared with613,
five functional files change: ImageCandidate, PngBoundary, PngInspection, new PngMetadata,
and NativeContent's two numeric policy expressions. The other three changed files are two
new window cases and their explicit selector. Lifecycle/renderer bodies remain unchanged.

Two actual hidden/offscreen window processes pass23 cases/186 conditions. The matrix has
20 inputs plus final Stop: six actual images, six texts and eight resource-free refusals.
It verifies exact requested policy, payload/extra-byte counts, EOF versus cap, closed read
handle, native wrappers, automatic managed status and actual text/image control state.

Images include RGB/RGBA, noisy fullHD, the4194304-pixel boundary,512chunks and all six admitted
metadata kinds together. Decoded RGBA and premultiplied BGRA expectations are independent
of the renderer. Input/pixel/dimension/chunk overflow, CRC corruption and an unadmitted
profile expose the exact closed refusal with no retained image. Large text verifies strict
encoding, invalid/control tails, byte-cap split scalars, CRLF and scalar-safe display limits.

The second process holds a completed16MiB RGB image delivery, switches to text and proves
that late image content cannot attach. It then holds the prepared actual renderer, starts
Stop and proves settings saving waits until renderer retirement. Final handles, pixel and
render-source fields and projection roots clear; each process writes settings once and
launches no file. The render hold is after SetBitmapAsync completes, not native cancellation.

## Bindings, original audit correction and independent review

671 checks949 pre-build inputs,511 exact imports, one clean App build,12consumer DLL pairs,
two pre-run binary/fixture sets,23/186 results and0 remaining App workers. The946 original
App613 inputs and1787product inputs remain unchanged, product diff0.

Original audit670 fails because its expected file list omits PngInspection.cs. The actual
extra change consists of the two metadata refusal variants already imported exactly from659.
An initial explanation incorrectly called this RGB width; the retained failure record includes
that correction.671 changes only the expected list and evidence IDs. No App source or test
changes follow from this audit correction, and successful tests are not repeated.

Initial fixtures were generated inline.672 therefore saves a reproducible independent
read-only verifier of the actual encoded bytes: Python stdlib CRC/zlib/filter0 reconstruction
and premultiplication match six image oracles; strict whole-prefix decode plus independent
scalar/CRLF display tokens match eight text outcomes. Six PNG refusal rows receive only input
hash binding in that verifier, not independent classification or general PNG validation.

Independent review673 finds no mandatory correction in the source,949bindings,511imports,
19binaries/20fixtures per run,23/186 results,672oracles and shared-text666/667results.
It does not run builds/tests, change files or extend acceptance to product/design/physical
input.671's final audit is root-reviewed.

## Measured endpoint and remaining work

The matrix records one selection per file, ending at automatic managed PaintSession. FullHD
is273.62ms/55.69MiB allocated; the pixel-boundary image is195.04ms/64.35MiB. These are single
observations including scheduling, actual native read/validation, pixel copies, premultiplication,
SoftwareBitmapSource and managed painting. They are not warm medians or directly comparable
with ReadAsync-only measurements. Later compositor/pixels are excluded; allocation is
process-wide, and momentary retained fields are not a native/heap/GPU memory bound.

Next attribute the synchronous renderer preparation cost for the two large images without
changing rendering behavior. Existing unrelated source/projection/owner proofs retain their
original scope. Old numeric typed-matrix expectations tied to1MiB/1024dimensions cannot be
reused as current-limit proof; this new20-input matrix supplies that selected correspondence.

Commands and exact arguments/times/exits remain under
D:/NeNeCommander/evidence/search-preview-20261203:

- `pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 669 -Source app-defaults-source-669`
- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/run-app-defaults-669.py`
- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/readback-app-defaults-671.py`
- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/readback-independent-fixture-oracles-672.py`

Current experimental App is app-defaults-source-669.659 remains the isolated port source.
Canvas, physical input/IME, final source/threat/conformance migration and ADR acceptance stay
open. No broad gate/CI, publication, new release or cleanup occurs. Continue until hide Stop;
all unfinished536 sources, original failures and generated artifacts remain retained.
