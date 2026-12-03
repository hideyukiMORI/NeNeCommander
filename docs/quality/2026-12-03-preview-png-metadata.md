# Bounded PNG metadata — December 3, 2026

Issue536 / proposed ADR0097. Isolated port635 extends624's RGB8/RGBA8 noninterlaced profile
with six small, uncompressed chunk types.493public API files, native decoder, held reader
and image lifetime remain unchanged. App613 and all1787product inputs remain unchanged.

## Admission policy and route

The policy is deliberately narrower than general PNG. The parser still validates every
chunk CRC and total input/chunk limits. It admits each supported metadata chunk at most
once, after IHDR and before IDAT. Color/significance chunks must also precede PLTE.
The same private, fully admitted snapshot reaches the same fixed PNG decoder; there is
no metadata decompressor, color converter, path resolver, extra file read or native call.

The selected structure/order follows the
[PNG recommendation](https://www.w3.org/TR/2025/REC-png-3-20250624/):

| Chunk | Selected admission |
| --- | --- |
| PLTE |1–256 three-byte entries; optional suggested palette for the two admitted truecolor types. |
| sRGB |One-byte intent0–3. |
| gAMA |Four-byte PNG integer, standard45455 only. Other in-range values, including0, are unadmitted. |
| cHRM |Eight PNG integers, exact standard sRGB coordinates only. |
| sBIT |Three/four bytes matching RGB/RGBA, each1–8. Stored full-range samples are rendered. |
| pHYs |Two PNG integers and unit0/1; only equal positive axes. Rendering uses pixel dimensions, not physical DPI. |

Bad sizes, duplicates, order, out-of-PNG integer bounds and explicit field violations are
Invalid. Unsupported color or geometry values are Unadmitted without certifying broader
PNG validity. Every other chunk remains unadmitted, including tRNS, compressed profiles,
text/EXIF, animation and unknown ancillary/critical types. No profile/monitor color
management or arbitrary metadata compatibility is claimed. Untagged pixels retain the
existing display policy; supported tags do not prove end-to-end display calibration.

## Trial sequence and proof

Original631 compiles and fails on the first valid suggested-palette image because624
rejects the chunk.632adds the one private metadata validator/internal refusal details.
Its68completed cases precede a fixture error: ABCD and abCD filenames collide on Windows.
Diagnostic633 records the actual second outcome as ProviderUnavailable, with only the
uppercase filename present. This is fixed boundary refusal before metadata decoding;
it is not a decoder failure or an IdentityChanged observation.

634 changes only the second fixture's name, preserving the lowercase chunk bytes, and
passes111cases/394conditions. Root review then removes an unsupported claim that gAMA0
is syntactically invalid: the inspected recommendation does not expressly establish that
constraint.635 changes that classification/test expectation to Unadmitted and passes the
final111cases/394conditions. Original634 remains successful under its old expectation,
not final evidence for gamma-zero classification. All original failures remain retained.

Final635 includes71metadata cases/227conditions:17actual-file/native image cases preserve
exact RGB/alpha with individual and combined chunks, while54cases prove typed refusals
before native decoding. The affected parser also repeats624's40directly related cases,
yielding34actual image cases,69refusals,7checkpoint cancellations and1delivery fault.
Final actual native totals are41starts and119acquisitions/119releases. Cancellation and
provisional ownership expectations remain; native/internal memory bounds are not inferred.

Three independent one-expression controls compile and fail:636omits duplicate tracking,
637accepts unequal pixel density,638admits nonstandard gamma. Assertions detect the changed
outcomes at duplicate PLTE, nonsquare pHYs and gamma0 respectively. This is sensitivity
proof, not a mutation score or proof that native code itself cannot reject malformed input.

Readback639 binds4135pre-build source observations, eight clean builds,32DLL consumer pairs,
all raw results,493unchanged API files,946unchanged App613inputs and1787unchanged product
inputs; product diff0. Every child process exits. Independent read-only review640 confirms
635's517inputs, selected source/result claims and no mandatory correction. Controls636–638
and audit639are root-reviewed; the reviewer executes no builds/tests.

## Execution, limits and continuation

Exact arguments, timings/exits are in preview-png-metadata-stages-631 through638.json:

- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/run-preview-png-metadata-631.py <attempt>`
- Each builds `Proof.csproj -c Release` with its dedicated `EvidenceOutput`, `UseSharedCompilation=false` and `-nr:false`, then executes the resulting test DLL with recorded fixture/result paths.
- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/readback-preview-png-metadata-639.py`

Current source: D:/NeNeCommander/evidence/search-preview-20261203/preview-png-metadata-source-635.
App remains app-neutralport-source-613 under that evidence root. Outputs/fixtures remain
D:/NeNeCommander/outputs/search-preview-20261203. Research630 and classification635 preserve
the initial proposal and later correction. All unfinished536 sources and failures remain.

Next measure larger admitted images to choose practical default limits, then atomically
adopt the new parser/decoder in the experimental App. This unit supplies no benchmark,
window/physical-input proof, full product gate, general-PNG or final design acceptance.
Native-format-branch and in-loop cancellation limits from624 also remain. Canvas/IME,
accessibility/localization, final conformance/migration and ADR0097acceptance remain open.
Continue until hide Stop; no cleanup or new Preview acceptance is implied.
