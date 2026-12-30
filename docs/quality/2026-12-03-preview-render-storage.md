# Preview renderer storage and phase attribution — December 3, 2026

Issue536 / proposed ADR0097. Experimental App679 transforms the renderer's private copy
in place and handles fully opaque/transparent pixels directly. The neutral RGBA owner,
port659, selected limits, native renderer lifetime and publication route remain unchanged.
No production source or final design/ADR acceptance follows from this local improvement.

## Measurement identifies the affected boundary

674 copies669 and adds only per-render clocks, one diagnostic observation field and a
focused repeated matrix. Three offscreen processes alternate the two large images, three
selections per image; one process reverses the order.676 proves the renderer body is exact
when those clock/field lines are removed. There are six warm observations per image.

Before SetBitmapAsync, the asserted UI context executes copies, conversion, proof hashing,
native input creation and clearing synchronously. Baseline warm medians are30.59ms for
fullHD and65.00ms for the pixel-boundary image. Initial and warm observations together span
29.26–85.53ms. This region includes diagnostic SHA256 and is not product-only rendering cost.

## Single-copy conversion

677 adds only the pixel proof/selector and a read-only observation of the current neutral
RGBA owner.678 changes one renderer file: CopyPixels still allocates a private consumer
array, but that same array becomes BGRA. Every pixel's original red, green, blue and alpha
are captured before any write. The rounded integer premultiplication expression is unchanged;
alpha remains untouched. Native CopyFromBuffer still copies before that private array clears.

679 additionally handles alpha255 by swapping red/blue without multiplication, and alpha0
by zeroing RGB. Partial alpha retains the original expression. No pool, cache, unsafe/SIMD
operation, new ownership, asynchronous stage or alternative renderer is introduced.
The removed managed array has exactly width×height×4 element bytes. Object/runtime/native
memory costs are separate; this is not a whole-process/live-memory bound.

## Correctness and lifetime proof

A256×256 fixture covers every0..255 component value against every0..255 alpha for each
channel. Red enumerates all values, green is a coprime permutation and blue is the inverse.
Independent Python integer expectations and actual encoded filter0 rows are rechecked.
677,678 and679 each pass the same actual-render proof: premultiplied BGRA hash matches,
the retained neutral RGBA hash is unchanged, one image/source remains and cancel/Stop retire
it. This checks65,536 component/alpha pairs per channel, not every four-channel combination.

678/679 also pass the two large-image delayed-delivery/prepared-render Stop cases. The hold
is after native SetBitmapAsync completes; no native cancellation claim is made. Their repeated
large-image runs preserve exact pixels, handles, wrappers and final Stop evidence. Unchanged
parser, text, default, source and unrelated product tests are not repeated.

## Results and diagnostic cost

Each comparative implementation674/678/679 uses the same matrix body, fixtures,18selections
and three-process ordering. Counts below use six warm observations per image.

| Input | Baseline674 / final679 managed paint median | Baseline / final allocated median | Baseline / final pre-Set synchronous median |
| --- | ---: | ---: | ---: |
|1920×1080RGBA noise|148.96 / 138.87ms|58,404,356 / 50,106,856B|30.59 / 26.36ms|
|2048×2048opaqueRGB|176.65 / 158.14ms|67,479,076 / 50,698,552B|65.00 / 44.03ms|

Observed allocation reductions8,297,500/16,780,524B are close to the removed arrays'
8,294,400/16,777,216element bytes; they are not equal because process-wide observations
include runtime/probe activity. Full distributions and the intermediate678 result remain.
Small sequential shared-host samples and limited order variation do not establish universal
speedup or latency limits. Endpoints stop at managed painting, before compositor/pixels.

680 adds only a clock between conversion and the existing proof-only SHA256. Six additional
attribution selections show two warm conversion samples per image:7.36–7.80ms for fullHD,
6.20–6.23ms for opaqueRGB; hash costs16.48–16.62ms and33.85–44.32ms respectively. Thus prior
conversion-and-hash regions must not be described as pure conversion or product cost.
No subtraction estimate is presented as measured hash-free product timing. Final production
migration must remove proof hashing, clocks and bridges before product performance acceptance.

## Binding, commands and continuation

681 checks4,749pre-build source observations across five clean App builds,60consumer DLL
pairs,15completed processes,60timed image selections and all retained input/expected-pixel
bindings. There are83completed case executions/593conditions, including repeated measurement
cases; these are not83unique logical tests or a mutation/coverage score. Current679's own
five processes complete26case executions/181conditions.949App669 and1787product inputs match,
product diff0 and0owned workers. Root review covers this local loop transformation; no new
independent review is claimed. The previous669 independent review remains scoped to669.

Permanent sources/results/scripts are in D:/NeNeCommander/evidence/search-preview-20261203;
build outputs/fixtures remain in the corresponding outputs root. Exact arguments and exits
are in app-selection-stages-674/677/678/679/680.json and each app-probe-stages file:

- `pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt <n> -Source <source>`
- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/run-app-render-pixels-677.py <677|678|679>`
- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/run-app-defaults-669.py <674|678|679|680> <recorded selectors>`
- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/readback-app-render-cost-676.py`
- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/readback-render-inplace-681.py`

Current experimental App is app-render-alpha-source-679.680 is diagnostic-only and659 remains
the exact imported port. Next reconcile final source/layout/threat/conformance migration
requirements and separate production logic from proof-only work. Canvas, physical input/IME
and ADR0097 acceptance remain open. No broad gate/CI/publication/new release/cleanup occurs.
Continue until hide Stop and preserve every unfinished536 source, output and original failure.
