# Native content through the unified selection host — December 3, 2026

Status: isolated Issue #536 experiment. Current source native-selection-source-262 connects
actual content and rendering to the single experimental Application SelectionSession. Product
sources and main9ba16ec remain unchanged; ADR-0097 remains proposed.

## Ownership and composition

The current249 Application owner, query/result objects, canonical actions and both-lane drain
remain. Payload holds one optional immutable content observation, pixel owner and prepared
renderer. The host adds its publication guard to that payload instead of replacing the native
presentation. Both the guard and renderer consult fresh Application authority; the existing
pump separately qualifies exact request generation. No former experimental SelectionHost is
reintroduced. The sole payload retirement detaches the actual Image before source disposal,
drops owned pixels/content and preserves every cleanup failure.

Seven reader/text/PNG/pixel/native/fixture files are byte-identical to191. ContentDriver changes
only its exact target projection to the Application PaneSelectionCandidate. PreparedRender
keeps the same premultiplied BGRA conversion and awaited SoftwareBitmapSource preparation;
its driver now tests the unified host's CurrentPreview. Source/result/ranking algorithms and
AsyncWorkOwner remain unchanged.433of434Application source files are unchanged from249; the
remaining file adds only experimental friend access for the isolated native test assembly.
That friend entry and all new APIs remain outside the product tree.

## Selected results and original failures

Fourteen native groups cover strict text and actual NotFound, authored PNG readback, mixed
text/image retirement, A/B/A coalescing, exact query receipts, canonical action after renderer
drain, pending Escape/focus, cached Stop before settings, fresh passive-pane rejection, observer
retirement, preparation/release failures, reentrant Stop, bounded query retirement and held
real-file cancellation. Actual files are newly authored fixtures under the dedicated D output
root. Provider actions and pane listings remain scripted.

-260 preparation records a nonfatal PowerShell variable interpolation mistake in runner
metadata; it is corrected before execution.260then preserves two test compile errors: a closed
record used as a constant pattern and an insufficient nullable guard.261changes only those.
-261builds cleanly and passes its first eight native groups/80conditions. Its later stale-source
case fails because the fixture calls Commander.NavigateAsync while selection is open: the
existing admission rule refuses the attempted update. This is a fixture failure, not evidence
that stale actual pane facts were accepted. The overall261result remains failed.
-262changes only the two external-update fixture sites to the existing Panes.NavigateAsync and
asserts the actual changed passive path. All implementation files and eight successful tests
are unchanged. The remaining six native groups pass41conditions plus one final guard. Previous
eight successes are reused rather than rerun.
-263uses262unchanged and passes the directly affected existing host24groups/151conditions under
its controlled context. One group contains12original Application-owner cases. The selected
aggregate is38groups/273conditions, with two suite guards included; it is not a passing261run.

Four final-source controls264–267build cleanly and fail exactly when pixel retirement, Image
source detachment, pump generation qualification or selected-action drain is omitted. These
are causal omission checks, not a mutation score. Native-read/preparation holds occur before
native read/SetBitmapAsync or after API completion, never inside a native call.

The eight reused native groups include three raw frames: authored image, black post-Stop frame,
and fresh A/B/A image. Exact and A/B/A raw hashes match; the full detached frame is black.
The failure writer did not persist frame dimensions, so the retained record does not claim an
exact capture extent. Positive dimensions and an exact authored center color were asserted in
the successful individual tests. The raw files and executed assertion source remain bound.

Root directly reviews final source, ownership transfer, cleanup/reentry and fixture changes.
No independent agent verdict is claimed. Original failures and all controls remain intact.

## Commands and evidence

Evidence: D:/NeNeCommander/evidence/search-preview-20261203.
Outputs: D:/NeNeCommander/outputs/search-preview-20261203.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-native-selection.ps1 -Attempt 260 -Source native-selection-source-260 -Mode all
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-native-selection.ps1 -Attempt 261 -Source native-selection-source-261 -Mode all
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-native-selection.ps1 -Attempt 262 -Source native-selection-source-262 -Mode native-stale,native-snapshot,native-faults,native-reentry,native-limit,native-read-cancel
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-native-selection.ps1 -Attempt 263 -Source native-selection-source-262 -Mode host
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-native-controls-268.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-native-selection-269.ps1
~~~

Stage files retain exact commands/times/exits.269binds8complete input sets/3800observations,
7clean builds,21accepted Domain/native dependency consumers and7experimental Application
consumer pairs. It verifies all434Application files, the7unchanged native-boundary files,
the exact two-site fixture change supporting reuse, four exact control omissions, three raw
frames, original product hashes/current product equality and zero owned live processes.
262records5native decoder starts/15unique wrapper acquisitions and completed releases; this
is that six-group run only, not a total inferred for the failed261process.

## Limits and next work

This is finite offscreen WinUI rendering through the unified experimental selection owner.
It does not accept product Presentation/App migration, ordinary pane preview, localized labels,
keyboard/IME/design, arbitrary provider-thread callbacks, public APIs or numerical defaults.
The existing observer entry is invoked after a deliberate outside-host pane update; this adds
no claim of actual gateway progress.263retains the separate real queued-settings coverage.

Reader identity is freshly observed at open, not certified against historical DirectoryEntry
identity. NTFS-only/no-follow/held-handle facts, full outer PNG validation and the narrow RGBA8
noninterlaced/no-ancillary subset retain their original limits. Extension dispatch is a fixture
choice. SoftwareBitmap copies, already returned pixel copies, native/GPU memory, release time,
allocation peaks/leaks and in-call cancellation are not newly proved. Release failures are
explicit diagnostic injections. Failing processes may exit without the final success cleanup
assertions; their absence now is only process inventory proof.

Next connect the original localized command projection to this same source owner and inspect
actual Presentation/App consumers for atomic migration. Ordinary pane preview/input/IME/design
and resource limits remain open. Keep536open,0097proposed and all unfinished D artifacts.
No product/full CI/Preview/publication/main integration or cleanup is claimed for this unit.
