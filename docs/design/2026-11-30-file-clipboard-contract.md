# File clipboard boundary proposal — November 30, 2026

Status: investigation proposal, not an accepted ADR or visual handoff.
Issue: [#561](https://github.com/hideyukiMORI/NeNeCommander/issues/561).
Resumed December 8 after #560's directory-merge contract was integrated on main.
No production implementation, Explorer compatibility or new authorization is claimed.

## Invariant and existing owners

Clipboard data exchanges a bounded offer of path identities and a Copy/Move preference.
It cannot authorize overwrite, establish copied content or authorize source removal.
All filesystem effects still use FileOperationGateway, its current provider routing,
verification, conflict continuation and selective deletion. A copied path string is
not a file-handle identity or evidence that an object has remained unchanged.

KeyboardIntentMapper should add the three file-list intents while leaving native
text editing and IME contexts intact. CommanderSession keeps admission and scope
precedence. DualPaneSession remains the only file-operation lifetime owner; it
captures the active listed destination before an asynchronous clipboard acquisition.
F5/F6 retain their passive-pane destination. No UI handler constructs transfer policy.

A new platform clipboard port needs an ADR before production code. Its proposed
responsibility is publication, bounded acquisition, exact-offer notification and
release. It owns native formats/apartments/media, never file effects. The application
owns the request, any informational cut state and the decision whether a completed
outcome qualifies for an advisory notification. Platform callbacks cannot invoke
DeleteRequest, a provider delete method, or a separate mutation engine.

## Capture and cancellation

| Event | Proposed requirement |
| --- | --- |
| Copy/Cut from a file list | Capture the exact currently visible selected batch, or focus fallback, once. Publication changes no source file. |
| Paste begins | Capture the active side, its exact current listed pane and destination before awaiting acquisition. |
| Acquisition still running | One admitted operation owner blocks competing file commands; Escape cancels that exact attempt. No source or destination is recaptured after the await. |
| Late completion after cancellation/shutdown | Release the exact acquired offer and ignore it. Never start the gateway or redirect it to a newer active folder. |
| Valid acquisition | Parse every raw path once with FileSystemPath.Parse and reject the whole offer if any entry is invalid or duplicate by FileSystemPathIdentityComparer. Then create the existing CopyRequest or MoveRequest. |
| Conflict pause/resume | Keep the same offer association and existing exact OperationAwaitingConflict ownership across all continuations. No clipboard reread or automatic new batch. |
| Clipboard replaced elsewhere | Existing admitted transfer keeps its captured request. Any informational publication state may retire; it cannot clear or overwrite the newer foreign clipboard. |
| Stopping | Close admission, cancel admitted acquisition/transfer work, observe late results and drain native leases through one owner. Do not abandon COM objects on an arbitrary thread. |

The exact representation of the acquisition activity and retained offer must be chosen
with the ADR. A second modal or a parallel transfer coordinator is not implied by this
table. A reusable async scheduler is not part of the proposal.

## Wire format findings

The memory-only diagnostic establishes candidate bounds and codec behavior, described
in the [quality record](../quality/2026-11-30-file-clipboard.md). The bounds are not yet
an approved product limit. Prefer a canonical20-byte Unicode DROPFILES header for
export. Import must bound the full returned allocation before copying or scanning;
terminate the list at its double-null, and preserve UTF-16 code units rather than
silently replacing undecodable text. Allocation padding is not another filename.
ANSI, virtual file content, text paths and arbitrary format conversion are outside
this initial proposed importer. Capabilities remain provider decisions in the gateway.

Historical proposal (superseded by [ADR-0105](../adr/0105-explorer-copy-preference.md) for value 5). Absent Preferred DropEffect would mean Copy. Only an exact Copy or Move value would
select the corresponding request; ambiguous bit sets and Link are refused. A requested
Move is an intent, not evidence that anything was copied or deleted.

## Outcome is different from completion notification

The current gateway can return Succeeded after explicit Skip. In #560, a selective
directory Move may also finish with SourcePartiallyDeleted while the requested root
and skipped entries remain. This is intentional behavior, not a gateway failure.
Therefore a successful completion enum, progress count, Copied effect or arbitrary
child receipt alone cannot mean the complete clipboard offer was moved.

| Actual gateway outcome | Proposed external reporting boundary |
| --- | --- |
| All Copy sources fully handled, no skips/uncertainty | May report Copy for the exact acquired offer after validating the complete outcome. |
| Every original Move root has its matching AtomicallyMoved or SourceDeleted effect, no skips/uncertainty | May consider an optimized-move completion sequence for that exact offer. Never request source-side deletion. |
| Partial source removal, skipped descendant/root, cancellation or failure | Preserve all gateway effects in the UI. Do not report whole-offer Move success or synthesize a reduced offer as if it were the original. |
| Notification rejected or source disconnected after successful transfer | Retain the actual transfer success and report notification failure separately. Do not repeat the transfer or delete any source as compensation. |
| Callback on our exported object | Treat it as untrusted advisory data for that exact publication. It never proves a VerifiedCopyReceipt or authorizes deletion. |
| Stale callback from an earlier publication | It cannot change a newer cut marker, clear a newer clipboard or affect current file operations. |

Qualification must compare the complete original source set with source-qualified
terminal effects, not counts or a differently cased display string. Child effects,
provider uncertainty and NotTransferred must remain visible. This is a proposed
notification predicate; no new destructive permission is introduced.

The Microsoft [Shell scenarios](https://learn.microsoft.com/en-us/windows/win32/shell/datascenarios)
and [communication formats](https://learn.microsoft.com/en-us/windows/win32/shell/clipboard)
distinguish target-owned moves from source-deletion requests. An OLE candidate would
signal target-owned completion without PerformedDropEffect=Move; exact ordering,
failed callbacks, concurrent consumers and Explorer behavior require controlled proof.
No generic Move completion helper is selected merely from its name.

## Transport and lifetime decision still required

The OLE candidate exposes explicit Shell formats and an exact acquired IDataObject,
but needs one owned STA/message-pump lifetime and precise STGMEDIUM release. The
current WindowsShellIoScheduler creates a short-lived apartment for one operation
and has no persistent pump, so it is not an approved lifetime for a published object.
Reusing the UI thread also needs proof that acquisition from a live external object
cannot violate responsiveness and stop/drain requirements.

WinRT DataPackage offers simpler integration but its foreground/threading, completion
semantics and ordinary-file Explorer compatibility must satisfy the same invariant.
Raw Win32 publication or immediate OLE flushing could remove live callbacks; they
must not be assumed equivalent for cut completion, pending-cut state or shutdown.
No transport is accepted by this proposal. Do not implement competing transports.

The [OleFlushClipboard contract](https://learn.microsoft.com/en-us/windows/win32/api/ole2/nf-ole2-oleflushclipboard)
permits persisted rendered formats after shutdown. Our additional exact-owner
requirement still needs a race-safe policy when another application replaces the
clipboard. A precheck alone does not establish that proof. Do not add unconditional
flush/clear, or restore a previously saved foreign clipboard as cleanup.

## Proof required before activation

1. One accepted ADR selects the transport, lifetime, media release, admission and
   shutdown contracts. Allocate after the existing #560 ADR-0096 reservation.
2. Pure boundary tests cover malformed/oversized/truncated offers, canonical duplicate
   identities, ambiguous effects and all-or-none validation. The current diagnostic
   is evidence for a proposal, not the production tests or a mutation score.
3. Application tests cover exact active-destination capture, stale/late completion,
   Escape, shutdown, conflict continuation, all-skip and selective directory Move,
   missing/mismatched terminal effects, duplicate notification and notification failure.
4. Native tests prove medium ownership, apartment lifetime, callback reentrancy,
   replacement during publication/stop and actual clipboard content availability.
   In-memory IDataObject tests alone do not establish global clipboard behavior.
5. A controlled Explorer matrix covers Copy/Cut in both directions, local same/cross
   volume, files/directories, merge Skip, cancellation, replacement, source/target
   disappearance and application shutdown. User clipboard preservation and isolation
   must be established before such tests run. None has run in this investigation.
6. Input/presentation checks cover text/IME/modal precedence, held-key repetition,
   help/context/palette entry, localization and pending-cut accessibility. Final visual
   choices await the requested design consultation; no invented cut styling is approved.
7. Select coverage/mutation/security/conformance and composition from the changed
   owners and actual consumers under ADR-0061. Reuse unaffected successful evidence.

The November 30 environment could not create the proposed new isolated window
station with its token. Its design-service quota result is historical, not a current
availability finding. Native isolation and design acceptance remain separate unresolved
conditions. Neither justifies touching the user's clipboard, weakening CREATE_ONLY,
bypassing review, or claiming the feature complete.

## December 8 candidate refinement

The [current task evidence](../quality/2026-11-30-file-clipboard.md#source-generated-com-apartment-proof--december-8-1605-jst)
resolves one feasibility question: an actual generated IDataObject, marshaled through
a COM stream to a second STA, receives all observed GetData/SetData callbacks on its
creating, pumping STA. Independent returned HGLOBALs and successful borrowed/owned
SetData media survive the native calls and normal release. This is memory-only,
same-process evidence; the diagnostic never calls the global clipboard APIs.

Use this one OLE candidate for the next lifetime proposal: Infrastructure owns a
clipboard-specific STA/message loop and its native objects/media; application state
never escapes into callbacks. A callback returns bounded captured data or records
an exact-publication advisory. It cannot perform file I/O, mutate pane/transfer state,
wait synchronously for the UI, or create source-deletion authority. The current
short-lived Shell scheduler remains unchanged. Do not start a parallel transport.

The [pending-call component proof](../quality/2026-11-30-file-clipboard.md#pending-native-call-and-existing-normal-close-owner--december-8-1623-jst)
selects the existing ADR-0071 wait-and-drain policy. Close admission and cancel the
captured intent, but retain the actual native call, late returned media and apartment
until completion. The existing AsyncWorkOwner/WindowShutdownOwner remains the task/
final-close owner. Discard a cancelled acquisition before gateway dispatch. Cancellation
does not stop synchronous foreign code, and ordinary close can remain pending until
it returns. Do not force teardown or create a second shutdown coordinator. This
component evidence does not claim a production adapter or a bounded stop time.

Still resolve and prove the publication/foreign-replacement/flush sequence and
complete-outcome notification before accepting the ADR or activating production.
Failed/reentrant native calls and actual composed shutdown remain selected adapter
proof; the successful held-call component run is not a substitute for them.

For a successful SetData only, fRelease decides borrowed versus transferred ownership;
a failed call leaves the caller responsible. GetData release must respect STGMEDIUM's
release owner. The present run does not test custom pUnkForRelease or failed SetData.
OleIsCurrentClipboard is valid for our own published object only and does not make a
following flush/clear atomic. No unconditional flush/clear or foreign restoration is
approved. A safe proposed shutdown contract is still required.

## Completion qualification and notification candidate — December 8

Bind the decision to the exact acquired offer and the final outcome returned by
its already-admitted gateway request, including every conflict continuation. Do
not accept an arbitrary outcome with similar paths or reread the global clipboard.
The following narrows the application predicate; it is not production behavior:

- Refuse whole-offer completion if the outcome is not Succeeded, has a failure or
  pending continuation/conflicts, or has any NotTransferred entry. Cancellation
  observed before entering the notification phase also prevents that phase; preserve
  all actual transfer effects. An already admitted native call still drains.
- For Move, collect only the source-qualified AtomicallyMoved/SourceDeleted terminal
  effects. Require exactly one for each original offered root, using the canonical
  path identity comparer, with no missing, duplicate or foreign terminal source and
  no SourcePartiallyDeleted effect. Child Copied/Verified effects are not substitute
  root completion. The gateway keeps all verification/deletion authority.
- For Copy, use the successful, no-skip outcome of the exact request and existing
  gateway validation. Do not demand a Copied effect on every root: resolved directory
  merge publishes Copied/Verified for selected child work, and an empty fully handled
  merge can legitimately have no such child effects. Preserve provider/artifact facts;
  this predicate must not introduce a second receipt validator or a cleanup-success claim.
- Notification attempt ownership is claimed before the first native callback. A
  rejection, exception or uncertain completion is terminal for that attempt, even
  if the native call may already have changed the source. Never retry the transfer,
  perform compensating deletion, or send duplicate completion automatically.

For a qualified Move, the one sequence to evaluate in the isolated compatibility
run is PerformedDropEffect=None, followed only after successful acceptance by
PasteSucceeded=Move, on that same retained IDataObject. It never sends
PerformedDropEffect=Move. For a qualified Copy, the candidate is
PerformedDropEffect=Copy; no delete-on-paste Move completion is sent. Each SetData
owns a separate four-byte HGLOBAL medium and follows its actual successful/failed
ownership result. The source may reject formats; notification failure remains
separate from the completed gateway effects. These are candidates, not a claim
that any given Explorer build honors them safely.

Microsoft's [Shell scenario contract](https://learn.microsoft.com/en-us/windows/win32/shell/datascenarios)
uses None for a target-owned optimized move and distinguishes delete-on-paste
completion. Its [format contract](https://learn.microsoft.com/en-us/windows/win32/shell/clipboard)
assigns semantics to each callback. Neither format is a transaction identifier or
a lock against another consumer. Do not call SetData a display-only/no-effect API:
foreign code may execute, and the sender cannot enforce its implementation. A
source pathname can also be recreated between the gateway outcome and callback;
an extra path-existence precheck would not atomically remove that race.

The controlled matrix must therefore retain the original complete offered set and
add these explicit cases: partial/all Skip with no whole-offer callback; first-call
rejection with no second call; lost/uncertain response without retry; another consumer
interleaved between notifications; original source paths recreated before callback;
and a newer foreign clipboard publication surviving all old-offer notifications and
shutdown. Check actual bytes/identities of the task-owned fixtures and sentinel offer,
not only a cut marker or HRESULT. These cases cannot run on the shared user clipboard.

Shutdown still has an unresolved platform proof. The documented
[WM_RENDERALLFORMATS rule](https://learn.microsoft.com/en-us/windows/win32/dataxchg/wm-renderallformats)
checks current ownership after opening the clipboard, because replacement can occur
before that lock. This is a requirement for that window-message handler, not evidence
that this proposal can combine OleIsCurrentClipboard and OleFlushClipboard atomically.
Keep persistence of our own data and preservation of a newer foreign offer in the
same isolated test. Do not replace the requested behavior with unconditional clearing,
a second raw-Win32 transport, or a weaker post-exit availability promise to avoid proof.
No transport ADR is accepted by this refinement.
