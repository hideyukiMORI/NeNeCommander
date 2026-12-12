# Shared pane/picker preview and input — December 2, 2026

Issue536 and ADR0097 remain open/proposed. This is a standalone host experiment with
actual accepted Application/Domain DLLs and canonical604 AsyncWorkOwner, scripted
content/storage/launch and controlled serialized host entry. No product code changes.

## One content lane and fresh return

ContentSelection has distinct typed pane and picker cases. A pane request captures the
exact current focused visible entry from actual pane state; a picker request retains
its exact surface/view/candidate. Both enter the same PumpLane. Opening a picker revokes
pane authority under Replacing and invalidates its old request before any callback.
The live lane remains the same while old work drains and the latest picker request waits.
Ranking remains independent. No old pane payload can reattach to the picker.

Cancel/Submit and content-using ordinary action own quiescence inside the existing Pane
owner. Both lanes start Stop before either is awaited; final current-pane qualification
precedes actual CommanderSession dispatch. Ordinary pending actions use the same sole
Escape interrupt. Window Stop retains all outcomes and still finally drains actual
settings. Action completion alone is not preview admission: old lane and Pane ordinary/
interrupt ownership must finish without fault. RequestPanePreview then captures fresh
current focus and may create one new lifetime of the same pump. Merely hiding the picker
does not request preview; a preview can remain disabled without blocking later input.

Published pane content requires exact selected request/source, current pane snapshots/
active side and scope-free pane ownership. The request represents listed entry authority,
not fresh underlying file identity/content. A real provider boundary remains unimplemented.

## Failures found and corrections

Preparation94 partially changed a new isolated source before assigning PowerShell's reserved
Host variable. No build/run occurred; partial source94 and failure94 are retained.95 uses
a task-specific variable and completes preparation.

Original95/96 reproduce cancellation/disposal failure while retiring pane preview to open
the picker. The initial host replaces the newly stopped lane before its actual owner drains,
losing ownership of the original failure.97 rejects the transition immediately if Invalidate
stops the previously live lane, retaining that lane through window Stop. Both originals stay.

97 passes45cases/261case assertions+1guard.98 changes only registration and adds two retirement
reentry cases plus the existing actual palette/context routes;4cases/30case assertions+1guard
pass. Review102 finds no additional correction in that shared-lane scope. Three causal controls
99–101 detect lost ordinary await, replacement of the shared lane and missing final pane check.

Self-review then identifies an unacceptable conservative behavior: every ordinary intent
waits for preview, including cursor movement and Tab.104/105 reproduce both. There is no
existing public content-effect classifier; the isolated proposal explicitly admits only six
exact focus movement intents plus ActivateOtherPane, and only with actual public scopes clear.
They retire selected authority/request before callbacks, then call the unchanged canonical
CommanderSession action without waiting for the retired content worker. All other intents
retain conservative quiescence. No new key mapping or alternate reducer/command executor exists.

106 passes15directly affected cases but independent review finds a regression: after normal
Cancel/selected Open drains, moving focus without first restarting pane preview treats the old
successfully Stopped lane as a new fault and freezes the host.107/108 reproduce both paths.
109 captures whether the lane was live before retirement, invalidates only that live lane and
fails only if this retirement stops it. Existing IsIdle still requires old owners drained and
fault-free.19directly affected cases pass254case assertions+1guard. Final read-only review112
verifies the correction and finds no additional required change. All original failures remain.

The new movement proof includes seven intents across70serialized movements while one preview
worker remains held: each movement completes, only one active and latest pending content request
survive, and only the final exact focus starts after cleanup. Stop reentry, cancellation/disposal
failure, prior successful drain, callback-before-action order and foreign-scope refusal are tested.
This establishes ordering/bounded references, not elapsed UI latency or total process memory.

## Current proof and causal controls

Readback103 binds the seven95–101 executions, all32–33inputs each, accepted consumer DLLs and
unchanged helpers/owner. Readback113 binds eight104–111 executions,34–36inputs each, and reconstructs
source98's host exactly after removing only109's movement classification/dispatch seam. The other
source98 implementation files remain byte-identical. It maps41unchanged cases from97/98 plus
19affected cases109:60distinct cases/489case assertions and3runner guards across the selected runs,
not a fresh60-case run.106's movement result is superseded; original49 cases are not all rerun.

