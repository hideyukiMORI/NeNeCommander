# Detector-derived PNG refusals — December 3, 2026

Issue536/proposed ADR0097. Pure png-refusal-source-470 replaces the original PNG validator's
string reasons with typed results at their actual detection conditions. It consumes an owned
byte-array assumption and returns either a validated shape or a typed refusal. It does not
acquire bytes, establish reader EOF, create native pixels or replace composed App source452.
No product/API/provider/format/numerical acceptance is implied.

## Change and invariant

The existing validator remains the only interpretation of the deliberately narrow PNG
subset. Input/chunk/dimension/pixel caps, CRC, ordering, exact raw extent/filter checks and
strict compressed termination stay. The private ExactCompressedInput implementation is
text-identical after line-ending normalization; its pinned-runtime completion inference and
one-byte feeding cost retain the limits recorded in the [original proof](2026-12-03-search-png-boundary.md).

Each detector now produces one PngIssue: Invalid, Limited or Unadmitted. Fourteen invalidity
cases preserve structural/CRC/raw/compressed provenance. Four resource cases distinguish
input bytes, chunks, dimensions and pixels. Six unadmitted cases retain bit depth, color
type, compression method, filter method, interlace or the unexamined chunk type as hex.
Internal sealed record cases do not establish a final public Application API.

Zero width/height is invalid and precedes positive policy excess. Positive dimensions above
1024 and positive pixel count above262144 are separate policy limits. Header fields are
then examined in original order; a value outside the admitted subset is Unadmitted, which
certifies neither validity nor invalidity of the unexamined broader format. CRC remains
before header/chunk semantics. Existing length/order/required-end/raw/filter/compressed
failures remain Invalid within the attempted PNG interpretation. A bad direct-validator
signature is Invalid.Signature; the separate routing461 still treats short exact signatures
as format-undetermined and does not invoke this validator for them.

Only internal PngRejected and compression InvalidDataException become typed refusal.
Cancellation and invalid caller arguments remain exceptions. No native exception is caught
here. The caller must still supply the owned complete payload; same-buffer routing/reader/
native/host composition is future work, and this validation alone is not successful preview.

## Selected evidence

470 passes7groups/280conditions after a clean restore/build with0warnings/errors. Cases cover
all24detector families, exact maximum dimensions/pixels and512chunks, every short input
prefix, all sample IDAT splits, empty IDAT, five filters, each CRC byte, wrong lengths/order,
positive and zero dimensions, each unadmitted header field, incomplete/corrupt/trailing zlib,
short/excess raw data, filter refusal and expanded-data stop. Deliberately combined failures
prove CRC before semantic inspection and zero/dimension limits before header-variant refusal.
Precancellation preserves the original token before format/limit checks. Validated shape and
raw extent are compared to authored fixtures; no native pixel equality is newly claimed.

Three clean-build controls471–473 fail exact assertions when zero dimensions become a limit,
pixel limits become dimension limits, or color type becomes bit depth. Original control
sources/results remain. These are targeted classification controls, not a mutation score.
There is no positive-run failure or implementation correction in this unit.

475binds905source observations across6sets, four clean builds/four run binaries and results,
unchanged authored Samples/configuration/control tests, original50/run51 and frozen452,
all1787accepted product inputs and0owned processes. Product diff0; main8f1c0f5 stays unchanged.
Independent read-only review476 finds no required correction to this pure classification/
shape scope. It does not approve native expected/fatal policy or product migration.

## Commands and next boundary

Permanent root: D:/NeNeCommander/evidence/search-preview-20261203.
Output root: D:/NeNeCommander/outputs/search-preview-20261203/text-{attempt}.

- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-text-v2.ps1 -Attempt 470 -Source png-refusal-source-470
- The same runner with matching471–473 attempts/sources: each clean build followed by its intended classification assertion failure.
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-png-refusal-475.ps1

Exact arguments/start/end/exit codes remain in stages470–473. Existing native, reader, App,
ranking, pure-text and measurement units are unchanged and not rerun. Documentation saving
uses normal commit hooks only, with no product/full CI or release/Preview.

Review476 identifies two concrete issues in the existing isolated452 ImageCandidate, not
newly claimed production defects: its broad COMException catch converts checkpoint callback
exceptions to ordinary native refusal; nested finally releases attempt every resource but
later release failures replace body/earlier-release exceptions. Next reproduce these and
preserve original exception identities, reverse release attempts and every cleanup failure.
Diagnostic faults after actual FinalRelease do not simulate a real native FinalRelease
failure. Actual-call HRESULT classification still needs a reviewed narrow rule and direct
proof before composition. Final Canvas/input/IME, API/provider/practical format/numerical
policy and atomic product migration remain open.536unfinished/0097proposed; retain all
unfinished source/output/evidence, including original failures. No cleanup acceptance.
