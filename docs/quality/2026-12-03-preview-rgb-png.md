# RGB PNG preview proof — December 3, 2026

Issue536 / proposed ADR0097. Isolated port624 adds eight-bit RGB PNG to the existing
RGBA PNG path. This is a narrow format increment, not general PNG support or final defaults.
App613 and all1787product inputs remain unchanged; no window/product migration is claimed.

## One route and exact scope

The existing held reader, fixed Windows PNG decoder and provisional PreviewImageLease
remain the only content route. The parser admits color types2/6 at eight bits, no interlace,
and only IHDR/IDAT/IEND. tRNS, palettes, metadata, animation, grayscale and16-bit remain
unadmitted. Unadmitted does not certify that every rejected byte value is valid broader PNG.

PNG RGB uses three samples; RGBA uses four, as defined by the
[PNG recommendation](https://www.w3.org/TR/2025/REC-png-3-20250624/#11IHDR).
PngShape now retains that validated byte width and uses it for scanline size/filter checks.
The fixed native decoder must report matching dimensions and either RGB/BGR24 for RGB
or RGBA/BGRA32 for RGBA, consistent with
[WIC native formats](https://learn.microsoft.com/en-us/windows/win32/wic/-wic-codec-native-pixel-formats).
GUIDs are bound to the installed26100SDK header in research622.

For N pixels, the existing validated policy limits N to Int32.MaxValue/4. RGB CopyPixels
receives stride3W and length3N into one4N array; RGBA receives4W/4N. RGB expands backward
inside that same array, loading all components before writing and setting alpha255.
RGBA retains straight alpha. A format-width mismatch remains a typed native mismatch.
No converter, codec dependency, second file read or externally resolved metadata is added.

## Selected proof

Original623 compiles cleanly and fails its first1x1RGB expectation because the unchanged
599implementation returns ImageUnadmitted.624 changes only PngBoundary/ImageCandidate;
the full test Program is byte-identical. Final624 passes40cases/167conditions:

- Seventeen actual-file/native image cases cover1x1/2x1RGB, odd-width3x2 and1367x2RGB
  for all five filters, and all five corresponding3x2RGBA filters.1367RGB crosses the
  parser's4096-byte scratch boundary. Independent expected bytes verify channels and alpha.
- Fifteen refusals cover RGB raw truncation/overflow, row filter, CRC, compressed trailing
  and checksum truncation, tRNS, six excluded color values,16-bit and interlace. All remain
  typed before native decoding. This is not a conformance claim for excluded formats.
- Seven native checkpoint cancellations and one post-decode delivery fault preserve
  cancellation/original exception identity and resource ownership. The final aggregate
  records24native starts and68actual wrapper acquisitions/68releases. Successful image
  cases also prove observed file handles close and the published lease retires.

Two single-line control copies compile and fail exact pixel assertions.625 uses forward
expansion, failing2x1after1x1passes.626 writes alpha0, failing1x1. These are targeted
sensitivity controls, not a mutation score. All original/control sources and failures remain.

Readback627 verifies2064pre-build input observations across four516-file sources, four
clean builds,16producer/consumer DLL pairs,493unchanged API files,946unchanged App613inputs
and1787unchanged product inputs. Product diff is0. Execution timestamps and retained
binaries bind each process to its actual consumer; all child processes exited.

Independent read-only review628 confirms624's arithmetic, capacity, overlap/alpha and
ownership, both516-input manifests and final40/167result with no mandatory correction.
Controls625/626 and audit627 are root-reviewed; the reviewer did not execute tests.

## Commands, limits and continuation

Exact arguments/timing/exits remain in preview-rgb-stages-623/624/625/626.json. Commands:

- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/run-preview-rgb-623.py <623|624|625|626>`
- Each invokes `dotnet build Proof.csproj -c Release -p:EvidenceOutput=<dedicated D output> -p:UseSharedCompilation=false -nr:false`, then the resulting test DLL with its recorded result/fixture paths.
- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/readback-preview-rgb-627.py`

Current connected source is D:/NeNeCommander/evidence/search-preview-20261203/preview-rgb-source-624.
Current App remains app-neutralport-source-613 under that evidence root. Generated outputs
and fixtures stay under D:/NeNeCommander/outputs/search-preview-20261203.

The result records do not expose the native format GUID, so exact pixels prove the observed
branch, not separate execution of every RGB/BGR native return. Checkpoint cancellation does
not establish interruption during native calls or activation inside the expansion loop.
Wrapper retirement is not a native/GPU/heap bound. No window, performance, full product gate,
coverage, unrelated regression or mutation score runs. No broader old proof is re-claimed
for changed parser/native code; unchanged reader/API/host evidence remains in its own scope.

Next settle practical ancillary-chunk admission and image defaults before adopting the
new native code in the experimental App. Canvas/physical input/IME, accessibility,
localization, final conformance/migration and ADR0097acceptance remain open. Continuous work
remains active until hide Stop.536is unfinished; preserve all sources, fixtures and failures.
