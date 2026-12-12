# Neutral preview port in the actual window — December 3, 2026

Issue #536 / proposed ADR-0097. Current isolated App613 atomically adopts target599's
public preview port and image lease through the existing content owner and renderer.
This is bounded actual-window composition proof, not production activation or final design.

## One route and owner

ContentDriver calls IContentPreviewPort with the exact typed selected path and one proposed
ContentPreviewPolicy. The port's native reader, normalization, cancellation and public
factories are unchanged from599. Its493Application and17Checks files match exactly.

The old private PreviewReadState and PixelLease are removed from this composed source.
The returned ContentPreviewReadOutcome stays provisional in ContentDriver until transfer
to the existing Payload. Failure before that transfer retires the returned image; Payload
owns retirement afterward. SoftwareBitmapSource preparation/attachment/detachment stays
inside the existing awaited render route. PumpLane's generation/current checks and
UnifiedHost's source/publication guards remain unchanged; no second execution lane appears.

SelectionObservation projects immutable text/counts, image extent or a closed, resource-free
refusal. Its Refused factory explicitly excludes image/text and admits only known refusal
cases. The view receives no image lease, native identity, HRESULT, parser offset or COM
object. Prepared image ownership remains outside the immutable snapshot.

Directory candidates currently also use the one port's fresh admission. It performs no
payload read for actual directory/reparse refusals. A source-only no-I/O directory shortcut
is not implemented here; it remains an optional final policy choice, not a claimed proof.

## Selected actual-window evidence

| Scope | Successful evidence |
| --- | --- |
| Actual target states |610:3cases/9conditions; image retirement, a file replaced by a directory, then a live file symlink. Distinct neutral reasons, no payload read/follow/launch and both-lane Stop. |
| Typed content and stale replacement |610:10cases/33conditions plus2cases/6conditions; real image/text independent of extension, neutral refusals, identity change, stale image-to-text and held renderer Stop. |
| State matrix |610:16cases/34conditions; empty/invalid/binary/unsupported text, truncation, pending/stale read, image/refusal, missing/sharing failure and cancellation/Stop. |
| Existing shared-window route |610:7cases/29conditions; pane/picker preview ownership, responsive selection, canonical action drain and close. |
| Cancellation and original faults |610:2recovery cases/5conditions plus content same-token stale and I/O same-token Stop cases,8and9conditions. |
| Terminal publication |610:2cases/20conditions; original plus render fault and held terminal notification preserve owned drain/settings. |
| Completed-read semantics |610:2cases/44conditions; pre-open/pre-publication/post-publication replacement, immutable historical text and no reread from observation/paint. |
| New transfer-failure boundaries |613:2cases/14conditions; actual successful port image followed by pre-Payload delivery failure, or completed native bitmap preparation followed by a failure. Both retire pixels/renderer/handles before automatic fault notification and preserve the original exception through Stop. |

These14successful processes total48logical cases/211conditions.12processes ran610;
613adds only two diagnostic fields, two explicit test bridges and a selector/new proof
method. Every earlier functional/test body remains exact by reconstruction, so the12
successful processes are reused. No assertion equates the610and613App DLL hashes.

The new completed-read receipt intentionally contains neutral counts/text, not native
object identity. Earlier537private-receipt identity correlation remains separate retained
evidence; this migration does not repeat or silently claim that direct correlation.
RetainedPixels is a friend-only momentary RequireLive observation, not a native free counter
or live-heap/GPU/whole-process memory bound.

## Failures, controls and bindings

Original609 fails with two compiler diagnostics: a wrong image-mismatch type name and a
remaining old read-state reference.610corrects them, including the same mismatch spelling
in the not-yet-compiled App view. Original source/logs remain.

Two independent one-line controls compile.612omits Payload's image retirement and fails
the existing stale ownership assertion.615omits ContentDriver's pre-transfer retirement
and fails the new resources-before-notification assertion. Both are combined conditions;
their records do not separately log an exact leaked pixel-byte count. They are sensitivity
controls, not a mutation score.

Readback617 verifies4,726pre-build source observations across five sources, all510imported
599files, four clean App builds plus original609failure,48actual consumer DLL comparisons,
all16process records and the owned fixture link. All884originalApp537and1787product inputs
remain unchanged; product diff is0. No matching owned App process remains. This is no cleanup
authorization:536and all source/output are unfinished and retained.

Independent read-only review618 checks610ownership/stale/projection boundaries and613's four
proof-only changes,946current input hashes and the14successful process results. It finds no
mandatory correction or false acceptance. It accepts612only as the recorded combined-condition
failure.615and audit617are root-reviewed; the reviewer did not execute builds/tests/audit.

Exact arguments, start/end and exit codes remain in app-selection-stages-609/610/612/613/615.json,
app-probe-stages-<attempt>.json and neutralport-runs-611/614.json / neutralport-run-616.json:

- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt <recorded number> -Source <recorded source>
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt <recorded build> -Attempt <exact recorded selector>
- python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/readback-app-neutralport-617.py

The existing runner restores/builds the one experimental App into its dedicated D output,
then launches the owned window hidden/offscreen without shared-desktop input injection.
The evidence uses direct API/probe bridges and synthetic files; it is not physical key/focus/
IME proof, production startup, accepted visual design or full native environment acceptance.
No unrelated ranking suite, benchmark, coverage, mutation score or full product gate runs.
Earlier allocation/latency numbers do not measure this changed API/lease composition.

Current source: D:/NeNeCommander/evidence/search-preview-20261203/app-neutralport-source-613.
Source/output roots remain search-preview-20261203 under evidence/outputs.
Practical image formats/defaults, Canvas handoff, physical input/IME, accessibility/localization
and final conformance/atomic product migration remain open. ADR0097stays proposed.
