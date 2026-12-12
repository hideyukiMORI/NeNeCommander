# Preview reader storage — December 3, 2026

Issue536/proposed ADR0097. This changes one existing experimental BoundedContentReader,
then composes the identical reader into the actual-window experiment441. Production
main8f1c0f5 and all1787accepted product inputs remain unchanged. No provider, format,
numeric default, design or production search acceptance follows from this unit.

## Change and invariant

The held handle's before.Standard.EndOfFile now guides initial byte-array capacity,
clamped to0..byteLimit. It does not decide EOF, payload count or content identity.
Every read remains positive-sized and at most65536bytes. At exhausted capacity, an actual
one-byte read distinguishes EOF from more data. Below the real byte cap, that byte is
retained as payload, storage grows within the cap, and strict decoding validates it.
At the real cap the extra byte remains observation-only, as before. Growth starts at up
to4096bytes then doubles, capped by the unchanged validated maximum1MiB.

Same native no-follow lease, held facts before/after, full revalidation, cancellation,
close-before-return and cleanup after decoded-owner failure remain in the same core.
There is no pool/cache, new native open, watcher, listing-identity guarantee or alternative
reader route. Text display capacity remains unchanged in this unit. A wrong small hint can
require additional arrays and reads; cumulative allocation can exceed the old fixed array.
No universal allocation improvement or live/native memory bound is claimed.

## Selected proof

- Baseline438 runs the exact six reader/decoder/image source files from433 against current
  accepted native producers:26groups/136conditions pass and reproduce the fixed storage.
- Current439 changes only BoundedContentReader. The same26groups/136conditions pass:
  real empty/tiny/64KiB-boundary files, zero/exact/over byte caps,17-byte short reads,
  explicit scripted content differing from native length, strict payload/probe separation,
  full facts refusal and exact cancellation/fault closure.
- Additional440 keeps439reader byte-identical and adds14groups/30conditions for UTF8,
  UTF16LE/BE and CRLF across growth, growth-probe cancellation/failure, actual and scripted
  PNG reads, byte-cap image refusal and decoded-pixel cleanup after a callback failure.
  Three native decodes acquire/release9wrappers. Scripted content is never called native I/O.
- Control442 drops the growth byte and fails the exact outcome assertion.443 removes
  the actual probe, first failing the no-read/closed-handle observation for an empty
  fixture.444 selects a zero-length hint with three supplied bytes and directly detects
  the resulting false EOF/content. All originals remain; none is an acceptance score.
- Composed441 changes the reader plus two diagnostic files: accurate attachment scope and
  raw start/end ticks. Twelve fresh sequential actual-window processes pass828conditions,
  retaining192samples(144warm), exact contents/authority and final cancel/Stop retirement.
  Ninety-six native image decodes acquire/release288wrappers. Unchanged prior host, pure
  ranking, native product and PNG suites are not repeated.

The small28byte native file exposes29bytes of arrays to I/O (28payload+1probe), compared
with1048576before. These are unique underlying arrays seen by the probe, excluding unseen
arrays, headers, other allocations and lifetime. For example, a scripted2byte hint growing
to4097bytes exposes12291array bytes, more than the old8192cap-sized array. The complete-path
measurement below is separate evidence of actual managed allocation, not that probe count.

## Current complete-path measurement

The same four fixture hashes,16selections per process,three rotated rounds and managed
PaintSession endpoint as433 are used. Fixture preparation/ranking, later native layout/
pixels,30ms pacing, validation and serialization remain outside selection time. Measurements
include previous-content retirement, native reader/decoder, image preparation and managed
painting. All192whole-path clocks now recompute from raw ticks, with nested frame containment.
Each profile has36warm observations; warm and first selections still paint3and2frames.

|Input|Prior/current managed allocation median B|Change|Current warm median / p95 / max ms|
|---|---:|---:|---:|
|28B text|1419120 / 370520|73.89% less|10.861 / 20.162 / 178.257|
|1MiB text|1558008 / 1557968|effectively unchanged|20.236 / 36.427 / 38.687|
|1096B PNG|5511664 / 4464120|19.01% less|19.872 / 23.800 / 28.367|
|1045373B PNG|7599756 / 7593580|effectively unchanged|192.612 / 204.127 / 214.587|

This supports smaller allocations for the two small inputs. It does not establish uniform
speedup: tiny text includes178.2569ms, and the compressible first-selection maximum is
343.7554ms. The incompressible median slightly increases from191.73345to192.6118ms.
First/GC/process-memory observations and all outliers remain in446. Process-memory points
include framework and fixture histories; sampled managed/private values are not peaks or
per-component bounds. No physical input/IME, final visual design or native leak claim.

At every publication the content handle is closed and no read is active. Only current
pixel/renderer fields remain; cancel/Stop clear them and write settings once per process.
Existing immutable completed-read semantics remain: repainting does not revalidate the
filesystem, and a subsequent request performs a fresh read.

## Commands, binding and review

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-reader-v2.ps1 -Attempt 439 -Source reader-storage-source-439
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-reader-v2.ps1 -Attempt 440 -Source reader-storage-source-440
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 441 -Source app-storage-source-441
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 441 -Attempt 441-contentcost-tiny-round0
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-storage-app-445.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/summarize-storage-446.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-storage-final-448.ps1
~~~

The same standalone runner also executes438/442/443/444; the same App runner executes all
four profiles in rounds0–2. Stage JSON retains exact argv/start/end/exit. Six standalone
builds and the composed441build have0warnings/errors.445binds1738App input observations,
12DLL pairs,12raw runs and1787accepted product inputs.448binds78standalone source/dependency
observations,18DLL pairs, six raw runs, exact copy/delta edges and all24old/new metric hashes.
Original sources and results remain immutable; no owned process or product delta remains.

Preparation445 contained a discarded empty-string Replace error before the actual scripts
were assigned and saved; the final scripts were inspected and completed successfully.
Original447 wrongly reparsed automatically converted DateTime values via culture-default
text, dropping subsecond precision and falsely reporting a newer binary.448 keeps raw JSON
timestamp strings:438DLL write03:16:33.0158579Z precedes runstart03:16:33.2003644Z. Original447
remains, and no behavioral test was rerun for the audit correction.

Root direct source/evidence review accepts this finite experiment; no independent verdict,
mutation score or production acceptance. Keep all unfinished536evidence/output and failures.
Next investigate the remaining fixed text display array using strict decoded-output bounds;
no character/line limit or decoder policy change is selected. Final numeric/provider/API,
Canvas/input and atomic product migration still remain. Documentation receives text/link/
diff review and normal hooks without CI or repeated product tests.
