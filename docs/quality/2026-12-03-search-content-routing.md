# Same-buffer content interpretation — December 3, 2026

Issue536/proposed ADR0097. Pure source content-route-source-461 implements the signature
precedence from the [reviewed contract proposal](../design/2026-12-03-search-contract-proposal.md).
This is an isolated interpretation experiment, not a product port or native-image acceptance.
The current composed App experiment remains452. All1787 accepted product inputs and main
8f1c0f5 remain unchanged.

## Invariant and decision table

One caller-supplied ReadOnlySpan is inspected. Cancellation and invalid caller arguments are
checked first; a supplied payload larger than the policy refuses before interpretation.
Only nonempty exact prefixes of the eight-byte PNG signature receive the undetermined
signature outcome. The actual reader EOF/ByteCap object is preserved in that outcome.
A complete signature selects a future validator, never successful pixels or proven validity.
The classifier contains no reader, path, native decoder, filename, retry or callback.

|Observed input within byte policy|Result|
|---|---|
|Empty, EOF|Existing successful empty text.|
|Empty, ByteCap|Existing text IncompleteSignature; no invented EOF or identified PNG.|
|Exact PNG prefix of1–7bytes, either end|IncompleteSignature with the original reader end; format remains undetermined.|
|Complete PNG signature, ByteCap|PngInputLimit; no text fallback.|
|Complete PNG signature, EOF, with or without later bytes|PngValidationRequired; actual integrity/variant/resource validation remains future work.|
|All other inputs|Exactly the existing BoundedText outcome, including Content, Invalid, Binary, UnsupportedEncoding and IncompleteSignature.|

Five sealed result records express those pure routes. They retain no source span or image
payload. The sole text path calls byte-identical451/452 BoundedText, preserving strict full-
prefix validation, EOF/cap, scalar/CRLF, encoding, character/line and cancellation behavior.
Unknown JPEG/GIF/BMP-looking bytes receive no new positive format recognition. Invalid text
means undecodable under the supported rules, not proven arbitrary-file corruption; correctly
decoded controls can remain Binary. A future same-buffer caller still needs composition
proof: this function alone cannot prove native handle lifetime or prevent a caller reopening.

## Selected proof

461 restores/builds cleanly with0warnings/errors and passes9groups/18650conditions.18360
conditions exhaust every single-byte deviation at every position of every1–8byte signature
length, under both reader ends, comparing the complete result to existing text decoding.
Other groups cover empty/partial/full signatures, exact/over byte limits, strict UTF8/UTF16
and UTF32 refusal, binary versus invalid, display caps with malformed trailing data, full1MiB
prefix validation, sliced backing buffers, immutable returned text, cancellation precedence
and null caller arguments. The whole-prefix malformed suffix is tested after display
truncation under both reader ends. Neither native images nor actual filesystem reads run.

Four executable controls463–466 each retain the exact test program and detect their intended
change: reversed PNG EOF/cap routing, omitted outer payload limit, treating empty as a PNG
prefix, and missing nonempty short-prefix handling. These are targeted causal checks, not a
mutation score. Original462's impossible relational pattern fails compilation with CS8518;
it never executes and is excluded from behavioral detection. The original source, logs and
incomplete stages remain. No positive implementation correction or retest is needed.

## Commands and evidence

Permanent evidence: D:/NeNeCommander/evidence/search-preview-20261203.
Generated binaries: D:/NeNeCommander/outputs/search-preview-20261203/text-{attempt}.

- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-text-v2.ps1 -Attempt 461 -Source content-route-source-461
- The same command with each matching Attempt/Source462 through466;462 fails build,463–466 build cleanly and fail the exact intended assertion.
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-content-route-468.ps1

Each stages file retains exact arguments, times and exit codes. Positive restore/build/run
occurred12:58:20–12:58:24JST; only the new selector suite is selected. Existing decoder,
reader/App ownership, image, ranking and benchmark evidence remains reusable on unchanged
inputs; no product build, CI or broad suite is started for this unit.

468 checks910source observations across8sets:451, frozen composed452, and461–466. It binds
five clean builds/five run binaries and raw outputs, four exact inherited files per new
source, unchanged control tests, the original excluded compile failure, all1787accepted
product inputs and0owned processes. Product diff is0. Direct root source review confirms
bounded eight-byte signature inspection and no native/filesystem calls in this new function;
no independent verdict or comprehensive format coverage is claimed.

## Remaining boundary

Do not compose these routes with the current blanket-COMException ImageCandidate yet.
Next derive closed PNG refusals at each actual detection condition and define reviewed
expected native failures versus original fatal exceptions, with cleanup/retirement proof.
Zero dimensions and positive policy excess must differ; unadmitted variants must not be
certified as valid broader PNG; native disagreement must retain its own provenance.
The current classifier establishes routing only, with no PNG/native-memory/latency guarantee.
Final API/provider/format/numerical policy, Canvas design, physical input/IME and atomic
product migration remain open.536 is unfinished and0097 remains proposed. Preserve all
sources/results, original failures and unfinished output; no cleanup or Preview acceptance.
