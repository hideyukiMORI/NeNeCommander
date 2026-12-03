# Current content pipeline measurements — December 3, 2026

Issue536/proposed ADR0097. Experiment433 adds fixture/test/measurement diagnostics to429;
existing reader, decoder, native renderer, shared host and painter remain byte-identical.
Accepted610 native producers are used. Product main8f1c0f5 and its1787verified inputs remain
unchanged. No new numeric/default/provider/API/design or production-search acceptance.

## Scope and results

Four inputs run in three independent actual-window processes each, sequentially with order
rotated between rounds. Each process performs1first,3warmup and12measured selections on
one prepared source:192samples total,144warm samples. Each profile's warm distribution has
36observations. Initial source/ranking preparation and fixture construction are outside
selection timing; every selection then performs real native I/O and current publication.

Clock starts before native SelectedIndex assignment and ends after managed PaintSession.
It includes previous-content retirement, worker scheduling, full held lease/bytes/decoding/
facts/revalidation/close, image premultiplication and awaited SoftwareBitmapSource, and
current publication/managed painting. It excludes later native layout/compositor/pixels,
30ms pacing, memory-point sampling, validation and serialization. Synchronous paint stages
are nested within whole-path timing and must not be added to it. No forced GC/tiering change.

|Input|Bytes|Warm median / p95 / max ms|First median ms|Warm managed allocation median B|
|---|---:|---:|---:|---:|
|tiny|28|11.725 / 16.719 / 16.946|43.877|1419120|
|textcap|1048576|26.248 / 31.313 / 32.954|56|1558008|
|compressible|1096|20.87 / 25.384 / 25.825|83.013|5511664|
|incompressible|1045373|191.733 / 218.309 / 282.371|332.917|7599756|

Textcap is exactly1MiB of valid ASCII at EOF, with65536characters displayed and explicit
character truncation. Compressible is1024x256 transparent RGBA; incompressible is512x510
RGBA from a deterministic generator. Both images fit the existing input/pixel/dimension
caps and use the same narrow fully checked PNG subset. Input hashes are identical across
all three processes for each profile. Exact text and expected premultiplied BGRA hashes
are verified after each timed observation, without an extra native pixel capture.

First selection paints2managed frames; every144warm selection paints3. Warm cumulative
managed paint medians are7.074/7.734/7.433/7.102ms, allocating165160/165176/177296/177320B.
The extra frame is observed here, not yet proved redundant. These totals do not establish
uniform speed or a latency SLA; the282.3713ms incompressible maximum remains in the record.
No speedup is inferred against older reader-only measurements with different boundaries.

The tiny28byte case still allocates1419120managed bytes per selection at the median.
Current reader allocates the full1MiB payload cap before reading, and the text accumulator
has its own fixed display capacity. This identifies a concrete allocation investigation;
it does not authorize skipping EOF, strict decoding, full facts or current ownership.
Any initial-size hint must remain storage guidance, never evidence of EOF or unchanged
identity. No pool/cache or new limit is introduced in this measurement unit.

## Ownership and limits

All12processes pass69conditions each:828conditions. Every selection completes one real
read with0open content handles/active reader calls at publication. Only current image
fields retain pixels and one renderer source. After cancellation, open handles, active
reads, retained pixel bytes and renderer sources are0; ordinary Stop writes settings once.
96native image starts acquire/release288unique COM wrappers. These field/reference facts
do not prove immediate native/GPU release, a live/peak memory cap or leak freedom.

Process-memory point observations include runtime, fixtures and deliberate test histories.
Across warm observations, maximum private bytes are124772352/132853760/133709824/164507648;
maximum estimated managed bytes are6853264/9311648/6605128/41356832. They are neither maxima
between samples nor per-component budgets. Recorded GC deltas remain; no forced collection
is issued by this measurement. Onscreen layout, DPI, actual input/IME and Canvas design
remain unproved. The generic inherited result scope incorrectly says images are attached
only for older notice/key/paint cases. These contentcost cases attach the neutral panel via
ProbeAttachPicker; exact source and metrics scope are authoritative, and originals remain.

## Commands and binding

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 433 -Source app-contentcost-source-433
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 433 -Attempt 433-contentcost-tiny-round0
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-contentcost-434.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/summarize-contentcost-435.ps1
~~~

Runner also executes textcap/compressible/incompressible with rounds0–2; stage JSON records
every exact argv/start/end/exit.433restore/build passes with0warnings/errors in37.38seconds.
434binds1736source observations/2sets, exact four-file diagnostic delta,12DLL producer/consumer
pairs,12raw runs/fixture hashes,1787accepted product inputs and0owned processes/product diff.
435binds all12metrics hashes,192phase/status/count/resource records, nested paint clocks and
allocation containment, input equality and exact image hashes. Whole-path elapsed values
are source-calculated; top-level raw start/end ticks were not retained. Nested frame ticks
are independently recomputed. No missing top-level clock values are reconstructed.

Root direct source/evidence review accepts this finite measurement unit; no independent
verdict or mutation score. Permanent source/results: D:/NeNeCommander/evidence/search-preview-20261203;
generated fixtures/builds: D:/NeNeCommander/outputs/search-preview-20261203. Keep all unfinished
536work and original failures. Documentation gets text/link/diff review and normal hooks,
without repeating unchanged behavior suites or CI. Next investigate the measured small-file
buffer cost while retaining complete read semantics and the proposed observed-content scope.