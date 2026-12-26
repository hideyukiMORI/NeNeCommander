# Image decode failure ownership — December 3, 2026

Issue536/proposed ADR0097. This isolated native experiment fixes exception conversion and
masking in the existing image candidate. Current composed App source452 is unchanged.
No product/API/provider/format policy, HRESULT allowlist or new Preview is accepted.

## Original findings and selected mechanism

Original479 copies ImageCandidate from png-source50 byte-for-byte. At each of seven
checkpoints, COMException carrying BADIMAGE, E_FAIL or E_OUTOFMEMORY is converted into
native-refused, even though the exception came from a callback rather than a native call.
The21 affected cases fail42 assertions; ordinary OutOfMemoryException and programming
exceptions preserve their identity. Actual invalid frame index1 yields0x88982F62 and
releases decoder then stream. That deliberately invalid request is diagnostic evidence,
not an expected failure policy for valid product requests.

Original480 adds only an explicit afterRelease diagnostic seam after successful actual
ComObject.FinalRelease, counter update and trace. The16 combinations of body/frame/decoder/
stream exceptions and partial-acquisition/nested/cancellation cases expose18 additional
identity failures. Nested finally attempts all releases but the last exception replaces
earlier failures. This is not a simulation of actual native FinalRelease failure.

Intermediate481 preserves faults and passes66cases/276conditions. Additional482 proves that
the remaining Refusal catch also converts callback faults:7cases fail14 assertions.
Independent review identifies two further weaknesses: List.Add used to capture a failure
may allocate before remaining retirement, and an ordinary caller frame does not prove
preservation of the original throw stack. Both are corrected before final acceptance.

The sole Decode operation now owns body/frame/decoder/stream exception reference slots.
It catches a body fault without a new collection allocation and attempts every acquired
resource's FinalRelease in reverse order inside finally. Each attempt records its fault in
its own fixed slot; no exception-reporting collection is created before all attempts.
A single failure is rethrown through ExceptionDispatchInfo; multiple failures form an
AggregateException in body/frame/decoder/stream order, retaining each original object,
including nested AggregateException objects. Reporting allocations occur after retirement.
Under actual memory exhaustion those allocations can themselves fail; recovery/reporting
success under whole-process OOM is not claimed.

Native shape/format disagreement returns its existing explicit refusal at the detector.
No exception type alone turns callback faults into that refusal. All actual native HRESULT
exceptions currently remain faults; this is a conservative intermediate behavior, not the
final expected-versus-fatal classification. No native ABI, acquisition mechanism, owned
input snapshot, pure PNG validator, dimension/byte/pixel policy or authored fixture changes.

## Evidence and limits

Final485 passes110cases/408conditions with253 acquired wrappers and253 successful actual
FinalRelease calls. It covers42 callback faults over seven stages; all16 body/three-release
combinations; partial acquisition, original cancellation/aggregate identities;20 authored
size/filter pixel fixtures, maximum admitted pixels, immutable snapshot; actual token
cancellation at seven stages and precancellation; early input/refusal paths; and actual
invalid-frame HRESULT with each combination of decoder/stream cleanup faults.

The dedicated non-inlined ThrowOriginal test helper proves the original throw frame remains.
Control486 replaces EDI with ordinary throw and fails12 stack assertions. Control487 flattens
the aggregate and fails the nested original-object assertion. Both compile cleanly and use
the exact final tests; neither is a mutation score. These tests exercise diagnostic faults
after real release, not failed native releases, leak freedom, native allocator exhaustion
or safe concurrent use of the static diagnostic counters.

Original483 fails compilation because the new test referenced nonexistent Fixture.Width/
Height properties.484 uses the independently authored PNG header fields; no483 runtime
result exists.484 passes before485 strengthens only the stack oracle. The first source481
write invocation had a JavaScript syntax error before filesystem execution. Readback489
contains an extra closing parenthesis and did not execute; corrected490 preserves it.
All original source/logs and intermediate results remain.

490binds949source observations across11sets, eight clean builds/run binaries, all original
and final outcomes, unchanged native/validator/fixtures/configuration and frozen452, plus
all1787accepted product inputs. Product diff0 and no owned process remains. Independent
read-only491 finds no further required correction within the isolated ownership scope.

## Commands and next boundary

Permanent root: D:/NeNeCommander/evidence/search-preview-20261203.
Output root: D:/NeNeCommander/outputs/search-preview-20261203/png-{attempt}.

- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-png.ps1 -Attempt 485 -Source png-failure-source-485
- The same runner with matching479–484 and486–487 source/attempt identifiers preserves original failures, intermediate passes and controls as described above.
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-png-failure-490.ps1

Stages record exact arguments, timestamps and exits. No unrelated ranking/text/reader/App
suite or benchmark repeats. Documentation saving uses normal hooks only, no product/full CI.

Next define a narrow native call-site HRESULT rule and its direct mapping/retirement proof,
then combine detector-derived470 with same-buffer461 and the owned read/native path.
Do not call an HRESULT alone malformed source or silently convert unknown/programming/
allocation failures. Current452, final API/practical formats/numbers, Canvas and physical
input/IME remain separate and unfinished. Retain all536 work/evidence and original failures.
