# PNG CRC cancellation and cost — December 3, 2026

Issue536 / proposed ADR0097. Isolated port659 uses the existing PNG CRC boundary and
preserves the guarded input stream, filter/native decoding, API and image owner. App613
and all production inputs remain unchanged. This completes the focused CRC follow-up,
not final defaults, application adoption or general PNG acceptance.

## Original failure and correction

Original657 adds a per-call byte-position probe to649's unchanged bitwise algorithm.
Known empty/123456789 answers and14 sizes through65536 bytes agree with the independent
MSB-polynomial fixture oracle without changing input. Six cancellation requests occur
inside the actual CRC on the8,298,025-byte chunk at positions0/1/4095/4096/4097/last.
All eventually return Cancelled before native decoding, but the first five continue
through almost the entire chunk: the4096-position assertion fails. Original evidence stays.

658 derives sixteen constants from four reflected0xedb88320 polynomial steps. Two nibble
lookups replace eight bit iterations. The same loop checks owned cancellation every4096
positions after the per-call probe. No shared callback state, global setting or dependency
is added. Production migration must strip the proof bridge/probe; the native port passes
no callback.659 has the exact658 implementation and the exact649 full-case Program.

658 passes21 logical cases/49conditions. Conservative observed positions after request
are1,4096,2,1,4096,1. Instrumented return times0.003–0.277ms are observations, not a hard
latency bound. The established bound is4096 probe positions, subject to token observation
and the surrounding parser checks.659 passes the unchanged280 full cases/742conditions,
including exact119native acquisitions/releases and identical image observations to649.

Two controls compile cleanly and fail as intended:660 removes only cancellation checking
and reproduces the bound failure;661 changes one table constant and fails the standard
CRC answer. These are sensitivity controls, not a complete mutation or coverage score.

## Same-harness measurements

662 uses the exact652 benchmark Program and659 functional parser plus the same explicit
CRC/inflate timing hooks. Nine separate processes each make five actual port reads using
unchanged642 fixtures and candidate8MiB/4096dimension/4194304pixels/512chunks. All45reads
pass exact pixels, cap/EOF counts, native and lease retirement, and pre-native limit refusal.

| Input | Guarded652 warm median | CRC662 warm median | Observed reduction |
| --- | ---: | ---: | ---: |
|1920x1080noise,8,298,128encoded bytes|275.83ms|94.78ms|65.6%|
|2048x2048RGB,53,282encoded bytes|94.63ms|91.34ms|3.5%|

Warm noisy-image CRC averages26.22ms; inflation49.34ms and native8.59ms remain measured
separately. Four warm samples per process on one host do not establish universal speedup
or order-independent timing. ReadAsync timing/allocation exclude consumer copy/hash and
retirement. Process working-set peaks include startup and earlier verification copies;
no hard managed/native/GPU memory bound is claimed. Raw distributions remain retained.

## Binding and review

664 verifies3102 pre-build source observations across six sources, six clean builds,
24consumer DLL pairs, nine measurement processes/45reads and both retained prior result
bindings. Removing timing lines reconstructs659 exactly; table constants are re-derived.
493API files,946App613 inputs and1787product inputs match, with product diff0.

Independent read-only review finds no mandatory correction in657–659 constants, update,
cancellation order or retained stream/filter behavior. It verifies each517inputs,658's
21/49 and659's280/742/119retirements.660/661controls,662performance and664audit are
root-reviewed. Defaults and App adoption were not part of this review.

Exact commands, arguments, times and exits are in preview-png-crc-stages-657–661.json and
preview-defaults-stages-662.json under D:/NeNeCommander/evidence/search-preview-20261203:

- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/run-preview-png-crc-657.py <attempt>`
- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/run-preview-defaults-662.py`
- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/readback-preview-png-crc-664.py`

Builds use Proof.csproj Release, unique D output, UseSharedCompilation=false and -nr:false.
No unrelated suite/full gate/CI ran. Current isolated source is preview-png-crc-source-659;
App remains app-neutralport-source-613. All unfinished536 sources/failures/outputs remain.

## Next boundary

MaximumInputBytes is shared by text and images. Before selecting8MiB as the default,
measure large UTF8/UTF16 and verify trailing invalid/binary input, byte-cap and display
character/line limits with the unchanged text route. Then adopt the same final port and
policy atomically into the experimental App and prove directly affected window boundaries.
Canvas consultation, physical input/IME, final migration/conformance and ADR acceptance
remain pending. Continue until hide Stop.
