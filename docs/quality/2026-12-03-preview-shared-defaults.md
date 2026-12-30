# Shared preview limits and text measurements — December 3, 2026

Issue536 / proposed ADR0097. Select the following limits for the next experimental App
composition: 8 MiB admitted input, 65,536 UTF16 display units, 4,096 text lines, 4,096 pixels
per image dimension, 4,194,304 image pixels and 512 PNG chunks. These are application policy
values, not public API maxima, final product acceptance, latency or memory guarantees.

## Decision and cost

The image measurements642–662 establish useful fullHD noise and 2048-square image examples,
exact pixel observations and four distinct overrun refusals. The input ceiling admits the
8,298,128-byte fullHD example. The pixel ceiling limits the neutral RGBA payload to16MiB
of element bytes. Native surfaces, validation/copy buffers, runtime objects, concurrent or
previous owners and process retention are separate costs. No whole-process cap follows.

MaximumInputBytes also bounds text.666 copies659 exactly except its measurement Program;
no decoder/storage/validation optimization is mixed with the policy decision.16 deterministic
files exercise actual native read admission and the public port in20 sequential child
processes, five reads each. Four cases also use the previous1MiB cap for comparison.

| Input | 1 MiB warm median | 8 MiB warm median | 8 MiB allocated median |
| --- | ---: | ---: | ---: |
| ASCII |11.56ms|88.70ms|16.42MiB|
| UTF16LE |7.36ms|41.07ms|16.42MiB|
| UTF8 multibyte |—|43.55ms|16.42MiB|
| UTF16BE |—|53.21ms|16.42MiB|

All candidate warm medians range34.46–97.20ms across these files; allocated medians range
16.29–16.42MiB. The existing reader owns one input array and ContentDecoder takes a separate
private snapshot before interpretation. Both copies remain intentional observed costs,
not a claim that an8MiB input requires only8MiB. Display storage stays independently capped.
For the1MiB comparison cases, allocated medians are about2.32MiB.

This small sequential single-host sample supports trying these limits in the existing owned
background preview. It does not establish a latency SLA, worst-case file cost or native/heap
bound. Four warm observations per process are retained individually. ReadAsync timing and
process-wide allocated-byte deltas exclude consumer text encoding/hash and include runtime
activity. Process peak working sets104.5–109.6MiB for candidate text include startup, garbage
and prior verification; they are neither isolated per-read increments nor native peaks.

## Boundary results

All100 reads and1,100 conditions pass. Each observed read verifies exact payload/extra-byte
counts, EOF versus byte cap, original policy identity, closed actual reader handle and zero
native image starts. Content results additionally match independent fixture text hashes,
UTF16 unit counts, encoding and display termination.

- Strict UTF8 and BOM UTF16LE/BE retain expected display content at the8MiB input boundary.
- Invalid UTF8, lone UTF16 high surrogates and a forbidden control at the far tail are refused
  even after the display cap. Invalid data after the line cap is also refused. The old1MiB
  prefix correctly cannot detect bytes outside its admitted input; that is not an old bug.
- Cap-plus-one and split UTF8/UTF16 scalar inputs retain ByteCap independently from display
  truncation. No incomplete scalar is exposed.
- LF and CRLF stop at4,096 lines. A scalar crossing the65,536-unit boundary is omitted whole,
  leaving65,535 units, while subsequent admitted bytes are still validated.

The unchanged decoder checks cancellation per256-byte chunk; this unit adds no in-decode
cancellation injection or new responsiveness claim. Previous tests keep their original scope.
No second reader, cache, pool, early-stop decoder or broader format support is added.

## Evidence and continuation

667 verifies517 pre-build source inputs, functional equality with659, one clean build and
four consumer DLL pairs. It binds all16 input hashes and20 pre-execution binary/fixture
sets to100 results.946App613 inputs and1,787product inputs remain unchanged, product diff0.
Root review checks fixture construction, exact text/cap assertions and measurement boundaries;
no additional independent review, coverage/mutation score or broad gate is claimed here.

Sources/scripts/results: D:/NeNeCommander/evidence/search-preview-20261203.
Build and fixtures: D:/NeNeCommander/outputs/search-preview-20261203.

- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/run-preview-text-defaults-666.py`
- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/readback-preview-text-defaults-667.py`

Exact build/child arguments, times and exits are in preview-text-defaults-stages-666.json;
all exits0, clean Release build with no shared compiler/node reuse. No CI or product change.

App613 still uses599native code and its old limits. Next atomically import659's same RGB/
metadata/guarded-input/CRC implementation and the selected policy, then prove directly affected
actual-window observations, refusal and retirement. Existing unchanged tests remain reusable.
Canvas, physical input/IME, final migration/conformance and ADR0097 acceptance remain pending.
Continue until hide Stop; preserve all unfinished536 work and original evidence.