|Control|Deliberate defect|Intended assertion detected|
|---|---|---|
|99|Do not await ordinary action's preview drain|Ordinary action must wait for actual shared-preview cleanup|
|100|Replace live shared preview lane when opening picker|Picker takes authority on the same active content lane and retires pane preview once|
|101|Omit final left/right pane qualification after wait|Changed pane invalidates ordinary action after preview wait|
|110|Omit old-preview invalidation before pure movement|Old preview authority and callbacks retire before canonical pane movement|
|111|Omit actual scope-clear qualification for pure movement|Foreign command scope prevents scope-free movement fast path|

All15executable attempts build with0warnings/errors. Five controls exit1 at their exact planned
assertions; they are causal controls, not a mutation score. No broad product suite/full gate/CI
or new Preview distribution runs. Reviewer work was read-only and did not independently execute
the cases or verify logs.

## Exact commands and retained evidence

Permanent root: D:/NeNeCommander/evidence/search-design-20261202.
Generated root: D:/NeNeCommander/outputs/search-design-20261202/preview-selection-NN.

All invocations use pwsh -NoProfile -File
D:/NeNeCommander/evidence/search-design-20261202/run-preview-selection-72.ps1
with -Attempt NN -Source ROOT/SOURCE and -SelectedCase VALUE where listed.
ROOT is the permanent root above. Original reproductions and controls pass -ExpectedExit 1.

|Attempt|Source|SelectedCase|
|---|---|---|
|95|shared-preview-source-95|shared-pane-opening-cancel-fault|
|96|shared-preview-source-95|shared-pane-opening-disposal-fault|
|97|shared-preview-source-97|omitted,45registered cases|
|98|shared-preview-source-98|shared-opening-cancel-admission,shared-opening-disposal-admission,selection-real-palette-route,selection-real-context-route|
|99|shared-preview-control-99|shared-ordinary-action-return|
|100|shared-preview-control-100|shared-pane-picker-one-lane|
|101|shared-preview-control-101|shared-ordinary-stale|
|104|shared-preview-reproduction-104|shared-focus-with-blocked-preview|
|105|shared-preview-reproduction-104|shared-tab-with-blocked-preview|
|106|shared-preview-source-106|15names in stages-106.json|
|107|shared-preview-reproduction-107|shared-move-after-cancel-without-preview|
|108|shared-preview-reproduction-107|shared-move-after-open-without-preview|
|109|shared-preview-source-109|19names in stages-109.json|
|110|shared-preview-control-110|shared-movement-cancel-before-action|
|111|shared-preview-control-111|shared-movement-foreign-scope|

The exact comma-separated selectors106/109 and all expanded dotnet restore/build/run arguments,
timestamps and exits remain in stages-NN.json. Plans95/104, controls99–101/110–111, review102/112,
readbacks103/113 and every immutable source/log/output remain. Repository verification is
documentation links, diff check and normal commit hooks; no product/test/tooling delta.

## Remaining decisions and next work

The seven-intent distinction is proposed behavior requiring canonical Application ownership in
the eventual atomic migration; it is not an accepted new production classifier. Other ordinary
intents still conservatively wait. Private bookmark-navigation ownership, actual selection scope
migration and all production synchronous/native input paths remain unproved. Controlled entry
does not certify arbitrary concurrent callers.

Actual content reads, fresh handle/identity/change observations, strict encoding/image integrity,
native decoder allocation/lifetime, filesystem and App/settings-window integration, whole-process
bytes/latency, complete source policies and visual/IME/focus handoff remain open. The chosen
visible candidate may represent a directory; actual provider outcome/unsupported policy is still
separate. No thumbnail or synthetic payload is evidence of file-content safety.

Next reconcile source-specific text/retained/work limits with actual history path limits and the
complete ranking pipeline. Preserve this unfinished worktree and all original evidence/output;
no cleanup or publication approval is pending. Do not accept0097 or close536 from this host proof.
