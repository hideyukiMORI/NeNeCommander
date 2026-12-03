# Shared preview renderer ownership — December 3, 2026

Status: isolated Issue536 / proposed ADR0097 experiment. No product renderer/API, format,
resource policy, UI design or search activation is accepted. The invariant is one content
lane owning actual preparation through terminal completion, then qualifying the exact
current typed selection before attachment. Retirement clears visible authority and attempts
all independently owned resources even when one cleanup fails.

## Composition and ownership

Current render-host-source106 compiles the actual accepted Application/Domain/Infrastructure
binaries and copies42original image-host64 files unchanged. The actual bounded reader,
strict PNG subset, private pixel owner, ContentDriver, SelectionHost and existing text/image
checks are among those unchanged files. Three original files change: the project adds the
already accepted WinUI package/application manifest and a new entry point; PumpLane adds
presentation ownership/publication; LifetimeSupport changes only the experiment wait helper.
Three extra files supply the manifest, renderer adapter and renderer fixture. This remains
outside repository src/tests/eng/.github; all48source inputs are bound per attempt.

The driver awaits the existing real local reader and holds its returned Payload while
preparing a SoftwareBitmapSource. A consumer copy is converted from RGBA to rounded
premultiplied BGRA. SoftwareBitmap.CreateCopyFromBuffer owns the upload input; the original
managed copies are cleared before the awaited SetBitmapAsync. Its using scope closes only
after the call completes. Earlier [synthetic renderer proof](2026-12-03-search-image-renderer.md)
provides the separate completed-call copy observations and official API references.

Payload gains one optional presentation capability, without another worker or publication
loop. PumpLane registers the returned Payload as its owned publication before invoking the
synchronous presentation callback. The callback reads the existing Host.PublishedPreview
qualification and sets actual Image.Source only if that exact Payload remains current.
A rejected attachment is retired. This checks both lane generation and current host/source
state; path equality alone grants no authority. The serialized UI context is checked.

Retirement first removes the lane publication and clears Payload's content/presentation
fields. The presentation clears Image.Source when it owns that source, then closes it.
Payload independently attempts image-pixel retirement and its cleanup callback, preserving
all errors. Failure while preparing retires the source and original Payload. A callback may
reenter Stop or replace the selection because ownership exists before attachment; it cannot
leave an unregistered visible source. Already copied consumer buffers and native/internal
resource release times remain outside PixelLease retirement guarantees.

## Focused observations

Current106 passes14renderer cases/138conditions, including one final native-wrapper balance
guard. There are18actual PNG decoder starts and54completed wrapper acquisitions/releases.
These are decoder-wrapper counters, not a count or release proof for all WinUI/GPU objects.
Eighteen prepared sources are individually observed closed once; the final authority case,
preparation failure, stale results and accepted attachments all use actual native sources.

- A real authored16x16 PNG passes the held-handle reader, strict decoder, private RGBA owner
  and awaited renderer. Its center over black is BGRA25,50,100,255 for RGBA200,100,50,128.
  After Stop the entire200x40 frame is black. A fresh A/B/A result has the same full-frame hash.
- Image-to-text change synchronously detaches the old image. Both continue through the same
  content lane. Repeated A/B/A retains only one active preparation and one latest request;
  stale completed sources never attach and their original pixels are retired.
- Pure pane movement proceeds while preparation is held. Selected Open waits, then uses the
  exact original typed target after retirement; returning to the pane creates a new source.
  Ordinary Open plus Escape waits for retirement and performs no launch.
- Stop keeps the same terminal task. Actual settings writing starts only after preparation
  and source/payload retirement; close waits for that settings completion.
- A deliberate outside-host pane change before attachment leaves lane generation unchanged,
  but the final existing host qualification rejects the stale source.
- Failure after actual preparation, two independent cleanup failures, reentrant Stop/replace
  during publication, and an exception after assigning Image.Source preserve retirement and
  the exact errors. Cleanup-failure injection occurs after the actual source Dispose; this
  does not demonstrate a native Dispose failure or recovery from every native error.

One hold is before SetBitmapAsync; another is after its actual completion and input closure.
Cancellation deliberately does not bypass those fixture holds. The existing task remains
owned, but no pause occurs inside the native call, and no actual in-call cancellation or
interruption guarantee is inferred. The selected/ordinary action and settings ports remain
scripted while the reader, decoder, UI dispatcher and renderer are real.

