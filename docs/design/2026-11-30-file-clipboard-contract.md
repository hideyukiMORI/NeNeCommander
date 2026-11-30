# File clipboard boundary proposal — November 30, 2026

Status: investigation proposal, not an accepted ADR or visual handoff.
Issue: [#561](https://github.com/hideyukiMORI/NeNeCommander/issues/561).
Depends on the accepted result and integration of #560's directory-merge contract.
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

Absent Preferred DropEffect would mean Copy. Only an exact Copy or Move value would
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

The current environment cannot create the proposed new isolated window station with
its token, and Claude consultation is usage-limited. These are separate unresolved
proof/design conditions. Neither justifies touching the user's clipboard, weakening
CREATE_ONLY, bypassing review, or claiming the feature complete.
