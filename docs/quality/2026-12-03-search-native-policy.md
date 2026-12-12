# Call-site native image failure policy — December 3, 2026

Issue536/proposed ADR0097. Native-policy495 combines the previously reviewed failure owner485
with one explicit HRESULT classifier. This is an isolated project-policy candidate;
current composed App452 and production inputs remain unchanged. No final public API,
practical PNG support, design, numeric policy or Preview is accepted.

## Recognized return values and retained faults

Only the actual preserved-signature integer return is examined at its call site.
CreateDecoder has no ordinary rejection mapping. For Initialize, FrameCount, Frame, Size,
PixelFormat and CopyPixels, the candidate recognizes exactly five WIC codes:

| Code | Preserved native provenance |
| --- | --- |
| 0x88982F07 | Image format unrecognized by the codec. |
| 0x88982F60 | Image unrecognized by the codec. |
| 0x88982F61 | Header unrecognized by the codec. |
| 0x88982F70 | Stream data unrecognized by the codec. |
| 0x88982F80 | Pixel format unsupported by the codec. |

The resulting NativeRejection carries the exact call and HRESULT. None certifies that
the source file is malformed; there is no text fallback or later decoder call. The existing
explicit native frame-count/dimension/pixel-format disagreement outcomes stay separate.

Values/names come from Microsoft's [WIC code list](https://learn.microsoft.com/en-us/windows/win32/wic/-wic-codec-error-codes)
and [COM code meanings](https://learn.microsoft.com/en-us/windows/win32/com/com-error-codes-10).
The [Initialize](https://learn.microsoft.com/en-us/windows/win32/api/wincodec/nf-wincodec-iwicbitmapdecoder-initialize),
[GetFrame](https://learn.microsoft.com/en-us/windows/win32/api/wincodec/nf-wincodec-iwicbitmapdecoder-getframe)
and [CopyPixels](https://learn.microsoft.com/en-us/windows/win32/api/wincodec/nf-wincodec-iwicbitmapsource-copypixels)
contracts return HRESULT and do not enumerate an exhaustive per-method allowlist.
Therefore this narrow call/code table is an explicit project choice, not a Microsoft
guarantee that each pair occurs on admitted input.

All other negative HRESULTs become faults, including memory exhaustion, bad arguments,
unknown/internal/wrong-state, missing frame, insufficient buffer, stream read and unsupported
SDK version. Nonnegative HRESULTs succeed. Unknown call identifiers are caller errors.
The same HRESULT carried by a thrown callback/cleanup exception never enters this mapping;
its original object remains a fault through owner485. Native construction remains a fault
even if it returns one of the five recognition codes.

[Marshal.ThrowExceptionForHR](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.interopservices.marshal.throwexceptionforhr?view=net-10.0)
can use existing current-thread IErrorInfo instead of the supplied code. The new mapper
uses the documented IntPtr(-1) form to base conversion on the actual return code.
[GetHRForException](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.interopservices.marshal.gethrforexception?view=net-10.0)
provides the focused seed for this diagnostic. On this runtime, the old default overload
given E_OUTOFMEMORY returns the exact previous BADIMAGE COMException object. The new form
keeps the current code and appropriate exception category. A raw HRESULT has no preexisting
managed exception identity to preserve; the resulting exception is then retained by485.

## Selected evidence

Pure494 passes191cases/205conditions: all seven calls across success, five recognized and
18 fault codes; invalid call identifiers; allocation/argument exception classes; and seeded
IErrorInfo independence. Actual native composition495 passes264cases/1178conditions and
653 acquired wrappers/653 successful FinalRelease calls. Its original110 ownership cases
are reused as source and rerun because the call boundaries changed.

Additional495 cases comprise77 call/code pairs,35 same-code throwing callbacks and42
recognized-refusal/cleanup combinations. The diagnostic seam substitutes a return code
after the real valid fixture call succeeds. It proves the production-shaped dispatch stops
at that call and retires every actual acquired wrapper; it does not prove the real codec
returns each substituted code for a valid payload or reproduce a failing native release.
Non-null out wrappers are counted before the seam, so a post-acquisition diagnostic fault
cannot hide ownership. CopyPixels rejection exposes no pixel array.

Controls496/497 use the exact pure test program and detect stale IErrorInfo use and erroneous
CreateDecoder admission.498 uses the exact495 tests and detects discarding the CopyPixels
rejection. All three compile cleanly and fail the intended assertion. They are targeted
controls, not a mutation score. No positive-run or build failure occurred in this unit.
The inherited Supplemental log's old no-policy wording describes that ownership-only group,
not the new NativeCases group or this policy proposal.

500 binds910source observations/7sets, five clean builds/run binaries/results, exact shared
494/495 policy and control tests, unchanged native ABI/validator/fixtures/configuration,
frozen485/452 and all1787accepted product inputs. Product diff0 and0owned workers.
Independent read-only501 finds no required correction after source/hash/control review. Its acceptance is limited to this isolated classification/call-stop/ownership scope.

## Commands and next boundary

Permanent root: D:/NeNeCommander/evidence/search-preview-20261203.
Output root: D:/NeNeCommander/outputs/search-preview-20261203/png-{attempt}.

- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-png.ps1 -Attempt 494 -Source native-policy-source-494
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-png.ps1 -Attempt 495 -Source native-policy-source-495
- The same runner for controls496–498, with their matching source identifiers.
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-native-policy-500.ps1

Exact arguments/start/end/exit codes remain in stages494–498. FinalRelease/native allocator/
whole-process OOM limits from485 remain. No unrelated text/ranking/reader/App suite or
benchmark repeats. Normal document hooks only; no product/full CI.

Next combine typed detector470, reviewed same-buffer routing461 and this native owner/policy,
then bind the resulting closed content outcome to the single held-reader path. No final
image outcome, pixel transfer API or reader/App migration follows from this unit alone.
Canvas/input/IME and final API/provider/practical-format/numeric decisions remain open.
Retain all unfinished536 source/output/evidence and original failures;0097 stays proposed.
