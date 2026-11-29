# File clipboard investigation — November 30, 2026

Status: investigation/proposed design only. No product implementation or clipboard
mutation has run. Issue #561 follows the basic-operation tracker #564. The current
#560 directory-merge acceptance continues independently in its existing worktree.

## Scope and current facts

The public request is file-list Ctrl+C/Ctrl+X/Ctrl+V, bidirectional Explorer copy/cut/
paste, understandable collisions/cancellation/failure, and unchanged text editing.
Main 75d22c9 has no file clipboard adapter or intent. Its canonical F5/F6 route is
KeyboardIntentMapper -> CommanderSession -> DualPaneSession -> CopyRequest/MoveRequest
-> FileOperationGateway. DualPaneSession.TransferAsync selects the current visible
selection/focus and captures the passive destination. StartAsync and conflict resume
own operation state, cancellation/progress, receipts and pane refresh.

Proposed invariant: clipboard import/export exchanges a bounded offer of paths and
an explicit transfer intent. It never grants overwrite consent, proves copied data,
or authorizes source deletion. A paste targets the captured active listed folder
and enters the same transfer gateway. F5/F6 keep their passive destination. Cut does
not remove source files at publication. Foreign completion callbacks cannot invoke
a new deletion route or manufacture a verified-copy receipt.

Current remote read-back confirms #530/#531/#562/#545/#523 are closed, #561/#536/#560
remain open, and the #564 checklist is stale. The repository has no open or closed
GitHub milestone objects. This investigation does not update remote issue bodies.

## Platform findings and unresolved choice

