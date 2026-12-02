# Ordinary pane and picker preview through one lane — December 3, 2026

Status: isolated Issue #536 experiment, source pane-selection-source-299. Product main9ba16ec
is unchanged and ADR-0097 remains proposed. This restores the earlier109 pane/picker behavior
through the unified Application selection owner; its former independent SelectionHost is absent.

## Invariant and mechanism

One existing content PumpLane owns ordinary pane content and picker content. Opening the
Application picker revokes ordinary authority before retiring its current payload; the live
lane is reused while any previous reader/renderer finishes. Ranking may progress separately,
and only the latest content request remains pending. Returning to ordinary preview creates a
replacement lane only when the stopped prior owner has fully drained without a fault.

A new immutable PanePreviewReceipt records the exact CommanderSession, both pane snapshots,
active side and focused original DirectoryEntry. The coordinator captures/qualifies this
observation through its existing scope ownership predicate. This receipt is not another
selection scope or an action token. The same Application SelectionSession still exclusively
owns palette, menu, picker, pending, cancelling and stopped states. Fresh receipt validation
and the existing pump generation guard both precede actual content publication.

A receipt can again describe an unchanged pane after a scope opens and closes. It is not a
monotonic revocation token; the host retires the old request at the scope transition, and the
separate pump generation prevents the old worker from publishing. Pure current-state validity
must not be described as an independent history of every transition.

The prototype classifies only the seven existing scope-free focus/pane-switch intents as
not consuming file content. They invalidate old preview without waiting for an unresponsive
reader/renderer. Other ordinary commands retain the existing pane AsyncWorkOwner, drain both
lanes, then qualify the captured pane/settings/scope identities immediately before canonical
CommanderSession dispatch. Changed focus cannot retarget a staged Open. Escape marks this
staged work cancelled and forwards through the original coordinator; admission remains
occupied until actual drain. Immutable settings values and editor/scope states are compared;
fresh persistence wrappers alone do not invalidate the staged command.

ContentSelection now has pane/picker variants sharing the exact typed candidate projection.
One ordinary content request allocates a one-item source, not the whole visible-item ranking
projection. Native reader, strict decoder/PNG subset, pixel ownership, renderer, pump algorithm,
AsyncWorkOwner and ranking/preparation implementations are unchanged.

## Selected verification

Run299 passes12 new groups/123conditions. A real held file-read result and a real completed or
not-yet-started renderer preparation are held only at explicit test seams. Cases cover:

- Actual ordinary PNG rendering and detachment, exact current entry and closed Application scope.
- Responsive focus movement and Tab while content remains held; A/B/A latest-request coalescing.
- Pane-to-picker shared lane, independent ranking progress, stale pane result refusal, and
  quiescent return to ordinary preview.
- Ordinary Open after actual renderer drain, changed-focus refusal, and pending Escape.
- Fresh passive-pane invalidation at the observer boundary, even when its supplied snapshot is old.
- Reentrant Open/preview/Stop during retirement, concrete release failure retention, and no
  replacement of a faulted owner.
- Modal settings exclusion/ordinary Escape, foreign Commander receipt refusal, and cached Stop
  with one settings finalization after renderer drain.

The changed common authority/retirement paths directly affect the existing host, localized
projection and native picker connection. The same299 binary passes24host groups/151conditions
in300,10localized groups/412conditions in301, and14native groups/122conditions in302. Selected
total:60groups/808conditions, including four final suite guards. The host's prior-owner group
contains12 original Application cases; no all-product regression or full CI is implied.

Five separate final-source controls303–307 each change exactly one guarded boundary and fail
at the intended assertion after a clean build: replacing the active lane, omitting receipt
identity, omitting final ordinary snapshot qualification, skipping ordinary drain, and omitting
retirement when opening the picker. They are causal omission controls, not a mutation score.
Failed control processes do not claim the successful final cleanup assertions.

The two successful native runs start28decoders and record84unique wrapper acquisitions and84
completed releases. Five retained200x40 raw frames bind the ordinary image, picker image and
fresh A/B/A image to identical bytes; both detached frames are entirely opaque black. These
counts concern tracked wrappers and copied frame data, not native internal/GPU allocation.

Root directly reviews the new receipt, shared content projection, Open/reconcile/movement/
ordinary/Stop changes and exact controls. No independent agent verdict is claimed for this unit.
No new implementation or fixture failure occurred in the executed positive runs. Tool-call
construction errors occurred before preparation/document-write execution; corrected calls
created each artifact once. All earlier experimental failure records remain unchanged.

## Commands and evidence

Permanent source/evidence root: D:/NeNeCommander/evidence/search-preview-20261203.
Generated output root: D:/NeNeCommander/outputs/search-preview-20261203.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/prepare-pane-selection-299.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-localized-selection.ps1 -Attempt 299 -Source pane-selection-source-299 -Mode pane-image,pane-move,pane-picker,pane-open,pane-stale-action,pane-escape,pane-snapshot,pane-reentry,pane-fault,pane-modal,pane-receipt,pane-stop
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-localized-built.ps1 -BuildAttempt 299 -Attempt 300 -Source pane-selection-source-299 -Mode host
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-localized-built.ps1 -BuildAttempt 299 -Attempt 301 -Source pane-selection-source-299 -Mode localized
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-localized-built.ps1 -BuildAttempt 299 -Attempt 302 -Source pane-selection-source-299 -Mode native-text,native-image,native-mixed,native-aba,native-query,native-submit,native-escape,native-stop,native-stale,native-snapshot,native-faults,native-reentry,native-limit,native-read-cancel
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-pane-controls-308.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-pane-selection-309.ps1
~~~

The separately authored PaneChecks.cs is frozen in299's complete input manifest. Preparation299
does not alone regenerate that test file. Stage records retain exact arguments/start/end/exits.
309 binds9input observationsets/5,733files,6clean builds,24accepted dependency consumers,
12experimental Application pairs,6Presentation pairs and all5frames.433of434existing Application
files remain exact277; CommanderSession changes and PanePreviewReceipt is added.155Presentation
files remain exact. Seven total source-file differences from277 include two newly added files.
All source observations remain unchanged, product inputs matchmain9ba16ec, and no owned process
remains.

## Limits and next work

This is an isolated host with explicit RequestPanePreview calls and the supplied observer-entry
seam. It does not yet insert that host into actual CommanderWindow, automate focus-triggered
preview, or prove real new picker input/IME/view/close behavior. Ordinary provider actions remain
scripted. The real content paths read only newly authored D-side fixtures.

Existing fresh-open identity, NTFS-only/no-follow, narrow PNG subset, copied-input, native memory,
path-depth cost and in-call cancellation limits remain. Numeric/format/dispatch defaults,
Application APIs, resource bounds and visual design remain proposed. No product activation,
release Preview, full gate or cleanup eligibility is established.

Next remove Fixture coupling from the isolated UnifiedHost and compose it with the actual
Commander's existing pane AsyncWorkOwner and rendering/close callbacks. Do not create a second
pane owner or retain a separate picker authority. Actual App290/294 consumer proof remains
separate until this connection is exercised. Preserve original startup-seam limits and all
unfinished D sources, outputs and original failures. Issue536 stays open; ADR0097 stays proposed.
