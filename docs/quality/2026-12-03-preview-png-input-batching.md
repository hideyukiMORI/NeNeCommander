# Strict PNG input batching and limit measurements — December 3, 2026

Issue536 / proposed ADR0097. Isolated port649 replaces one-byte supply with guarded batch
reads inside the existing PNG validation stream. Same reader/decoder/API/lease, no dependency,
process-global flag, reflection or extra content route. App613 and product remain unchanged.

## Candidate limits and measured bottleneck

Fixtures642 exercise a candidate8MiB input cap,4096per dimension,4194304pixels and512chunks,
with existing65536text-character/4096line limits. This is not yet the product default.
Nine separate643processes perform five actual port reads each. The independent fixture hash,
actual decoded pixels, observed EOF/cap counts, closed handle and final lease/native retirement
are checked. Inputs include an8,298,128-byte1920x1080noisePNG and a2048x2048pixel-boundaryPNG.
Byte/pixel/dimension/chunk overflow refuse before native decoding;512chunks remain accepted.

Original635's fullHD warm median is1407.52ms, with about39.7MiB process-wide managed allocation
per read. The compressed pixel-boundary input takes108.74ms and about32.2MiB. These allocation
values include runtime/background work but exclude later consumer copy/hash/retirement.
Cumulative process working-set highs173/196MiB include startup and prior verification copies;
they are not native/GPU peaks or a memory bound. Cold means process first call, not cold disk.

The identical645/652diagnostic harness measures CRC, inflate-validation and native phases.
645attributes about1.2seconds of the noisy image to bytewise inflation and0.2seconds to CRC.
This identifies the work being optimized; no product/UI timing is inferred.

## Guarded input and runtime dependency

ExactCompressedInput counts the complete concatenated IDAT length with checked arithmetic.
For more than four remaining bytes, each read copies at most the destination size, current
segment remainder and total remainder minus four. The last four bytes are supplied singly,
including when they straddle nonempty/empty IDAT chunks. Offset and remaining count advance
by the actual copied amount. A positive read past exhaustion still throws; empty reads do
not advance. The caller still makes positive-size output reads, checks expected raw length
and filters, and requires complete input exhaustion after the inflater finishes.

Engineering inference from the inspected
[runtime ReadCore](https://raw.githubusercontent.com/dotnet/runtime/v10.0.15/src/libraries/System.IO.Compression/src/System/IO/Compression/DeflateZLib/DeflateStream.cs)
and [Inflater](https://raw.githubusercontent.com/dotnet/runtime/v10.0.15/src/libraries/System.IO.Compression/src/System/IO/Compression/DeflateZLib/Inflater.cs):
non-gzip completion precedes another source read. If the true end lies in the batched prefix,
the four guarded bytes remain unoffered. If it lies in the guard, singly supplied bytes cannot
hide a following suffix. Truncation still requires an input read that throws. Thus completion
plus exhaustion preserves the old strictness while reducing input-call overhead. This remains
runtime-sensitive engineering, not a new public ZLibStream guarantee; runtime changes require
rechecking. Research646 retains the proposal, primary sources and conceptual review.

## Selected proof and original failures

Original647 fails two CA2022 analyzer checks in new exception-expectation tests.648uses the
returned count in an explicit unexpected-success failure; no suppression is added. Its
functional parser is exactly635.649changes only the private input stream. Both execute the
same Program and pass280logical cases, including all111affected image/metadata/native cases.
Image observations are exact between runs;119actual native acquisitions/releases match.

New cases cover trailing lengths1–17 and larger boundaries through16385, all small-input
prefixes and segment splits, Adler cuts1–6/byte corruption, concatenated zlib streams, guarded
suffix positions, empty IDATs, exact source reconstruction, array offset/zero reads, positive
exhaustion and cancellation after an actual prefix. Condition counts33584/742 differ because
the same direct-stream test asserts each individual Read; they are not coverage scores.

Two one-expression controls compile and fail.650removes the guard and falsely validates a
one-byte suffix, caught by the first trailing assertion.651returns EOF instead of throwing
and falsely validates one-byte checksum truncation, caught by the cut assertion. Original
sources/logs remain; these controls are not a mutation score.

653adds four direct stream cases/34conditions without changing implementation. Actual read
sizes are16,1,1,1,1 for20bytes, and9,7,1,1,1,1 across the chosen empty/guard-split segments.
Three-byte input and all-empty segments also preserve exact bytes/exhaustion behavior.

## Performance comparison and bindings

Both implementations use the same fixed fixtures, policy, actual port and byte-identical
benchmark Program. Each separate process supplies one first-call and four warm observations.
No parallel measurement, broad suite, benchmark threshold or product gate runs.

| Image | Original645 warm median | Guarded652 warm median | Observed reduction |
| --- | ---: | ---: | ---: |
|1920x1080noise,8,298,128encoded bytes|1438.64ms|275.83ms|80.8%|
|2048x2048RGB,53,282encoded bytes|109.40ms|94.63ms|13.5%|

All sampled decoded pixels and native/lease retirement checks pass. Raw distributions remain;
this is a small single-host comparison without order randomization, not universal speedup.
The optimized noisy case still spends about206ms in CRC; CRC cancellation/cost is the next
focused issue. General hard latency or peak/native/GPU memory limits are not established.

Audit654binds4653pre-build source observations across nine sources, eight clean builds and
original647failure,32DLL pairs and all13measurement processes/65reads. Removing only the
explicit diagnostic timing lines reconstructs635from645and649from652. Both benchmark
Programs are exact.493API/946App613/1787product inputs remain unchanged, product diff0.
All child processes exit; no unfinished source/output is removed.

Independent review655 checks the conceptual runtime argument and649implementation,
648/649's517inputs each, exact Program,280case results and119/119native counters, with
no mandatory correction. Controls650/651, direct probe653, performance652 and audit654
are root-reviewed; the independent reviewer does not execute builds/tests or accept defaults.

## Commands and continuation

Exact arguments, timings and exits are retained in preview-png-guard-stages-647/648/649/650/
651/653.json and preview-defaults-stages-643/645/652.json. Executed command families:

- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/run-preview-png-guard-647.py <attempt>`
- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/run-preview-defaults-<643|645|652>.py`
- Each builds `Proof.csproj -c Release` with a unique D output, `UseSharedCompilation=false`, `-nr:false`, then executes the bound test DLL with recorded result/fixture arguments.
- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/readback-preview-png-guard-654.py`

Current source: D:/NeNeCommander/evidence/search-preview-20261203/preview-png-guard-source-649.
App remains app-neutralport-source-613. Evidence and outputs remain under their existing
search-preview-20261203roots. No further format or API/lease changes accompany this stream.

Next improve and prove CRC cancellation/cost, then decide practical defaults and atomically
adopt the same port into the experimental App. Final source/layout/conformance, Canvas,
physical input/IME, accessibility/localization and ADR0097/product acceptance remain pending.
Continuous work remains active until hide Stop; preserve every unfinished536 source/failure.
