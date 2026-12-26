# Synthetic WinUI pixel presentation — December 3, 2026

Status: isolated Issue536 / proposed ADR0097 experiment. No production renderer, style,
codec/default, selection route or resource policy is accepted. The invariant is one privately
owned RGBA payload and explicit consumer ownership; this unit investigates its rendering
boundary with authored pixels, without reopening a file or running the shared host.

## API facts and bounded question

Microsoft documents [WriteableBitmap.PixelBuffer](https://learn.microsoft.com/en-us/windows/windows-app-sdk/api/winrt/microsoft.ui.xaml.media.imaging.writeablebitmap.pixelbuffer?view=windows-app-sdk-1.8)
as direct writable storage and shows a BGRA copy through a stream. That example asks its
separate decoder for straight alpha. We do not infer the actual composition rule from that
sample: the experiment compares straight and premultiplied bytes in the installed runtime.
[Invalidate](https://learn.microsoft.com/en-us/windows/windows-app-sdk/api/winrt/microsoft.ui.xaml.media.imaging.writeablebitmap.invalidate?view=windows-app-sdk-1.8)
requests redraw; it does not establish a completed render or release of all native memory.

[SoftwareBitmap.CreateCopyFromBuffer](https://learn.microsoft.com/en-us/uwp/api/windows.graphics.imaging.softwarebitmap.createcopyfrombuffer?view=winrt-26100)
creates separate storage. [SoftwareBitmapSource.SetBitmapAsync](https://learn.microsoft.com/en-us/windows/windows-app-sdk/api/winrt/microsoft.ui.xaml.media.imaging.softwarebitmapsource.setbitmapasync?view=windows-app-sdk-1.8)
requires BGRA with premultiplied alpha and returns an asynchronous operation.
[Close / Dispose](https://learn.microsoft.com/en-us/windows/windows-app-sdk/api/winrt/microsoft.ui.xaml.media.imaging.softwarebitmapsource.close?view=windows-app-sdk-1.8)
provides an explicit source-lifetime boundary. These APIs remain experimental candidates;
no second product preview path is introduced by comparing them.

## Fixture, source and capture boundary

Current renderer-source85 copies nine implementation/configuration files byte-identically
from image-host64, including PixelLease, reader and PNG/native source. The original reader
and native decoder are compiled but not invoked here. A separate entry point uses only
synthetic RGBA. The project adds the already accepted Microsoft.WindowsAppSDK2.6.5 package,
self-contained x64 deployment and the existing application manifest. It adds no dependency
to the repository. Package/deployed hashes are bound, but no loaded-module trace was captured.

One offscreen, nonactivating XAML Window uses a160x32-DIP root. Ten authored swatches are
expanded into160x16 pixels,16pixels per swatch, so center samples are away from interpolation
edges. Cases include opaque red/blue/gray/white, alpha0/1/64/127/128/254/255, and nonzero RGB
under zero alpha. The RGBA owner is copied before RGBA-to-BGRA conversion. Premultiplication
uses rounded8-bit component*alpha/255. Expected center values are explicitly authored arrays.

Captures use [RenderAsync](https://learn.microsoft.com/en-us/windows/windows-app-sdk/api/winrt/microsoft.ui.xaml.media.imaging.rendertargetbitmap.renderasync?view=windows-app-sdk-1.8)
and [GetPixelsAsync](https://learn.microsoft.com/en-us/windows/windows-app-sdk/api/winrt/microsoft.ui.xaml.media.imaging.rendertargetbitmap.getpixelsasync?view=windows-app-sdk-1.8),
which returns BGRA bytes. The observed XamlRoot scale is1.25: the requested160x32 capture
has actual200x40pixels/32,000bytes. Sampling uses those returned dimensions. This is an
observed configuration, not a guarantee that requested dimensions equal physical pixels.
The final fixture explicitly checks its observed extent; other DPI/scaling remains unproved.

Capture follows UpdateLayout and a30ms fixture yield. RenderAsync is not exact frame
synchronization; this is finite visual-tree readback, not display-monitor capture, actual
user input, screenshot/design approval or a latency SLA. Every returned raw frame is kept.
No final styling or user files are involved.

## Observations and ownership

Current85 passes8,180conditions across eight captures. Eight thousand conditions check all
pixels in the final200x40 black frame; this count is not8,180 distinct behavioral cases.
The other180conditions cover buffer equality, ownership, samples and capture extents.
Earlier84's177conditions remain a limited reference, not additional acceptance counts.

| Input RGBA | Premultiplied BGRA | Actual over black | Actual over white |
| --- | --- | --- | --- |
|200,100,50,128 |25,50,100,128 |25,50,100,255 |152,177,227,255 |
|250,120,60,0 |0,0,0,0 |0,0,0,255 |255,255,255,255 |
|63,127,191,64 |48,32,16,64 |48,32,16,255 |239,223,207,255 |

The straight-buffer diagnostic preserves unscaled channels, including nonzero RGB at alpha0.
Over black it visibly contributes those invalid premultiplied channels. The premultiplied
candidate matches all authored centers over transparent/black/white within the declared
one-byte tolerance; current observed centers are exact. This supports the tested byte
representation, not all formats, gamma, monitor profiles, HDR or colorimetric accuracy.
The earlier PNG subset excludes ancillary color/gamma/profile chunks. Treating its numeric
RGBA as this display input is still a proposed color policy, not general PNG color support.

The experiment establishes separate ownership at specific completed-call boundaries:

- Clearing the upstream RGBA copy and original RGBA, then retiring PixelLease, leaves the
  WriteableBitmap PixelBuffer unchanged and renderable. The BGRA arrays passed to Write
  remain unchanged until its captures finish. Independence after changing those exact
  supplied BGRA arrays is not directly observed by this experiment.
- Creating SoftwareBitmap copies the array: changing that caller array leaves a complete
  CopyToBuffer readback equal to the original bytes.
- After SetBitmapAsync completes, overwriting the SoftwareBitmap with zeros and disposing
  it does not change this observed SoftwareBitmapSource rendering. Its entire transparent
  frame hash equals the premultiplied WriteableBitmap frame.
- The actual Image.Source is set to null before SoftwareBitmapSource.Dispose. Removing the
  child and rendering over black yields precisely background in all8,000 returned pixels.

These are observed independence and detachment facts. They do not prove internal GPU/native
free timing, zeroization, absence of leaks or whole-process bounds. WriteableBitmap instances
and diagnostic captures also exist in the fixture; dropping a product payload alone cannot
be described as reclaiming every consumer copy. Work queued inside SetBitmapAsync is not
covered by the earlier reader/native drain proof.

## Controls, original failures and source binding

Permanent root: D:/NeNeCommander/evidence/search-preview-20261203.
Generated root: D:/NeNeCommander/outputs/search-preview-20261203.

Commands:

- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-renderer.ps1 -Attempt 85 -Source renderer-source-85
- The same runner with -Attempt 86 -Source renderer-source-86, then corresponding87/88 arguments, builds three separate
  omission controls. Each normal build succeeds, then the run exits1 at the intended check.
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-renderer-91.ps1
  — passes seven12-input sets/84files, six clean builds,18accepted DLL consumers, all nine
  unchanged64files per source,29raw-frame readbacks and exact control-source differences.

The exact usable normal command is:

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-renderer.ps1 -Attempt 85 -Source renderer-source-85
```

Do not rerun a completed attempt: the runner refuses existing stage records.
Original stdout/stderr/stages/results and raw BGRA files remain immutable.

Control86 omits premultiplication and fails blue25 versus actual50 at the half-alpha swatch.
Control87 omits red/blue swapping and fails opaque-red blue0 versus255. Control88 omits the
explicit Source=null assignment and fails its ordering assertion before Dispose/child removal.
The latter proves the ordering guard detects omission; it is not a separate captured stale
frame or a native release test. Controls89/readback91 bind all differences and outcomes.

Original82 fails compilation because the underscore callback parameter is treated as an
assignment target;83 changes its name and builds.83 then fails the capture fixture after
child removal yields an empty image, and its earlier sample indexing used requested rather
than actual DPI-scaled width. Those83 sample colors are not acceptance.84 corrects extent/
sampling with constant color tiles and tolerates an empty detached capture.85 adds independent
SoftwareBitmap copy/overwrite evidence and a fully checked black replacement frame.
Readback90 fails only its StrictMode XML ItemGroup reference lookup;91 uses SelectNodes.
All original failures, scripts and source snapshots remain. No baseline result is rewritten.

Repository src/tests/eng/.github still match main9ba16ec. Repository verification is limited
to document links/diff and normal commit hooks. No product suite, full/deep CI or release
Preview is run for these documentation records.

## Next boundary and remaining limits

A single shared preview still needs to own asynchronous renderer preparation and retirement.
Before integration, qualify any completed SetBitmapAsync result against the current typed
selection/generation, dispose stale sources, and drain its actual task before Open/Stop/
settings. Do not treat a post-completion detach as cancellation of an in-flight native call.
Prove these boundaries through the existing owner/lane before choosing a product API.

Original native allocation, ancestor costs, source adapters, numeric preparation reuse,
SelectionSession/private bookmark migration, actual input/IME/design and atomic product
activation requirements remain.0097 stays proposed;536 stays open. All unfinished sources,
outputs and worktree remain; no cleanup/publication hold exists.

Independent read-only review93 matches84inputs/109bound artifacts/29frames and the sample/black-pixel counts. It corrects the original overbroad WriteableBitmap caller-array wording to the actually changed upstream RGBA arrays. No experiment is rerun; no other important false acceptance is reported.
