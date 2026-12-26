# Preview text display storage — December 3, 2026

Issue536/proposed ADR0097. A one-line change to the existing experimental BoundedText
sizes its display array to min(character cap, payload byte count after the leading BOM).
No production source, format, numeric default or input contract changes. Current accepted
main8f1c0f5 and all1787 product inputs remain identical.

## Invariant and selected scope

Only strict UTF8, UTF16LE and UTF16BE are admitted by this candidate. For these encodings,
emitted UTF16 units cannot exceed the supplied bytes after the recognized BOM. Strict
fallback rejects malformed input instead of adding replacement characters. Display handling
preserves or omits scalar/CRLF units; it never expands them. Consequently, storage bounded
by those bytes cannot introduce an earlier Characters outcome than the existing semantic
cap. Empty/BOM-only input needs no output elements. This reasoning does not apply to arbitrary
future encodings, replacement fallback or a future transforming display policy.

The sole allocation site changes; Decoder.Convert, whole-prefix validation, binary policy,
EOF/ByteCap distinctions, pending scalar/CR, character/line precedence and cancellation stay
unchanged. No exact decoded-length prepass, pool, cache or second decoding path is added.
The earlier fixed allocation could reserve65536chars/131072element bytes even for28byte
text; the new array needs at most28chars/56element bytes for that input. Object headers,
returned strings, decoder/runtime overhead and caller retention are separate allocations.

Pure source451 copies the five frozen source13 files, changing only that allocation line.
The unchanged complete decoder suite passes16groups/18439conditions after the implementation
change, including UTF8/UTF16 prefixes, exhaustive BE odd tails, zero/full limits, all hard
breaks, scalar/CRLF atomicity, buffer crossings and invalid data after display truncation.
The clean standalone build has0warnings/errors. No new mutation score or independent review
is claimed; direct root source review checks the encoding/output-size argument above.

Actual-window source452 copies all869files from441 and changes only Checks/BoundedText.cs,
byte-identical to451. Six fresh sequential processes exercise tiny and full-cap text, three
rounds each. They pass414conditions and retain96samples,72warm. Exact contents, current
Application/pane authority, closed reader handles before publication, cancel/Stop field
retirement and one settings write per process pass. Images, native reader races, ownership,
ranking and product suites remain reusable on their unchanged relevant inputs; none is
repeated merely because the composed build includes those files.

## Measurement

The exact same fixture hashes,16selections per process and managed PaintSession endpoint as
441 are retained. Three first selections and36warm observations per input are separate.
Every whole-path/nested clock recomputes from recorded ticks. Time includes previous-content
retirement, scheduling, native read/decode/facts/close, publication and managed painting;
fixture/ranking preparation,30ms pacing, validation/serialization, later native layout and
pixels remain outside it. No forced GC or runtime tuning is added.

|Input|Prior/current managed allocation median B|Current warm median / p95 / max ms|
|---|---:|---:|
|28B text|370520 / 239416 (35.38% less)|10.778 / 19.043 / 19.863|
|1MiB text|1557968 / 1557976 (effectively unchanged)|21.441 / 30.611 / 31.748|

The changed array has131016fewer element bytes for the tiny input; the observed whole-process
median differs by131104B and includes other runtime allocations. Do not equate those two
numbers. Tiny measured p95/max allocation is352840B and first-selection maximum47.4701ms;
full-cap first maximum56.9916ms. All process-memory points, GC counts and distributions remain.
The full-cap warm latency median increases from20.2358to21.4414ms. No uniform speedup,
latency SLA, live/native/whole-process cap or leak-freedom claim follows from this experiment.

## Commands, binding and original audit failure

Permanent sources/raw results: D:/NeNeCommander/evidence/search-preview-20261203.
Generated binaries/fixtures: D:/NeNeCommander/outputs/search-preview-20261203.

- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-text-v2.ps1 -Attempt 451 -Source text-storage-source-451
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 452 -Source app-textstorage-source-452
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 452 -Attempt 452-contentcost-{tiny|textcap}-round{0|1|2}
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/summarize-textstorage-453.ps1
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-textstorage-455.ps1

The six exact run identifiers/order and arguments are retained in each stages file.453checks
96metric records.455binds1748source observations across four exact sets, both clean builds,
12producer/consumer DLL pairs, the standalone binary, six actual-window run binaries/results,
18old/new metric-file hashes and1787accepted product inputs. Only one source line changes
and the app receives that exact file;0owned workers and product diff0 remain.

Original454 stops at its process-presence check after earlier audits pass. Its command-line
substring matcher can match the surrounding PowerShell command containing the matcher itself.
The diagnostic reproduces a pwsh-only match(PID39364); the original454 match list was not
saved, so its exact original process identity is inferred, not directly recorded. The455
review string abbreviates this inference.455 adds the executable-kind qualification for the
managed DLL, retaining the exact App path. Its check passes with0workers. The original script,
diagnostic and failure remain; no behavioral test or measurement is repeated for this fix.

## Next boundary

Current immutable experiment is app-textstorage-source-452. Existing byte/character ceilings
and ownership counts now have narrower storage implementations and composed measurements,
but remain proposed product policy. Reconcile a concrete final numerical/provider/API proposal
against these observations and the existing source/resource ledger. Final Canvas design,
physical input/IME, typed outcomes and atomic product migration remain open. ADR0097 stays
proposed;536 is unfinished. Preserve all unique work/evidence/output and original failures;
no new Preview, full CI, publication, product activation or cleanup acceptance occurs here.