Microsoft's [Shell clipboard formats](https://learn.microsoft.com/en-us/windows/win32/shell/clipboard)
define CF_HDROP as an existing-file path list and Preferred/Performed/Logical effects
and Paste Succeeded as distinct communication formats. A source's preferred effect
is a request, not a completed operation. The
[Shell transfer scenarios](https://learn.microsoft.com/en-us/windows/win32/shell/datascenarios)
distinguish target-owned optimized moves from copies that request source-side deletion.
The latter cannot be accepted as authority for this application's deletion gateway.
Initial compatibility must explicitly cover ordinary filesystem objects, not assume
that all virtual items and third-party data objects use the optimized path.

[WinRT copy and paste](https://learn.microsoft.com/en-us/windows/apps/develop/communication/copy-and-paste)
provides DataPackage/RequestedOperation; the
[Clipboard API](https://learn.microsoft.com/en-us/uwp/api/windows.applicationmodel.datatransfer.clipboard?view=winrt-26100)
has UI/foreground constraints. SetContentWithOptions can exclude history and roaming.
StorageItems and completion behavior must be proved with Explorer before choosing
that transport; a generic ReportOperationCompleted(Move) must not accidentally ask
another application to delete paths already removed by our verified Move.

The alternative OLE transport offers precise Shell formats but needs explicit COM,
medium and apartment lifetime. The existing WindowsShellIoScheduler owns one short
STA operation and does not run a persistent message loop. It cannot safely be used
as an unreviewed long-lived clipboard owner. A dedicated clipboard lifetime or an
existing host dispatcher contract must be designed before implementation, without
adding a second generic scheduler or filesystem-operation path.

[OleGetClipboard](https://learn.microsoft.com/en-us/windows/win32/api/ole2/nf-ole2-olegetclipboard)
can make RPC calls to a live source and returns untrusted data; objects should not
be held unnecessarily. Import must bound counts, bytes and individual path length,
parse every path once, reject malformed/ambiguous/duplicate input as a whole, retain
exact capture ownership, and handle cancellation/late completion without redirecting
the paste. No text-to-file fallback, shell command, network credential mechanism,
clipboard history read, observer log or implicit content export is proposed.

[OleIsCurrentClipboard](https://learn.microsoft.com/en-us/windows/win32/api/ole2/nf-ole2-oleiscurrentclipboard)
applies only to an object the source published. It is not an identity check available
to arbitrary consumers. Sequence numbers alone also do not prove object lifetime.
A completion must address the exact acquired offer; cleanup must never clear a newer
foreign clipboard. Pending-cut state is informational, not pane selection ownership.

## Validation boundary before product code

Resolve one transport using a bounded, task-owned protocol experiment. Do not write
or restore the user's clipboard. Windows documents that a
[window station owns its clipboard](https://learn.microsoft.com/en-us/windows/win32/winstation/about-window-stations-and-desktops);
a separate desktop in WinSta0 is insufficient isolation. A dedicated noninteractive
window station/process may support native codec/lifetime proof. Its feasibility and
any inability to establish actual Explorer compatibility remain explicit; synthetic
IDataObject callbacks are not an Explorer end-to-end test.

After the transport decision: propose the application port, one clipboard state
owner, exact paste continuation/receipts and shutdown drain in an ADR; review the
trust boundary before implementation. Select pure parser/ownership/input tests,
codec and native lifetime tests, relevant transfer consumers, adversarial cases,
coverage/mutation and security analysis from the actual change. Unchanged unrelated
settings, bookmarks and provider suites are not repeated. App and keyboard/IME proof
remain distinct from a full physical-input claim.

## Design consultation and execution record

The first detailed consultation launch was rejected before execution by automatic
approval: specific authority for potentially sensitive project information export
was not established. No brief or repository content was sent by that rejected action.
The safer replacement sends only published Issue561, published keyboard behavior and
generic UX questions. Its fixed payload hash is
F7744672E0461A4F4B1B41CA8217C71ED55AD3F753E8D7C8FCEF90B269835CE5.
Read/Write tools are disabled; Skill and read-only discovery are available. It was
approved and launched08:36:16JST, hidden PID16068. The service rejected execution before any model output because the weekly
allowance is100% used (HTTP429); reset is December1,01:00JST. Exit1, generated
tokens0 and costUSD0 are recorded. No Skill invocation, advice or Canvas artifact
was produced. Design consultation remains pending; no substitute approved visual
handoff is claimed and no retry/overage/model switch is made.

Evidence and raw output are D:/NeNeCommander/evidence/file-clipboard-20261130 and
D:/NeNeCommander/outputs/file-clipboard-20261130. The clean worktree was created from
main75d22c9 at D:/NeNeCommander/worktrees/issue-561-clipboard on feat/561-file-clipboard.
Only the investigation and handoff documents are authored in the repository. Git
hooks are inherited as.githooks. Separate helper builds/runs are described below; no
product build/test/shared-clipboard interaction/publication/merge/release has run.
Keep this unfinished work and all unique evidence. After acceptance/integration and
permanent evidence collection, verify exact paths, ignored/untracked files, links and
running references before cleanup; preserve branches/commits and unrelated work.

## Isolated native feasibility preparation — 08:41 JST

Prepared isolation-source04 is a diagnostic outside production, using only the pinned
SDK and framework references. Offline restore and Release build both pass with zero
warnings/errors; it has not executed. The script creates a unique create-only window
station with a current-user/SYSTEM DACL, confirms its name/noninteractive flag, creates
and binds a private desktop, then uses an invisible owner window. Every clipboard
access is preceded by the station/desktop guard. Only a fixed diagnostic Unicode
marker is written/read/removed in that new station. Original clipboard contents are
never read or copied. Handles and the initial process/thread association are restored.
A necessary independent read-only source review is pending before execution.

Sources, exact commands, hashes and results are in isolation-build04.json/log and
isolation-prepared04.json. No product source/build/test, shared clipboard, Explorer
or physical-input proof is implied. The existing directory-merge mutation28 remains
independent and running; no frozen input has changed.

## Isolated-station result — 08:45 JST

Read-only review06 found no required correction in isolation04. Execution06 stopped
at CreateWindowStation before clipboard access. The original error remains. Diagnostic07
changes only error-code reporting and confirms ERROR_ACCESS_DENIED(5). Named window
station creation requires administrator membership under the documented API.

Prepared08 uses the documented null-name path without requesting elevation. CREATE_ONLY
remains1 (also checked in the installed WinUser.h); the returned name must differ from
the original and from WinSta0, and every access still checks the noninteractive station
and private desktop. Read-only delta review09 found no required correction. Offline
restore/Release build08 passes zero warnings/errors. Execution09 stops at creation
with ERROR_ALREADY_EXISTS(183): the session-derived station already exists, so the
create-only guard correctly refuses reuse. No clipboard API ran in06/07/09; each
process reports original station restored. No user clipboard content was inspected,
saved, overwritten or restored.

This environment cannot yet provide the proposed new isolated station with the current
token. Do not remove CREATE_ONLY, reuse an existing station, switch to WinSta0, request
UAC/admin changes, or claim native clipboard interoperability. All original sources,
logs and results remain. An isolated environment or a separately authorized controlled
clipboard acceptance will be needed for end-to-end proof; no such action is prepared
or requested here. Protocol/parser design and memory-only experiments may continue,
but the native/global clipboard and Explorer proof remain unexecuted.
