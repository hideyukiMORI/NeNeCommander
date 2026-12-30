# Preview retirement at snapshot rendering boundaries — December 3, 2026

Status: isolated Issue #536 experiment; ADR-0097 remains proposed. The invariant is that
a host render boundary reconciles the current selection owner before exposing further
content. An obsolete displayed source is explicitly detached and retired through its
existing content lane. A getter returning null alone does not retire Image.Source.

## Current mechanism

The actual CommanderWindow has command-start/completion RenderSession calls, direct
OperationProgressed/RenderPanes, and queued SettingsProgressed/RenderSession. There is no
universal snapshot-changed observer. SnapshotRenderBridge models these entry shapes in the
isolated experiment; it is not compiled into CommanderWindow. Supplied notification values
may be old. Qualification always reads the actual CommanderSession.Current on the serialized
UI context. The bridge suppresses render callbacks after the host enters Stopped.

Current render-host-source-118 adds ReconcileCurrentSnapshot to the existing SelectionHost.
It shares the existing preview qualification expression, invalidates captured surfaces by
current public scopes and exact left/right/active ownership, and does not use the temporary
Replacing phase itself as a source-invalidity test. Unchanged authority survives repeated
session, pane and settings notifications without another preparation or source attachment.

Before cleanup callbacks it closes selection admission and clears selected/surface/view
authority. The same preview lane invalidates its current/pending requests, detaches the
actual Image.Source and retires renderer/pixels. A stale picker has no ranking client, so
its existing ranking lane starts its cached terminal StopAsync. The actual owner continues
to block reopening until drain; its fault is retained and prevents successful replacement.
Final Stop still observes that same task/fault. No detached ranking worker or second owner
is introduced.

Reconciliation preserves reentrant Stop and records cleanup failure through existing lane
faults. TryOpen, Replace and OfferRanking additionally recheck current state and their own
surface after retirement callbacks. They cannot return a stale replacement admitted before
a callback changed the real pane. A fresh picker can open after the retired owner drains.

## Focused evidence and original failures

- 112 adds a render-boundary/getter-only seam to106 and reproduces an actual source left
  attached after real MoveNext. 113's preparation rewrite missed mixed line endings, leaving
  its source exactly equal to112; its run repeats that failure. Both clean builds and failed
  results remain. 114 implements reconciliation and passes that one case/12conditions.
- 115 passes12new snapshot cases plus14existing renderer cases,26/253. Additional116 changes
  tests only and demonstrates that a same-state notification during Replace incorrectly
  cancels the replacement. 117 removes phase dependence; that case passes, then a real pane
  change inside retirement demonstrates the missing post-callback admission check.
- Final118 passes16snapshot plus14renderer cases:30cases/291conditions, including one final
  decoder-wrapper guard.36actual PNG decoder starts acquire/release108wrappers;36prepared
  renderer sources are each observed closed once after detachment. These counters do not
  cover all WinUI/GPU resources or establish native release time/leak absence.
- Because the final guards change opening/ranking/replacement behavior,126 reruns the
  directly affected14text and15image content-host cases:29cases/235conditions,80native
  starts/240wrapper acquisitions/releases. Its only source difference from118 is an entry
  branch that runs this suite without starting the later WinUI application; reversing that
  entry reconstructs118 exactly. Successful118 renderer proof is reused, not repeated.
  Together the final implementation has59selected cases/526conditions.
- Four omission controls119–122 build cleanly and fail their intended boundary: skipping
  RenderSession reconciliation leaves the image; replacing terminal ranking stop with
  invalidation leaves the ranking owner live and blocks reopening until the10second fixture
  watchdog; omitting pre-cleanup admission closure permits reentry; omitting the post-callback
  stopped guard revives a stopped phase. These are finite causal controls, not a mutation score.

The cases include changed active focus, a changed passive pane owner, a public settings
scope with identical pane references, stale operation/session notification values, queued
settings delivery, unchanged notifications, picker/ranking retirement, held completed native
preparation, reentrant request/Stop, two exact cleanup failures and notifications after Stop.
Three replacement-entry cases perform a real synchronous pane movement during cleanup and
require rejection followed by a genuinely usable fresh picker after owner drain.

The inherited126 stdout scope text saying unchanged host/reader19 is historical and stale.
The final manifests and this document establish the changed host and reader64 composition;
numerical case/guard counts are read from the individual records and final summary.

## Verification commands and bindings

Permanent root: D:/NeNeCommander/evidence/search-preview-20261203.
Generated output: D:/NeNeCommander/outputs/search-preview-20261203.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 112 -Source render-host-source-112 -Mode case:snapshot-pane-movement-detaches
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 114 -Source render-host-source-114 -Mode case:snapshot-pane-movement-detaches
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 115 -Source render-host-source-115 -Mode control
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 116 -Source render-host-source-116 -Mode case:snapshot-replacement-reentry
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 117 -Source render-host-source-117 -Mode control
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 118 -Source render-host-source-118 -Mode control
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-render-host.ps1 -Attempt 126 -Source render-host-source-126 -Mode retained
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-snapshot-125.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-snapshot-127.ps1
~~~

113 uses the112 command with matching113source/attempt.119–122 use the same runner,
matching source/attempt and case names recorded in snapshot-control-plan123. Mode control
selects renderer cases; a successful current candidate using that mode is not a negative
control. The runner refuses overwriting completed attempts. Preparation124's overly broad
replacement-count guard and initial readback127 here-string preparation failure are recorded;
neither changed the final implementation or its successful results.

Readbacks125/127 bind12sets/588inputs,12clean builds,36accepted DLL consumers and6raw-frame
readbacks. All46unmodified106files match in each of the first11sets;126 is identical to118
apart from its exactly reversible entry branch. The six frames from115/118 match original106
hashes (authored image, detached black frame, fresh A/B/A). Those are offscreen visual-tree
readbacks at125% DPI, not display/input synchronization. No owned renderer process remained
at readback. Product src/tests/eng/.github remain unchanged from main9ba16ec.

Independent read-only review128 confirms the three corrections and finds no additional
required correction. It explicitly requires the integration limit below. Repository
verification is document links/diff and normal commit hooks; no product full gate, CI,
release Preview, publication or cleanup is claimed by this unit.

## Integration limits and next boundary

The bridge's HandleAsync calls the actual application but does not reproduce CommanderWindow's
_paneWork admission. Operation/settings notifications here are manually delivered using the
real snapshot types; this does not establish their real end-to-end emission in an arbitrary
asynchronous command or its interaction with Stop. Host-owned selected/ordinary/Stop behavior
remains supported by the existing renderer cases, separately from this external bridge.

A mutation that never reaches any render/notification boundary is not automatically observed.
The next unit must compose reconciliation with the existing host command owner and actual
progress/settings callbacks, preserving the single action admission and owned terminal task.
Do not introduce a universal polling observer or independent command route to cover this gap.

Other numeric/preparation/source-adapter/private-bookmark/SelectionSession migration work,
native/GPU resource limits and actual input/IME/design remain open. This evidence accepts no
product format/API/default and does not close536 or accept0097. All unfinished D worktrees,
sources, outputs and original failures remain; there is no cleanup/publication hold.