The three current raw frames are RenderTargetBitmap visual-tree readbacks from an offscreen,
nonactivating window. Captures follow UpdateLayout and a30ms fixture yield. Actual DPI is125%
and extent200x40/32,000bytes; this is not display capture, exact frame synchronization, real
keyboard/IME input, design approval or proof at other scaling settings.

## Original failures, correction and controls

Attempt96 builds cleanly and completes the29directly affected content checks:14text cases/
81conditions and15image cases/153conditions plus one final guard,235total. Its later actual
UI portion times out at45seconds. The exact owned PID38524 and executable were checked before
termination; timeout96 retains that record. No renderer acceptance comes from96. The exact
cause was not established by a single-variable reproduction.

97 changes the fixture Until helper to await1ms on the actual UI dispatcher, preserving
Task.Yield on ControlledContext and adding a10second diagnostic watchdog. It adds four
renderer diagnostics and passes13renderer cases/130conditions. The earlier text/image result
is reused on identical affected reader/host/Payload inputs, not rerun merely for the UI
fixture change. Inherited96 stdout descriptions of an unchanged host are stale summary text:
the bound inputs and this document establish the new Payload/Publish behavior.

Independent review finds that one added Console.WriteLine runs before failure cleanup. A
throwing diagnostic writer can skip pixel/Payload retirement and replace the original
failure.105 adds that exact case without changing97 implementation, builds, and fails the
expected retirement assertion.106 removes all four diagnostic insertions, returning the
support file exactly to96, and passes all14renderer cases/138conditions. The final review
confirms the original exception identity and completed cleanup with no additional required
correction. Original96 timeout and105 failure remain immutable evidence.

Five earlier omission controls98–102 build cleanly and fail their intended assertions:
current-host qualification, awaited post-call delivery, explicit Image.Source detachment,
pixel retirement, and continued cleanup after presentation failure. Those guards/cleanup
operations remain unchanged in106; only the intervening diagnostics are removed and the
new case is added. The controls are reused with that explicit source mapping; they are not
a new mutation score or all14cases failing independently.

## Commands and immutable bindings

Permanent root: D:/NeNeCommander/evidence/search-preview-20261203.
Generated root: D:/NeNeCommander/outputs/search-preview-20261203.

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 96 -Source render-host-source-96
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 97 -Source render-host-source-97 -Mode control
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 105 -Source render-host-source-105 -Mode case:render-diagnostic-writer-failure-retirement
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 106 -Source render-host-source-106 -Mode control
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-render-host-104.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-render-host-107.ps1
```

The same runner executes98–102 with matching source/attempt and -Mode control; exact mutations
are recorded in control-plan103. Existing attempt records cannot be overwritten by the runner.
Mode control skips the retained29case suite; it does not mean that106is a negative control.

Readbacks104/107 and review108 bind nine48-input sets/432files, nine clean builds,27accepted
DLL consumers and16raw-frame readbacks. All42unchanged64files are compared in all nine sets.
The two readbacks bind120prior plus34new artifact entries, including their linkage record;
these are artifact entries, not154independent behaviors. Source/deployed binary hashes are
not a loaded-module trace. No owned renderer process remains alive at the readback.

Repository verification is document links/diff and normal commit hooks. No product suite,
full/deep CI or release Preview is run for these document records. Original success/failure
results, generated outputs and every source snapshot remain available.

## Next boundary and remaining limits

The final gate rejects a source invalidated before attachment. Once an image has already
been attached, an outside-host Commander snapshot change is not yet wired to automatic
source detachment. A getter becoming null does not erase Image.Source. The next unit must
connect the canonical snapshot notification/host invalidation path and prove its ordering,
including reentry and disposal faults, without adding another selection/action mechanism.

The narrow PNG/color/identity limits remain. Native/GPU memory, actual release timing, leaks,
path ancestry costs, source adapters, numeric/preparation reuse, SelectionSession/private
bookmark migration and actual input/IME/design remain prerequisites.0097 stays proposed and
536 stays open. All unfinished worktrees/sources/output stay; no cleanup/publication hold.