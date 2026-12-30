# File clipboard investigation — November 30, 2026

Status: Draft #633, Issue #561. The December 27 sections cover the
initial release scope under [ADR-0107](../adr/0107-session-local-cut.md).
Earlier sections retain their dated scope.
Production clipboard activation remains blocked.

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

## Memory-only wire-format investigation — 09:03 JST

Diagnostic12/13 uses only fixed synthetic bytes and a copied, hashed normal Domain
assembly. The canonical FileSystemPath.Parse and identity comparer perform path
validation once; all path-source hashes equal the current clipboard branch. No path
is accessed. This does not add a production parser or a new dependency. Candidate
limits are 1MiB allocation,4096items,32767UTF-16 code units per path; these are proposed
resource bounds, not an accepted product limit. ANSI is explicitly unsupported and
missing Preferred DropEffect means Copy; only exact1/2 select Copy/Move, with0/3/4/
unknown values refused. Provider capability and source-root checks remain the gateway's
responsibility, beyond wire decoding.

Both offline Release builds pass with zero warnings/errors. The13 persistent log
records38managed checks (including50000seeded corruptions), then6native comparison
checks passing before one native count assertion fails. The managed cases cover
header/size/offset/termination/count/path boundaries, all-or-none refusal, duplicate
Windows/WSL identities, WSL case distinction, native allocation padding and ambiguous
effects. Failed12/13 remain failed; they are not relabeled as complete passing runs.

The separate native14 characterization uses21fresh, zeroed4096-byte HGLOBAL objects,
verifies every input byte after copying, and calls DragQueryFileW only on fixed,
documented Unicode structures with invented paths. No clipboard/OLE/window/file API
is called. At pFiles20, fWide1/2/FFFFFFFF all return exactly2correct paths. At each
pFiles21/22/24/32/40/64, all3fWide variants return20instead of2; those mismatched
counts are not enumerated. Native14 exits0 as a completed characterization with18
observed differences, not21successful compatibility cases. Underlying cause and
behavior on other Windows builds are unproved. Runtime OS version reports10.0.26300.0;
shell32 file version is10.0.26100.9949. A CIM OS-detail query was denied; no elevated
query is required for this scoped conclusion.

The [DROPFILES definition](https://learn.microsoft.com/en-us/windows/win32/api/shlobj_core/ns-shlobj_core-dropfiles)
specifies a byte offset and a nonzero Unicode flag. The measured difference means a
future exporter should use the canonical20-byte header, and a bounded managed reader
must not assume undocumented native behavior for unusual offsets. This is an
engineering inference, not a claim that Windows' implementation was inspected.
[GlobalSize](https://learn.microsoft.com/en-us/windows/win32/api/winbase/nf-winbase-globalsize)
may include allocation padding; the reader ends at the complete list terminator and
never treats later bytes as another path. The native comparison follows
[DragQueryFileW](https://learn.microsoft.com/en-us/windows/win32/api/shellapi/nf-shellapi-dragqueryfilew)
count/length contracts on task-owned valid data only.

Exact preparation hashes, restore/build/run arguments, exits,38managed cases,
50000corruptions, native rows and failures are retained in codec-prepared12/13,
codec-build12, codec-run12/13, codec-checks12/13, native-codec-run14,
native-codec-checks14 and codec-findings15 in the dated evidence root. Source trees
codec-source12/13/native-codec-source14 and D output trees remain unfinished evidence.
No production input, native28 frozen input, public repository or design approval is
changed by this investigation. No new native/global clipboard proof is claimed.

The approval explanation to hide distinguishes the first rejected detailed export
from the approved public-only brief and Claude's later usage-limit refusal. hide's
acknowledgement is not treated as a new external-data permission. Unaffected technical
work continues under the existing continuous-development instruction.

Independent read-only review16 finds no required correction in codec13/native14 API
widths, Unicode layout, HGLOBAL ownership or bounded claims. It performs no build,
execution, edit or Clipboard access and does not add runtime compatibility evidence.

## Proposed capture/completion contract — 09:11 JST

The [boundary proposal](../design/2026-11-30-file-clipboard-contract.md) records exact
active-destination capture before await, one operation/continuation owner, bounded
all-or-none import and source-qualified notification. It explicitly distinguishes
Succeeded with Skip or SourcePartiallyDeleted from whole-offer Move completion.
Notification failure cannot retry file effects or authorize source deletion. Transport,
STA/lifetime/shutdown races, live Explorer and final visuals remain unresolved; this
is not an accepted ADR or product implementation. Independent read-only review19
finds no required correction, without execution or edits.

Command reconciliation20 preserves original13/14 metadata where PowerShell joined
three display-command strings into one array element, and records their exact three
structured command/argument arrays separately. Actual executions, logs and exits are
unchanged, so no diagnostic is rerun. Text review17 first found one trailing blank
line; CRLF/EOF-only normalization then passes diff-check. Local documentation commit
eab9fd6 passes normal commit hooks (112rules/security24), without product tests or CI.

## Source-generated COM apartment proof — December 8, 16:05 JST

hide's current continuous-milestone instruction remains active. Search/preview
#536 is saved independently on Draft #613; this clipboard work changes none of its
source or evidence. Live Issue #561 still requests file-list Ctrl+C/X/V, Explorer
copy/cut/paste in both directions, clear conflict/cancellation/failure outcomes and
unchanged text editing. No GitHub milestone is assigned. The actual #560 directory
merge is now accepted on main; its old pending state above is historical.

The existing clean feat/561-file-clipboard tree was reconciled with accepted main
daf08b4 through normal merge 600d7b3, without conflicts or product tests merely for
base movement. The original branch contains four research documents and no product
implementation. Current AGENTS/state/workflow, ownership/input/security and coding
contracts govern the continuation. The old design-service quota is a November 30
observation, not evidence of today's availability or permission to bypass a denial.

### Decision and exact scope

The next useful decision was whether the existing source-generated COM mechanism
can support a dedicated STA IDataObject owner, instead of assuming that creating a
managed object on an STA establishes callback affinity. The existing short-lived
WindowsShellIoScheduler has no persistent message pump and is not extended by this
experiment. One standalone, offline .NET diagnostic creates an owned source STA
with a native message loop and a separate client STA. It marshals the IDataObject
through CoMarshalInterThreadInterfaceInStream/CoGetInterfaceAndReleaseStream, then
calls the real native vtable. It does not unwrap the object into a direct managed
call. The declared IID and all nine method slots preserve the IDataObject ABI.

The workload is two invented Unicode paths in one canonical 20-byte DROPFILES
payload and two synthetic four-byte advisory values. The advisory format number
is diagnostic-only; no Shell communication format is registered. The source owns
an immutable byte copy; GetData creates a separate HGLOBAL for each successful
request. The client releases returned media through ReleaseStgMedium. Successful
SetData with fRelease=false borrows the caller's medium, while fRelease=true takes
and releases it. All COM initialization, native references and the message pump
remain within this one process. A task-owned WM_QUIT ends only its source thread.

No global clipboard API, file lookup, Shell transfer, Explorer process, shared
window-station change or desktop input is present. OLE initialization and normal
COM marshaling do not establish clipboard publication/acquisition proof. This is
a diagnostic outside the repository, not a second product transport or new dependency.

### Original commands and results

All artifacts are retained under D:/NeNeCommander/outputs/file-clipboard-20261208.
The plan was written before execution; its stopping condition is one completed
characterization or a concrete failure, not an open-ended runtime campaign.

```powershell
dotnet restore apartment-source-01/ApartmentProbe.csproj --configfile NuGet.Config
dotnet build apartment-source-01/ApartmentProbe.csproj -c Release --no-restore -nr:false
dotnet apartment-source-01/bin/Release/net10.0/ApartmentProbe.dll apartment-result-01.json
```

The working directory for these exact commands is that output root. The recorder
retains each command's argument array, start/end times, elapsed duration and exit.
NuGet.Config has no package source; the pinned SDK/BCL need no new dependency.

| Selected unit | Original result |
| --- | --- |
| Offline restore 01 | Exit 0; 1.895 s. |
| Release build 01 | Exit 0, zero warnings/errors; 4.930 s. |
| Native apartment run 01 | Twelve recorded conditions, no failure, exit 0; 16:05:43.998–16:05:44.308 JST, 0.305 s. |

Three GetData and two SetData callbacks all execute on source thread 42300 while
the client is thread 9564. IAgileObject and IMarshal queries both return E_NOINTERFACE
(0x80004002); standard cross-apartment marshaling still succeeds. These are direct
observations of this generated object/runtime, not a claim that every managed COM
object has the same affinity. The two simultaneous returned media are distinct,
contain the exact expected bytes and remain independent when the first is released.
A later fresh read succeeds. Unsupported text format is refused. The borrowed
advisory remains readable by its caller; the exact object records values [1, 2].
Both apartments uninitialize after their owned client/reference/media cleanup.
No COM-reference leak census, pUnkForRelease override, failed SetData ownership,
concurrent foreign process or hanging/reentrant RPC is claimed by this run.

apartment-plan-01, apartment-restore/build/run-01, the full logs and result JSON,
original source and apartment-input-binding-01 retain the evidence. The last file
binds only the diagnostic source/project/configuration, built DLL and result bytes;
it is not a repository-wide fingerprint. No failed runtime attempt is omitted.
A later exploratory rg call with a Windows wildcard in a literal path is rejected
before reading product code; subsequent source discovery must use rg --files or
--glob. This is a discovery error, not a product failure.

### Consequence and remaining acceptance

The source-generated IDataObject plus a dedicated pumping STA is now the single
candidate for the next OLE lifetime proposal. This resolves the concrete callback-
affinity feasibility question and stops this experiment. It does not accept an ADR,
activate a port, add Ctrl+C/X/V, or establish Explorer compatibility. No concurrent
WinRT/raw-Win32 implementation is started. The existing gateway remains the only
filesystem-effect path and DualPaneSession retains transfer admission/lifetime.

The [STA contract](https://learn.microsoft.com/en-us/windows/win32/com/single-threaded-apartments)
requires message dispatch and marshaled cross-apartment pointers. The
[SetData contract](https://learn.microsoft.com/en-us/windows/win32/api/objidl/nf-objidl-idataobject-setdata)
transfers medium ownership only after successful reception with fRelease=true.
[ReleaseStgMedium](https://learn.microsoft.com/en-us/windows/win32/api/ole2/nf-ole2-releasestgmedium)
must honor the returned medium/release owner; freeing every HGLOBAL directly is
not equivalent. These requirements inform the remaining negative/lifetime proof.

Keep three unresolved decisions explicit before product activation: native offered-
object replacement and shutdown without clearing/flushing foreign content; retained
ownership and drain when foreign RPC is still executing; and the exact source-
qualified completion policy, including partial moves, rejected notifications and
concurrent consumers. The documented OleIsCurrentClipboard check is a source-only
observation, not an atomic claim-and-flush or an import identity check. A completed
memory-only call does not establish safe teardown during a live foreign call.

Shell's documented optimized-move sequence avoids PerformedDropEffect=Move and
uses the exact acquired object's completion channel. It does not allow this app to
turn a foreign callback into DeleteRequest or to infer complete movement from a
Succeeded enum with Skip. External object behavior is not controlled by our sender;
protocol-value safety and actual Explorer behavior remain separate proof claims.

The native isolation failures from November 30 remain unchanged. Do not remove
CREATE_ONLY, reuse that station, access/restore the user clipboard or infer new
permission for shared-desktop input. Native/global clipboard and Explorer proof
need an isolated environment or separately authorized controlled acceptance. Final
input/design proof and the accepted transport/lifetime ADR are still outstanding.
Only these research documents change; text/link/diff review and normal Commit
checks are selected, with no product suite, coverage, mutation or CI. Retain the
unfinished worktree, prior failures and new raw evidence; no cleanup is due.


## Pending native call and existing normal-close owner — December 8, 16:23 JST

Current ADR-0071 already chooses cancellation followed by actual owned cleanup,
without a shutdown timeout for a blocking synchronous call. AsyncWorkOwner and
WindowShutdownOwner implement that ordering; a new clipboard shutdown coordinator
or forced apartment teardown is not needed. The remaining concrete question was
whether this owner can retain an actual marshaled GetData call after cancellation,
discard its late bytes and close only after native release.

drain-plan-01 selects one explicit-barrier case, not a rerun of apartment-01. The
diagnostic copies the current unchanged AsyncWorkOwner, WorkDrainState and
WindowShutdownOwner source files. The existing normal Application/Domain assemblies
from the earlier ranking input-binding supply their actual UserIntent dependencies;
no ranking code executes and no application type stub is substituted. Their exact
source/copy hashes are in drain-input-binding-01. The fresh diagnostic build compiles
the three current owner sources; no copied Presentation binary supplies those owners.

A synthetic IDataObject GetData callback signals entry and waits on a task-owned
barrier on its source STA. The separate native client remains inside the COM call.
The actual work owner receives a normal-close cancellation through the copied
WindowShutdownOwner. Assertions before releasing the barrier prove the terminal
task remains pending, repeated Stop shares that task, replacement work and duplicate
close are refused, and neither token disposal, apartment teardown nor final close
has happened. A finally block releases the diagnostic barrier; no timed sleep,
global clipboard call or physical input drives this ordering.

When GetData returns, the diagnostic verifies the exact synthetic bytes and calls
ReleaseStgMedium, releases the client interface and uninitializes its apartment.
The cancelled acquisition publishes nothing. It then posts WM_QUIT to only its
source thread and awaits that thread's reference release and OleUninitialize.
Only after this work finishes does the existing owner dispose its token and admit
the one final-close callback. That callback separately observes completed media and
apartment cleanup. The native GetData callback executes on the source STA; the final-close callback here is not a WinUI dispatcher proof.

| Selected unit | Original result |
| --- | --- |
| Offline drain restore 01 | Exit 0; 1.265 s. |
| Release drain build 01 | Exit 0, zero warnings/errors; 3.647 s. |
| Native drain run 01 | 16/16 conditions; 16:23:55.156–16:23:55.380 JST, 0.221 s; normal process exit 0. |

Final facts are NativeCompleted/MediumReleased/ClientUninitialized/
SourceUninitialized=true, Published=0, CancellationDisposed=1, CloseCount=1,
CloseSawReleasedMediaAndApartments=true and no observed defects. Original commands,
argument arrays, logs, result and source remain in the same December 8 output:

~~~powershell
dotnet restore drain-source-01/DrainProbe.csproj --configfile NuGet.Config
dotnet build drain-source-01/DrainProbe.csproj -c Release --no-restore -nr:false
dotnet drain-source-01/bin/Release/net10.0/DrainProbe.dll drain-result-01.json
~~~

This is actual COM and current-owner component evidence for the proposed successful
late-return path. It is not a production clipboard adapter, composed WinUI close,
failed/reentrant foreign call, interprocess security proof, bounded shutdown time,
or a guarantee that an uncooperative native call will return. The diagnostic's
discard decision is proposed adapter behavior, not behavior already added to main.
Stop this experiment at its supported ownership decision; reuse the preceding
independent medium/affinity result instead of replaying it.

The OLE proposal can use the existing wait-and-drain contract: close admission,
cancel the captured intent, keep its native call/media/apartment owned until return,
discard a stale/cancelled acquisition, then drain through the existing window owner.
Do not replace this with a timeout that destroys the active apartment. Actual
publication replacement/flush safety and whole-offer completion notification remain
unresolved, separately from this now-proved component ordering.

Read-only environment discovery found neither WindowsSandbox executable at the two
checked System32 paths nor a command alias in this session. The installed Docker
CLI could not read its sandboxed config and found no default engine pipe; this does
not establish the status of every host VM or Docker context. No engine/feature was
installed, enabled or started. At 16:18 JST, hide was asked whether a Windows VM
with clipboard sharing disabled or a dedicated machine is available. That question
remains pending; elapsed time grants no access to the user clipboard.

Literal Windows wildcard/path discovery and initially guessed source paths failed
before reading files; rg --files located the actual Lifecycle owner. No product
failure or repair is attributed to discovery mistakes. No product source, dependency,
gate, settings or user trial changed. The repository edit remains documents only,
with text/link/diff review and normal Commit checks. No CI or unrelated test/mutation
tier runs. Retain the unfinished Draft #633 and both dated evidence roots; there is
no completed-task cleanup.

## Completion and replacement review — December 8, 17:24 JST

Read-only review at current head 0eae374 follows the exact gateway owners and official
OLE/Shell contracts to make the remaining clipboard decision concrete. This adds no
production source or test result. The existing boundary proposal now specifies the
whole-offer completion predicate, one candidate notification sequence and additional
controlled cases; global clipboard activation remains blocked on isolated proof.

TransferExecution.ExecuteEntryAsync records root and descendant Skip in
NotTransferred. ExecutePlanAsync can still return Succeeded after those explicit
choices. MoveOneAsync adds SourceDeleted for the original root only when the resolved
plan does not retain it; successful atomic moves publish AtomicallyMoved. The current
ProviderDirectoryRemovalValidation requires the exact selected removal inventory.
These facts support requiring one terminal effect per offered Move root, as well as
success/no-skip and the exact retained request/offer association. Neither a count nor
arbitrary child effects establish whole-offer movement.

The Copy predicate deliberately differs: AddTransferEffects publishes resolved-merge
Copied/Verified effects on New/Overwrite plan entries, not necessarily on the original
root. A root-effect requirement would reject legitimate completed merges, including
empty child work. Use the existing gateway's complete successful no-skip outcome for
that exact Copy request, without duplicating its receipt validation or claiming that
all retained artifacts have disappeared. Read the existing
ProviderDirectoryRemovalValidationTests, GatewaySkippedReceiptTests and
TransferDirectoryContinuationTests as source evidence for the current contract;
none is rerun or presented as a new execution result.

The official sources consulted are linked in the proposal: OleSetClipboard,
OleFlushClipboard, OleIsCurrentClipboard, OleUninitialize, WM_RENDERALLFORMATS,
Shell data-transfer scenarios and Shell clipboard formats. A
[July 2025 third-party report](https://stackoverflow.com/questions/79716748/is-windows-explorers-handling-of-delete-on-paste-buggy)
claims source deletion after reporting PasteSucceeded despite no actual complete
move. It is an unverified report without an accepted answer, not proof of current
Explorer behavior. It motivates explicit partial-offer and recreated-source cases,
without overriding the primary contract or implying that a completed optimized move
is equivalent to the report's intentionally unmoved fixtures.

The proposed Move sequence first sends PerformedDropEffect=None, then only on an
accepted first call sends PasteSucceeded=Move. This is one candidate for the controlled
matrix, not an accepted guarantee: concurrent consumers, a new clipboard publication,
source recreation, failed or indeterminate callbacks still need actual native proof.
Claim notification-attempt ownership before calling foreign code; do not retry an
unknown side effect. The exact transfer outcome remains visible even when notification
is rejected. The existing source-only ownership precheck does not settle the shutdown
race; the WM_RENDERALLFORMATS after-open check explains why. No empty/flush/restore,
clipboard listener, global format registration, native call or desktop input runs.

The selected repository verification is text/local-link/diff review and the normal
Commit hook. There is no product, mutation, build or CI execution for this document
refinement. Relevant reads use Get-Content on the exact owner files and rg -n for
Succeeded, NotTransferred, effect publication and current tests. Two exploratory
reads use a wrong ADR filename and an unsupported literal Windows wildcard path;
rg --files and -g locate the intended existing files. Those discovery failures change
no source. The previous 12-condition apartment and 16-condition held-call results
remain independent, unchanged evidence; they do not prove these newly specified cases.

The pending 16:18 isolated-Windows question has no answer recorded. Do not infer
permission from elapsed time or this proposal. Keep Draft #633, its transport ADR,
actual Explorer/input/design acceptance unfinished. No completed-task cleanup is due. The
existing output/worktree and raw earlier failures remain retained.

## December 12: in-memory file list admission

hide confirmed there is currently no isolated Windows environment. No shared
clipboard access, export, input injection, provider work or Explorer experiment.
Main 28bd793 supplies the current pinned SDK. The Draft now contains the pure
WindowsFileDrop decoder and FilePasteRequest validation. This supersedes older
documentation-only status for this part. No transport/lifetime ADR is adopted.
The decoder takes already bounded bytes and an optional decoded preference.
The future native owner must cap the actual allocation before copying, distinguish
absent preference from malformed data and keep the exact acquired offer alive.

Accept an even in-range byte offset past the 20-byte header, a nonzero Unicode
flag, at most 1 MiB, 4096 paths and 32767 UTF-16 units per path. Stop at the
list terminator. Preserve code units and ignore padding. Missing preference or
1 maps to Copy and 2 maps to Move. The existing domain parser, copy/move
factories and path comparer retain provider semantics. No partial request,
new execution route or source removal. Root offers are refused at admission.

From the existing #561 worktree:

~~~powershell
$project = 'tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'
dotnet restore $project --locked-mode -p:Configuration=Release
dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileDropTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/FileOperations/FilePasteRequest.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileDrop.cs src/NeNeCommander.Application/FileOperations/FileOperationRequestFailureKind.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsFileDropTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --cached --check
~~~

Evidence in D:/NeNeCommander/outputs/file-clipboard-20261208. CA1062 corrected
in the data-driven test before the first 12 passes. Three further tests passed
on Unicode/length/rejection reasons. CS-013 Inspect found cognitive complexity
16 in Decode. Separate header and name handling. Final 15/15 passed, zero
skips (drop04.log), changed-file whitespace passed, final Inspect zero findings,
15290 unresolved invocations (drop-complexity02.log). No product key binding,
completion notification, native transport or release acceptance is implied.

## December 12: whole-offer transfer facts

FilePasteCompletion checks the final gateway facts in memory. Succeeded excludes
failure and pending conflict by construction. Any skip prevents completion.
Empty merged copies qualify. Move requires exactly one terminal effect per
original root under provider-aware path identity, even for mixed routes.
This internal check alone cannot establish offer ownership, authorize removal
or issue a notification. Exact acquisition, cancellation and single-attempt
ownership remain pending with the transport decision.

~~~powershell
$project='tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj'
dotnet restore $project --locked-mode -p:Configuration=Release
dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteCompletionTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/FileOperations/FilePasteCompletion.cs tests/NeNeCommander.Application.Tests/FilePasteCompletionTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --cached --check
~~~

Same evidence directory as above. Corrected line endings, cognitive complexity
13 (limit 10) and IDE0046. Final completion04.log shows 5/5 passed, zero skips,
including WSL case sensitivity and skipped descendants. Whitespace passed.
completion-inspect03.log reports zero findings and 15307 unresolved invocations.
No desktop, clipboard, filesystem transfer or Explorer interaction.

## December 12: bounded Unicode export in owned memory

WindowsFileDrop.Encode validates and snapshots canonical paths before requesting
any output storage. It clears the exact payload including header padding and
terminators, and preserves UTF-16 units. This code handles only CF_HDROP bytes.
It does not acquire clipboard ownership, publish a preference or execute a transfer.

~~~powershell
$project='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'
dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileDropTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileDrop.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsFileDropTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --check
git diff --cached --check
~~~

Existing locked restore reused. Fixed IDE0046, IDE0058 and IDE0305. In the same
output directory encode03.log records 18/18 passed with zero skips, including
dirty output storage, Unicode round trip, invalid batches and the exact 1 MiB
boundary plus one UTF-16 unit. Whitespace passed. encode-inspect.log reports
zero findings and 15322 unresolved invocations.

## December 12: preferred drop effect in owned memory

Decode now accepts the logical preference bytes. Absence alone defaults to Copy.
A supplied value must be one little-endian DWORD equal to 1 or 2. The eventual
native reader must distinguish allocation padding from the logical value and
refuse failed retrieval. Encoding rejects non-transfer kinds before writing.
No shared clipboard, COM or filesystem operation is involved.

~~~powershell
$project='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileDropTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileDrop.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsFileDropTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --check
git diff --cached --check
~~~

Locked restore reused. Same output directory, preference1.log 20/20 passed,
zero skips. Whitespace passed. pref-inspect.log recorded zero findings and
15329 unresolved invocations.

## December 12: completion through gateway and directory execution

The existing gateway records CopyTargetCreated before copy verification and
retains it on success. The original predicate rejected both verified routes
(paste-gateway01.log, 2 failures in 9). Accept that intermediate fact only
under the existing success and no-skip checks. Move still requires every root
terminal exactly once. No new provider calls, transport or deletion authority.

~~~powershell
$project='tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~FilePaste'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/FileOperations/FilePasteCompletion.cs tests/NeNeCommander.Application.Tests/FilePasteGatewayTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
$project='tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteGatewayTests.MoveAsyncWhenDirectoryRetainsSkippedChild|FullyQualifiedName~ProviderDirectoryRemovalValidationTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/DirectoryTransferExecutionTestContext.cs tests/NeNeCommander.Application.Tests/FilePasteGatewayTests.cs
git diff --check
git diff --cached --check
~~~

In the same evidence directory paste-gateway02.log shows 10/10 including
failed verification without source deletion, pause, all Skip and mixed Move.
gateway-inspect.log shows zero findings, 15348 unresolved invocations before
the test-only fixture extension. Exposed the exact original Move request in
the mixed merge fixture. paste-directory.log shows 10/10 including the new
selective removal case and affected validation tests. Both format checks
passed. Scripted provider only, no actual file operations or native calls.

## December 12: active paste destination

Capture uses the existing CanInteractWithPanes guard and the exact active
listed pane, even for an empty folder with an absent passive pane. A request
must carry the captured location object. Cancellation, a different active
side, replacement of the pane snapshot or concurrent external work prevents
a match. This predicate checks only the destination. It cannot replace
session-owned operation identity, admission, cancellation or shutdown.
F5/F6 and the session command routes are unchanged. No input binding added.

~~~powershell
$project='tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteDestinationTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/FilePasteDestination.cs tests/NeNeCommander.Application.Tests/FilePasteDestinationTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --cached --check
~~~

IDE0046 fixed before tests. Same output directory, paste-destination02.log
4/4 passed with zero skips, whitespace passed, destination-inspect.log
zero findings and 15371 unresolved invocations. Scripted session snapshots
only. No clipboard access or filesystem mutation.

## December 12: source selection

The internal FileClipboardOffer captures the active side, Copy/Move preference
and immutable selection or focus fallback from DualPaneSession.SelectSources.
The only change to that shared method is assembly visibility. No publication,
cut marker, mutation, input handling or platform adapter is activated. The
size in bytes is checked separately at encoding.

~~~powershell
$project='tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~FileClipboardOfferTests|FullyQualifiedName~DualPaneCopySessionTests|FullyQualifiedName~DualPaneMoveSessionTests|FullyQualifiedName~DualPaneDeletionSessionTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/FileClipboardOffer.cs tests/NeNeCommander.Application.Tests/FileClipboardOfferTests.cs src/NeNeCommander.Application/Panes/DualPaneSession.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --check
git diff --cached --check
~~~

Same output directory. paste-offer01.log 17/17 passed, zero skips including
the existing Copy, Move and Delete session callers, active side, selection
changes, focus, blocked input and the 4096/4097 boundary. Format passed.
offer-inspect.log reports zero findings and 15394 unresolved invocations.

## December 12: proposed transport lifetime

[ADR-0104](../adr/0104-file-clipboard-lifetime.md) proposes one OLE adapter
and retains the isolated shutdown and notification proof as open conditions.
No ADR acceptance or transport implementation. Reviewed the template sections,
checked local links in the ADR and index using Get-Content, regex link extraction
and Test-Path, then git diff --check and git diff --cached --check. Documentation
only, no product build, test, mutation or workflow run.

## December 12: rejected media, custom release owner and nested callback

Three separate offline x64 diagnostics adapted the earlier apartment probe in
D:/NeNeCommander/outputs/file-clipboard-20261208/media-20261212-01 through
media-20261212-03. Each retains its plan.txt, Program.cs, project and pinned
SDK file, restore.log, build.log, run.log and result.json. These are temporary
diagnostic sources outside the product. No new dependency or product code.
Each directory used the following commands with package sources cleared.

~~~powershell
dotnet restore ApartmentProbe.csproj --configfile ../NuGet.Config
dotnet build ApartmentProbe.csproj -c Release --no-restore -nr:false
dotnet bin/Release/net10.0/ApartmentProbe.dll result.json
~~~

All three builds succeeded without warnings. Each result recorded no failure,
distinct owner and caller STAs, and all observed callbacks on the owner.

| Run | Observed result |
| --- | --- |
| 01 | 14 recorded conditions. Failed GetData returned no medium. Rejected SetData with either release flag left the original bytes readable by the caller, which released the medium. No advisory was recorded. A local HGLOBAL-backed stream supplied the custom release owner and reached zero on the independent final release. |
| 02 | 10 recorded conditions. GetData returned a medium with nonzero pUnkForRelease across the STA boundary. After the client used ReleaseStgMedium, the source stream retained its exact handle and bytes. The final release returned zero in this run. |
| 03 | 7 recorded conditions. A cross-STA borrowed SetData synchronously called through the same object's native GetData entry on its owner thread. Independent bytes survived the nested call. The outer advisory was recorded once and the borrowed bytes remained readable. |

Reviewed result.json with ConvertFrom-Json and checked the sources for global
clipboard and input calls with Select-String. No desktop input, real filesystem
transfer, global clipboard call, format registration or Explorer process.
The nested entry was deliberate and local to the receiving apartment. It does
not establish behavior of a foreign process, replacement races or application
shutdown. No notification protocol or production transport is accepted.
Text and diff review only for this evidence update.

## December 12: file drop mutation review

At a082da7 the first focused Complete run failed at 86.59% (71 killed,
11 survived, exit 2). Add a valid path misaligned or overlapping the header,
an aligned offset two bytes past the allocation and an exact 4096-name
round trip. No production or threshold changes. From the #561 worktree,
$d points to D:/NeNeCommander/outputs/file-clipboard-20261208.

~~~powershell
Set-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/FileOperations/WindowsFileDrop.cs' --test-case-filter 'FullyQualifiedName~WindowsFileDropTests' --break-at 90 --output "$d/drop-mutation01" --skip-version-check
Set-Location ../..
$project='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~DecodeWhenOffsetWould|FullyQualifiedName~DecodeWhenOffsetIsJust|FullyQualifiedName~EncodeWhenExactlyAtItemLimit'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsFileDropTests.cs
git diff --check
Set-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/FileOperations/WindowsFileDrop.cs' --test-case-filter 'FullyQualifiedName~WindowsFileDropTests' --break-at 90 --output "$d/drop-mutation02" --skip-version-check
Set-Location ../..
git diff --cached --check
~~~

drop-added.log 4/4 passed and changed-file whitespace passed. Both reports
retained in drop-mutation01 and drop-mutation02 under reports/mutation-report.json.
Run02 found 24 tests and reached 91.46% (75 killed, seven survived,
no timeouts, exit 0, threshold 90%). The result applies only to WindowsFileDrop.
925/956/957/969 remove required non-null collaborator guards. Their omission
remains untested. 981 and 995 move an equality boundary where four remaining
bytes cannot contain a valid absolute path with two terminators. 1014 changes
the zero case already handled by the preceding immediate return. No baseline,
suppression, coverage claim or inference about native transport.

## December 12: paste request, destination and completion mutation

Application-only Complete mutation at the protected 95% threshold. Keep the
same existing $d output root and locked restore. Exercise FilePasteRequest
directly so native decoding cannot mask an admission error.

~~~powershell
$project='tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteRequestTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/FilePasteRequestTests.cs
Set-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/FilePaste*.cs' --test-case-filter 'FullyQualifiedName~FilePaste' --break-at 95 --output "$d/paste-mutation01" --skip-version-check
Set-Location ../..
$project='tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteRequestTests.CreateWhenCopyRequested|FullyQualifiedName~FilePasteRequestTests.CreateWhenArguments|FullyQualifiedName~FilePasteDestinationTests.MatchesWhenRequest|FullyQualifiedName~FilePasteDestinationTests.MatchesWhenArguments'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/FilePasteRequestTests.cs tests/NeNeCommander.Application.Tests/FilePasteDestinationTests.cs
Set-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/FilePaste*.cs' --test-case-filter 'FullyQualifiedName~FilePaste' --break-at 95 --output "$d/paste-mutation02" --skip-version-check
Set-Location ../..
git diff --check
git diff --cached --check
~~~

request1.log 3/3 passed. paste-mutation01 failed at 88.14% with 52 killed,
five survivors and two uncovered. Explicitly require CopyRequest for Copy,
reject unrelated requests even on successful completion, and check missing
arguments before cancellation or invalid-count short circuits. request2.log
4/4 passed. Both format checks passed. paste-mutation02 found 21 tests and
killed all 59 executable mutants (26 completion, 21 request, 12 destination)
without timeouts, 100%, exit 0. Stryker also reported 13 compile errors and
10 ignored mutations in those files outside the scored set. See both output
directories under reports/mutation-report.json. No source or policy change,
no combined score and no claim for native integration.

## December 12: clipboard source capture mutation

The isolated Application selection capture has its own Complete measurement.
Same output root and threshold, unchanged production.

~~~powershell
Set-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/FileClipboardOffer.cs' --test-case-filter 'FullyQualifiedName~FileClipboardOfferTests' --break-at 95 --output "$d/offer-mutation01" --skip-version-check
Set-Location ../..
$project='tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj'; dotnet test --project $project -c Release --no-restore -- --filter 'FullyQualifiedName~FileClipboardOfferTests.CaptureWhenRequiredInputs'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/FileClipboardOfferTests.cs
Set-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/FileClipboardOffer.cs' --test-case-filter 'FullyQualifiedName~FileClipboardOfferTests' --break-at 95 --output "$d/offer-mutation02" --skip-version-check
Set-Location ../..
git diff --cached --check
~~~

offer-mutation01 failed at 87.50%, 14 killed and two missing-argument guards
survived. Use the existing null-guard assertions against the unlisted pane
case. offer-guards.log 1/1 passed and changed-file format passed.
offer-mutation02 passed at 100%, 16 killed, six compile errors outside the
score. Both reports retained under reports/mutation-report.json within
their output directories. This score applies only to FileClipboardOffer.

## December 12: copy and move skips on resume

Exercise the existing gateway and scripted provider for both transfer kinds.
A successful resume with any skipped item must still reject whole-offer
completion. Check that the non-skipped item ends at verification for a copy
with no deletion, and at source removal for a move. No native callback or
shared clipboard is involved.

~~~powershell
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteGatewayTests.ResumeAsyncWhenSkipped'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/FilePasteGatewayTests.cs
git diff --cached --check
~~~

4/4 passed (skip-copy01.log), format exit 0. The earlier mutation results
describe the earlier test inputs. No production change or new score claimed.

## December 12: identical callback failures before and after observation

The proposed ADR-0104 advisory rule needs a counterexample to inferring
non-delivery from a failed return. Use a synthetic in-process IDataObject
across two STAs. Four independent calls use marker bytes, not Shell effects.
No retry, publication, clipboard access, file transfer or product change.

D:/NeNeCommander/outputs/file-clipboard-20261208/media-20261212-04
retains plan.txt, Program.cs, project, SDK file, logs and result.json.
The existing offline source configuration was reused.

~~~powershell
dotnet restore ApartmentProbe.csproj --configfile ../NuGet.Config
dotnet build ApartmentProbe.csproj -c Release --no-restore -nr:false
dotnet bin/Release/net10.0/ApartmentProbe.dll result.json
~~~

Build passed with zero warnings. All 12 conditions passed. Four owner STA
callbacks returned E_FAIL (0x80004005). With release=0 the receiver recorded
only marker 1 of 0 and 1. With release=1 it recorded only marker 3 of 2 and
3. Each original medium remained readable on return and was released by
the caller. Both apartments exited. These controlled outcomes show why a
failure alone cannot distinguish an unrecorded advisory from a recorded one.
Keep notification uncertainty separate from file completion and never repeat
file work or infer deletion permission. This provides no Explorer evidence,
cross-process proof or decision on notification order or transport activation.

The prior skip test change also passed
`pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect`
on a655ae1 (zero findings, 15433 unresolved invocations).

## December 12: file drop guard coverage

Default reference array slots provide missing runtime collaborators without
nullable suppression. Check the four guard parameter names, null list member
refusal and zero committed bytes. No clipboard or file transfer.

~~~powershell
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileDropTests.ConvertWhenRequiredInputsAreMissing'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsFileDropTests.cs
Set-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/FileOperations/WindowsFileDrop.cs' --test-case-filter 'FullyQualifiedName~WindowsFileDropTests' --break-at 90 --output "$d/drop-mutation03" --skip-version-check
Set-Location ../..
git diff --cached --check
~~~

drop-guards.log passed 1/1, format exited 0. drop-mutation03 reached
96.34% at the unchanged 90% threshold, 79 killed and three survivors
(981, 995, 1014 as analyzed in run02), no timeouts, seven compile errors
and nine ignored outside the score. The four guard omissions are detected.
See drop-mutation03/reports/mutation-report.json. This is a codec-only result.

## December 12: simultaneous snapshots survive withdrawal

Two offline x64 diagnostics in the same file-clipboard output directory,
media-20261212-05 and media-20261212-06, reuse the offline restore, build
and execution commands from run04. Each directory retains the source, plan,
project, SDK file, logs and result.json. Both builds passed without warnings.
The custom object lives on its own pumping STA. Marshal a separate stream
to each of two simultaneous caller STAs. Both must obtain their own HGLOBAL
before either sends a synthetic marker. Both must finish their single calls
before either checks its original bytes. No global clipboard, actual Shell
advisory, external process, file operation or publication is involved.

- Run05 recorded two distinct handles and intact payloads after both calls.
  Sent [1,1] and Effects [1,1] show that per-caller single delivery permits
  two identical notifications. Ignore the inherited outer unwind check
  (no nested call in this version) and the older two-apartment wording.
- Run06 withdrew further reads at the first notification. All nine checks
  passed. Six callbacks ran on the owner. Each repeat read returned
  DV_E_FORMATETC with an empty medium. Both original snapshots remained
  readable, with the same two advisories and distinct live handles. All
  three apartments exited.

Refusing new reads cannot revoke acquired bytes. Never rely on withdrawal
or a count of callbacks to establish exclusive transfer ownership or to
authorize removal. Actual Explorer behavior across processes, a second
consumer between two different Shell formats and recreated paths still
require isolated proof. ADR-0104 remains proposed.

## December 12: ADR-0104 accepted by hide

The decision supersedes the proposed status in earlier entries. Use one
clipboard port and the existing file operation gateway. Implementation may
proceed. Keep product shortcuts and native activation disabled pending
isolated Explorer and lifetime proof. Neither the candidate callback sequence
nor a shutdown flush is authorized for use on a shared desktop. Reviewed
decision text, local links with Test-Path and git diff --check. Documentation
only, no build, test or CI required.

## December 12: session-owned paste without native activation

DualPaneSession now admits an internal paste against the active listed pane.
PaneOperationSession owns the existing gateway dispatch, conflict resume and
cancellation for the session. Only that owner retains the acquired clipboard
object. The session freezes competing actions before acquisition and through
release. A rejected or stale result performs no file work. Repeated conflict
retains the original request. Terminal success without skips may notify once.
Use the gateway outcome for file effects even when notification is uncertain.
Keep the shortcut, native adapter, publication and window shutdown unwired.

Commands from the #561 root (Release, scripted ports only):

~~~powershell
dotnet build tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -nr:false
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteSessionTests'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteSessionTests.PasteAsyncWhenCancelledInside|FullyQualifiedName~FilePasteSessionTests.PasteAsyncWhenNotAdmitted'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DualPaneConflictSessionTests|FullyQualifiedName~DualPaneCopySessionTests|FullyQualifiedName~DualPaneCreateDirectoryTests|FullyQualifiedName~DualPaneCreateTextFileTests|FullyQualifiedName~DualPaneDeletionSessionTests|FullyQualifiedName~DualPaneMoveFocusTests|FullyQualifiedName~DualPaneMoveSessionTests|FullyQualifiedName~DualPaneOperationLifetimeTests|FullyQualifiedName~DualPaneRenameSessionTests|FullyQualifiedName~DualPaneSessionTests|FullyQualifiedName~FilePasteSessionTests'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteSessionTests.PasteAsyncWhenNotificationThrows'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/IFileClipboardPort.cs src/NeNeCommander.Application/Panes/IFilePasteOffer.cs src/NeNeCommander.Application/Panes/PasteNotification.cs src/NeNeCommander.Application/Panes/OperationActivity.cs src/NeNeCommander.Application/Panes/OperationKind.cs src/NeNeCommander.Application/Panes/OperationCompleted.cs src/NeNeCommander.Application/Panes/DualPaneSnapshot.cs src/NeNeCommander.Application/Panes/DualPaneSession.cs src/NeNeCommander.Application/Panes/PaneOperationSession.cs tests/NeNeCommander.Application.Tests/FilePasteSessionTests.cs tests/NeNeCommander.Application.Tests/ScriptedPasteOffer.cs
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/FilePasteSessionTests.cs tests/NeNeCommander.Application.Tests/ScriptedPasteOffer.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --cached --check
~~~

adopt-build01 IDE0040 resolved with explicit interface visibility. Release
builds 02/03 passed without warnings. Initial CS-013 Inspect reported
DualPaneSession size 369 and handler complexity 11. Separating the gateway
lifetime resolved both. session-test01 CA2000 and IDE diagnostics resolved
by separating the scripted acquisition port from its per-call lease and
correcting the test code. session-test02 5/5, session-test03 50/50,
session-test04 2/2. The session-test03 and 05 filter is identical. After unifying completion construction and guaranteeing
refresh on advisory failure, session-test05 passed 52/52. session-test06
adds one passing transport exception test. Count 53 distinct cases, including
11 paste cases and 42 regressions for the directly shared operation owner.
No real files, clipboard or input devices used by these tests. Changed-file
whitespace passed. Final Inspect exited 0 with no findings and 15520 unresolved invocations. Earlier mutation measurements apply only to the indicated
helpers. Native interaction, shutdown drain and full integration proof remain
open for Draft #633.

## December 13: Explorer Copy preference (ADR-0105)

On the dedicated FAMICOM local console (Windows 26300 x64), hide confirmed
no concurrent use, history/sync off and disposable contents. Registry reads
for history/sync were inconclusive. The isolated COM check passed 9/9.
Explorer to Explorer copy preserved both 65-byte files (SHA-256 matched HERO).
The initial comparison used array length by mistake. Per-file comparison passed.
These observations are separate from application transfer proof.

With the 72243e9 decoder, the read-only OLE probe observed the same 118-byte
drop length for both actions. Ctrl+C returned DWORD 5 and was rejected.
Ctrl+X returned 2 and produced Move. Both preference allocations were 4 bytes.
The original file digest was unchanged. See D:/NeNeCommander/outputs/famicom-20261213
($d below), ExplorerRead/ExplorerRead-20261213-102220-876-Copy.json and
ExplorerRead/ExplorerRead-20261213-102228-450-Cut.json.

hide approved [ADR-0105](../adr/0105-explorer-copy-preference.md). Only exact
5 joins Copy. Unknown flags, Link alone and combinations with Move remain
rejected. No new operation or outbound effect. Existing request factory,
gateway, source limits and notification code are unchanged.

~~~powershell
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileDropTests'
Set-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/FileOperations/WindowsFileDrop.cs' --test-case-filter 'FullyQualifiedName~WindowsFileDropTests' --break-at 90 --output "$d/drop-mutation" --skip-version-check
Set-Location "$d/ExplorerRead5"
dotnet publish -c Release -r win-x64 --self-contained true -o dist
./dist/ExplorerRead.exe --self-test
'' | ./dist/ExplorerRead.exe
~~~

Before the fix only the new 5 case failed (25/26). Afterward 26/26 passed.
Focused mutation 19:26:39–19:27:28 JST, 96.39% against 90%. All scored
mutants at the preference check and request selection were killed. Three
surviving equality changes concern unchanged size, offset and name limits.
No whole-layer claim. The diagnostic links WindowsFileDrop.cs directly.
Six codec cases, x64 layouts and bounded medium release passed. HERO refused
normal launch (exit 2). All 198 ZIP entries and remote SHA-256 matched:
ExplorerRead5.zip 71BDD17229BDECEF2F2DE6DB531A3BC5333416DB1D7D7609BEEAED6A96A0F770.
FAMICOM readback passed 2/2 with the 2e55c3f decoder. hide reconfirmed
isolation and used Explorer on the same Inbox file. Ctrl+C (5) produced
Copy at 19:38:14 JST and Ctrl+X (2) produced Move (displayed as Cut) at
19:38:22 JST. Both returned 118 bytes and a four-byte preference, no error.
HERO compared both JSON files with the Results share using Get-FileHash
and checked the expected and observed actions, effect, lengths and pass flags.
Evidence under $d/ExplorerRead5:
- ExplorerRead5-20261213-103814-630-Copy.json
- ExplorerRead5-20261213-103822-772-Cut.json

The Inbox source SHA-256 still matched the original
123E4E5193CF9C3785575A551EF9F64E6E75657A0927C448EA7BA1C90688BD2B.
This proves Explorer-to-decoder recognition only. No paste, notification, replacement, shutdown
or shortcut activation proved by this diagnostic. Keep #633 Draft.

## December 13: Explorer Copy through FileOperationGateway

The isolated FAMICOM Paste561 diagnostic used the 2e55c3f decoder and
the existing FileOperationGateway with ProviderFileOperationPort. Only
NeNe-Paste-561.txt from the local Inbox could be copied to Results.
The harness required the known digest and refused existing targets.

Under D:/NeNeCommander/outputs/famicom-20261213/Paste561 on HERO:
~~~powershell
dotnet build -c Release -p:DefineConstants=HERO_TEST -o localtest
./localtest/Paste561.exe
dotnet publish -c Release -r win-x64 --self-contained true -o dist
'' | ./dist/Paste561.exe
~~~
Offline copy, verification, selection, effect and collision checks passed.
The distributed build refused HERO (exit 2). Paste561.zip SHA-256 was
42AC5DE810182E6169BDD1C9FD0E5BD34F8B49DFFBA9D94749A8BE4B5A65F614.

- 20:06:58 JST, Paste561-20261213-110658-810.json: admission failed
  before dispatch. Source unchanged and target absent. The exact input
  mismatch is unknown. The separate PasteCheck561 diagnostic does not
  establish the cause of this failure.
- 20:26:34 JST, Paste561-20261213-112634-698.json: hide used Explorer
  Ctrl+C and confirmed with Y. The original Paste561 reported effect 5,
  one completion, CopiedEffect then VerifiedEffect and no failure.
  HERO compared the recovered JSON against the share and checked all
  three files with Get-Item and Get-FileHash. The original, Inbox source
  and Results copy were 60 bytes each, SHA-256
  ED2F7F85640BC457D29DF091F4F24664155A8AE5CF02B05C7B0E84B6A6059611.
  See Paste561-112634-comparison.json alongside both original results.

This establishes a single same-volume copy from an Explorer offer.
The probe directly submitted the decoded request. Application Ctrl+V,
retained-object notification, Move, outbound publication and shutdown
remain unproved. Keep native activation disabled and #633 in Draft.

## December 13: live Copy publication to Explorer

On FAMICOM, hide confirmed isolation before Publish561 offered only
NeNe-Out-561.txt from Inbox. The diagnostic linked WindowsFileDrop.Encode
and EncodePreference at d6b135d and hosted its own pumping STA and IDataObject.
It kept the source open for reading. The application UI was not involved.

HERO commands in D:/NeNeCommander/outputs/famicom-20261213/Publish561:
~~~powershell
dotnet publish -c Release -r win-x64 --self-contained true -o dist
./dist/Publish561.exe --self-test
'' | ./dist/Publish561.exe
~~~
The in-process test passed format enumeration, separate media, Copy
roundtrip and refusals. Normal launch on HERO refused (exit 2). All 203
entries matched. The received Publish561.zip SHA-256 was
16A587D58E8B6AA4F203342EF4D32F521BD537C3CC0CF0273ACEE20695C0E5A5.

At 21:56:32 JST, Publish561-20261213-125632-366.json reported Pass,
TargetMatches and Replaced. HERO verified the recovered JSON against
the Results share. Get-Item and Get-FileHash confirmed the HERO original,
Inbox source and Results target each contained 60 bytes with SHA-256
5FF3E14A1512EA8E9ECC60692C285C60F206B279653E48B512B4FD25EDA4E083.
See Publish561-comparison.json in the same evidence directory.

The offer served 33 file-list reads and 89 preference reads. It refused
all 59 SetData calls by design. The diagnostic recorded neither format
nor caller for those calls. These counts cannot identify completed
transfers, callback ordering or notification acceptance. OleIsCurrentClipboard
returned S_FALSE before exit. No clear, restore or flush was requested.
This proves live single-file Copy to Explorer and observed loss of ownership.
It does not establish the replacement contents after exit, own-offer
persistence, shutdown races, Cut, or production shortcut readiness.
Keep #633 in Draft.

## December 13: controlled process exit and replacement

FAMICOM Lifetime561 (ZIP SHA-256 D70192EC089D0C062B674CFAD41DB1C63F2067E196B51FD4BC917F477FDFBC33)
used the two NeNe-Out-561.txt paths above. hide confirmed isolation.
HERO recovered both JSON files in D:/NeNeCommander/outputs/famicom-20261213/Lifetime561
and verified both against Results with Get-FileHash. Both file fixtures
still matched the original digest.

- Lifetime561-20261213-133637-730-OwnExit.json: the child owned the
  Inbox offer before normal exit (code 0). The first OleGetClipboard
  failed with CLIPBRD_E_CANT_OPEN (800401D0). No data was read.
  Persistence remains unproved. The error alone does not establish loss.
- Lifetime561-20261213-133637-878-Replacement.json: after the child
  reported ownership, the parent published the Results path. The child
  observed loss of ownership and exited normally. The parent then read
  the exact replacement Copy and still owned it. This proves that ordering
  only. No clear, restore or explicit flush occurred.

The follow-up ExitTiming561 takes three separate observations after a
single publisher exit. Keep all samples, including failures. The first
read can affect later reads. The replacement case is not repeated.
For each kit in its own named output directory, HERO ran:
~~~powershell
dotnet publish -c Release -r win-x64 --self-contained true -o dist
./dist/Lifetime561.exe --self-test
'' | ./dist/Lifetime561.exe
~~~
Use ExitTiming561.exe for the second kit. COM and dry child-process
tests passed, including retention of a simulated first acquisition error
in the timing kit. Normal HERO launch refused (exit 2). No product
activation or shutdown decision follows from these partial results.

## December 20: Surface shutdown trial

[ADR-0104](../adr/0104-file-clipboard-lifetime.md) requires both availability
after exit and preservation of newer offers. This Copy-only diagnostic uses
the draft's WindowsFileDrop codec and OLE STA. It performs no file transfer.
The production shutdown policy and key bindings remain on hold.

### Without explicit rendering

At 16:39 JST hide ran Surface561-01 on a dedicated Windows build 26300 x64
Surface. The checklist was confirmed and the in-process COM checks passed
9/9. The controller observed normal publisher exit. OleGetClipboard succeeded
at each observation. GetData for CF_HDROP returned DV_E_FORMATETC (80040064)
each time, before the Preferred DropEffect read. Both availability flags
were false. The sequence number was 11 before and after each read. A window
was reported only after the first read. These observations do not rule out
an earlier replacement or identify the opener.

| Planned ms | Observed start/end ms | Readback |
| --- | --- | --- |
| 0 | 0–4 | GetData 15: 80040064 |
| 250 | 256–256 | GetData 15: 80040064 |
| 1500 | 1507–1507 | GetData 15: 80040064 |

The three observations came from one run. Earlier reads can influence later
ones. Keep the separate December 13 acquisition failure. A fixed delay did
not recover the offer in the observed interval. Under
`D:/NeNeCommander/outputs/issue-561-surface-20261220`, the screen transcript
and pasted JSON share stem `ExitTiming561-Surface-20261220-073913-303`
with suffixes `-screen.md` and `-chat.json`. All three rows match. The pasted
data has no byte-level binding to the Surface file. ZIP SHA-256
`584B22D9391BD03156AC6F0F6F9CC7A1450705B83DDC2E8E5DE3B0788DE97C3A`.

### Conditional rendering and replacement

Surface561-02 under `D:/NeNeCommander/outputs/issue-561-surface-close-20261220`
retains the child publisher, the same 60-byte source and the three sample
targets. A separate controller can publish a second path. Pipes order the
actions without racing sleeps. A positive initial and final ownership check
and matching nonzero sequence numbers allow a single OleFlushClipboard.
There is no clear, restore or retry. The last check and the call are separate.
The trial cannot establish atomicity between them.

| Case | Controlled order | Required observation after child exit |
| --- | --- | --- |
| BeforeFlush | Controller replaces after close begins, before final guard | Skip rendering. Controller still owns the exact replacement Copy. |
| AfterFlush | Controller replaces after successful rendering, before publisher exit | Controller still owns the exact replacement Copy. |
| OwnExit | No replacement | Both formats available and exact original Copy after successful rendering. |

Each sample checks the single decoded path and Copy effect. Wrong ownership,
unexplained sequence movement or an incomplete run blocks acceptance. A result
from a live controller does not prove persistence after that controller exits.

HERO commands in the respective output roots, using the pinned SDK and
the existing #561 build inputs (draft 4e958bd for the second trial):

~~~powershell
dotnet publish src/ExitTiming561.csproj -c Release -r win-x64 --self-contained true -o Surface561
& ./Surface561/ExitTiming561.exe --self-test
'' | ./Surface561/ExitTiming561.exe
dotnet publish src/Close561.csproj -c Release -r win-x64 --self-contained true -o SurfaceClose561
& ./SurfaceClose561/Close561.exe --self-test
'' | ./SurfaceClose561/Close561.exe
~~~

Both builds and offline tests passed. Normal redirected launches refused
with exit 2. The second self-test passed COM 9/9, admission 32/32, media
and refusal checks, three dry child handshakes and negative verdict checks
including the two earlier error types. No live clipboard use on HERO.
SurfaceClose561.zip contains 200 entries checked against the staged files
by length and SHA-256, 44,465,817 bytes compressed, SHA-256
`56F93D6F02D9398C0B8641EF80E0695F80597D9B72452A869A6E0015334810A9`.

### Surface561-02 live result, 17:06 JST

hide ran `Close561.exe` with `TEST` on Windows build 26300 x64. The local
isolation checklist was confirmed and COM passed 9/9. The controller
recorded three normal child exits and **2/3 cases passed**. Each row is a
single ordered run. Times are milliseconds after observing the child exit.

| Case | Close and ownership | Readback at actual start times |
| --- | --- | --- |
| BeforeFlush | Sequence 39 to 44. Final owner check S_FALSE. Rendering skipped. | Exact replacement Copy at 1, 254 and 1502 ms. |
| AfterFlush | Render succeeded, sequence 49 to 51. Replacement at 56. | Exact replacement Copy at 0, 259 and 1509 ms. |
| OwnExit | Render succeeded, sequence 61 to 63. | GetData 49318 failed with 800401D0 at 0–3 ms. Exact original Copy at 256 and 1502 ms. **Failed.** |

The controller retained the replacement in all six relevant observations.
Both formats were advertised in all nine observations. Each read ended
with the same sequence number it started with. In OwnExit the first call
to OleGetClipboard and the CF_HDROP read succeeded. The next request for
Preferred DropEffect failed with CLIPBRD_E_CANT_OPEN. The registered
format number is specific to this run. This is separate from the December
13 acquisition failure and the missing formats in Surface561-01. No
window was reported at the sample boundaries. The cause remains unknown.

Both later reads succeeded without republishing. They do not erase the
first failure or establish a safe wait duration. Do not guess Copy or
dispatch a transfer when a present preference cannot be read. Keep the
last-check-to-render race and immediate availability unresolved under
ADR-0104. No repeated live run, automatic retry, product activation or
integration follows from this trial.

HERO retained `Close561-20261220-080610-299.jsonl` in the Surface561-02
output root. The received download and saved copy both measured 2,524
bytes with SHA-256
`0FE394DD7DAF7490C1D2645F358E134A3703B5BA6354BAF3B1230BBBC4046C21`.
No separate digest was collected at the Surface. HERO used
`Get-FileHash -LiteralPath $source` and `Get-FileHash -LiteralPath $dest`,
then `Get-Content -LiteralPath $dest | ForEach-Object { ConvertFrom-Json -InputObject $_ }`.
The five records matched the expected kit, case order and summary.
Independent checks of the guards, HRESULTs, replacement ownership, three
timestamps per case, sequence numbers, format flags and readbacks yielded
3/3, 3/3 and 2/3 exact reads respectively.

### Surface561-03 live result, 17:53 JST

This diagnostic distinguishes immediate readback, controlled contention
and a replacement **between** the last ownership check and OleFlushClipboard.
The Windows 26300 x64 run confirmed isolation, COM 9/9 and normal child
exits. It used one original publication for Own and Hold, then a fresh
publisher and a separate controller's replacement for Late.

| Case | Observed | Conclusion |
| --- | --- | --- |
| Own | Flush returned S_OK, sequence 12 to 14. The read started 1.5076 ms after observing exit and completed at 7.5806 ms. | Exact original path and Copy. One immediate success. |
| Hold | After the file list read, a helper held OpenClipboard(NULL) across the Preferred DropEffect request. It signalled HELD and exited with code 0 on release. Sequence stayed 14. | GetData 49315 returned 800401D0 at the intended stage. The controlled failure reproduced the symptom. |
| Late | The publisher observed ownership twice at sequence 19. A pipe barrier allowed the controller to publish sequence 24 before the admitted flush. The old flush returned 80004005 (E_FAIL). | The exact new path and Copy were readable after publisher exit. Sequence stayed 24 and the controller retained ownership before and after readback. |

The holder only opened and closed the clipboard. It never read or wrote
data. Both formats were advertised and all three window probes were false
even with the deliberate hold. A null [open window](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getopenclipboardwindow)
cannot exclude contention. The format ID is per run. This shows one
sufficient cause of the earlier symptom, without identifying the opener
or proving what occurred in Surface561-02. Keep that failed observation.

The late injection was restricted to a known test controller window and
matching replacement sequence. The old offer served zero file and effect
callbacks. The controller recorded zero extra renders before inspection.
The preservation verdict depends on the actual replacement and ownership,
not the generic failure code. Never classify E_FAIL as evidence of safe
replacement or automatically retry a failed flush. The controlled case
does not make the check and call atomic or guarantee arbitrary competing
publishers. No Cut, transfer, Explorer interaction or production activation
is established. [ADR-0104](../adr/0104-file-clipboard-lifetime.md) still
requires safe handling of unreadable preferences and independent shutdown
and notification proof.

HERO kept the sources, packages and received `Race561-20261220-085320-856.jsonl`
under `D:/NeNeCommander/outputs/issue-561-surface-race-20261220`.
The 1,585-byte download and retained copy matched by Get-FileHash, SHA-256
`A1F89C974AD044E0F51FD776DADC1C7AD11685AAF3536DA85B6168CD202337D3`.
The same JSONL readback procedure as Surface561-02 checked all five rows,
including phase timing, live format ID, guards, sequence and owner samples,
holder release, callbacks, decoded results and summary. No independent
Surface digest or evidence distinguishing the two package layouts was supplied.

~~~powershell
dotnet publish src/Race561.csproj -c Release -r win-x64 --self-contained true -o Race561
& ./combined/Race561.exe --self-test
'' | ./combined/Race561.exe
~~~

Build and offline COM, admission, simulated preference failure, handshake
and negative verdict tests passed. Redirected normal input was rejected
(exit 2). The four-file supplement matched 192 shared dependencies in
the previous kit. Running `./Race561.exe --self-test` in the supplement
alone failed before application startup (missing hostpolicy.dll on HERO).
The Surface launch failure was reported without an error transcript.
A complete package with the same tested executable and an error-retaining
launcher passed length and SHA-256 checks for all 201 entries. Running
`'' | & ./patch-only-check/Start-Race561.cmd` stopped on missing hostfxr.dll
(exit 3). `'' | & './full check/Start-Race561.cmd'` reached the application's
redirected input refusal (exit 2). Neither launch check used the live HERO
clipboard.

## December 20: retained Windows offer reader

On a9569ac plus the seven C# inputs in this change, WindowsFileDropReader
consumes one borrowed IDataObject synchronously on the caller's STA.
It neither obtains nor releases the outer object. The eventual port must
own it through conflict, notification and shutdown. No global clipboard
access, keyboard registration, publication, flush, retry or worker was
added. The reader returns the existing WindowsFileDrop.Decode / FilePasteRequest
result. No new execution path or file authority is granted.

- ADV-016. GetData once for CF_HDROP. A registered preference with a
  successful QueryGetData gets one read. Even DV_E_FORMATETC on that
  read or the Surface CLIPBRD_E_CANT_OPEN yields InvalidOffer, never Copy.
  A failed registration, ambiguous query, or failed file read also refuses.
- Only a query returning DV_E_FORMATETC plus a complete DATADIR_GET list
  containing CF_HDROP and omitting the preference allows the absent default.
  Refuse incomplete, contradictory or oversized lists. The conservative
  local cap is 256 descriptors plus one end check. This may reject a
  legitimate non-enumerating or unusually large offer. Enumeration is
  corroboration, not a claim of atomicity or trust in a foreign provider.
- Check GlobalSize before locking or copying. Limit CF_HDROP to 1 MiB,
  and the preference allocation to 64 bytes including allocator slack.
  Only its first DWORD is decoded. Return each successful medium through
  ReleaseStgMedium, including provider-owned and refused media. Release
  target-device memory and the unique enumerator on the same thread.
- ADV-005. Cancellation between provider calls stops acquisition. A call
  in progress may still block. The application must retain its existing
  cancellation and stale-result checks. Reuse the unchanged 72243e9
  FilePasteSessionTests.PasteAsyncWhenOfferIsInvalidRefusesBeforeGatewayAsync
  result for InvalidOffer (no gateway or notification). No direct port
  integration is claimed.

Focused Release commands from the issue worktree:

~~~powershell
$out='D:/NeNeCommander/outputs/issue-561-ole-read-20261220'
dotnet build src/NeNeCommander.Infrastructure.Windows/NeNeCommander.Infrastructure.Windows.csproj -c Release --no-restore
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileDropReaderTests'
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileDropReaderTests' --coverage --coverage-output-format cobertura --coverage-output "$out/reader.cobertura.xml"
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileDropReaderTests' --coverage --coverage-output-format cobertura --coverage-output "$out/reader-final.cobertura.xml"
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileDropReaderTests' --coverage --coverage-output-format cobertura --coverage-output "$out/reader-com.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/FileOperations/INativeWindowsFileOffer.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/INativeWindowsOfferFormats.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileDropMedium.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileDropReader.cs tests/NeNeCommander.Infrastructure.Windows.Tests/OwnedFileDropOffer.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsFileDropReaderTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/IOwnedFileDropOffer.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --cached --check
~~~

The first build rejected a direct COM type pattern and an unused import.
The revised build passed. Test compilation rejected a managed implementation
of the consumer-only generated interfaces, style violations and then token
position. The first fixture projected the framework IDataObject and IEnumFORMATETC
as COM objects, testing the generated consumer against a separate ABI
declaration. First 19 passed, then 21 on STA including pUnkForRelease
reference balance on success and refusal. The first coverage report missed
GlobalLock refusal after valid size. Inject only the failed lock on a real
owned allocation, verify one attempt and no query. Also cancel inside each
GetData. These 23/23 passed. The first commit hook then flagged the required
managed SetData boolean parameter under CS-002. The final test-only COM
producer declares the consumed IDataObject prefix with native 32-bit BOOL
and PreserveSig on GetData. Keep the framework FORMATETC, STGMEDIUM and
IEnumFORMATETC. This also permits a direct S_FALSE read refusal test.
Final x64 Release 24/24 passed, none skipped. No desktop clipboard or
filesystem transfer was used.

QLT-008 focused reader-com.cobertura.xml records WindowsFileDropReader
53/53 lines and 32/32 branches, WindowsFileDropMedium 51/51 and 22/22.
No gaps reported in those two classes. This does not cover the OS, generated
marshalling internals, hostile native memory corruption or a whole layer.
Format passed and CS-013 Inspect reported no findings. Retain the reports
and logs under $out for the unfinished draft. The normal Commit hook applies.
No unrelated suite, mutation of native pointer arithmetic or full CI requested.

Acceptance remains blocked under ADR-0104. The next boundary is retaining
and releasing the exact offer on its apartment in the actual port. Recheck
interprocess behavior, Explorer interoperability, lifetime through shutdown,
replacement, notification and physical input before activation. The December
20 Surface results above used diagnostic binaries, not this reader.

## December 20: OLE acquisition and lifetime

Draft #633 on db82d39 plus this change. Under ADR-0104 and ADR-0071,
WindowsFileClipboardPort implements the existing application port. Its single
STA owns OLE initialization, one admission slot and the exact unique wrapper
until the owner releases the offer. There is no pending operation queue or
new transfer command. The two application interfaces and the closed advisory
result cross the assembly boundary without exposing COM. The session entry
remains internal. There is no UI composition or product activation.

- Close refuses admission, cancels acquisition and drains through OleUninitialize.
  The port does not issue cancellation to an already delivered session. The
  session must cancel or resolve its conflict and dispose that offer before
  the host awaits the port's final shutdown. Shutdown may wait on a foreign
  call. Duplicate and stale disposal cannot release a replacement.
- The worker never holds the admission lock across native work or message
  dispatch. A failed read releases the wrapper before returning a refusal.
  An unexpected apartment fault reaches the acquisition or release waiter
  and shutdown. NotifyAsync always reports Refused without sending SetData.
- The reader, codec, gateway and conflict policy are unchanged. Reuse the
  prior 24 reader tests for wire and medium behavior. The two focused suites
  below separately exercise the port with real local COM wrappers and the
  existing session with its controlled port. They do not prove a composed UI.

Focused Release commands from the issue worktree:

~~~powershell
$out='D:/NeNeCommander/outputs/issue-561-ole-lifetime-20261220'
dotnet build src/NeNeCommander.Infrastructure.Windows/NeNeCommander.Infrastructure.Windows.csproj -c Release --no-restore
dotnet restore src/NeNeCommander.Presentation.WinUI/NeNeCommander.Presentation.WinUI.csproj --locked-mode -p:Configuration=Release
dotnet build src/NeNeCommander.Presentation.WinUI/NeNeCommander.Presentation.WinUI.csproj -c Release --no-restore
pwsh -NoProfile -File ./eng/verify-record-closure.ps1 -Mode Product
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteSessionTests'
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileClipboardPortTests' --coverage --coverage-output-format cobertura --coverage-output "$out/port.cobertura.xml"
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileClipboardPortTests' --coverage --coverage-output-format cobertura --coverage-output "$out/port2.cobertura.xml"
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileClipboardPortTests' --coverage --coverage-output-format cobertura --coverage-output "$out/port3.cobertura.xml"
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileClipboardPortTests' --coverage --coverage-output-format cobertura --coverage-output "$out/port4.cobertura.xml"
$dll=(Resolve-Path 'src/NeNeCommander.Infrastructure.Windows/bin/Release/net10.0-windows10.0.26100.0/NeNeCommander.Infrastructure.Windows.dll').Path
dotnet run --project "$out/pump/Pump.csproj" -c Release -- $dll
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/IFileClipboardPort.cs src/NeNeCommander.Application/Panes/IFilePasteOffer.cs src/NeNeCommander.Application/Panes/PasteNotification.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/IWindowsClipboardSource.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardSource.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFilePasteOffer.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardApartment.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileClipboardPort.cs tests/NeNeCommander.Infrastructure.Windows.Tests/TestClipboardSource.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsFileClipboardPortTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --cached --check
~~~

Build ownership and unused-return diagnostics were corrected. The first
CS-002 inspection needed the missing Presentation assembly. Locked restore
and Release build passed, then 178 abstract records and 161 visible closed
roots gave zero failures. The 11 FilePasteSessionTests passed. Test compilation
initially rejected a directly constructed COMException and later detected a
test lease disposal path. Use the HRESULT translation and awaited disposal.
The first nine Windows tests all failed on CoWaitForMultipleHandles returning
0x80004021 here. Keep the failed report as partial. The single replacement
pump uses [MsgWaitForMultipleObjectsEx](https://learn.microsoft.com/windows/win32/api/winuser/nf-winuser-msgwaitformultipleobjectsex)
and rechecks ownership after at most one dispatched message. Nine passed,
then eleven with a null object and a worker fault. CS-013 inspection rejected
primary constructor syntax. Use an explicit constructor. Final x64 Release
12/12 passed including a wait fault after delivery. Format passed. Final
CS-013 Inspect reported zero findings.

QLT-008 review of port4.cobertura.xml and separate evidence:

- Verified native reference count above baseline while retained and back to
  baseline on release, late cancellation, read refusal and post-delivery fault.
  One STA was reused across replacements. Close during blocked GetData did
  not complete before the test released the call. The unobserved cancellation
  filter alternative does not turn an unrelated error into a normal refusal.
  Cancellation checks with the linked token end at handoff. Both phases of
  unexpected worker failure have explicit waiter assertions.
- The suite exercised event wakeup. The separate local pump probe posted
  through a WindowsFormsSynchronizationContext from another thread to the
  actual WindowsClipboardApartment. The callback ran on its owner STA 4 and
  the worker drained. It used no shared clipboard. A wake with no queued
  message simply returns to the ownership check. Native wait failure itself
  was not forced using an invalid handle. The controlled wait exception
  tested propagation and release. Retain logs, reports and the probe under
  $out while the draft remains open.
- WindowsClipboardSource.RegisterPreference and Acquire remain unexecuted.
  No global reads or writes, Explorer, live transfer or interprocess proof
  here. [OleGetClipboard](https://learn.microsoft.com/windows/win32/api/ole2/nf-ole2-olegetclipboard)
  retains provider resources. Verify consequences across long conflicts and
  replacement on an isolated Windows desktop before activation.

Acceptance remains blocked. Still required are isolated acquisition and
Explorer proof, safe publication and replacement across shutdown, advisory
safety, host close ordering and keyboard/IME acceptance. No release, full
gate, broad mutation or publication was requested by this focused change.

## December 20: immutable outbound IDataObject

Draft #633 on 1390a98 plus this change. WindowsClipboardData prepares a
single read-only object from captured paths and Copy or Move. It calls the
existing WindowsFileDrop encoders before exposing an object. No clipboard
or file access, pane lookups or deletion callbacks are part of rendering.
No selection logic, execution route, content conversion or dependency added.

The shared source-generated IDataObject now has all nine slots. Only
CF_HDROP and the registered Preferred DropEffect are readable.
[QueryGetData](https://learn.microsoft.com/en-us/windows/win32/api/objidl/nf-objidl-idataobject-querygetdata)
and GetData validate the same format, device, aspect, index and HGLOBAL
mask. Each read returns a new zero-initialized movable allocation. A failed
write does not transfer a handle. Refusing SetData leaves the caller's
medium intact regardless of the release flag. No outgoing advisory or
incoming subscription is enabled.

Use [SHCreateStdEnumFmtEtc](https://learn.microsoft.com/en-us/windows/win32/api/shlobj_core/nf-shlobj_core-shcreatestdenumfmtetc)
for independent GET cursors with exactly two descriptors. The shared ABI
passes the enumeration pointer directly. On import the reader wraps the
successful result uniquely, then releases the wrapper and original owned
reference on the same STA. No absence default on enumeration failure.

Focused Release commands from the issue worktree:

~~~powershell
$out='D:/NeNeCommander/outputs/issue-561-ole-export-20261220'
dotnet build src/NeNeCommander.Infrastructure.Windows/NeNeCommander.Infrastructure.Windows.csproj -c Release --no-restore
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileDropReaderTests|FullyQualifiedName~WindowsFileClipboardPortTests'
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsClipboardDataTests' --coverage --coverage-output-format cobertura --coverage-output "$out/data1.cobertura.xml"
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsClipboardDataTests|FullyQualifiedName~WindowsFileDropReaderTests|FullyQualifiedName~WindowsFileClipboardPortTests' --coverage --coverage-output-format cobertura --coverage-output "$out/data2.cobertura.xml"
dotnet run --project "$out/shell/ShellRead.csproj" -c Release
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/FileOperations/INativeWindowsFileOffer.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileDropReader.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileDropMedium.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardData.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsClipboardDataTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --cached --check
~~~

Initial build stopped on IDE0046. After correction, 36 existing reader
and lifetime cases passed. First 12 outbound cases passed. Added canonical
format and missing pointer checks, failed allocation and lock, and checked
the actual DWORD after rejected SetData. Because the medium and ABI are
shared, the final x64 Release run includes all three impacted classes:
14 outbound, 24 reader and 12 lifetime cases passed (50/50, zero skipped).
Format and CS-013 Inspect passed with zero findings. Unchanged application
capture and codec inputs reuse the existing FileClipboardOfferTests and
WindowsFileDropTests evidence. No whole-layer coverage or CI claim.

QLT-008 focused data2.cobertura.xml and separate Windows evidence:

- WindowsClipboardData covered 66/66 lines and all measured branches.
  Ordered Unicode round trips passed through the generated COM producer and
  consumer after clearing the original source array. The framework's typed
  IEnumFORMATETC observed exactly the two intended descriptors. Refusals,
  independent handles, registration bounds and unchanged caller-owned bytes
  have direct assertions.
- WindowsFileDropMedium 80/80 lines. Only the 32-bit FORMATETC stride
  alternative was unobserved on x64. WindowsFileDropReader 59/59 lines.
  A non-null successful enumerator without the required COM interface was
  not fabricated. The type guard refuses it before calling Next. The
  controlled provider implements the declared interface and failed or
  inconsistent lists are covered. This does not certify arbitrary malformed
  native pointers or other architectures.
- Independent process-local probe ShellRead uses the Release assembly and the
  framework's IDataObject, without WindowsFileDropReader. For each of Copy
  and Move it cleared the input array, retrieved CF_HDROP twice and verified
  both paths in order via [DragQueryFileW](https://learn.microsoft.com/en-us/windows/win32/api/shellapi/nf-shellapi-dragqueryfilew),
  including Japanese and a surrogate pair. It read the logical preference
  between calls (1 then 2 in the respective runs) and released each medium.
  Both passed. Retain the probe, logs and reports under $out for this draft.

Activation remains blocked under ADR-0104. No OleSetClipboard, live clipboard,
Explorer transfer, external Cut completion, shutdown flush or shortcut was
exercised or enabled. Next connect the captured offer to publication on the
same retained STA. Still require isolated replacement and exit proof before
activation. The private probe makes no claim about the live Shell consumer.

## December 20: publication on the retained STA

Draft #633 on 1c0b7fe plus this change. DualPaneSession.PublishAsync is an
internal entry. PaneOperationSession captures selected paths or focus once
with FileClipboardOffer.Capture, installs cancellation and publishes the
existing pending activity before the first await. The session restores the
prior activity on return. No request enters FileOperationGateway. The port
receives the ordered list and Copy or Move, never a pane or a delete command.

WindowsFileClipboardPort takes a bounded snapshot and shares one admission
slot, wake event and pumping STA with paste. It rejects competitors instead
of queuing them. Registration, encoding, one publication and a check of the
same IDataObject run off the UI thread and outside the admission lock.
Close stops admission, cancels work before submission and drains an in-flight
call. Escape or close cannot undo a submitted write. A registered object
owns its captured bytes independently of the initiating pane.

| Publication observation | FileClipboardPublication |
| --- | --- |
| No submission, including invalid input or observed early cancellation | Refused |
| Set succeeded and the ownership check returned S_OK | Published at the check only |
| Set succeeded and the ownership check returned S_FALSE | Replaced |
| Failed or indeterminate write, indeterminate check or cancelled port without an outcome | Uncertain |

[OleSetClipboard](https://learn.microsoft.com/en-us/windows/win32/api/ole2/nf-ole2-olesetclipboard)
retains the object's COM reference for delayed rendering.
[OleIsCurrentClipboard](https://learn.microsoft.com/en-us/windows/win32/api/ole2/nf-ole2-oleiscurrentclipboard)
observes ownership at one instant. Never retry, clear, restore an older
clipboard, infer file effects or flush on the strength of that observation.
No retained Cut indication or advisory is enabled. The dormant adapter has
no exit persistence policy yet. A live publication may become unavailable
when OLE shuts down. Do not enable it until ADR-0104's exit conditions pass.

Focused Release commands from the issue worktree:

~~~powershell
$out='D:/NeNeCommander/outputs/issue-561-ole-publish-20261220'
dotnet build src/NeNeCommander.Infrastructure.Windows/NeNeCommander.Infrastructure.Windows.csproj -c Release --no-restore
pwsh -NoProfile -File ./eng/verify-record-closure.ps1 -Mode Product
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FileClipboardOfferTests|FullyQualifiedName~FileClipboardPublicationTests' --coverage --coverage-output-format cobertura --coverage-output "$out/app.cobertura.xml"
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileClipboardPortTests|FullyQualifiedName~WindowsClipboardPublicationTests' --coverage --coverage-output-format cobertura --coverage-output "$out/win.cobertura.xml"
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileClipboardPortTests|FullyQualifiedName~WindowsClipboardPublicationTests' --coverage --coverage-output-format cobertura --coverage-output "$out/winfinal.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/DualPaneSession.cs src/NeNeCommander.Application/Panes/FileClipboardPublication.cs src/NeNeCommander.Application/Panes/IFileClipboardPort.cs src/NeNeCommander.Application/Panes/PaneOperationSession.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/IWindowsClipboardSource.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardSource.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileClipboardPort.cs tests/NeNeCommander.Application.Tests/FileClipboardPublicationTests.cs tests/NeNeCommander.Application.Tests/ScriptedPasteOffer.cs tests/NeNeCommander.Infrastructure.Windows.Tests/TestClipboardSource.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsClipboardPublicationTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --cached --check
~~~

Corrected the initial missing System import, ownership diagnostic on paste
handoff and conditional style findings. Build succeeded with zero warnings.
The public result has four closed alternatives. CS-002 checked 179 abstract
records and 162 visible closed roots with zero failures. Application passed
21/21. Windows passed 24/24 then 26/26 with the two pre-worker cancellation
cases. Final total 47 with no skips. Format passed. CS-013 Inspect reported
zero findings. Reuse the unchanged 1c0b7fe medium and Shell parser evidence.
No broad regression or release gate is claimed.

QLT-008 review of app.cobertura.xml and winfinal.cobertura.xml:

- FileClipboardPublicationTests proves selected paths, focus fallback,
  frozen input, Escape, no file effects and preservation of a late result.
  All measured lines and branches in PaneOperationSession.PublishAsync ran.
  The four unused RestrictDerivation methods are compiler barriers under
  ADR-0073 and have no runtime callers.
- WindowsClipboardPublicationTests proves the same STA as paste, reentrant
  rendering of the original names after changing the caller's array, exact
  object identity, admission in both directions, pre-submission denial,
  ambiguous errors, fault propagation and replacement while closing. Both
  first-provider guards ran. The nested Publication class had no measured
  gaps. The remaining alternative in the acquisition cancellation filter
  belongs to paste, covered by the earlier review.
- The two suites use independent controlled ports. The global OLE calls
  in WindowsClipboardSource are intentionally unexecuted on the shared
  desktop. This does not prove global registration, interprocess ownership,
  actual Explorer transfers, post-exit availability or host close ordering.
  Retain reports and logs under $out for the open draft.

Activation is still blocked. The next proof needs the new registration
path on an isolated Windows desktop, including immediate replacement,
close during publication and exact bytes after exit. Keep product shortcuts,
composition and external completion notifications disabled.

## December 20: registration kit 04

Register561-04 targets the dormant publication path from 812908f. No
production inputs changed. The standalone x64 diagnostic compiles the
eleven clipboard sources from Infrastructure.Windows directly and references
the existing Release Application and Domain binaries. Its controlled
IWindowsClipboardSource uses CoMarshalInterThreadInterfaceInStream and
CoGetInterfaceAndReleaseStream between separate pumping port apartments.
No shared clipboard is accessed by the self-test.

In D:/NeNeCommander/outputs/issue-561-registration-20261220 with the pinned
SDK and local packs, the initial self-test passed Copy and Cut. The final
version adds delayed readback from a second publisher after disposing the
first publisher's apartment. Both names in each batch, order, destination
and exact operation were checked. No file request was executed.

~~~powershell
dotnet publish src/Register561.csproj -c Release -r win-x64 --self-contained true -o kit
& ./kit/Register561.exe --self-test
dotnet publish src/Register561.csproj -c Release -r win-x64 --self-contained true -o Register561-04
& ./Register561-04/Register561.exe --self-test
'' | & ./Register561-04/Register561.exe
& './extracted check/Register561-04/Register561.exe' --self-test
'' | & './extracted check/Register561-04/Start-Register561.cmd'
Get-FileHash -Algorithm SHA256 ./Register561-04.zip
git diff --cached --check
~~~

Final self-test passed 3/3 and the admission truth table passed 128/128.
Only the final package is intended for isolated use. Register561-04.zip
contains the full runtime, launcher and instructions, excluding PDBs.
All 199 entries matched by count and individual SHA-256 after extraction.
The archive is 44385232 bytes, SHA-256
3385CF4803C151A5CA73B430206D62ACACDB232029C614793244870B439DE5B6.
The extracted copy repeated the passes. Both redirected normal launch
checks stopped before global access (exit 2). The launcher kept the
result visible and no live JSONL was produced. Retain the kit and source
in the same D output directory for the unfinished work.

The live branch remains unexecuted. It requires an isolated local Windows
11 x64 test console, ordinary local privileges, no enabled history or sync
detected and explicit TEST confirmation. It rejects HERO. It can replace
clipboard contents up to three times without restoration. Only synthetic
paths are used. The planned observations are Copy, Cut, and a replacement
Copy before and after stopping the old apartment. Later global reads and
replacements require the process to own the clipboard. An ownership check
is not atomic. The safety boundary still requires an isolated machine.

No live OLE success, cross-process Explorer transfer, simultaneous external
replacement or post-process persistence follows from this diagnostic.
The latter still requires separate proof under ADR-0104. Do not activate
shortcuts, advisory delivery or exit flushing based on this test.

## December 20: observe the last publication at close

The Windows port now keeps at most one confirmed outbound identity on its
own STA. WindowsClipboardPublisher owns the existing submission and ownership
mapping. A refusal before submission leaves the prior identity alone. Clear
the local reference before attempting the next write. If delivery or ownership
is uncertain, keep that outcome without falling back to an older identity.
A known replacement stays retired. These rules never clear the clipboard.

On normal close, finish admitted work and release the exact paste wrapper
before observing a still-confirmed publication once on that same STA outside
the gate, before OleUninitialize. Repeated disposals join the same lifetime.
ExitPublication exposes the last observation only after successful apartment
shutdown. Refused means nothing reached submission. Published means the
identity matched at the observation point only. The observation grants no
authority to flush, retry, restore or run file operations.

Focused ADR-0061 scope covers the port, publication, held acquisition and
close. No new native API, format, application contract or UI activation.
Reuse prior decoder, exporter and application proofs for unchanged inputs.

~~~powershell
$out = 'D:/NeNeCommander/outputs/issue-561-ole-close-20261220'
dotnet build src/NeNeCommander.Infrastructure.Windows/NeNeCommander.Infrastructure.Windows.csproj -c Release --no-restore
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileClipboardPortTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardCloseTests' --coverage --coverage-output-format cobertura --coverage-output "$out/winfinal.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileClipboardPort.cs tests/NeNeCommander.Infrastructure.Windows.Tests/TestClipboardSource.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardPublisher.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsClipboardCloseTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location $out
dotnet run --project ./src/Observe561.csproj -c Release
Pop-Location
git diff --cached --check
~~~

- The initial build reported IDE0032. The final Release test build used
  an auto-property with a guarded getter and passed 36/36, including ten
  close cases. Formatting passed. CS-013 reported zero findings.
- Cobertura showed all lines and branches of WindowsClipboardPublisher
  and the nested Publication covered. WindowsFileClipboardPort had all
  lines and 98% branches. Its only gap was the previously reviewed
  acquisition cancellation exception filter at line 206. No exemption.
- The separate Observe561 diagnostic links the changed port and publisher,
  excludes WindowsClipboardSource and has no global clipboard mode. It passed
  Copy, Cut, replacement before the final check and replacement between
  sampling identity and returning the answer (4/4). It marshals real COM
  interfaces between STA threads and checks both Unicode names, order,
  operation and destination. The private transport captured both formats
  from the winning object, released the media and decoded the owned bytes
  after all three apartments stopped. The newer offer was also read from
  another STA after the first publisher stopped.
- In the last case the old owner still received Published. Only the
  diagnostic's private lock and second identity comparison prevented
  capturing the stale bytes. That lock cannot exclude another process.
  This is a counterexample to treating an observation as permission,
  not a claim about Windows flush behavior. No global reads, writes or
  flushes, file effects or interactive desktop changes were exercised.
  Keep this diagnostic under the D output directory while #561 is open.
  Kit 04 remains a separate earlier snapshot.

ADR-0104 still requires isolated Windows post-process readback and preservation
of a newer external offer, actual host drain, Explorer interoperability and
advisory safety. No persistence strategy was enabled.

## December 20: isolated paste advisory

The existing PaneOperationSession completion check remains the only caller
after a verified transfer. In WindowsFileClipboardPort the retained lease
can now claim one advisory, including a claim cancelled before dispatch.
Only an IIsolatedPasteSource supplies the candidate format IDs. The actual
WindowsClipboardSource does not implement that contract and cannot send
this advisory. No system format registration or UI activation was added.

The owning STA uses the exact acquired object and decoded request after
its message pump wakes. No gate spans SetData. Never reacquire, dispatch
a file operation or retry. Validate registered IDs against the preference
format and each other before the Move sequence. Copy sends Performed=1.
Move sends Performed=0, then PasteSucceeded=2 only after S_OK and another
cancellation check. Never send Performed=2. Each DWORD is in an independent
movable HGLOBAL borrowed with fRelease=FALSE, released by the caller even
on failure. A pre-call refusal differs from a nonzero result or incomplete
sequence, which remains uncertain. This cannot change verified file effects.

Focused ADR-0061 scope includes the Windows lease and shared port, lifecycle
and publication, and the reader because its private COM fixture now exposes
the SetData slot with raw pointers and preserved HRESULTs. Reuse the earlier
application completion, conflict, refresh and gateway tests for unchanged
inputs. No new dependency, native import or global data path. Keep the
ADR-0104 trust-boundary review and isolated acceptance open before activation.

~~~powershell
$out = 'D:/NeNeCommander/outputs/issue-561-ole-advisory-20261220'
dotnet build src/NeNeCommander.Infrastructure.Windows/NeNeCommander.Infrastructure.Windows.csproj -c Release --no-restore
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileClipboardPortTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsPasteAdvisoryTests|FullyQualifiedName~WindowsFileDropReaderTests' --coverage --coverage-output-format cobertura --coverage-output "$out/advisory.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFilePasteOffer.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileClipboardPort.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/IIsolatedPasteSource.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsPasteAdvisory.cs tests/NeNeCommander.Infrastructure.Windows.Tests/IOwnedFileDropOffer.cs tests/NeNeCommander.Infrastructure.Windows.Tests/OwnedFileDropOffer.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsPasteAdvisoryTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location $out
dotnet run --project ./src/Advisory561.csproj -c Release
Pop-Location
git diff --cached --check
~~~

- Corrected IDE0046 in the sequence and IDE0055, IDE0017 and CA2000 in
  the fixtures. Release test build passed 79/79 including 19 new cases.
  Formatting passed and CS-013 reported zero findings.
- The private tests cover byte values and format order, replacement,
  reentrant duplicate claims, stale leases, allocation failure, invalid
  identifiers, unexpected request type, failed or positive nonzero HRESULTs,
  pump failure and interruption by Escape, release or close while the
  medium is borrowed. The receiver reads the medium after interruption.
  Reference counts return to baseline and the waiting tasks settle.
- Cobertura: WindowsFilePasteOffer had all lines and branches. The port
  retained its previously reviewed acquisition cancellation filter gap
  (line 207), with all lines covered. WindowsPasteAdvisory had all branches
  and 95.24% lines. The defensive COMException handler at lines 95 and 97
  was not entered. The PreserveSig slot returns receiver failures directly
  as HRESULTs, including E_FAIL across apartments. Those failure paths
  exercised uncertainty and release. A managed COM interop exception at
  the call boundary remains unobserved. No exception injection through
  unrelated cancellation code and no exemption.
- The D-only Advisory561 diagnostic linked the changed adapter sources,
  excluding WindowsClipboardSource. A private COM stream connected two
  real pumping STA ports. Copy, Move, rejection of the first Move call
  and rejection of the second passed 4/4. All callbacks ran on the
  publisher's thread, distinct from the reader. A nested file-list read
  left the borrowed bytes intact. The successful sequences were 1 and
  0 then 2. E_FAIL on call one stopped at 0. E_FAIL on call two stopped
  after 0 then 2. Both were uncertain. All duplicate claims were refused.
  Retain that source and evidence in the same D directory for open #561.

No shared clipboard, Explorer, user input or actual file transfer was used.
This is an isolated candidate only. Competing consumers, recreated paths,
interprocess behavior and actual Explorer acceptance still require proof.
No host shutdown persistence or shortcut behavior is claimed.

## December 20: competing consumers and recreated paths

**Move activation blocked by a reproduced late-inspection hazard.**
A consumer holding an old CF_HDROP list can first inspect the named entry
after another consumer has moved it and a different file exists at that
path. The gateway then observes the replacement as its initial source.
Checking that observation again cannot associate it with the old offer.
The transfer was deliberately stopped at a destination conflict. No loss
or Explorer behavior is inferred from that observation.

Under ADR-0104, IWindowsClipboardSource now defaults to refusing Move.
WindowsClipboardPublisher rejects Cut before registering a format or
submitting data. The port releases an incoming Move without exposing an
accepted request to the session. It never substitutes Copy. Only isolated
test transports opt in. The Windows adapter inherits the refusal. No
change to the ADR-0105 decoder, gateway, F5/F6 or host composition.
An earlier diagnostic binary such as kit 04 predates this guard.

### Evidence

- WindowsPasteRaceTests acquires the same private offer on two STAs.
  One gateway pauses on an existing destination before the other moves
  the file atomically. Recreate the same-length source before notification
  or during the first SetData. While that callback is blocked, resume
  KeepBoth using the original continuation. Both runs reject with
  IdentityChanged, no effects, provider steps or new continuation.
  File IDs and bytes of the moved original, replacement and existing
  destination survive. After releasing both leases and closing the winner,
  the other port can still acquire the newer Copy sentinel.
- Consumers561 used a private marshaled COM object, two separate consumer
  STAs, one publisher STA, two gateways and owned NTFS files. Both readers
  decoded the same Cut before the first move. With the first advisory
  held, the late gateway saw the replacement ID, distinct from the moved
  original. Cancelled before any second effect. The publisher observed
  Performed=0 and PasteSucceeded=2. This schedule overlaps the first
  callback, without asserting what happens in the gap after it returns.
- The guarded diagnostic repeated the same scenario with the second
  transport first using the default, then opting into the isolated trial.
  Default returned InvalidOffer and refused notification. Opt-in reproduced
  the replacement observation. All three files retained their expected IDs
  and contents after each shutdown. The separate D sources, logs and
  synthetic fixtures remain for open #561. These are in-process COM results.
  No global clipboard, Explorer, other user's files or external process
  participated.

### Focused verification

~~~powershell
$out = 'D:/NeNeCommander/outputs/issue-561-ole-race-20261220'
$tempRoot=Join-Path $out 'temp'
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null
$env:TMP=$tempRoot
$env:TEMP=$tempRoot
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsPasteRaceTests'
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileClipboardPortTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsPasteAdvisoryTests|FullyQualifiedName~WindowsFileDropReaderTests'
Push-Location $out
dotnet run --project ./src/Consumers561.csproj -c Release
Pop-Location
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileClipboardPortTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsPasteAdvisoryTests|FullyQualifiedName~WindowsFileDropReaderTests|FullyQualifiedName~WindowsClipboardMoveAdmissionTests|FullyQualifiedName~WindowsPasteRaceTests' --coverage --coverage-output-format cobertura --coverage-output "$out/consumer.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/IsolatedPasteSource.cs tests/NeNeCommander.Infrastructure.Windows.Tests/OwnedFileDropOffer.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsPasteAdvisoryTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsPasteRaceTests.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/IWindowsClipboardSource.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardPublisher.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileClipboardPort.cs tests/NeNeCommander.Infrastructure.Windows.Tests/TestClipboardSource.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsClipboardMoveAdmissionTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location $out
dotnet run --project ./guarded/Consumers561.csproj -c Release
Pop-Location
git diff --cached --check
~~~

The first diagnostic ran before introducing the default refusal. Use the
guarded version to compare both cases on the changed sources. Corrected
a redundant cast and extracted the lease checks after an initial CS-013
finding (42 lines). The initial race cases passed 2/2 and affected fixture
consumers 79/79. Changing the shared source contract and both admission
points required rechecking those boundaries. Final Release passed 85/85,
including four default-policy cases, both race cases, acquisition, retained
lease, publication, notification and shutdown. Format passed and CS-013
reported zero findings. No product-wide gate requested for this restricted
Windows adapter change. Reuse unchanged decoder, gateway and session proof.

Cobertura covered all lines and branches of the interface default and
publisher. The port had all lines and 98.57% branches with only the
previously reviewed cancellation filter alternative at line 207 absent.
The real source was constructed to check its default policy without any
native clipboard call. No coverage exemption or activation claim.

A general Move solution still needs evidence tying the original object to
the authorized transfer, including consumers outside this process. Per-lease
notification, withdrawal of subsequent reads and extra path-existence checks
do not supply that evidence. Post-exit persistence, external replacement,
Explorer and host input acceptance remain open.

## December 20: same-session Cut identity

The pane session records one ordered local batch before Cut publication.
FileOperationGateway.CaptureCutAsync uses the existing nonblocking execution
lease and InspectAllAsync with IdentityOnly. No destination, conflict decision
or deletion capability is requested. Reject unsupported path classes, roots,
missing stable IDs, cancellation and incomplete or mismatched observations.
Copy publication still performs no source inspection.

Retain the binding only for a confirmed, uncancelled Cut. An admitted new
publication retires it. The first admitted paste consumes it even on failure.
For Move require the same session and port instance and the original ordered
paths under FileSystemPathIdentityComparer. Bind trusted local observations
to the validated request without changing its destination. No ID is decoded
from the clipboard. ExecuteTransferAsync compares both full and stable
identities against the very snapshots it passes to FrozenTransfer. A mismatch
fails the whole batch with IdentityChanged before conflict or provider work
beyond inspection. Preserve a specific inspection failure such as NotFound.
Conflict resume retains the bound request. Ordinary F6 moves carry no Cut
evidence and use the existing inspection and transfer rules.

**Scope limit.** The port instance and matching file observations do not
authenticate an external IDataObject, identify an intervening publication
with identical paths, protect other processes or freeze directory children
before transfer preflight. This is an additional local guard. The default
Windows Move refusal remains in force in both directions. Keep external
notifications, shortcuts and host composition inactive under ADR-0104.

### Evidence and commands

ADR-0061 scope covers the internal capture and request binding, the common
Copy/Move inspection branch, session cancellation, conflicts, notification
and release. No provider contract, file transfer algorithm, delete admission,
native ABI or UI was changed. Reuse earlier proof of unchanged provider
containment, overwrite, verification and deletion safeguards. No global
clipboard or desktop input was involved.

~~~powershell
$out = 'D:/NeNeCommander/outputs/issue-561-cut-binding-20261220'
$tempRoot=Join-Path $out 'temp'
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null
$env:TMP=$tempRoot
$env:TEMP=$tempRoot
dotnet build src/NeNeCommander.Application/NeNeCommander.Application.csproj -c Release --no-restore
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FileClipboardPublicationTests'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-build -- --filter 'FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FileClipboardPublicationTests' --output Detailed --timeout 25s
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FileClipboardPublicationTests' --output Detailed
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FileCutIdentityTests|FullyQualifiedName~FilePasteGatewayTests|FullyQualifiedName~GatewayMoveTests|FullyQualifiedName~GatewayAtomicMoveTests|FullyQualifiedName~GatewayCopyTests|FullyQualifiedName~DualPaneMoveSessionTests|FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FileClipboardPublicationTests' --coverage --coverage-output-format cobertura --coverage-output "$out/cut.cobertura.xml"
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FileCutIdentityTests|FullyQualifiedName~FilePasteGatewayTests|FullyQualifiedName~GatewayMoveTests|FullyQualifiedName~GatewayAtomicMoveTests|FullyQualifiedName~GatewayCopyTests|FullyQualifiedName~DualPaneMoveSessionTests|FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FileClipboardPublicationTests' --coverage --coverage-output-format cobertura --coverage-output "$out/final.cobertura.xml"
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-build -- --filter 'FullyQualifiedName~GatewayTransferAdmissionTests|FullyQualifiedName~DualPaneCopySessionTests' --coverage --coverage-output-format cobertura --coverage-output "$out/admission.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/FileOperations/FileCutSnapshot.cs src/NeNeCommander.Application/FileOperations/FileOperationGateway.cs src/NeNeCommander.Application/FileOperations/MoveRequest.cs src/NeNeCommander.Application/Panes/PaneOperationSession.cs tests/NeNeCommander.Application.Tests/FileCutTestContext.cs tests/NeNeCommander.Application.Tests/FileClipboardPublicationTests.cs tests/NeNeCommander.Application.Tests/FilePasteSessionTests.cs tests/NeNeCommander.Application.Tests/ScriptedPasteOffer.cs tests/NeNeCommander.Application.Tests/FileCutIdentityTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location $out
dotnet run --project ./src/CutIdentity.csproj -c Release
Pop-Location
git diff --cached --check
~~~

- Initial build passed. Two early session runs waited on a scripted response
  after six completed cases. Stopped those test processes. The new fixture
  supplied a different stable ID from the existing verification receipt.
  Aligned the fake IDs and bounded scripted waits, explicitly allowing late
  results after cancellation (CA2016). Then 15/15 passed. Initial focused
  suite passed 59/59. Extracted binding to address a CS-013 finding of 11
  and corrected IDE0046. Final Release passed 62/62 plus 8/8 additional
  transfer-admission and ordinary Copy cases on the same build. Formatting
  passed and CS-013 reported zero findings.
- FileCutIdentityTests checks replacement with unchanged apparent metadata,
  rewrite, missing ID, provider path mismatch, disappearing source, late
  batch change, order, unbound or replayed attempts, unrelated ports, capture
  failures, cancellation, nested admission and unsupported paths. The pane
  tests cover successful transfer, repeated conflict, Escape and late advisory.
- Cobertura for the final build covered all lines and branches of the cut
  snapshot, capture, session binding, publication and paste entry. The
  remaining cancellation jump at gateway line 158 in final.cobertura.xml
  was covered by admission.cobertura.xml. The only uncovered MoveRequest
  line was the unchanged RestrictDerivation compiler marker. No waiver.
- The D-only CutIdentity diagnostic used the application test assembly name
  for internal test access, the Release assemblies and private COM transport
  linked to the Windows adapter. Two reader STAs decoded the same Cut from
  a third STA. To stress the gateway independently of single use in the
  session, explicitly bound both requests to the same original evidence.
  The first atomically moved the NTFS file. Recreated the source with
  different bytes and object ID but the same name, length, creation time
  and last-write time. With the first callback held, the second gateway
  returned IdentityChanged, no continuation, zero effects and zero provider
  steps. All three file IDs and contents matched expectations after shutdown.
  Retain the diagnostic and owned evidence under the D output directory
  while #561 remains open. This does not prove Explorer interoperability.

## December 20: Cut origin

A second Cut can describe the same paths, files and effects. Each pending
pane Cut now has a distinct FileCutOrigin. Only a confirmed publication
whose caller has not cancelled can supply the pane's next paste. Compare
the reference on the acquired lease with the session's own reference and
require the same port before MoveRequest.BindCut. No clipboard format,
file identifier or serialized value can provide this reference.

WindowsClipboardPublisher keeps the origin beside the confirmed exporter
on its STA. The first isolated decoded Move consumes the origin even on
mismatch. Resolve the wrapper to its managed exporter, compare references
and check ownership again. Release the temporary COM reference in finally.
Keep close observation independent. Copy cannot carry an origin. The pane
consumes its own evidence on the first admitted paste, including refusal.
Existing conflict resume continues with the bound request and retained
object. The pane rejects foreign origins before file inspection or advisory
delivery.

This only recognizes the exact local exporter on a private transport.
An opaque OLE proxy cannot prove origin. A current-owner check is a
point-in-time observation and cannot authorize a later write or flush.
The default Windows source still refuses Cut and Move. No global clipboard,
Explorer, production shortcut or host shutdown path was exercised or enabled.

### Evidence and commands

ADR-0061 focused scope covers both port implementations, lease identity,
pane admission, the dedicated STA and adjacent publication, close, race
and advisory behavior. The file gateway, native formats, protocol and
filesystem operations did not change. Reuse the previous gateway and
NTFS results for those unchanged boundaries only.

~~~powershell
$out = 'D:/NeNeCommander/outputs/issue-561-cut-origin-20261220'
$tempRoot=Join-Path $out 'temp'
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null
$env:TMP=$tempRoot
$env:TEMP=$tempRoot
dotnet build src/NeNeCommander.Infrastructure.Windows/NeNeCommander.Infrastructure.Windows.csproj -c Release --no-restore
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FileClipboardPublicationTests|FullyQualifiedName~FileCutIdentityTests' --coverage --coverage-output-format cobertura --coverage-output "$out/app.cobertura.xml"
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileClipboardPortTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsPasteAdvisoryTests|FullyQualifiedName~WindowsClipboardMoveAdmissionTests|FullyQualifiedName~WindowsPasteRaceTests|FullyQualifiedName~WindowsCutOriginTests' --coverage --coverage-output-format cobertura --coverage-output "$out/consumer.cobertura.xml"
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PasteAsyncWhenEarlierCutOfSameSelectionReturnsRejectsReplayAsync'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/FileCutOrigin.cs src/NeNeCommander.Application/Panes/PaneOperationSession.cs tests/NeNeCommander.Application.Tests/ScriptedPasteOffer.cs src/NeNeCommander.Application/Panes/IFileClipboardPort.cs src/NeNeCommander.Application/Panes/IFilePasteOffer.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardPublisher.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileClipboardPort.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFilePasteOffer.cs tests/NeNeCommander.Application.Tests/FileCutIdentityTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsCutOriginTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --cached --check
~~~

- Initial overlapping builds hit CS2012. Serialized the subsequent builds,
  fixed CA1068 on internal cancellation parameters and used HRESULT failure
  conversion in the fixture to resolve CA2201. No suppression was added.
- Application Release passed 34/34 plus the focused repeat-Cut case 1/1.
  Reject missing, unrelated, stale and cross-port origins before any new
  inspection or advisory. Coverage for FileCutOrigin, PublishedCut and
  pane PublishAsync was complete in the application run.
- Windows Release first passed 67/67. Then made lease construction discard
  the origin on refusal, including cancellation inside the ownership check.
  Final Windows Release passed 69/69. A private generated COM exporter was
  recognized once. Replaying its earlier twin with identical paths and
  preference failed even when the current exporter still had ownership.
  Replacement, uncertain ownership, a COM failure, cancellation and foreign
  COM data returned no origin. The foreign reference count returned to its
  baseline. No system clipboard or filesystem data was used in those tests.
- WindowsClipboardPublisher and WindowsFilePasteOffer have full measured
  line and branch coverage in the Windows run. The port has full line
  coverage. Its remaining branch is the existing cancellation exception
  filter at AcquireOnApartment. No exception was injected after handoff.
  Formatting passed,
  CS-013 reported zero findings and the staged diff check passed.

## December 20: suspended paste at close

An operation awaiting a conflict decision has returned to its caller but
still owns one retained offer. The host already stops admission and awaits
pane work before CommanderSession.StopAsync (ADR-0071). At that boundary
DualPaneSession now retires local clipboard admission and Cut evidence.
Only a suspended paste resumes with the existing Escape decision against
the exact gateway continuation. No new transfer path or shutdown owner
was added. Ordinary Escape still refreshes the panes. Close skips refresh
and advisory delivery, awaits the same lease disposal and shares the
drain across repeated requests. The final settings queue drains even if
release faults. Failure propagates to the existing shutdown owner.

This is the session phase of shutdown. Do not await the apartment's exit
alone while a conflict owns an offer. Native composition, global clipboard
use, Explorer compatibility and post-exit preservation of both our own
and a newer foreign publication remain unproved. No flush or shortcut
activation was added.

### Evidence and commands

ADR-0061 scope covers admission, conflict ownership, release, adjacent
ordinary conflicts and final settings persistence. No native ABI, format,
gateway, provider or window close adapter changed. Reuse prior STA, input
and window checks only for their unchanged behavior.

~~~powershell
$out = 'D:/NeNeCommander/outputs/issue-561-clipboard-close-20261220'
$tempRoot=Join-Path $out 'temp'
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null
$env:TMP=$tempRoot
$env:TEMP=$tempRoot
dotnet build src/NeNeCommander.Application/NeNeCommander.Application.csproj -c Release --no-restore
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FileClipboardPublicationTests|FullyQualifiedName~FilePasteShutdownTests|FullyQualifiedName~WindowPlacementSettingsTests|FullyQualifiedName~SettingsSessionShutdownTests|FullyQualifiedName~FileCutIdentityTests' --coverage --coverage-output-format cobertura --coverage-output "$out/app.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/PaneOperationSession.cs src/NeNeCommander.Application/Panes/DualPaneSession.cs src/NeNeCommander.Application/Sessions/CommanderSession.cs tests/NeNeCommander.Application.Tests/ScriptedPasteOffer.cs tests/NeNeCommander.Application.Tests/FilePasteShutdownTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location $out
dotnet run --project ./src/Shutdown.csproj -c Release
Pop-Location
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-build -- --filter 'FullyQualifiedName~DualPaneConflictSessionTests|FullyQualifiedName~ConflictSubmissionOwnershipTests' --coverage --coverage-output-format cobertura --coverage-output "$out/ordinary.cobertura.xml"
git diff --cached --check
~~~

- Initial build flagged CA1859. Returned the concrete snapshot task from
  the nested stop method. Release then passed 51/51 and the same build
  passed 9/9 ordinary conflict and decision ownership cases. Formatting
  passed and CS-013 reported zero findings.
- The focused coverage report exercised the stop branches, late clipboard
  refusal, suspended lease release, settings drain and failure propagation.
  The existing lost-request exception in PasteAttempt.RunAsync was not
  exercised. The gateway always returns its own frozen request. No invalid
  continuation was manufactured to force the invariant to fail.
- FilePasteShutdownTests holds disposal pending through duplicate stop,
  rejects replay at the gateway, and verifies no extra read, provider call
  or notification. A separate release failure waits for the final placement
  write before reaching the caller.
- A D-only diagnostic used the test friend assembly name, Release assemblies,
  the linked Windows port and private COM wrappers. The actual gateway
  encountered a same-name NTFS conflict for both Copy and Cut. For Copy,
  stopped the commander session before the port. For Cut, requested port
  disposal first, verified it was pending, then stopped the session before
  awaiting port exit. Both cancelled with one acquisition, two listing reads,
  no advisory or effect, successful STA exit and unchanged contents and IDs
  for both files. Retain the diagnostic, owned files and results in the
  output directory above while #561 remains open. This did not launch a GUI
  or read or write the system clipboard.

## December 20: replacement while reading

A file list and its Preferred DropEffect come from separate calls on the
same wrapper. They cannot be combined if the backing clipboard has visibly
changed. WindowsFileClipboardPort now samples the source before acquiring
the object, before reading it and immediately before handing off an accepted
request, including after local Cut resolution. Reject zero or a change.
Release acquired COM references on the owning apartment, issue no advisory
and do not reacquire. A subsequent user action can acquire a fresh offer.
After handoff, conflicts and release still use only the retained offer.

The only new system call is
[GetClipboardSequenceNumber](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getclipboardsequencenumber)
in WindowsClipboardSource. The number is local to the window station and
delayed rendering can change it. A valid delayed offer may therefore be
refused on first use. No automatic retry or guess of Copy is allowed.
Equal samples cannot authenticate an exporter or exclude a wrap, a
misbehaving source or a later replacement. They grant no authority to
flush. The observed Surface busy read remains a separate refusal case.

### Evidence and commands

ADR-0061 focused scope covers the internal source contract, acquisition,
both read formats, local Cut resolution, advisory ownership and STA close.
Only a read-only DWORD observation was added at the existing inactive
boundary. No new access to bytes, data format, native memory ownership,
file operation or external publication was enabled. Reuse the prior session
and gateway evidence. No full or deep-review result is claimed here.
Keep the native boundary review and isolated Explorer acceptance pending.

~~~powershell
$out = 'D:/NeNeCommander/outputs/issue-561-copy-retention-20261220'
$tempRoot=Join-Path $out 'temp'
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null
$env:TMP=$tempRoot
$env:TEMP=$tempRoot
dotnet build src/NeNeCommander.Infrastructure.Windows/NeNeCommander.Infrastructure.Windows.csproj -c Release --no-restore
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileClipboardPortTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsPasteAdvisoryTests|FullyQualifiedName~WindowsClipboardMoveAdmissionTests|FullyQualifiedName~WindowsPasteRaceTests|FullyQualifiedName~WindowsCutOriginTests|FullyQualifiedName~WindowsClipboardSequenceTests' --coverage --coverage-output-format cobertura --coverage-output "$out/consumer.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/FileOperations/IWindowsClipboardSource.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardSource.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileClipboardPort.cs tests/NeNeCommander.Infrastructure.Windows.Tests/TestClipboardSource.cs tests/NeNeCommander.Infrastructure.Windows.Tests/IsolatedPasteSource.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsCutOriginTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsClipboardSequenceTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location $out
dotnet run --project ./src/Sequence.csproj -c Release
dotnet run --project ./close/Shutdown.csproj -c Release
Pop-Location
git diff --cached --check
~~~

- Release build passed with zero warnings. Focused Windows tests passed
  80/80. Formatting passed and CS-013 reported zero findings. Windows
  clipboard port line coverage was complete. Only the existing acquisition
  cancellation exception filter at line 208 has a branch gap. The real
  WindowsClipboardSource was deliberately not exercised on a shared machine.
- WindowsClipboardSequenceTests injects replacement during acquisition,
  file list delivery, preference query, preference read and enumeration
  for missing preference. It checks zero at each sample, cancellation,
  balanced references, no automatic replay and a separate fresh request.
  WindowsCutOriginTests also replaces during the final owner check.
- In the D-only diagnostic, removed unused fixture links after CA1812.
  A real marshaled COM wrapper on a second STA served the original Move
  list followed by a different offer's Copy effect. The port rejected
  the mixed pair. A new request returned only the second path as Copy.
  Both apartments drained. The change number was scripted in this trial.
- With a stable private sequence, repeated the previous NTFS conflict
  diagnostic against the changed port. Copy and Cut cancelled cleanly
  with both file IDs and contents preserved, including a pending apartment
  stop for Cut. Retain both updated harnesses and owned results under the
  output root while #561 is open. Older linked harnesses target the earlier
  internal transport contract.

## December 21: Explorer first read kit 05

Read561-05 checks one controlled Explorer Copy against the actual acquisition
path from ba74fef. A successful read must decode exactly the packaged sample,
the expected destination and Copy, with all three sequence observations
equal and nonzero. The destination is just a parsed name. No gateway,
notification, transfer, deletion or publication is invoked in the live
trial. A user copying the sample replaces the existing clipboard contents.

**Isolated Windows only.** The executable rejects HERO, redirected input
and output, remote sessions, elevated or non-local users and unsupported
devices. Check Windows 11 x64, a dedicated local Surface or FAMICOM account
with no personal data, history and synchronization off and sharing tools
stopped. Extract the complete archive to local NTFS and launch
Start-Read561.cmd. Confirm with TEST only after the on-screen checklist.
After the prompt select only Sample/NeNe561.txt in Explorer and press Ctrl+C
once. Return to the console and press Enter.

Require a new nonzero sequence after confirmation. Check the
[clipboard owner](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getclipboardowner)
and the local Explorer executable before the attempt and recheck the same
window and process at the acquisition checkpoints. These checks can refuse
a legitimate offer. They cannot prove origin or make the read atomic.
Only the dedicated environment permits this diagnostic. No global clipboard
or desktop access was authorized on the development machine.

Read561-05-*.jsonl records the kit, revision, OS build, UTC timestamps,
baseline, sequence samples, acquisition HRESULT when called, match flag and
verdict. No path, clipboard payload, account or machine name is recorded.
A missing or incomplete log is inconclusive. A changed first read can be
followed by one explicit additional read with 2 and Enter only while the
last sequence and owner still match. Do not recopy. A second success exits
5 and leaves the original failure intact. A change is not proof of delayed
rendering. Do not infer a safe retry interval or relax the production guard.

### Evidence and commands

This is a diagnostic-only checkpoint. Retain sources and offline evidence
in D:/NeNeCommander/outputs/issue-561-explorer-read-20261221 while #561 is
open. Read561 links the existing Windows adapter files and the same Release
Application and Domain dependencies. The private fixture allows constructing
a Move for the refusal test. The live reader never opts into Move.
Reuse the December 20 port and shutdown results for unchanged production
inputs. No new production behavior, user clipboard or Explorer result.

~~~powershell
dotnet publish ./src/Read561.csproj -c Release -r win-x64 --self-contained true -o ./Read561
& ./Read561/Read561.exe --self-test
& './展開テスト 05/Read561.exe' --self-test
'' | & './展開テスト 05/Start-Read561.cmd'
'' | & './incomplete/Start-Read561.cmd'
Get-FileHash -LiteralPath ./Read561-05.zip
git diff --cached --check
~~~

- Corrected a private fixture that refused its own Move before the reader
  could reject it. Final offline checks passed 8/8 private COM and guard
  cases plus all 128 admission combinations.
- The archive (44,508,534 bytes) was extracted to a path with spaces
  and Japanese characters. All 203 entries matched by size and SHA-256.
  Extracted self-test passed. The redirected launcher refused HERO with
  exit 2 and produced no live log. The incomplete launcher exited 3.
- Read561-05.zip SHA-256 B190FA74669090422E6F9B67FAC06435DF6BCD2158C50E8CEE356AEBA72B327B.
- Live run pending. No post-exit preservation, Explorer interoperability or
  readiness for shortcut activation follows from these offline results.

## December 21: paste destination across conflicts

The initial request already checked the active side and exact listing.
A same-path reload while a conflict was pending could still leave a
decision applicable to the old request. PasteAttempt now retains the
original FilePasteDestination through every round. Match the original
request and listing after preflight and before resuming a qualified
decision. Ignore unrelated or obsolete submissions before entering the
paste attempt.

If the target is stale or the linked token has been cancelled, consume
the exact continuation through FileOperationGateway.ResumeAsync with
Cancel. Release the retained object without advisory, clipboard reread
or refresh of a replacement listing. Ordinary current decisions retain
the existing gateway and refresh behavior. This is an application-level
listing check. Filesystem identity checks remain the gateway's responsibility.

### Evidence and commands

ADR-0061 scope covers the changed paste and shared conflict dispatch,
including ordinary F5/F6 decisions, close, repeated conflicts, cancellation,
Cut admission and release. Reuse previous Windows transport, decoder and
provider proof for unchanged inputs. No new OS API, clipboard activation
or external file access is required. The separate Explorer 05 live test
remains pending. Its reader inputs were not changed.

~~~powershell
$out = 'D:/NeNeCommander/outputs/issue-561-paste-cancel-20261221'
$tempRoot=Join-Path $out 'temp'
New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null
$env:TMP=$tempRoot
$env:TEMP=$tempRoot
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteConflictLifetimeTests'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FileClipboardPublicationTests|FullyQualifiedName~FilePasteShutdownTests|FullyQualifiedName~DualPaneConflictSessionTests|FullyQualifiedName~ConflictSubmissionOwnershipTests|FullyQualifiedName~FilePasteConflictLifetimeTests|FullyQualifiedName~FileCutIdentityTests' --coverage --coverage-output-format cobertura --coverage-output "$out/app.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/PaneOperationSession.cs tests/NeNeCommander.Application.Tests/FilePasteConflictLifetimeTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location $out
dotnet run --project ./src/Conflict561.csproj -c Release
Pop-Location
git diff --cached --check
~~~

- Before the fix four targeted cases failed. Three stale Skip decisions
  reached a second preflight and returned success. A reload during initial
  preflight exposed a late conflict. No destructive action was reproduced.
- Corrected IDE0046 in decision dispatch. Final Release passed 54/54,
  including all four regressions, replay of an obsolete decision after a
  second conflict and cancellation through either input token. Formatting
  passed and CS-013 reported zero findings. The measured RunAsync and
  decision dispatch branches were covered. The invariant exceptions for
  an unrelated request or missing continuation require invalid gateway
  output and were not forced.
- D-only diagnostic with the test friend assembly name, Release binaries,
  linked Windows port, private COM and new NTFS fixtures passed Copy and
  Cut. Both real same-name conflicts allowed KeepBoth. After refreshing
  the same target folder through the pane owner, submitting the old
  KeepBoth cancelled the transfer. The new listing remained current, no
  extra file appeared, source and target contents and file IDs matched,
  no advisory was sent and the STA exited after one acquisition. Keep the
  diagnostic and owned files under the output root while #561 is open.
  No shared clipboard, desktop input or dedicated machine was used.

## December 25 — Qualify the last ownership observation (#561, ADV-005)

Resumed the existing Draft #633 from 33d95d0 after comparing main, the
open Issue, gh pr view 633 and the December 20 handoff. Preserve the two
untracked December 12 report and handoff files. Read Surface561-02 and
Surface561-03 above. The former had a failed immediate preference read,
the latter one controlled replacement with preserved data despite E_FAIL.
Neither identifies a safe flush interval.

[OleIsCurrentClipboard](https://learn.microsoft.com/en-us/windows/win32/api/ole2/nf-ole2-oleiscurrentclipboard)
observes a supplied object. [OleFlushClipboard](https://learn.microsoft.com/en-us/windows/win32/api/ole2/nf-ole2-oleflushclipboard)
has no expected-object argument. The two operations do not provide a
documented atomic compare and flush. [GetClipboardSequenceNumber](https://learn.microsoft.com/en-us/windows/win32/api/winuser/nf-winuser-getclipboardsequencenumber)
can return zero without access and delayed rendering can defer a change.
Use sequence changes only to veto a positive observation.

After drain, WindowsClipboardPublisher.ObserveAtClose samples on the
publishing STA before checking the last confirmed object. It resamples
only after S_OK. Zero, a changed number or a COM failure yields Uncertain.
Keep an explicit replacement answer. Never resubmit, clear, restore, retry
or flush. An unchanged number and S_OK are still only observations. A
replacement after that final sample remains possible. A rendering change
may also produce Uncertain without a replacement. There is no new native
API, owner, transport, shortcut or production activation.

### Commands and evidence

Run in D:/NeNeCommander/worktrees/issue-561-clipboard on SDK 10.0.405.
Log and timing JSON pairs under $d retain JST start, end, elapsed seconds
and exit status. The private test source and COM wrappers never read or
write the shared clipboard. No file operation or native input was issued.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-561-close-20261225'
dotnet restore tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj --locked-mode -p:Configuration=Release -nr:false
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DisposeAsyncWhenOwnerReturnsSuccess|FullyQualifiedName~DisposeAsyncWhenSequenceFails'
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardSequenceTests|FullyQualifiedName~WindowsCutOriginTests|FullyQualifiedName~WindowsClipboardMoveAdmissionTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/close.cobertura.xml"
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DisposeAsyncWhenNothingSubmitted|FullyQualifiedName~DisposeAsyncWhenOwnershipChanges'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardPublisher.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/IWindowsClipboardSource.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsClipboardCloseTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Set-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/FileOperations/WindowsClipboardPublisher.cs' --test-case-filter 'FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardSequenceTests|FullyQualifiedName~WindowsCutOriginTests|FullyQualifiedName~WindowsClipboardMoveAdmissionTests' --break-at 90 --output "$d/publisher-mutation" --skip-version-check
Set-Location ../..
git diff --check
git diff --cached --check
~~~

Locked restore passed. close-red failed 6/6 before the change. A scripted
19 to 24 transition during the ownership query, 19 to 0, an initial zero
and either sample throwing all previously reported Published. Stable 19
to 19 retained Published but failed the same-apartment sampling assertion.
These are controlled observations, not a reproduction of a Windows race.

close-green passed 53/53. Review of close.cobertura.xml shows all executable
lines and all eight branch outcomes of ObserveAtClose exercised. Additional
assertions in close-samples passed 5/5 overlapping cases for no sample without
a publication and no second sample on negative or uncertain ownership.
The other tests and product inputs are unchanged. close-format passed.
close-inspect found zero violations with 16,133 unresolved invocations.

The first publisher-mutation run passed 93.02% against 90% (40 killed,
3 survived, 7 compile errors and 7 ignored in the file). All three survivors
were outside ObserveAtClose. Review of publisher-mutation/reports/mutation-report.json
found one observable gap. Mutant 807 would check ownership again on a replay
with an exhausted local Cut origin. Even without a second origin this can
call foreign code. Assert the observation count after replay in both private
COM paths. cut-replay passed 7/7 on the unchanged implementation.

~~~powershell
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~AcquireAsyncWhenIdenticalCuts|FullyQualifiedName~AcquireAsyncWhenCancelledDuringOwnerCheck'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsCutOriginTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Set-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/FileOperations/WindowsClipboardPublisher.cs' --test-case-filter 'FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardSequenceTests|FullyQualifiedName~WindowsCutOriginTests|FullyQualifiedName~WindowsClipboardMoveAdmissionTests' --break-at 90 --output "$d/publisher-mutation02" --skip-version-check
Set-Location ../..
~~~

The line 45 mutant (792) changes the conjunction to disjunction. The only
factory, WindowsClipboardData.Create, sets data if and only if failure is
absent. Both operands therefore always agree. At line 70 (803), omitting
the catch return falls through to _last, already set to Uncertain before
Publish. Observe normalizes its own COM errors. These two mutations have
no distinct outcome on the admitted inputs. Retain both in the score.

cut-format and cut-inspect passed. The latter found no violations and
16,136 unresolved invocations. publisher-mutation02 passed 95.35% at the
same threshold (41/43 killed, only 792 and 803 survived, 7 compile errors
and 7 ignored outside scoring). No suppression or baseline. This measures
WindowsClipboardPublisher only.

The next isolated observation still needs a known replacement after the
last sample and independent exact post-exit reads of both payload formats.
Check who owns the replacement, not just the API result. Preserve an
unreadable first attempt independently. No persistence strategy or
activation is accepted here. Retain the worktree and outputs while open.

## December 25 — confirm the submitted object before retaining a Cut

The earlier close observation passed the normal commit checks and was
published to Draft #633 as 97865e0456a2fb07377a8fc580380d15efa83029.
Readback confirmed the draft revision and updated evidence. Keep the two
pre-existing untracked December 12 documents untouched.

The close review raised the same question at submission. A transport can
report success for the initial owner query while the sequence changes.
A Published result would retain a Cut origin. The new tests exercise the
production STA with private offers only. They perform no real clipboard
access or file transfer. Sequence equality is still only supporting evidence.
See the Microsoft API references in the preceding section.

Use ObserveStableOwner after a successful submission and at close. Only
a stable, nonzero pair around a positive answer can retain a confirmed
object. A failed native write needs no sample. A missing or changed sample
or a COM failure leaves the outcome uncertain. A definite negative answer
is still Replaced. Acquisition already has its own sequence checks around
the entire read, including any local origin lookup. Leave those intact.
Do not retry, clear or restore. No shortcut or production activation.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-561-close-20261225'
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PublishAsyncWhenOwnerReportsSuccess|FullyQualifiedName~PublishAsyncWhenSampleFailsAfterWrite'
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardSequenceTests|FullyQualifiedName~WindowsCutOriginTests|FullyQualifiedName~WindowsClipboardMoveAdmissionTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/submit.cobertura.xml"
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PublishAsyncWhenOwnerChangesDuringConfirmationRetiresCut'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardPublisher.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/IWindowsClipboardSource.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsCutOriginTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsClipboardPublicationTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsClipboardCloseTests.cs
Push-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/FileOperations/WindowsClipboardPublisher.cs' --test-case-filter 'FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardSequenceTests|FullyQualifiedName~WindowsCutOriginTests|FullyQualifiedName~WindowsClipboardMoveAdmissionTests' --break-at 90 --output "$d/submit-mutation" --skip-version-check
Pop-Location
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --check
git add -- src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardPublisher.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/IWindowsClipboardSource.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsCutOriginTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsClipboardPublicationTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsClipboardCloseTests.cs docs/PROJECT_STATE.md docs/SECURITY_MODEL.md docs/quality/2026-11-30-file-clipboard.md
git diff --cached --check
git commit -m "fix(clipboard): 公開直後の所有確認が不確かな切り取りを引き継がない (#561)"
~~~

submit-red failed 6/6. Initial zero, 9 to 0, 9 to 10 and failures on
either sample returned Published. The stable 9 to 9 case also failed
because no sample ran on the publishing apartment. submit-green passed
59/59. Count the initial samples separately from those at close. In
submit.cobertura.xml all executable lines and reported branches of
WindowsClipboardPublisher ran. submit-cut then passed the added private
COM replay case. Reacquiring the exact same managed exporter could still
decode the isolated test request but carried no Cut origin and triggered
no new ownership check. Neither a genuine foreign Move nor a gateway
dispatch is authorized by that test. submit-format passed.

submit-mutation passed at 95.45% (42/44 killed, seven compile errors,
eight ignored outside scoring). The two survivors are still 792 and
803 as analyzed above. ObserveStableOwner contains no surviving change.
The 90% bar was unchanged. This scope does not establish post-exit
availability, clipboard isolation or native Explorer behavior. Retain the
worktree and the local output directory pending isolated acceptance.

submit-inspect exited 0, zero findings and 16,153 unresolved invocations.
git diff --check passed with a working-copy line ending notice for this
Markdown file. The private tests add no executable entry point or packaging.

## December 25 — share the suspended paste drain during synchronous reentry

submit-commit passed conformance (112 rules), the 24-case commit security
registration check and the message check. Publish 0153f4526cff2caa6cc38c38fbbffb5e811e2846
to the existing branch. Verify the remote and compare the updated draft body
after editing. The untracked December 12 handoff and daily report are intact.

A second close after the first StopClipboardAsync returns already shared the
drain. A callback during disposal could arrive earlier, before the coalescing
assignment completed. At that point the pane had left the conflict, so the
nested call obtained a completed task. An independent shutdown could advance
to settings before the acquired offer was released and miss a release fault.

Retain ADR-0071's precondition that the host drains pane work first. The
existing PaneOperationSession now assigns one unwrapped task before invoking
the same Escape continuation. PasteAttempt.StopAsync captures synchronous
startup failures into its returned task too. Reentrant, ordinary duplicate
and later calls all receive the same task, including its original exception.
No new worker or release route. The synchronous scripted callback initiates
a nested close without blocking on its own release.

~~~powershell
git fetch origin feat/561-file-clipboard
git push -u origin HEAD:refs/heads/feat/561-file-clipboard
git ls-remote origin refs/heads/feat/561-file-clipboard
gh pr view 633 --repo hideyukiMORI/NeNeCommander --json state,isDraft,headRefOid,body
$body | gh pr edit 633 --repo hideyukiMORI/NeNeCommander --body-file -
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~StopClipboardAsyncWhenReleaseReenters'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteShutdownTests|FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FilePasteConflictTests|FullyQualifiedName~FileClipboardPublicationTests|FullyQualifiedName~SettingsSessionShutdownTests|FullyQualifiedName~DualPaneConflictTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/drain.cobertura.xml"
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteConflictLifetimeTests|FullyQualifiedName~DualPaneConflictSessionTests|FullyQualifiedName~WindowPlacementSettingsTests|FullyQualifiedName~ConflictSubmissionOwnershipTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/PaneOperationSession.cs tests/NeNeCommander.Application.Tests/FilePasteShutdownTests.cs tests/NeNeCommander.Application.Tests/ScriptedPasteOffer.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/PaneOperationSession.cs{1748..2488}' --mutate '**/Panes/PaneOperationSession.cs{12086..12330}' --test-case-filter 'FullyQualifiedName~FilePasteShutdownTests' --break-at 95 --output "$d/drain-mutation" --skip-version-check
Pop-Location
git diff --check
git add -- src/NeNeCommander.Application/Panes/PaneOperationSession.cs tests/NeNeCommander.Application.Tests/FilePasteShutdownTests.cs tests/NeNeCommander.Application.Tests/ScriptedPasteOffer.cs docs/COMMAND_MODEL.md docs/PROJECT_STATE.md docs/SECURITY_MODEL.md docs/quality/2026-11-30-file-clipboard.md
git diff --cached --check
git commit -m "fix(clipboard): 解放中に再入した終了要求でも同じ処理の完了を待つ (#561)"
~~~

- drain-red failed 2/2. The second call returned before normal release
  and did not observe the release exception. Both failures reproduced
  without OLE, desktop input or actual transfer.
- drain-green passed 28/28. In drain.cobertura.xml both changed methods
  executed all their lines and reported branches. The initial filter used
  two names that did not select the intended conflict fixtures. Correct
  the names and include placement and decision ownership in drain-conflicts,
  21/21. Assert that an interrupted paste disposes exactly once, emits no
  advisory, performs no extra read and delivers the same defect to both
  callers. The existing settings test waits for final persistence on fault.
- drain-format passed. drain-inspect passed with zero findings and 16,163
  unresolved invocations. drain-mutation targeted the two changed method
  spans at the 95% Application bar. In the whole file 59 compile errors
  and 117 ignored lie outside scoring. Both scored mutations were killed
  (3406, inverting the existing drain test, and 3511, discarding retirement).
  This is not a class-wide score. Keep the red and callback-order tests
  as direct proof of the behavior the mutation operators do not generate.

The public shortcut and native composition remain disabled. The paired
post-exit and newer-offer proofs are still required. No activation, CI,
merge, release or completed worktree cleanup.

## December 25 — retire the Cut origin across separate publications

The drain commit 88066452d47266fd6136addbf736e955f381d3ea passed
112 conformance rules, the 24-case security registration check and the
message check in 26.532 s. Repeat the guarded fetch, push, remote check
and PR body update above. Both heads and the draft body matched.

A stable positive submission and a stable later acquisition left a gap
between the two samples. Republish the same managed exporter with the
same paths and effect on a private transport. It is current again, but
its sequence has changed before the first acquisition sample. origin-red
failed precisely that row of seven. A superseded Cut origin was returned.

Retain the sample from the positive publication check on the publishing
STA. Compare it to the existing acquisition sample when consuming the
origin. A change vetoes the origin before another COM query. The test
transport can still decode the Move. PublishedCut.Bind rejects an unbound
Move before gateway inspection. Equality cannot authorize a Move, identify
a writer or guarantee continuity. Delayed rendering can conservatively
cost a local Cut. Do not infer hostile replacement or relax any other
check. Keep Copy, the production Move refusal and close observation intact.

~~~powershell
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~AcquireAsyncWhenIdenticalCutsRequireExactCurrentObjectAsync'
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardSequenceTests|FullyQualifiedName~WindowsCutOriginTests|FullyQualifiedName~WindowsClipboardMoveAdmissionTests|FullyQualifiedName~WindowsFileClipboardPortTests|FullyQualifiedName~WindowsPasteRaceTests|FullyQualifiedName~WindowsPasteAdvisoryTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/origin.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardPublisher.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileClipboardPort.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsCutOriginTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/FileOperations/WindowsClipboardPublisher.cs' --test-case-filter 'FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardSequenceTests|FullyQualifiedName~WindowsCutOriginTests|FullyQualifiedName~WindowsClipboardMoveAdmissionTests' --break-at 90 --output "$d/origin-mutation" --skip-version-check
Pop-Location
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsCutOriginTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardPublisher.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileClipboardPort.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsCutOriginTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --check
git add -- src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardPublisher.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileClipboardPort.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsCutOriginTests.cs docs/PROJECT_STATE.md docs/SECURITY_MODEL.md docs/quality/2026-11-30-file-clipboard.md
git diff --cached --check
git diff --cached --stat
git commit -m "fix(clipboard): 再公開された同じオブジェクトに切り取り元を引き継がない (#561)"
~~~

- origin-green passed 94/94. In origin.cobertura.xml every reported
  line and branch of SubmitOnce, ResolveCut, ObserveAtClose,
  ObserveStableOwner and ReadAndRetain ran. The unchanged cancellation
  exception filter at port line 208 has one of two outcomes. The new
  comparison runs before the retained offer exists.
- origin-format passed. origin-inspect flagged 43 logical lines in the
  expanded test. Preserve origin-inspect-result.json. Move scenario setup
  into LocalSource.PrepareAcquisition and strengthen replay by returning
  the sequence to its earlier value. origin-replay passed all 11 origin
  cases. origin-format02 and origin-inspect02 passed with zero findings
  and 16,163 unresolved invocations in the latter.
- origin-mutation before the fixture split scored 44/46 killed (95.65%),
  above the 90% Windows threshold. The same two equivalent variants
  survive at 792 and 803 as in submit-mutation. In the publisher, seven
  compile errors and eight ignored are outside the denominator. No score
  is claimed for the added replay assertion or the entire adapter.

Keep the private COM and owned race fixtures distinct from Explorer
acceptance. No shared clipboard, persistence experiment or activation.

## December 25 — preserve advisory facts and independent faults during paste retirement

The ca3a865 commit passed the normal checks in 24.55 s (112 conformance
rules, 24 registered adversarial cases, message convention). The guarded
branch fetch, fast-forward push, remote head comparison and draft body
readback matched. Inspect CaptureCutAsync cancellation before publication
and WindowsFileDropMedium allocation and four-byte preference bounds.
Leave those contracts unchanged.

The existing PasteAttempt owns transfer, advisory, refresh and release.
Nested finally blocks allowed a later failure to replace an earlier
one. Keep the same order, pane context, lease and conflict continuation.
Wait for both tasks before inspecting individual defects. Use async
callbacks to include synchronous startup failures. Propagate the ordinary
single exception or cancellation through WhenAll. When both phases fault,
combine distinct causes by reference, including a shared STA defect only
once. Keep a completed advisory alongside its transfer before attempting
refresh. Do not retry a call or compensate by deleting a file.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-561-close-20261225'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PasteAsyncWhenRetirementAlsoFailsPreservesEachDefectAsync'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FilePasteConflictLifetimeTests|FullyQualifiedName~FilePasteShutdownTests|FullyQualifiedName~FileClipboardPublicationTests|FullyQualifiedName~FileCutIdentityTests|FullyQualifiedName~DualPaneConflictSessionTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/retire.cobertura.xml"
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PasteAsyncWhenRetirementAlsoFailsPreservesEachDefectAsync|FullyQualifiedName~HandleAsyncWhenReadFaultedEscapeAbandonsWithoutTouchingTheDisposedToken'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/PaneOperationSession.cs tests/NeNeCommander.Application.Tests/FilePasteSessionTests.cs tests/NeNeCommander.Application.Tests/ScriptedPasteOffer.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/PaneOperationSession.cs{14765..19037}' --test-case-filter 'FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FilePasteConflictLifetimeTests|FullyQualifiedName~FilePasteShutdownTests|FullyQualifiedName~FileClipboardPublicationTests|FullyQualifiedName~FileCutIdentityTests|FullyQualifiedName~DualPaneConflictSessionTests' --break-at 95 --output "$d/retire-mutation" --skip-version-check
Pop-Location
~~~

- retire-red failed three of four new rows. Refresh, release or both
  overwrote an earlier failure. The same-reference row already passed.
- retire-green stopped at IDE0305. Replace ToArray with a collection
  expression and repeat as retire-green02. 53/55 passed. Two assertions
  incorrectly assumed immediate pane interaction after refresh failed.
  Check ADR-0058 and the existing abandonment test. Assert PaneLoading
  until Escape and PaneReadAbandoned after it. retire-recover passed
  5/5. The first collection has 45 covered line records and all reported
  branches in the target, but accompanies the two assertion failures.
- retire-format passed. retire-inspect found zero issues with 16,174
  unresolved invocations. retire-mutation scored 91.67%, below the
  Application 95% bar (exit 2). Fourteen killed, eight timeouts, two
  survivors (3559 omitted waiting before inspecting cleanup, 3579 let
  a present offer bypass cancellation). In this file 68 compile errors
  and 104 ignored were unscored. Keep the failed run.

~~~powershell
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteRetirementTests'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FilePasteConflictLifetimeTests|FullyQualifiedName~FilePasteShutdownTests|FullyQualifiedName~FileClipboardPublicationTests|FullyQualifiedName~FileCutIdentityTests|FullyQualifiedName~DualPaneConflictSessionTests|FullyQualifiedName~FilePasteRetirementTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/retire2.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/PaneOperationSession.cs tests/NeNeCommander.Application.Tests/FilePasteRetirementTests.cs tests/NeNeCommander.Application.Tests/ScriptedPasteOffer.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/PaneOperationSession.cs{14765..18951}' --test-case-filter 'FullyQualifiedName~FilePasteRetirementTests|FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FilePasteConflictLifetimeTests|FullyQualifiedName~FilePasteShutdownTests|FullyQualifiedName~FileClipboardPublicationTests|FullyQualifiedName~FileCutIdentityTests|FullyQualifiedName~DualPaneConflictSessionTests' --break-at 95 --output "$d/retire-mutation02" --skip-version-check
Pop-Location
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PasteAsyncWhenSkipConflictsAgainRetainsExactOfferUntilFinalDecisionAsync|FullyQualifiedName~PasteAsyncWhenCancelledAtLastProgressSkipsNotificationAsync|FullyQualifiedName~PasteAsyncWhenRefreshFailsKeepsNotificationAsync'
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/PaneOperationSession.cs{15545..15582}' --mutate '**/Panes/PaneOperationSession.cs{18352..18499}' --test-case-filter 'FullyQualifiedName~PasteAsyncWhenSkipConflictsAgainRetainsExactOfferUntilFinalDecisionAsync|FullyQualifiedName~PasteAsyncWhenCancelledAtLastProgressSkipsNotificationAsync|FullyQualifiedName~PasteAsyncWhenRefreshFailsKeepsNotificationAsync' --break-at 95 --output "$d/retire-mutation03" --skip-version-check
Pop-Location
~~~

Move the new cases to FilePasteRetirementTests. Delay a failing release
until its start is observed. Cancel from the last progress callback,
after successful verification. A cancellation inside verification itself
would change the gateway result. Test a refresh defect following each
possible advisory result. retire-notice-red failed exactly these three of
nine cases. Each result was null. Move the terminal assignment ahead of
refresh. retire-notice-green passed 60/60 in 13.500 s including build
and collection. The 44 reported line records and branches within
PasteAttempt lines 349–435 in retire2.cobertura.xml are covered.

retire-format02 passed. retire-inspect02 passed with zero findings and
16,200 unresolved invocations. retire-mutation02 scored 100% with
20 killed and three timeouts. Both earlier survivors now die directly.
In this file 69 compile errors and 104 ignored remain outside scoring.
The remaining timeouts inverted retention of a conflict (3542) or
changed advisory eligibility (3577, 3578). Pre-answer release, refresh
and notification in the repeated-skip case. Check zero release after
each pending conflict, one release at completion and zero notifications.
retire-direct passed 5/5. retire-mutation03 killed all six variants on
the two affected conditions, including 3542, 3577 and 3578, without
timeouts (69 compile errors, 121 ignored in this file). The two passes
overlap. No new whole-class score, change to mutation policy or broader
lifetime claim. The additional test change only pre-completes three
responses and checks the first pause. Reuse the unaffected results.
Log probes during setup preceded creation of the second inspect and
mutation logs. Read the completed files once available.

~~~powershell
git diff --check
git add -- src/NeNeCommander.Application/Panes/PaneOperationSession.cs tests/NeNeCommander.Application.Tests/ScriptedPasteOffer.cs tests/NeNeCommander.Application.Tests/FilePasteSessionTests.cs tests/NeNeCommander.Application.Tests/FilePasteRetirementTests.cs docs/PROJECT_STATE.md docs/quality/2026-11-30-file-clipboard.md
git diff --cached --check
git diff --cached --stat
git commit -m "fix(clipboard): 貼り付け後の通知結果と複数の終了エラーを保持する (#561)"
~~~

These tests use owned scripted ports and no shared clipboard. Public
activation, external interoperability and isolated input proof remain open.

## December 25 — private COM, real NTFS and late presentation failure

The retirement commit 0e78fce3d33620eb088355e9e0979d3fc6c42806 passed
the normal checks in 55.700 s (112 rules, 24 registered cases and
commit-message check). Guarded fetch and fast-forward push to
feat/561-file-clipboard succeeded. Confirmed the remote ref and Draft
#633 body readback. Keep the earlier untracked December 12 handoff
and daily report unchanged.

Use a D-only diagnostic based on the December 21 Conflict561 project.
Inspect the existing fixture and link its current port sources and Release
dependencies. Use WindowsClipboardApartment and WindowsFileClipboardPort
with a process-private IIsolatedPasteSource, a real COM wrapper and a
scripted sequence. The transport never opens the system clipboard. The
existing WindowsLocalFileOperationAdapter handles the actual transfer.
The pane refresh has a scripted failure. Check RefreshBothAsync on
DualPaneSession, which owns this operation. An initial lookup for a
standalone PaneOperationRefresh.cs found no such file.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-561-close-20261225'
$previous='D:/NeNeCommander/outputs/issue-561-paste-cancel-20261221/src'
$trial="$d/retirement-ntfs"
New-Item -ItemType Directory -Path "$trial/src","$trial/temp"
Copy-Item -LiteralPath "$previous/Conflict561.csproj" -Destination "$trial/src/Retirement.csproj"
$env:TEMP="$trial/temp"
$env:TMP=$env:TEMP
dotnet run --project "$trial/src/Retirement.csproj" -c Release
~~~

The exact harness remains at retirement-ntfs/src/Program.cs. Reject linked
ancestors and a non-NTFS drive. Make a separate unique directory per run
with fresh source/item.txt and an empty target. Write only with CreateNew.
Retain the input and output files under the four owned directories named
by retire-ntfs.log. retire-ntfs passed all four cases in 22.196 s including
compilation. There were no Explorer calls or actual clipboard format
registrations. Count the advisory format request independently of SetData.

| Case | Observed result |
| --- | --- |
| Copy with a valid advisory format and exporter refusal of SetData | One format request. Preserve Uncertain plus the exact refresh error. |
| Copy with an invalid advisory format | One format request. Preserve Refused plus the exact refresh error. |
| Copy with a fault in the STA format getter | The paste reports the STA fault and the refresh failure in that order. Release adds no duplicate. The port stop still reports the same STA fault, with uncertain close ownership. |
| Same Cut exporter with changed sequence | The session rejects the request. No destination file, advisory format request or refresh. Source ID and content unchanged. |

Each Copy acquired once and recorded exactly one Copied and one Verified
effect. Verify the source ID, both contents, distinct destination ID and
one file per directory. Escape recovers the faulted listing after release.
No compensating deletion or retry. This is neither live clipboard proof
nor an isolated Explorer result. Keep activation disabled.

## December 25 — CodeQL and resource review on 0e78fce

Check the verified Draft #633 ref before preparing an isolated detached
checkout. The working copy already has 1,004 generated C# probe files
under artifacts/record-closure/Product. Leave those and the two December
12 documents intact. Compare the detached C# inputs to git ls-files
case-sensitively. Read AGENTS.md, PROJECT_STATE and DEVELOPMENT_WORKFLOW
at the candidate and compare with the earlier required reading. Review
SEC-008, ADR-0031, ADR-0102, ADR-0104 and the relevant source and tests.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-561-close-20261225'
$repo='hideyukiMORI/NeNeCommander'
$rev='0e78fce3d33620eb088355e9e0979d3fc6c42806'
$root='D:/NeNeCommander/worktrees/issue-561-codeql-0e78fce'
git rev-parse HEAD
git status --short
gh pr view 633 --repo $repo --json isDraft,headRefOid
git worktree add --detach $root $rev
Set-Location -LiteralPath $root
git status -sb
git ls-files -- '*.cs'
Get-ChildItem -Path . -Recurse -File -Filter '*.cs'
git diff --name-only origin/main...HEAD -- '*.cs'
$tool='D:/NeNeCommander/outputs/search-pane-preview-20261208/codeql-tool-2.27.6/codeql/codeql.exe'
$n='01'
& $tool database create "$d/codeql-database-$n" --language=csharp --build-mode=none "--source-root=$root" --codescanning-config=.github/codeql/codeql-config.yml --threads=2 --ram=4096
& $tool database analyze "$d/codeql-database-$n" codeql/csharp-queries:codeql-suites/csharp-security-and-quality.qls --format=sarif-latest "--output=$d/codeql-results-$n.sarif" --sarif-category=/language:csharp --threads=2 --ram=4096
dotnet restore NeNeCommander.slnx -p:Configuration=Release --locked-mode -nr:false
Get-FileHash "$d/codeql-results-$n.sarif"
$s=(Get-Content -Raw "$d/codeql-results-$n.sarif" | ConvertFrom-Json -AsHashtable -Depth 100).runs[0]
Compare-Object -CaseSensitive @(git ls-files -- '*.cs') @($s.artifacts | ForEach-Object { [uri]::UnescapeDataString($_.location.uri) })
$s.artifacts | Where-Object {$_.ContainsKey('contents')}
$s.results | ForEach-Object { $_.ruleId; $_.locations[0].physicalLocation; $_.message.text }
$s.invocations[0].toolExecutionNotifications | Group-Object {$_.descriptor.id}
Select-String -SimpleMatch "Error: Command 'dotnet restore --no-dependencies" "$d/codeql-create-$n.log"
~~~

Both runs match all 1,635 tracked source paths with no inline artifacts.
Use the 63 changed C# paths from the merge base with origin/main for the
diagnostic breakdown. Inspect all findings independent of path. Six
internal restore errors in each run. Database, analysis and regular
locked restore commands each exited 0.

| Run | Creation s | Analysis s | Restore s | Compilation / summaries / extraction messages | Changed-path diagnostics |
| --- | ---: | ---: | ---: | --- | ---: |
| 01 | 328.664 | 188.691 | 3.471 | 2994 / 756 / 10001 | 217 |
| 02 | 263.952 | 241.384 | 3.706 | 229 / 40 / 486 | 129 |

Run01 SHA-256 7232FD175830FC0A3343430EAA41AA5DB3463BBF57B0838EECB07E3AD31A64EB.
Seven results. Missing SDK symbols made separate members on line 64 of
RecursionGraph.cs appear identical (PartialDefinitionPart and ReducedFrom).
Inspect the ten missing namespace groups. Retain this incomplete experiment
locally. No upload. For run02 make the five existing compiler and restored
reference assemblies discoverable inside the dedicated checkout only.
Validate the SDK and project.assets.json first. Compare source and copy hashes
and record assembly versions. No changes to solution, dependencies, source
selection, suite, extractor mode or query configuration.

~~~powershell
$path='artifacts/codeql-existing-references'
if (Test-Path $path){throw 'existing reference folder'}
if ((dotnet --version) -ne '10.0.405'){throw 'SDK drift'}
$j=Get-Content tests/NeNeCommander.Infrastructure.Windows.Tests/obj/project.assets.json -Raw |ConvertFrom-Json -AsHashtable
$tf='net10.0-windows10.0.26100.0'
if (!$j.targets[$tf]['MSTest.TestFramework/4.5.3'].compile.ContainsKey('lib/net9.0/MSTest.TestFramework.dll') -or ($j.project.frameworks[$tf].downloadDependencies | Where-Object name -eq 'Microsoft.Windows.SDK.NET.Ref').version -ne '[10.0.26100.57, 10.0.26100.57]'){throw 'version mismatch'}
$pkg=@($j.packageFolders.Keys)[0]
$sdk='C:/Program Files/dotnet/sdk/10.0.405/Roslyn/bincore'
$win=Join-Path $pkg 'microsoft.windows.sdk.net.ref/10.0.26100.57/lib/net8.0'
$refs=@("$sdk/Microsoft.CodeAnalysis.dll","$sdk/Microsoft.CodeAnalysis.CSharp.dll","$win/Microsoft.Windows.SDK.NET.dll","$win/WinRT.Runtime.dll",(Join-Path $pkg 'mstest.testframework/4.5.3/lib/net9.0/MSTest.TestFramework.dll'))
$files=@($refs | ForEach-Object {Get-Item -LiteralPath $_})
[void](New-Item -ItemType Directory -Path $path)
$receipt=@(foreach($f in $files){ $dest=Join-Path $path $f.Name
Copy-Item -LiteralPath $f.FullName -Destination $dest
$hash=(Get-FileHash -LiteralPath $f.FullName).Hash
if((Get-FileHash $dest).Hash -ne $hash){throw 'hash mismatch'}
[pscustomobject]@{file=$f.FullName;version=[Reflection.AssemblyName]::GetAssemblyName($f.FullName).Version.ToString();sha256=$hash} })
$receipt | ConvertTo-Json|Set-Content -Encoding utf8NoBOM "$d/codeql-references-02.json"
$receipt|Select-Object version,@{n='File';e={Split-Path $_.file -Leaf}}
if ((git status --porcelain) -or (git rev-parse HEAD) -ne $rev){throw 'unexpected tracked changes'}

$n='02'
~~~

Repeat the database through diagnostic commands above using 02.
The extra RecursionGraph result disappears. Run02 SHA-256
C21462222C33642012BA3FA058A2C7526FAC87FDC27E7A2B3248B98EE94B6764.
For changed files, 78 compilation diagnostics comprise CS0177 (1),
CS0762 (2), CS8795 (18), CS0433 (2), CS1061 (13) and CS8410 (42).
The extractor lacks generated interop bodies and sees ambiguous
IAsyncDisposable definitions. Also retain 34 type and 17 target
resolution messages. Check the real Release builds in this checkout.

~~~powershell
dotnet build tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -nr:false
dotnet build tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -nr:false
~~~

Both passed with zero errors and warnings in 20.157 and 10.579 s.
This checks compilation only. The extraction gaps remain. Verify
the clean detached revision and remote Draft head against the SHA
above. Hash-check the SARIF with Get-FileHash before upload.

~~~powershell
$ref='refs/heads/feat/561-file-clipboard'
$pr=gh pr view 633 --repo $repo --json isDraft,headRefOid | ConvertFrom-Json
if (!$pr.isDraft -or $pr.headRefOid -ne $rev -or (Get-FileHash "$d/codeql-results-02.sarif").Hash -ne 'C21462222C33642012BA3FA058A2C7526FAC87FDC27E7A2B3248B98EE94B6764'){throw 'unexpected analysis inputs'}
$bytes=[IO.File]::ReadAllBytes("$d/codeql-results-02.sarif")
$mem=[IO.MemoryStream]::new()
$gzip=[IO.Compression.GZipStream]::new($mem,[IO.Compression.CompressionLevel]::Optimal,$true)
$gzip.Write($bytes,0,$bytes.Length)
$gzip.Dispose()
$payload=@{commit_sha=$rev;ref=$ref;sarif=[Convert]::ToBase64String($mem.ToArray())} | ConvertTo-Json -Compress
$mem.Dispose()
$payload | gh api --method POST "repos/$repo/code-scanning/sarifs" --input - | Tee-Object -FilePath "$d/codeql-upload-02.json"
if ($LASTEXITCODE -ne 0){exit $LASTEXITCODE}
$id=(Get-Content "$d/codeql-upload-02.json" -Raw | ConvertFrom-Json).id
gh api "repos/$repo/code-scanning/sarifs/$id"
foreach($kind in 'analyses','alerts'){
    gh api --paginate --slurp "repos/$repo/code-scanning/${kind}?ref=refs%2Fheads%2Ffeat%2F561-file-clipboard&per_page=100" | Set-Content -Encoding utf8NoBOM "$d/$kind-02.json"
}
~~~

Receipt bb9f82a4-0007-11f2-822d-00fd3c558945 complete. GitHub analysis
2483950311, /language:csharp, 164 rules, no service warning or error.
Six open alerts. Compare every most_recent_instance to the revision
and branch. No dismissal or waiver.

- #162 and #163, cs/constant-condition in AsyncWorkOwner.cs lines 95 and
  135. Ordinary replacement and interrupt can both synchronously stop
  the owner while disposing the prior run. Review both cases of
  StartWhenPriorDisposalStopsOwnerRejectsReplacement in
  AsyncWorkOwnerStartingCleanupTests. One and two disposals respectively,
  pending inside disposal and no replacement. Removing either guard
  would accept work after Stop. Retain both as reviewed nondefects.
- #171, cs/string-concatenation-in-loop in
  WindowsTransferPathObservationLongTests.cs line 70. Each iteration
  adds 151 characters and must supply the complete immutable prefix to
  root.Resolve before deciding whether another segment fits. Fixed test
  lengths of 256, 469 and 1,996 limit the loop to at most 13 additions.
  A builder still needs a new string per observation and adds another
  mutable object. Retain the direct bounded expression as a nondefect.
- #173, cs/type-test-of-this in OperationActivity.cs line 19. The
  current cases classify correctly but a new case would silently fall
  through to idle behavior for cancellation. Replace the structural
  placeholder with the actual classification under ADR-0073 below.
- #174 and #175, cs/missed-using-statement in WindowsFileClipboardPort.cs
  lines 17 and 18. Both fields must survive construction. A lexical
  using would invalidate the first wait, publication or cancellation.
  A real defect exists before successful startup. The constructor could
  throw without transferring ownership to a disposable port. The OS
  event would await finalization. The private token source at that
  point has no timer or registrations. It too should be disposed.
  Read-only independent review at the same HEAD agreed after inspecting
  construction, shutdown, publisher, lease and advisory paths and the
  port, close, race and advisory tests with git rev-parse HEAD, rg and
  Get-Content. The reviewer ran no tests and made no edits.

At run02 review time raw open 6, reviewed nondefect 3, fixed awaiting
reanalysis 0, unresolved 3. Keep the Draft. Address all three below.

## December 25 — cancellation belongs to each activity

Read the six sealed public cases, the two nested cases, DualPaneSession
and DualPaneSnapshot. Inspect the property support in RecordClosureProbe
and ADR-0073. A Windows rg call with a literal Operation* path failed.
Use a directory plus -g 'Operation*.cs'. There is no separate Stryker
configuration in the test directory. Use the root file as before.

Replace the empty derivation guard and the subtype test with one
inaccessible abstract getter. Only PendingClipboard and OperationRunning
accept Escape as cancellation. Idle, rejected, completed, confirmation,
conflict and name entry retain their existing behavior. No dispatch
or public API change. A new case has to specify its classification.

~~~powershell
Set-Location -LiteralPath 'D:/NeNeCommander/worktrees/issue-561-clipboard'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~DualPaneOperationLifetimeTests|FullyQualifiedName~DualPaneConflictSessionTests|FullyQualifiedName~DualPaneRenameSessionTests|FullyQualifiedName~DualPaneDeletionSessionTests|FullyQualifiedName~DualPaneCreateTextFileTests|FullyQualifiedName~DualPaneCreateDirectoryTests|FullyQualifiedName~PanePointerOperationTests|FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FilePasteRetirementTests|FullyQualifiedName~FileClipboardPublicationTests|FullyQualifiedName~FilePasteShutdownTests|FullyQualifiedName~OtherPaneNavigationOperationTests|FullyQualifiedName~DualPaneCopySessionTests|FullyQualifiedName~DualPaneMoveSessionTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/activity.cobertura.xml"
$proof="$d/activity-proof"
if (Test-Path -LiteralPath $proof) {throw 'existing proof'}
$files=@('global.json','eng/architecture.json')
foreach ($project in (Get-Content -Raw eng/architecture.json|ConvertFrom-Json).projects){
    if ($project.path -notlike 'src/*' -or $project.name -eq 'NeNeCommander.App'){continue}
    $target=([xml](Get-Content -Raw $project.path)).Project.PropertyGroup.TargetFramework
    $files+=$project.path
    $files+=((Split-Path -Parent $project.path)+"/bin/Release/$target/"+$project.name+'.dll')
}
if ($files.Count -ne 10){throw 'unexpected inputs'}
foreach ($file in $files){
    New-Item -ItemType Directory -Path (Split-Path -Parent "$proof/$file") -Force | Out-Null
    Copy-Item -LiteralPath $file -Destination "$proof/$file"
    if ((Get-FileHash $file).Hash -cne (Get-FileHash "$proof/$file").Hash){throw 'copy mismatch'}
}
pwsh -NoProfile -File ./eng/verify-record-closure.ps1 -RepositoryRoot "$proof"
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/OperationActivity.cs{859..900}' --mutate '**/Panes/OperationActivity.cs{987..1029}' --mutate '**/Panes/OperationRunning.cs{308..349}' --mutate '**/Panes/OperationCompleted.cs{272..314}' --mutate '**/Panes/OperationRequestRejected.cs{298..340}' --mutate '**/Panes/OperationAwaitingConflict.cs{288..330}' --mutate '**/Panes/OperationAwaitingConfirmation.cs{429..471}' --mutate '**/Panes/OperationAwaitingName.cs{696..738}' --test-case-filter 'FullyQualifiedName~DualPaneOperationLifetimeTests|FullyQualifiedName~DualPaneConflictSessionTests|FullyQualifiedName~DualPaneRenameSessionTests|FullyQualifiedName~DualPaneDeletionSessionTests|FullyQualifiedName~DualPaneCreateTextFileTests|FullyQualifiedName~DualPaneCreateDirectoryTests|FullyQualifiedName~PanePointerOperationTests|FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FilePasteRetirementTests|FullyQualifiedName~FileClipboardPublicationTests|FullyQualifiedName~FilePasteShutdownTests|FullyQualifiedName~OtherPaneNavigationOperationTests|FullyQualifiedName~DualPaneCopySessionTests|FullyQualifiedName~DualPaneMoveSessionTests' --break-at 95 --output "$d/activity-mutation" --skip-version-check
Pop-Location
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/OperationActivity.cs src/NeNeCommander.Application/Panes/OperationRunning.cs src/NeNeCommander.Application/Panes/OperationCompleted.cs src/NeNeCommander.Application/Panes/OperationRequestRejected.cs src/NeNeCommander.Application/Panes/OperationAwaitingConflict.cs src/NeNeCommander.Application/Panes/OperationAwaitingConfirmation.cs src/NeNeCommander.Application/Panes/OperationAwaitingName.cs
git diff --check
git add -- src/NeNeCommander.Application/Panes/OperationActivity.cs src/NeNeCommander.Application/Panes/OperationRunning.cs src/NeNeCommander.Application/Panes/OperationCompleted.cs src/NeNeCommander.Application/Panes/OperationRequestRejected.cs src/NeNeCommander.Application/Panes/OperationAwaitingConflict.cs src/NeNeCommander.Application/Panes/OperationAwaitingConfirmation.cs src/NeNeCommander.Application/Panes/OperationAwaitingName.cs
git diff --cached --check
git diff --cached --stat
git commit -m "refactor(clipboard): 操作状態ごとに中断要求を受けるか明示する (#561)"
~~~

activity-tests passed 74/74 in 29.425 s. Inspect the Cobertura method
lines for get_IsRunning. All eight executed. The isolated compiler proof
uses exact copies of the four Release assemblies and manifests to
preserve the earlier artifacts. In 28.918 s, 179 abstract records,
162 visible roots closed including OperationActivity, zero failures.
activity-mutation killed all eight selected Boolean reversals directly
in 69.281 s. No timeout. Inspect the JSON per file. No score for other
methods. Formatting passed in 11.761 s. Commit
2ba113b7e920d82b25eef852840358e37b23c671 passed 112 rules,
24 registered cases and the message check in 46.859 s.

## December 25 — synchronous apartment failure

Inspect WindowsFileClipboardPort, WindowsClipboardApartment, comparable
lease cleanup and fault tests. Check named-field observation only in
the test. Use an isolated diagnostic linking the actual port and replacing
only the apartment implementation. Have StartAsync capture the two
initially live signals from the unpublished target and throw the exact
same fault before starting any thread. Observe disposal before the
diagnostic releases its references in finally. No global clipboard access.

~~~powershell
$trial="$d/startup"
if (Test-Path $trial) {throw 'already exists'}
New-Item -ItemType Directory -Path "$trial/src","$trial/temp" | Out-Null
Get-Content "$d/retirement-ntfs/src/Retirement.csproj" | Where-Object {$_ -notmatch 'WindowsClipboardApartment.cs'} | Set-Content -LiteralPath "$trial/src/Startup.csproj" -Encoding utf8NoBOM
# Program.cs retained under startup/src, including UnusedSource and the failing apartment.
$trial="$d/startup"
$env:TEMP="$trial/temp"
$env:TMP=$env:TEMP
dotnet run --project "$trial/src/Startup.csproj" -c Release
$project="$d/startup/src/Startup.csproj"
(Get-Content $project | Where-Object {$_ -notmatch '/tests/'}) | Set-Content -LiteralPath $project -Encoding utf8NoBOM
$trial="$d/startup"
$env:TEMP="$trial/temp"
$env:TMP=$env:TEMP
dotnet run --project "$trial/src/Startup.csproj" -c Release
~~~

startup-red failed to build in 4.981 s. The earlier NTFS trial linked
three unused helpers reported by CA1812. Remove the trial test links
from this diagnostic. Keep warnings as errors. startup-red02 exited 1
in 4.957 s. All 64 failures propagated, 0 events closed and 0 token
sources disposed at the observation point. No reliance on GC or global
process handle counts.

Validate the source and pump before allocation. If the event constructor
fails, the token source has not been allocated. If the token source or
thread startup throws, close the event and any token source already
allocated and rethrow. After successful launch observe the lifetime
outside the catch. The worker still owns the signals during all pumps,
including a borrowed offer. DisposeAsync awaits the lifetime after
OleUninitialize. No lexical using can end at the constructor boundary.

~~~powershell
$trial="$d/startup"
$env:TEMP="$trial/temp"
$env:TMP=$env:TEMP
dotnet run --project "$trial/src/Startup.csproj" -c Release
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileClipboardPortTests|FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsPasteAdvisoryTests|FullyQualifiedName~WindowsPasteRaceTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardSequenceTests|FullyQualifiedName~WindowsCutOriginTests|FullyQualifiedName~WindowsClipboardMoveAdmissionTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/startup.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileClipboardPort.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsFileClipboardPortTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/FileOperations/WindowsFileClipboardPort.cs{1290..1864}' --test-case-filter 'FullyQualifiedName~WindowsFileClipboardPortTests' --break-at 90 --output "$d/startup-mutation" --skip-version-check
Pop-Location
~~~

startup-green 64/64 in 4.480 s for both resources and fault identity.
startup-windows passed 96/96 in 27.010 s, including null guards and the
real STA held in its last pumping wait. Check both sides of disposal.
Formatting passed. Inspect returned zero findings and 16,208 unresolved
invocations. Coverage missed lines 44 and 47–49. startup-mutation
failed the 90% threshold in 65.625 s at 40%. Two guards killed.
The initially signaled event survived and both disposal deletions
had no coverage. Keep the failure.

Give the same constructor a controlled startup delegate. The normal
overloads always use WindowsClipboardApartment.StartAsync. The
permanent failure test observes exactly the two named private fields
on the unpublished loop target. It checks the initially unsignaled
event before any worker or caller can race the observation. Require
the exact fault, closed handle, disposed source and zero clipboard
acquisitions. No new public access, mutable global or alternate
production starter.

~~~powershell
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileClipboardPortTests|FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsPasteAdvisoryTests|FullyQualifiedName~WindowsPasteRaceTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardSequenceTests|FullyQualifiedName~WindowsCutOriginTests|FullyQualifiedName~WindowsClipboardMoveAdmissionTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/startup02.cobertura.xml"
Push-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/FileOperations/WindowsFileClipboardPort.cs{1595..2190}' --test-case-filter 'FullyQualifiedName~WindowsFileClipboardPortTests' --break-at 90 --output "$d/startup-mutation02" --skip-version-check
Pop-Location
$trial="$d/startup"
$env:TEMP="$trial/temp"
$env:TMP=$env:TEMP
dotnet run --project "$trial/src/Startup.csproj" -c Release
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileClipboardPort.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsFileClipboardPortTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
~~~

startup-windows02 passed 97/97 in 17.606 s. All constructor lines
executed. The null side at line 55 is unobserved. It requires allocation
of CancellationTokenSource itself to fail. Do not force process memory
exhaustion. Source order and the null conditional preserve that failure
after releasing the event. startup-mutation02 passed in 62.868 s.
All six scored mutants killed directly, including both disposals,
initial state and three argument guards. In both runs the selected
file had 25 compile errors and 153 ignored outside scoring. No
threshold change or whole-class claim.

startup-green02 overlapped the Stryker rebuild and failed to compile
in 3.235 s. CS0006 named the missing Release Domain and Application
assemblies, followed by unresolved types. Check the rebuilt files and
timestamps, then run the diagnostic after Stryker. startup-green03
passed 64/64 in 4.934 s. Formatting passed in 9.444 s. Inspect
passed in 33.980 s with zero findings and 16,221 unresolved invocations.
Retain both inspection results. Early tail probes for startup and
test logs sometimes preceded creation. Use completed JSON receipts.

~~~powershell
git diff --check
git add -- src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileClipboardPort.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsFileClipboardPortTests.cs docs/PROJECT_STATE.md docs/quality/2026-11-30-file-clipboard.md
git diff --cached --check
git diff --cached --stat
git commit -m "fix(clipboard): STA起動失敗時に待機ハンドルを直ちに解放する (#561)"
~~~

Run02 remains the pre-fix analysis. Raw open 6, reviewed nondefect 3,
fixed awaiting reanalysis 3, unresolved beyond those 0. Keep all active
D checkouts and evidence pending completion. No activation, persistence,
external application, physical input, shutdown integration or release claim.

## December 25 — reanalysis of the startup fix

Commit e5b08dc5e5b2362ab2882f9a69f3ae56b7666e71 passed the normal
112-rule, 24-case and message checks in 25.488 s. The ten appended
PowerShell blocks parsed without errors. Git reported LF normalization
on the Markdown. Verify HEAD~2 against the remote and Draft head before
pushing both commits. Read back the exact ref and updated Draft body.

~~~powershell
git fetch origin feat/561-file-clipboard
git rev-parse FETCH_HEAD
git rev-parse HEAD~2
git push -u origin HEAD:refs/heads/feat/561-file-clipboard
git ls-remote origin refs/heads/feat/561-file-clipboard
gh pr edit 633 --repo $repo --body-file -
gh pr view 633 --repo $repo --json isDraft,state,headRefOid,body
$rev='e5b08dc5e5b2362ab2882f9a69f3ae56b7666e71'
Set-Location -LiteralPath $root
git status --porcelain
git rev-parse HEAD
git branch --show-current
$refs=Get-Content -Raw "$d/codeql-references-02.json" | ConvertFrom-Json
foreach($f in $refs){
    if ((Get-FileHash -LiteralPath (Join-Path 'artifacts/codeql-existing-references' (Split-Path $f.file -Leaf))).Hash -ne $f.sha256){throw 'pinned input mismatch'}
}
git switch --detach $rev
git diff --name-only 0e78fce HEAD -- '*.cs'
$n='03'
~~~

Use the same dedicated detached checkout after confirming its previous
clean state at 0e78fce. Fourteen generated C# files were in obj following
the normal Release builds. Reuse the creation, analysis, locked restore,
source comparison, hash-checked upload and paginated API commands above,
using 03 for the result and receipt suffixes. No source exclusion.
All three commands exited 0 in 297.698, 266.459 and 3.162 s respectively.
Exactly 1,635 tracked sources in the SARIF, no mismatch, no inline contents.
SHA-256 10B74F0F95284E2B06DFEA031F0499F0978FAC8BB84FCB1243BD6832010D89BD.
Six internal restore errors. The extractor now found 337 references,
zero unresolved references at indexing and 76 resolved conflicts.
It could not inspect some native coverage DLLs. Retain 195 compilation
diagnostics, 33 summaries and 366 extraction messages. The location
comparison first attempted to index summaries with no location. Repeat
with a locations guard. All 33 are summary records. The 68 C# files in
the branch diff have the same 129 diagnostics by category as run02.
The nine C# files changed since run02 have 41 of those, 21 compilation
and 20 extraction messages. Only WindowsFileClipboardPort.cs line 14
(IAsyncDisposable ambiguity) and its test file from line 93 onward.
No locations in the added startup code or the new tests. The definition
ambiguity remains relevant to disposal analysis. Rely also on the
actual Release execution and direct resource tests above.

Receipt 8b1d09f4-000b-11f2-8b44-c04b8863a1b0 complete.
GitHub analysis 2484035930, /language:csharp, 164 rules, no service
warning or error. All open instances match the candidate and branch.
GitHub reports #173, #174 and #175 fixed. The two field suggestions
are reported again under new numbers. Review their actual behavior.

- #176 and #177, cs/missed-using-statement, WindowsFileClipboardPort.cs
  lines 17 and 18. Revisit the independent review's construction objection.
  The constructor now releases a partially or fully allocated pair before
  rethrowing synchronous failure. The permanent test and 64-iteration
  experiment observe each resource directly. Both disposal deletion
  mutants fail. After successful launch, Admit, Next and Retain need
  the event. Publisher and acquisition need the source's token through
  shutdown. The held-pump proof checks the handle during close, after
  release of the final wait and after completion. The earlier delivered
  lease and duplicate shutdown tests still pass. A using ending at
  construction or before the apartment is joined would break those
  consumers. Keep explicit cleanup in the startup catch and the existing
  serialized DisposeAsync finally. Both remaining style suggestions are
  reviewed nondefects at this revision.
- The run02 #162 and #163 reentrant replacement guards at lines 95
  and 135 of AsyncWorkOwner.cs are unchanged. Recheck the ordinary and
  interrupt disposal callbacks in AsyncWorkOwnerStartingCleanupTests.
  This change does not affect that synchronous Stop path. The #171
  fixed path inputs and root.Resolve requirement at line 70 of
  WindowsTransferPathObservationLongTests.cs also remain unchanged.
  Retain the three run02 dispositions.

Raw open 5, reviewed nondefect 5, fixed awaiting reanalysis 0, unresolved
0. No dismissal. No Explorer, persistence, activation or release claim.
Keep both active D worktrees and their evidence while the Draft is open.

~~~powershell
git diff --check
git add -- docs/quality/2026-11-30-file-clipboard.md
git diff --cached --check
git diff --cached --stat
git commit -m "docs(clipboard): 起動失敗の修正後に解析結果と資源の寿命を再確認する (#561)"
~~~

## December 25 — preserve ownership between posted pane operations

The 8dda743 record passed the Commit checks in 26.456 s. Remote SHA,
Draft #633 and body were verified. No change to the two untracked
December 12 records. Keep work and evidence in the same D locations.

Read the selection, port, apartment, gateway and retirement code against
ADR-0104. The port snapshots bounded input before admission. The actual
pane caller captures the pane selection, marks the operation pending
before handoff and passes its captured list. The port never calls a
user list under the lock or on its STA. Admission still linearizes under
the lock. No reason to introduce another lock around the snapshot.
The final sequence check follows ResolveCut, and cancellation prevents
arming a Cut in the pane owner. No new native ownership assumption.

A different problem was reproducible. Two synchronization contexts can
post to one serialized queue. When a continuation posts instead of
running inline, the session could briefly display a completed or rejected
operation while its offer was retained. The normal progress display
could also outlive its cancellation target. Drive one owner turn at a
time with the existing CapabilityOwnerContext. The test-only PostingView
posts to that same owner. No concurrent session access or timed sleeps.

- dispatch-red failed 3/3 in 14.353 s. After both Copy and invalid input
  the active side changed to Right before release. Escape after the
  verified transfer still produced one advisory instead of zero.
- Return the operation activity privately from execution and continuation.
  Keep the original PasteAttempt in charge across transfer, notification,
  refresh and release. Only the final release publishes a terminal result.
  The first build failed IDE0046 in 2.928 s. Simplify the confirmation
  expression. dispatch-green2 passed 35/35 in 9.940 s.
- dispatch-conflict01 failed two of three new rows in 7.846 s. Escape
  after one or two additional turns left the conflict awaiting a decision.
  Publish the decision and hand it cancellation in one turn. The old phase
  may no longer reset its successor's callback. dispatch-impact passed
  114/114 in 11.146 s. Whitespace passed in 10.620 s, Inspect reported
  zero findings with 16,238 unresolved invocations in 57.580 s.
- Read-only independent review (git diff, Get-Content and rg on the
  owner, dispatch tests, gateway and intent routes) found an extra
  posting opportunity for ordinary requests. Extended the existing
  scripted inspection queue with one deliberately delayed task.
  Renamed FilePasteDispatchTests to PaneOperationDispatchTests as
  the tests now cover both paths. dispatch-ordinary01 failed 3/3 in
  9.233 s. An Escape on turn two for Copy and Move and on turn zero
  for Delete still resulted in a prompt. No real deletion or move.
- Keep the ordinary cancellation target until the result is ready for
  publication. Abandon a cancelled delete confirmation as Escape would.
  Retire a cancelled conflict through its exact gateway continuation.
  Preserve real completed effects. Both execution and resumption use
  the same typed result from FileOperationOutcome. Its TransferConflictPause
  already requires both a conflict set and a continuation together.
  The scripted tests deliver Escape at every queued turn through the
  first exposed decision, including the visible prompt. Two existing
  advisory tests also check the exact pending state.
- dispatch-ordinary02 passed 118/118 in 12.841 s. The scope includes the
  direct ordinary operation, naming, confirmation, refresh, conflict,
  focus, filter, pointer and navigation boundaries of this shared owner.
  Formatting passed in 8.573 s. CS-013 passed in 30.759 s, 2,307 types,
  15,452 members, 16,245 unresolved invocations. No finding.
  dispatch2.cobertura.xml covers every changed line and branch. The
  empty cancellation action and the defensive check for a mismatched
  continuation remain gaps in that sample. The later direct cancellation
  test executes the no-op action. No forged continuation or waiver.

### Owner checks and mutation evidence

Use the filters in order against the corresponding attempts. Reuse the
first 35-case command after correcting IDE0046. The earlier file and class
names below predate the test rename. Inspect used the script's own result
and D copies dispatch-inspect-result.json and dispatch-inspect02-result.json.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-561-close-20261225'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteDispatchTests'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteDispatchTests|FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FilePasteConflictLifetimeTests|FullyQualifiedName~FilePasteRetirementTests|FullyQualifiedName~FilePasteShutdownTests'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PasteAsyncWhenEscapeAtConflictHandoff'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteDispatchTests|FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FilePasteConflictLifetimeTests|FullyQualifiedName~FilePasteRetirementTests|FullyQualifiedName~FilePasteShutdownTests|FullyQualifiedName~FileClipboardPublicationTests|FullyQualifiedName~FileCutIdentityTests|FullyQualifiedName~DualPaneConflictSessionTests|FullyQualifiedName~DualPaneCopySessionTests|FullyQualifiedName~DualPaneCreateDirectoryTests|FullyQualifiedName~DualPaneCreateTextFileTests|FullyQualifiedName~DualPaneOperationLifetimeTests|FullyQualifiedName~DualPaneDeletionSessionTests|FullyQualifiedName~DualPaneMoveSessionTests|FullyQualifiedName~DualPaneRenameSessionTests|FullyQualifiedName~DualPaneMoveFocusTests|FullyQualifiedName~PaneFilterOperationTests|FullyQualifiedName~PanePointerOperationTests|FullyQualifiedName~OtherPaneNavigationOperationTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/dispatch.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/PaneOperationSession.cs tests/NeNeCommander.Application.Tests/FilePasteDispatchTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~HandleAsyncWhenEscapeBeforeDecision'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PaneOperationDispatchTests|FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FilePasteConflictLifetimeTests|FullyQualifiedName~FilePasteRetirementTests|FullyQualifiedName~FilePasteShutdownTests|FullyQualifiedName~FileClipboardPublicationTests|FullyQualifiedName~FileCutIdentityTests|FullyQualifiedName~DualPaneConflictSessionTests|FullyQualifiedName~DualPaneCopySessionTests|FullyQualifiedName~DualPaneCreateDirectoryTests|FullyQualifiedName~DualPaneCreateTextFileTests|FullyQualifiedName~DualPaneOperationLifetimeTests|FullyQualifiedName~DualPaneDeletionSessionTests|FullyQualifiedName~DualPaneMoveSessionTests|FullyQualifiedName~DualPaneRenameSessionTests|FullyQualifiedName~DualPaneMoveFocusTests|FullyQualifiedName~PaneFilterOperationTests|FullyQualifiedName~PanePointerOperationTests|FullyQualifiedName~OtherPaneNavigationOperationTests|FullyQualifiedName~ScriptedFileOperationPortTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/dispatch2.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/PaneOperationSession.cs tests/NeNeCommander.Application.Tests/PaneOperationDispatchTests.cs tests/NeNeCommander.Application.Tests/FilePasteSessionTests.cs tests/NeNeCommander.Application.Tests/ScriptedFileOperationPort.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~CancelWhenGatewayHasRetired' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/dispatch-late.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/PaneOperationDispatchTests.cs
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/PaneOperationSession.cs{3668..5213}' --mutate '**/Panes/PaneOperationSession.cs{7867..11087}' --mutate '**/Panes/PaneOperationSession.cs{13395..13900}' --mutate '**/Panes/PaneOperationSession.cs{14577..18200}' --test-case-filter 'FullyQualifiedName~FilePasteDispatchTests|FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FilePasteConflictLifetimeTests|FullyQualifiedName~FilePasteRetirementTests|FullyQualifiedName~FilePasteShutdownTests|FullyQualifiedName~FileClipboardPublicationTests|FullyQualifiedName~FileCutIdentityTests|FullyQualifiedName~DualPaneConflictSessionTests|FullyQualifiedName~DualPaneCopySessionTests|FullyQualifiedName~DualPaneCreateDirectoryTests|FullyQualifiedName~DualPaneCreateTextFileTests|FullyQualifiedName~DualPaneOperationLifetimeTests|FullyQualifiedName~DualPaneDeletionSessionTests|FullyQualifiedName~DualPaneMoveSessionTests|FullyQualifiedName~DualPaneRenameSessionTests|FullyQualifiedName~DualPaneMoveFocusTests|FullyQualifiedName~PaneFilterOperationTests|FullyQualifiedName~PanePointerOperationTests|FullyQualifiedName~OtherPaneNavigationOperationTests' --break-at 95 --output "$d/dispatch-mut01" --skip-version-check
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/PaneOperationSession.cs{2623..4425}' --mutate '**/Panes/PaneOperationSession.cs{7079..10337}' --mutate '**/Panes/PaneOperationSession.cs{12644..13170}' --mutate '**/Panes/PaneOperationSession.cs{13826..17445}' --test-case-filter 'FullyQualifiedName~PaneOperationDispatchTests|FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FilePasteConflictLifetimeTests|FullyQualifiedName~FilePasteRetirementTests|FullyQualifiedName~FilePasteShutdownTests|FullyQualifiedName~FileClipboardPublicationTests|FullyQualifiedName~FileCutIdentityTests|FullyQualifiedName~DualPaneConflictSessionTests|FullyQualifiedName~DualPaneCopySessionTests|FullyQualifiedName~DualPaneCreateDirectoryTests|FullyQualifiedName~DualPaneCreateTextFileTests|FullyQualifiedName~DualPaneOperationLifetimeTests|FullyQualifiedName~DualPaneDeletionSessionTests|FullyQualifiedName~DualPaneMoveSessionTests|FullyQualifiedName~DualPaneRenameSessionTests|FullyQualifiedName~DualPaneMoveFocusTests|FullyQualifiedName~PaneFilterOperationTests|FullyQualifiedName~PanePointerOperationTests|FullyQualifiedName~OtherPaneNavigationOperationTests|FullyQualifiedName~ScriptedFileOperationPortTests' --break-at 95 --output "$d/dispatch-mut02" --skip-version-check
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/PaneOperationSession.cs{10030..10123}' --mutate '**/Panes/PaneOperationSession.cs{15718..15775}' --test-case-filter 'FullyQualifiedName~CancelWhenGatewayHasRetiredDoesNotTargetDisposedAttemptAsync|FullyQualifiedName~PasteAsyncWhenEscapeAtConflictHandoffRetiresOnceAsync' --break-at 95 --output "$d/dispatch-mut03" --skip-version-check
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/PaneOperationSession.cs{10024..10130}' --mutate '**/Panes/PaneOperationSession.cs{15708..15797}' --test-case-filter 'FullyQualifiedName~CancelWhenGatewayHasRetiredDoesNotTargetDisposedAttemptAsync|FullyQualifiedName~PasteAsyncWhenEscapeAtConflictHandoffRetiresOnceAsync' --break-at 95 --output "$d/dispatch-mut04" --skip-version-check
Pop-Location
~~~

- dispatch-mut01 failed at 89.66% in 80.524 s. 25 direct kills,
  one timeout, two survivors (cancellation target reset and pending
  status), one uncovered diagnostic literal for an impossible unpaired
  pause. The initial attempt to read the report used the search output
  path. Read the correct clipboard JSON before deciding what to change.
- dispatch-mut02 passed at 96.77% in 92.191 s. 29 direct kills, one
  timeout, one survivor, 69 compiler rejections and 84 ignored in the
  file. The pending status now has explicit proof. Eliminate duplicate
  mapping of the same typed pause for first and continued requests.
- Add a direct check of PaneOperationSession.Cancel after a gateway
  attempt retires. It cannot call a disposed source and must leave the
  pending confirmation unchanged. dispatch-late passed in 12.313 s.
  Whitespace passed in 8.220 s. dispatch-mut03 exited zero after
  45.180 s but selected no complete mutation. Do not count that as
  evidence. Compare actual report spans to CRLF source, extend both
  ranges through the ends of the expressions. dispatch-mut04 killed
  #3493 (missing reset) and #3535 (negated TryKeepConflict) directly
  in 57.050 s, zero timeouts or survivors. Keep this focused result
  separate from the previous 31 and the protected 95% threshold.

### Private COM and local NTFS with posted completions

~~~powershell
$trial="$d/dispatch-ntfs"
$env:TEMP="$trial/temp"
$env:TMP=$env:TEMP
dotnet run --project "$trial/src/Dispatch.csproj" -c Release
~~~

dispatch-preparation.txt preserves the exact D-only setup. Copy the
earlier Retirement.csproj and Program.cs without binaries and copy
the test-only owner queue into the new project. Each posted callback
runs under a distinct view of that single queue. Use the real STA, COM
wrapper and WindowsLocalFileOperationAdapter with a private transport,
scripted sequences, no user clipboard, Explorer, real format registration
or user files. Keep unique owned directories under dispatch-ntfs.
The harness checks all ancestors, NTFS, exclusive creation, file IDs,
contents, exact effects, call counts and final state.

dispatch-ntfs01 passed 5/5 in 6.908 s including build. The four copies
each allowed six observations between final progress and advisory.
Switching panes was denied each time. Escape after verified copy (21
turns) left two distinct IDs, identical content, one Copied and one
Verified effect, one refresh read and zero notification attempts.
The three tests with refresh faults retained Uncertain, Refused and
both independent faults respectively (25, 25 and 22 turns). The changed
sequence on a reused Cut exporter still refused without a file transfer,
notification or refresh (7 turns). All acquired once. Preserve the five
directory names in dispatch-ntfs01.log. No activation or persistence proof.

### Match the returned decision to its publication

Read-only review of the revised owner and queue (git diff, Get-Content
and rg on the two affected files) confirmed cancellation and found a
second observable boundary. The original caller could still receive
an obsolete prompt if Escape dismissed it before StartAsync resumed.
Check the result of a still-incomplete call against the actual session.
A caller that finished before Escape retains its historical snapshot.

~~~powershell
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~HandleAsyncWhenEscapeBeforeDecision'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PaneOperationDispatchTests|FullyQualifiedName~DualPaneConflictSessionTests|FullyQualifiedName~DualPaneCopySessionTests|FullyQualifiedName~DualPaneCreateDirectoryTests|FullyQualifiedName~DualPaneCreateTextFileTests|FullyQualifiedName~DualPaneOperationLifetimeTests|FullyQualifiedName~DualPaneDeletionSessionTests|FullyQualifiedName~DualPaneMoveSessionTests|FullyQualifiedName~DualPaneRenameSessionTests|FullyQualifiedName~DualPaneMoveFocusTests|FullyQualifiedName~PaneFilterOperationTests|FullyQualifiedName~PanePointerOperationTests|FullyQualifiedName~OtherPaneNavigationOperationTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/dispatch-return.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/PaneOperationSession.cs tests/NeNeCommander.Application.Tests/PaneOperationDispatchTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/PaneOperationSession.cs{7079..7753}' --test-case-filter 'FullyQualifiedName~PaneOperationDispatchTests|FullyQualifiedName~DualPaneConflictSessionTests|FullyQualifiedName~DualPaneCopySessionTests|FullyQualifiedName~DualPaneCreateDirectoryTests|FullyQualifiedName~DualPaneCreateTextFileTests|FullyQualifiedName~DualPaneOperationLifetimeTests|FullyQualifiedName~DualPaneDeletionSessionTests|FullyQualifiedName~DualPaneMoveSessionTests|FullyQualifiedName~DualPaneRenameSessionTests|FullyQualifiedName~DualPaneMoveFocusTests|FullyQualifiedName~PaneFilterOperationTests|FullyQualifiedName~PanePointerOperationTests|FullyQualifiedName~OtherPaneNavigationOperationTests' --break-at 95 --output "$d/dispatch-mut05" --skip-version-check
Pop-Location
~~~

dispatch-return01 failed 3/3 in 10.076 s on turn five. Copy and Move
returned a conflict after the session had cancelled it, and Delete
returned confirmation after the session was idle. Forward the ordinary
owner task directly. A rejection still returns a completed task.
dispatch-return02 passed 62/62 in 12.754 s. StartAsync executed both
branches and all lines. Formatting passed in 8.770 s. Inspect passed
in 29.921 s with 2,307 types, 15,456 members, no findings and 16,249
unresolved invocations. This last change affects ordinary entry only.
Paste calls ExecuteAsync directly. Reuse its unchanged evidence.
dispatch-mut05 killed the single scored StartAsync change in 52.453 s.
The unchanged ordinary owner and shared gateway results above remain
applicable. The two open integration trials retain all previous limits.
No shortcuts enabled or new production dependencies.

~~~powershell
git diff --check
git add -- src/NeNeCommander.Application/Panes/PaneOperationSession.cs tests/NeNeCommander.Application.Tests/PaneOperationDispatchTests.cs tests/NeNeCommander.Application.Tests/FilePasteSessionTests.cs tests/NeNeCommander.Application.Tests/ScriptedFileOperationPort.cs docs/PROJECT_STATE.md docs/quality/2026-11-30-file-clipboard.md
git diff --cached --check
git diff --cached --stat
git commit -m "fix(clipboard): 結果公開前のペイン操作とEscの取りこぼしを防ぐ (#561)"
~~~

## December 25 — local analysis of the posted-operation change

Commit 1ed024c5512d78a8421b1501fe48a65a86e6468c passed the 112 rules,
24 registered adversarial cases and commit message check in 30.710 s.
Fast-forward push and Draft #633 ref/body readback matched. Preserve the
two earlier untracked records. Reuse the isolated run03 procedure through
local comparison only. Verify the previous detached HEAD e5b08dc, the
clean checkout and hashes of the five reference inputs before switching.

~~~powershell
$rev='1ed024c5512d78a8421b1501fe48a65a86e6468c'
git switch --detach $rev
git diff --name-only e5b08dc HEAD -- '*.cs'
git diff --name-only origin/main...HEAD -- '*.cs'
git ls-files -- '*.cs'
Get-FileHash "$d/codeql-results-04.sarif"
~~~

The same buildless configuration, security-and-quality suite and
locked restore commands as run03 used run04 names. Times 263.087,
233.458 and 2.838 s, exit 0. Six extractor-internal restore errors,
337 resolved references and zero unresolved in its reference count.
All 1,636 tracked C# sources match case-sensitively. No inline artifacts.
Local SHA-256
4CD15F0719BE1C4EDFDF878791041444BFD656EEBF4CD00D1E2530132BD154AC.

No delta in diagnostic type, path and message with multiplicity.
195 compilation diagnostics, 33 summaries and 366 extraction messages.
The 70 branch paths have 129 of those. Of the four changed paths since
run03, only PaneOperationSession.cs line 442 has diagnostics. The
extractor sees IAsyncDisposable in Microsoft.Bcl.AsyncInterfaces and
System.Runtime at IFilePasteOffer, then fails to bind DisposeAsync at
the unchanged offer release (one compiler and three extraction messages).
Keep this limitation. The actual Release compiler and direct tests of
release, terminal-drain failure and real STA cleanup cover that call.

The five findings match run03 by rule, location and message. Retain the
individual ADR-0102 dispositions above. Neither callback reentry guard
(#162/#163) nor the bounded long-path fixture (#171) changed. The
apartment startup and teardown ownership of the signals (#176/#177)
is unchanged. The new trial still joins the STA before teardown.
Raw local 5, reviewed nondefects 5, unresolved locally 0. No service
upload attempted. Automatic approval review had blocked the corresponding
search submission for lack of established external review authorization.
Keep SEC-013 service readback pending, without reusing an old receipt as
current approval. Explorer and the isolated shutdown proof remain open.

~~~powershell
git diff --check
git add -- docs/quality/2026-11-30-file-clipboard.md
git diff --cached --check
git diff --cached --stat
git commit -m "docs(clipboard): 操作の引き渡しを修正した後のローカル解析を記録する (#561)"
~~~

## December 25 — reconcile actual paste effects after Escape

The local run04 evidence commit a44857c passed normal conformance, security
and message checks in 24.364 s. Its feature ref and open draft 633 body
matched on readback. Keep subsequent work local following the automatic
approval refusal on the search branch. No service submission.

ADR-0018 separates a transfer's Escape cancellation from caller lifetime
during pane reconciliation. ADR-0104 uses the existing refresh path.
The paste attempt was passing the cancelled transfer token into that path.
A scripted listing that returns success regardless of cancellation hid
the effect. Check the tokens actually received by the directory port.
Keep original and decision callers linked for the lifetime of each turn.
Cancel the child during acquisition, transfer or advisory. On entry to
refresh, hand the current Escape action to the caller-linked refresh
source. A new Escape can therefore still stop a pending refresh.
The current attempt still owns the offer and the freeze through release.
Stale conflicting targets and shutdown retirement still skip this step.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-561-close-20261225'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PasteAsyncWhenEscapeBetweenTransferAndAdvisory|FullyQualifiedName~PasteAsyncWhenCancelledAtLastProgress'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PasteAsyncWhenEscapeDuringInspection|FullyQualifiedName~PasteAsyncWhenCancelledInsideNotification|FullyQualifiedName~PasteAsyncWhenEscapeDuringRefresh'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FilePasteRetirementTests|FullyQualifiedName~PaneOperationDispatchTests|FullyQualifiedName~FilePasteConflictLifetimeTests|FullyQualifiedName~FilePasteShutdownTests|FullyQualifiedName~FilePasteDestinationTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/refresh.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/PaneOperationSession.cs tests/NeNeCommander.Application.Tests/PaneOperationDispatchTests.cs tests/NeNeCommander.Application.Tests/FilePasteRetirementTests.cs tests/NeNeCommander.Application.Tests/FilePasteSessionTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/PaneOperationSession.cs{15351..15584}' --mutate '**/Panes/PaneOperationSession.cs{16976..17115}' --test-case-filter 'FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FilePasteRetirementTests|FullyQualifiedName~PaneOperationDispatchTests|FullyQualifiedName~FilePasteConflictLifetimeTests' --break-at 95 --output "$d/refresh-mut" --skip-version-check
Pop-Location
~~~

- refresh-red failed 1/2 in 16.968 s. Escape between verified Copy
  and the queued advisory also cancelled the read. Actual caller
  cancellation at the last progress notification propagated correctly.
- refresh-red02 failed 2/3 in 8.810 s. Escape during inspection and
  inside notification had the same leak into the read. The separate
  Escape during a held read worked. Preserve that behavior.
- refresh-green passed 49/49 in 16.077 s including conflicts, admission,
  dispatch, retirement and shutdown. Formatting passed in 10.862 s.
  Inspect passed in 50.887 s, 2,307 types, 15,457 members, zero findings
  and 16,265 unresolved invocations.

### Real NTFS contents and both visible listings

The D-only refresh-preparation.txt contains the exact setup, source
edits, binary verification and launch commands. Reuse the private
dispatch-ntfs COM fixture above with the real WindowsLocalDirectoryReader
on both panes. No Explorer, native keyboard, real clipboard or system
format registration. Use a fresh empty directory on NTFS for each run.
Load the source in the right pane and the empty target on the left.
Add fresh.txt on the right after listing to detect stale content there.
Check the source identity and text, the copy's distinct ID and exact text,
one Copied and one Verified effect and one acquisition. On the first
completed progress turn send Escape before any advisory. Hold normal
input through the posted callbacks. Require zero advisory attempts,
normal stop and both updated visible-entry collections.

Build the clean 1ed024c Application in the existing detached checkout
after confirming no src difference from a44857c. Before build 5.332 s,
probe build 3.343 s. Same harness SHA256
5EFFB0BA89DB2F91D09EE39EB2FB4D477D09BF76D05A8BBF125B81310D940C94.
Each trial took 31 callbacks, six final progress observations, one
Escape, three left reads and two right reads including setup.

| Binary | Trial result | Visible destination/source | Both final read tokens |
| --- | --- | --- | --- |
| E2DC863E before | 3/3 stale, exit 3 in 0.645 s | 0/1, neither new file | Cancelled |
| C3EF3D71 after | 3/3 current, exit 0 in 0.507 s | 1/2, both new files | Live |

Both variants copied successfully on disk. Keep all six fixture IDs
in refresh-ntfs-before.log and refresh-ntfs-after.log. The observation
covers the pane model and actual local filesystem. Visual composition,
live clipboard, input and isolated Explorer evidence remain open.

The changed cancellation links and refresh callback ran in the coverage
slice. refresh-mut killed its only scored change (#3549 at line 381)
in 47.829 s, 69 compiler rejections and 116 ignored in that file.
The selected mutations do not model passing the wrong token. The
explicit red tests and controlled file reproduction address that gap.

~~~powershell
git diff --check
git add -- src/NeNeCommander.Application/Panes/PaneOperationSession.cs tests/NeNeCommander.Application.Tests/PaneOperationDispatchTests.cs tests/NeNeCommander.Application.Tests/FilePasteRetirementTests.cs tests/NeNeCommander.Application.Tests/FilePasteSessionTests.cs docs/PROJECT_STATE.md docs/SECURITY_MODEL.md docs/quality/2026-11-30-file-clipboard.md
git diff --cached --check
git diff --cached --stat
git commit -m "fix(clipboard): 貼り付け中の取消を完了後の一覧更新に持ち越さない (#561)"
~~~

## December 25 — attempt both pane refreshes after a transfer

Local 1a62fd5 passed conformance (112 rules), security (24 registered
cases) and message checks in 44.018 s. Preserve the two pre-existing
untracked December 12 records. No remote updates.

The first provider task could throw before the second refresh in
DualPaneSession.RefreshBothAsync. Typed failed reads already continued.
Cover the defect path as well. Maintain sequential calls on the pane
owner and retain the exact terminal transfer result. Reuse the existing
CompletePhaseAsync in PaneOperationSession for both ordered reads.
Capture which pane goes first before awaiting it. On successful creation
or rename, refresh the original active pane with the preferred path.
Otherwise keep the left-then-right order and preserve the earlier focus.
Synchronous provider errors enter the same two-task observation path.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-561-close-20261225'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~PasteAsyncWhenFirstRefreshFaults|FullyQualifiedName~PasteAsyncWhenBothRefreshesFault'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FilePasteRetirementTests|FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FilePasteConflictLifetimeTests|FullyQualifiedName~FilePasteShutdownTests|FullyQualifiedName~PaneOperationDispatchTests|FullyQualifiedName~DualPaneCopySessionTests|FullyQualifiedName~DualPaneConflictSessionTests|FullyQualifiedName~DualPaneCreateDirectoryTests|FullyQualifiedName~DualPaneCreateTextFileTests|FullyQualifiedName~DualPaneRenameSessionTests|FullyQualifiedName~DualPaneMoveSessionTests|FullyQualifiedName~DualPaneMoveFocusTests|FullyQualifiedName~DualPaneOperationLifetimeTests|FullyQualifiedName~DualPaneDelete' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/pair.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Application/Panes/DualPaneSession.cs src/NeNeCommander.Application/Panes/PaneOperationSession.cs tests/NeNeCommander.Application.Tests/FilePasteRetirementTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~HandleAsyncWhenSideChangesDuringRefreshStillReadsBothPanesOnce|FullyQualifiedName~DualPaneDeletionSessionTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/DualPaneCreateDirectoryTests.cs
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/DualPaneSession.cs{16460..17409}' --mutate '**/Panes/PaneOperationSession.cs{10527..11369}' --test-case-filter 'FullyQualifiedName~FilePasteRetirementTests|FullyQualifiedName~DualPaneCreateDirectoryTests|FullyQualifiedName~DualPaneRenameSessionTests|FullyQualifiedName~DualPaneMoveSessionTests|FullyQualifiedName~DualPaneCreateTextFileTests' --break-at 95 --output "$d/pair-mut" --skip-version-check
Pop-Location
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~HandleAsyncWhenRightCreateConflicts'
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Panes/DualPaneSession.cs{16460..17409}' --mutate '**/Panes/PaneOperationSession.cs{10527..11369}' --test-case-filter 'FullyQualifiedName~FilePasteRetirementTests|FullyQualifiedName~DualPaneCreateDirectoryTests|FullyQualifiedName~DualPaneRenameSessionTests|FullyQualifiedName~DualPaneMoveSessionTests|FullyQualifiedName~DualPaneCreateTextFileTests' --break-at 95 --output "$d/pair-mut02" --skip-version-check
Pop-Location
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/DualPaneCreateDirectoryTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
~~~

- pair-red failed all three cases in 10.468 s. Only one right read
  (setup) after a first refresh defect. Ensure original notification
  facts and the successful operation survive, the healthy pane gains
  its updated listing and shared faults are reported only once.
  Independent advisory, left, right and release exceptions retain order.
- pair-green passed 81/81 in 11.928 s. Coverage hit both primary
  RefreshBothAsync conditions. Format 8.185 s, Inspect 26.477 s with
  zero findings. The original deletion substring did not select
  DualPaneDeletionSessionTests. Use the exact class with a right-side
  successful creation whose active side changes during a pending
  read. pair-focus passed 6/6 in 7.109 s, format 7.727 s.
- pair-mut scored 15/17 (88.24%, exit 2, 49.565 s). #3231 allowed
  success focus on failure. #3235 always read the active pane first.
  Add a conflict on the right where the rejected name does appear in
  the fresh listing but the original selected file also remains. Hold
  the left read to assert order. Verify the right retains the original
  identity from the new listing. pair-conflict passed in 8.790 s.
  pair-mut02 killed all 17 in 51.484 s, 122 compiler rejections and
  196 ignored in the two files. Same ranges, filters and threshold.
  Format 7.630 s. Final Inspect 25.838 s, 2,307 types, 15,466 members,
  no findings, 16,299 unresolved invocations.

### Independent second-pane observation on real NTFS

Reuse the previous private COM copy with real Windows enumeration.
Inject a known exception only after the left reader obtains its third
result and before returning it to the pane. No OS or user clipboard.
Check the same exact error reaches the caller, the copy and verification
effects, identities, data, shutdown and suppression of advisory remain
correct, and Escape recovers the failed left read. Keep the old left
view on failure. Right should still list the new marker. Exact commands
in pair-preparation.txt and six private IDs in pair-ntfs-{before,after}.log.
Probe build 2.926 s. The earlier assembly C3EF3D71 failed 3/3
(exit 3 in 0.461 s, 27 turns each), one right read and stale marker
in every case. Current 53095275 passed 3/3 (exit 0 in 0.454 s,
33 turns each), two right reads and the new marker visible each time.
The injected left failure remains visible and is not a successful read.

The common base of the two local features is 28bd793. Comparing
git diff --name-only from that base found four shared documents and
two shared source files (DualPaneSession.cs and CommanderSession.cs).
A combined source check is a separate integration probe. No branch
combination, service acceptance or merge is implied by this commit.

~~~powershell
git diff --check
git add -- src/NeNeCommander.Application/Panes/DualPaneSession.cs src/NeNeCommander.Application/Panes/PaneOperationSession.cs tests/NeNeCommander.Application.Tests/FilePasteRetirementTests.cs tests/NeNeCommander.Application.Tests/DualPaneCreateDirectoryTests.cs docs/PROJECT_STATE.md docs/SECURITY_MODEL.md docs/quality/2026-11-30-file-clipboard.md
git diff --cached --check
git diff --cached --stat
git commit -m "fix(clipboard): 片側の更新で例外が出ても反対側の一覧を更新する (#561)"
~~~

### Local CodeQL of the pane refresh at a8cdf91

The pair commit passed conformance (112 rules), security (24 registered
cases) and message checks in 21.048 s. Keep local proof distinct from
the last remote head. The prior detached local CodeQL tree was clean at
1ed024c. Verify the original reference hashes, advance only the detached
checkout to a8cdf91 and repeat run04 local create, analyze and locked
restore with suffix 05 and analysis05. All exited zero in 279.563,
235.384 and 3.174 s. No remote submission or service receipt.

~~~powershell
git diff --name-only 1ed024c a8cdf91 -- '*.cs'
git diff --name-only origin/main...a8cdf91 -- '*.cs'
git ls-files -- '*.cs'
Get-FileHash "$d/codeql-results-05.sarif"
~~~

SHA256 58A78237DF48DA3541E0A7556164E7D0BB31DCECAF39AE9AB572CBB2339D2776.
All 1,636 tracked paths match. No inline artifacts. Same five raw
findings by rule, path, line and message. Same reviewed nondefects
and dispositions as run04. No additional unresolved local finding.
Same 195 compilation, 33 summary and 366 extraction messages by
type, path and text. Six extractor-side restore errors. 129 diagnostics
on 71 branch C# paths. Among the six changed since run04, only
PaneOperationSession.cs has diagnostics at line 448 (one compiler
and three extraction messages at the same offer.DisposeAsync).
An exploratory location filter encountered notifications without a
location. Restrict to located records in these three categories.

~~~powershell
dotnet run --project "$d/offer-binding/Binding.csproj" -c Release -- "$d/pair-ntfs/after/NeNeCommander.Application.dll" "src/NeNeCommander.Application/bin/Release/net10.0/NeNeCommander.Application.dll"
~~~

offer-binding01 passed in 5.276 s. Use PEReader on the private NTFS
probe DLL (53095275) and the local input change below (8D743B33).
Read metadata and decode instruction boundaries without loading either
as executable code. Both IFilePasteOffer definitions inherit
System.Runtime's IAsyncDisposable. Both PasteAttempt.ReleaseAsync state
machines contain one callvirt to its DisposeAsync at IL_0038, one
ValueTask.GetAwaiter at IL_0040 and ValueTaskAwaiter.GetResult at
IL_008D. The actual compiler resolved the interface. Preserve the
extractor limitation and the separate dynamic release tests.

## December 25 — keep pending clipboard work in control of Escape

Use the dual pane owner's IsFrozen test for settings, color scheme and
address entry. Keep the existing read check for address editing.
PaneInputOwnership now consumes the same CanInteractWithPanes as the
session. Retain the independent editor and transient checks. The
removed concrete OperationRunning checks missed the pending clipboard
variant. No new key, native adapter wiring, visible style or host command.

~~~powershell
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~HandleAsyncWhenClipboardPendingPreservesEscape'
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~CommanderSessionTests|FullyQualifiedName~CommanderSessionAddress|FullyQualifiedName~CommanderSessionBookmarkOwnershipTests|FullyQualifiedName~CommanderSessionLocationsTests|FullyQualifiedName~CommanderPointerAdmissionTests|FullyQualifiedName~PaneOperationDispatchTests|FullyQualifiedName~FilePasteShutdownTests|FullyQualifiedName~FilePasteSessionTests|FullyQualifiedName~FilePasteRetirementTests|FullyQualifiedName~DualPaneOperationLifetimeTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/owner.cobertura.xml"
dotnet restore tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -p:Configuration=Release --locked-mode -nr:false
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~CommandEntryPresentationTests|FullyQualifiedName~PanePointerMappingTests|FullyQualifiedName~PanePointerReceiptTests|FullyQualifiedName~PanePointerFocusTests|FullyQualifiedName~PaneFilterPresenterTests|FullyQualifiedName~PaneFilterProjectionTests|FullyQualifiedName~PaneFilterFocusTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/owner-pres.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Application.Tests/CommanderSessionTests.cs src/NeNeCommander.Application/Sessions/CommanderSession.cs src/NeNeCommander.Application/Panes/DualPaneSession.cs src/NeNeCommander.Presentation.WinUI/Input/PaneInputOwnership.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location tests/NeNeCommander.Application.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Sessions/CommanderSession.cs{9517..9536}' --mutate '**/Sessions/CommanderSession.cs{9663..9682}' --mutate '**/Sessions/CommanderSession.cs{21423..21476}' --test-case-filter 'FullyQualifiedName~CommanderSessionTests|FullyQualifiedName~CommanderSessionAddressNavigationTests|FullyQualifiedName~CommanderSessionLocationsTests|FullyQualifiedName~CommanderSessionBookmarkOwnershipTests' --break-at 95 --output "$d/owner-mut" --skip-version-check
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Application.csproj --mutate '**/Sessions/CommanderSession.cs{9517..9536}' --test-case-filter 'FullyQualifiedName~HandleAsyncWhenClipboardPendingPreservesEscapeAsync' --break-at 95 --output "$d/owner-mut02" --skip-version-check
Pop-Location
~~~

- owner-red failed 6/6 in 16.941 s. During both publication and
  acquisition the commander opened each of settings, colors and the
  address editor. These could take the next Escape. After the change
  each stays closed, the operation receives cancellation, retires and
  permits normal settings entry. owner-green passed 106/106 in 16.483 s.
- owner-pres exited 1 in 1.505 s with NETSDK1004, missing test assets.
  Targeted locked restore 3.824 s, owner-pres02 passed 39/39 in
  19.357 s. Application coverage hit all lines and branches of
  IsFrozen, OpenSettingsEditor, OpenColorSchemePicker and AddressOwnership.
  Presentation coverage hit all of PaneInputOwnership.IsAvailable.
  Its narrower view has 2/4 AddressOwnership and 5/8 IsFrozen branches
  exercised by the application slice above. Format passed in 14.481 s,
  Inspect in 57.242 s, 2,307 types, 15,466 members, zero findings,
  16,305 unresolved invocations.
- owner-mut passed with two direct kills and one timeout (#4335,
  the settings check at line 208), 43 compiler rejections and 163
  ignored in that file, 70.296 s. owner-mut02 selected just that
  guard and the six discriminating tests. One direct kill in
  47.121 s, no timeout. Keep both reports.

### Isolated source overlay and command ownership

Use D:/NeNeCommander/outputs/issue-536-561-joint-20261225. Exact
PowerShell including probe source in reproduction.txt. Compare the
local heads from 28bd793, archive the search build inputs at a975908
and overlay the 70 clipboard src/tests paths through a8cdf91 with
git diff --binary and git apply outside Git. Check both forward and
reverse applicability without reversing the patch. No working branch
merge or simulated resolution of the four shared documents.

| Input | SHA256 |
| --- | --- |
| search.zip | 64816861C49CAEF818589044F4A05226794BA040C666A7008E2C837F27CE6256 |
| clipboard.patch | 101FB8EF2C41B82A24EF91B57F7005D58C8AC675DCBA12F0E11B8AC07C75E5AC |
| owner.patch (this follow-up) | 3500CE4128E400E1152254E28494B3E6FB86592363F74811255A91E459EBE8DE |

- Locked restore 3.674 s. joint-app passed 134/134 in 14.430 s
  including selection, reveal, read reentry, cancellation, paste,
  shutdown and dual-pane owners. This is a local combined-source
  probe, separate from both PRs.
- joint-admission failed 6/8 in 9.273 s. Holding the clipboard first
  denied new selection and preview. A direct internal DualPaneSession
  call while the picker was open, pending or cancelling reached the
  inert port once in each direction. The pane layer cannot observe
  those transient owners. No actual clipboard content or valid transfer
  was supplied. Do not bind a future shortcut directly to this layer.
- joint-display-before failed both checks in 10.504 s. The real
  CommandEntryPresenter still offered commands while the operation
  blocked selection and preview. Apply owner.patch and check reverse
  applicability. joint-display-after passed both in 9.187 s. Commands
  are enabled before and after the pending phase and disabled during
  it and inside the picker. joint-owner passed 8/8 in 8.680 s.
- In the D-only caller trial, check the file-list ownership condition
  used by PanePreviewContextAvailable immediately before touching the
  transport. joint-guard stopped on IDE0046 after 5.658 s. Use a
  conditional expression. joint-guard02 passed 18/18 in 8.350 s
  including settings, colors, bookmarks, help, locations, address,
  filter, window adjustment, palette and stopped selection. This is
  a feasibility check. Leave that experimental caller outside production.
  Under ADR-0104 the eventual CommanderSession route must enforce
  ownership before publication or acquisition and before consuming a
  key. A preview predicate alone cannot establish actual file-list
  focus or IME state. The direct internal calls still bypass that
  higher layer. Keep actual binding, composition, localization and
  design handoff together after isolated proof.

~~~powershell
git diff --check
git add -- tests/NeNeCommander.Application.Tests/CommanderSessionTests.cs src/NeNeCommander.Application/Sessions/CommanderSession.cs src/NeNeCommander.Application/Panes/DualPaneSession.cs src/NeNeCommander.Presentation.WinUI/Input/PaneInputOwnership.cs docs/PROJECT_STATE.md docs/SECURITY_MODEL.md docs/quality/2026-11-30-file-clipboard.md
git diff --cached --check
git diff --cached --stat
git commit -m "fix(clipboard): 応答待ちの入力権限を設定とコマンド表示にも適用する (#561)"
~~~

### December 25 — local CodeQL for input ownership at 840c482

The pending-owner commit passed 112 conformance rules, 24 registered
threat cases and the message check in 32.765 s. Reuse the original
pinned references. Require clean detached a8cdf91 and matching
clipboard branch at 840c482. Advance only the detached tree.
Run the same local create, analyze and locked restore commands with
suffix 06 and analysis06. Exits zero in 283.172, 229.402 and 2.765 s.
Exact invocations and comparison are in `codeql-06-commands.txt`
under the existing issue-561-close-20261225 output directory.

~~~powershell
git diff --name-only a8cdf91 840c482 -- '*.cs'
git diff --name-only origin/main...840c482 -- '*.cs'
git ls-files -- '*.cs'
Get-FileHash "$d/codeql-results-06.sarif"
~~~

SHA256 04873D529876D90FFBD11781A66B5373546CF5C2C5F4085087DBEB41E197606F.
All 1,636 tracked paths match with no inline sources. Same five
reviewed findings as 05 by rule, location, line and full message.
No new local finding. The extractor has the same 195 compilation,
33 summary and 366 extraction messages by type, path and text.
Six extractor restore failures. 129 located diagnostics on the
73 branch C# paths, zero on the four paths changed since 05.
The separate interface binding check above still applies.
No upload or service receipt.

### December 25 — compare the two local tips without integrating

Compare 64e6d46 (#536) and 840c482 (#561) against 28bd793.
`D:/NeNeCommander/outputs/issue-536-561-joint-20261225` retains
overlap-cmd.txt, the seven sets of files under overlap, boundary.patch
and boundary-cmd.txt plus logs. A pre-commit read at b3cc4c1 and
a8cdf91 had only two shared code files. After the 840c482 change
PaneInputOwnership also overlaps. Recheck all seven with git merge-file
in stdout mode using the exact blobs. No Git ref, index or checkout
change. All three C# outputs agree with the D trial ignoring line
endings. COMMAND_MODEL and the ADR index also reconcile as text.
The PROJECT_STATE header and active work block must describe both
drafts against the then-current baseline. In SECURITY_MODEL retain
the ADV-011 snapshot paragraph with its continuation and the full
clipboard section separately. Recheck the live diff when integrating.
These are three text conflicts, no resolution in either draft.

~~~powershell
git merge-tree --trivial-merge 28bd793 docs/536-search-design feat/561-file-clipboard
git diff --name-only a975908 64e6d46 -- src tests
dotnet test --project tests/NeNeCommander.Application.Tests/NeNeCommander.Application.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~SelectionPublicationBoundaryTests|FullyQualifiedName~JointAdmissionTests|FullyQualifiedName~HandleAsyncWhenClipboardPendingPreservesEscape'
dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~CommandEntryPresentationTests|FullyQualifiedName~PanePointerMappingTests|FullyQualifiedName~PanePointerReceiptTests|FullyQualifiedName~PanePointerFocusTests|FullyQualifiedName~PaneFilterPresenterTests|FullyQualifiedName~PaneFilterProjectionTests|FullyQualifiedName~PaneFilterFocusTests|FullyQualifiedName~SelectionPublicationBoundaryTests|FullyQualifiedName~SelectionSourceConnectionTests|FullyQualifiedName~SelectionQueryPresenterTests|FullyQualifiedName~SelectionSourcePresenterTests|FullyQualifiedName~SelectionWorkLaneTests|FullyQualifiedName~SelectionCancellationPublicationTests|FullyQualifiedName~DescendantPickerTests|FullyQualifiedName~CommanderSelectionHostTests'
~~~

Apply the four-file search delta only in the D overlay, verifying the
patch before application and in reverse afterward. Under the same
inert transport, Application 29/29 (11.228 s), Presentation 113/113
(27.188 s). This exercises combined suppression and result publication,
not a real shortcut or isolated desktop. Direct pane bypass remains
outside the supported input boundary as recorded above.

## December 25 — distinguish refusal from release on private COM imports

Recheck ADV-016 after the combined probe. SelectSources uses the
existing pane snapshot or focused item. The path parser checks the
canonical form as well as input length. The advisory already passes
FALSE to SetData and keeps ownership. Acquire already has its own
finally block. Leave those paths unchanged. The two import calls
below treated every nonzero status as if nothing had been returned.

Microsoft documents the general HRESULT distinction in
[COM error handling](https://learn.microsoft.com/en-us/windows/win32/learnwin32/error-handling-in-com).
The [GetData](https://learn.microsoft.com/en-us/windows/win32/api/objidl/nf-objidl-idataobject-getdata) and
[EnumFormatEtc](https://learn.microsoft.com/en-us/windows/win32/api/objidl/nf-objidl-idataobject-enumformatetc) contracts describe S_OK and the caller's
release obligations. The [medium release rules](https://learn.microsoft.com/en-us/windows/win32/api/ole2/nf-ole2-releasestgmedium) include a
provider-supplied release owner. The positive noncanonical responses
below are controlled robustness cases. They do not establish that
Explorer normally produces them.

Separate ownership from admission. Only S_OK can admit data or
start enumeration as before. A nonnegative result with an output
must still pass through ReleaseStgMedium or release its returned
enumerator reference. A failure transfers no ownership even if an
output slot was written. No data retry, fallback copy or notification
change. No change to the shared clipboard, activation or persistence.

### Private COM evidence

Use only test-owned media and references on an STA. Commands and
intermediate edits including failed setups are in codeql-06-commands.txt
and loan-failure-commands.txt in the existing D folder. Four Microsoft
references were inspected directly. The first display helper expected
a structured result, then read the returned text instead.

~~~powershell
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~ReadWhenProviderOwnsMediumReturnsReferenceToProvider|FullyQualifiedName~ReadWhenEnumerationReportsOtherSuccessReleasesWithoutReading'
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsFileDropReaderTests|FullyQualifiedName~WindowsFileClipboardPortTests|FullyQualifiedName~WindowsClipboardSequenceTests|FullyQualifiedName~WindowsClipboardDataTests|FullyQualifiedName~WindowsPasteAdvisoryTests|FullyQualifiedName~WindowsClipboardMoveAdmissionTests|FullyQualifiedName~WindowsPasteRaceTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsCutOriginTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$d/loan.cobertura.xml"
Push-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/FileOperations/WindowsFileDropMedium.cs{2936..3546}' --mutate '**/FileOperations/WindowsFileDropReader.cs{2964..3449}' --test-case-filter 'FullyQualifiedName~WindowsFileDropReaderTests' --break-at 90 --output "$d/loan-mutation" --skip-version-check
Pop-Location
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FailedFileDropOwnershipTests'
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~FailedFileDropOwnershipTests|FullyQualifiedName~WindowsFileDropReaderTests'
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include tests/NeNeCommander.Infrastructure.Windows.Tests/IOwnedFileDropOffer.cs tests/NeNeCommander.Infrastructure.Windows.Tests/OwnedFileDropOffer.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsFileDropReaderTests.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileDropMedium.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileDropReader.cs tests/NeNeCommander.Infrastructure.Windows.Tests/IFailedFileDropOffer.cs tests/NeNeCommander.Infrastructure.Windows.Tests/FailedFileDropOwnershipTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/FileOperations/WindowsFileDropMedium.cs{2936..3546}' --mutate '**/FileOperations/WindowsFileDropReader.cs{2964..3449}' --test-case-filter 'FullyQualifiedName~WindowsFileDropReaderTests|FullyQualifiedName~FailedFileDropOwnershipTests' --break-at 90 --output "$d/loan-mutation02" --skip-version-check
Pop-Location
~~~

- loan-red 3/5 failed in 20.123 s. The provider reference count
  observation rose from 2 to 3 for one preference medium (status 1)
  and two returned enumeration pointers (1 and 262144). Both S_OK
  controls passed. The three failures had one unreturned reference
  each in the test process.
- loan-green passed 138/138 in 12.127 s. ReadMedium and
  ConfirmsAbsence reached all lines and branches. Both containing
  types reached all lines and 33/34 branches. No whole-layer claim.
- loan-mut detected 15/17 in 69.316 s, below 90%. Removing the
  negative-status exit and changing the enumeration guard from OR
  to AND survived. Empty failure outputs masked an incorrect release.
  loan-borrow failed at build in 5.698 s on SYSLIB1097 and six IDE0022
  diagnostics. Keep the test project settings unchanged. Use a classic
  test-only COM prefix with raw output slots plus the existing generated
  consumer and one ReadNative helper. Hold a second test reference
  while observing failed calls so one incorrect Release can be counted.
  loan-borrow02 passed 29/29 including both failed-output cases in
  10.856 s. No new production dependency or unsafe test build.
- Whitespace passed in 11.518 s. CS-013 Inspect returned zero findings
  over 2,310 types and 15,484 members with 16,313 unresolved calls.
  loan-mut02 killed 8 medium and 9 reader variants in 57.143 s.
  Same 17 variants, 100% with no timeout. No suppression or threshold
  change. The last test finished at 13:52:18 JST. Results collected at
  resumption around 23:21 JST. No intervening work is claimed.

~~~powershell
git diff --check
git add -- tests/NeNeCommander.Infrastructure.Windows.Tests/IOwnedFileDropOffer.cs tests/NeNeCommander.Infrastructure.Windows.Tests/OwnedFileDropOffer.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsFileDropReaderTests.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileDropMedium.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileDropReader.cs tests/NeNeCommander.Infrastructure.Windows.Tests/IFailedFileDropOffer.cs tests/NeNeCommander.Infrastructure.Windows.Tests/FailedFileDropOwnershipTests.cs docs/PROJECT_STATE.md docs/SECURITY_MODEL.md docs/quality/2026-11-30-file-clipboard.md
git diff --cached --check
git diff --cached --stat
git commit -m "fix(clipboard): 読み取りを拒否した成功応答の参照を解放する (#561)"
~~~

## December 26 — compiled release paths and joint copy

The latest change from 840c482 to 6c0fc1b touched the COM reader,
medium and five test files. Verify the existing Release binaries before
reusing the focused results above. Compare the CodeView GUID and portable
PDB ID for each assembly and the PDB source hashes for all seven files.
Read the two method bodies and exception regions with PEReader. Earlier
inline attempts stopped on namespace placement and unhandled operand
types. The completed inspection (18:21:49–18:21:50 JST, 0.542 s) matched
all seven files. The output directory retains the exact scripts, logs
and timing. Each trial uses a fresh output directory.

~~~powershell
$r='D:/NeNeCommander/outputs/issue-561-com-20261226'
& "$r/inspect-release.ps1"
& "$r/pair.ps1"
~~~

- ReadMedium branches at IL_002A. Negative status skips the release of
  the provider medium. Nonnegative status enters the try at IL_0035.
  Only zero reaches CopyBytes. ReleaseStgMedium at IL_004D runs in
  finally before the separate storage cleanup at IL_0054.
- ConfirmsAbsence returns early for a negative status or null pointer.
  Only zero calls InspectFormats at IL_001F. The finally at IL_002A
  releases the non-null successful output even on an early refusal.
  This check covers the compiled branches and complements the private
  reference counts. The earlier CodeQL run 06 covers only 840c482.
  Current candidate analysis and service acceptance remain pending.

The joint trial (18:23:15–18:23:35 JST, 19.728 s including builds)
used git archive at afb003d, applied the clipboard delta 28bd793..6c0fc1b
to the selected Domain, Application, Windows and test paths, and verified
reverse applicability. Rebuild the Windows project and the existing
pair-ntfs probe against that combination. Both Release builds produced
zero warnings and errors. In 3/3 fresh NTFS fixtures the private COM
copy preserved original content and identity, created a distinct verified
copy, suppressed the advisory after Escape and retained the injected
left read error. The right listing showed both entries, including
fresh.txt. Escape recovered the left pane. No OS clipboard or Explorer
input. The prior combined input and presentation tests used 840c482.
Their inert port does not call the changed Windows reader or medium.
The three shared C# files are unchanged since that comparison.
Document reconciliation, isolated native input and exit persistence
remain open. hide authorized the two ordinary pushes and Draft body
updates on December 26. No analysis upload or integration was authorized
by that instruction.

## December 26 — first read of an Explorer copy request

Read561-06 at `c3685ff` on Windows build 26300 passed on attempt 1
at 19:12:52 JST. Explorer copied the single fixture `Sample/NeNe561.txt`
to the clipboard. The reader returned a copy request for exactly that
path with acquisition HRESULT 0. The sequence changed from baseline 414
to 429 before reading. All three samples and the final check were 429.
The Explorer owner matched at the checkpoints. No retry was needed.

The local receipt check matched the kit revision and both recorded
file hashes, then checked the header and the only observation.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/issue-561-read06-20261226/verify.ps1
~~~

This observation does not rule out intermittent clipboard contention.
It covers neither a paste nor a file transfer. Bidirectional Explorer
transfers, cut, replacement, shutdown persistence, notifications and
product input remain open. File-list shortcuts stay disabled.

## December 26 — controlled replacement and normal exit

Exit561-07 at `780433a` on Windows build 26300, 20:21:48–49 JST.
The publisher used WindowsFileClipboardPort and WindowsClipboardSource.
A barrier held the publishing STA after its last sequence sample while
continuing to pump messages. B published a different single-file Copy
before A returned from the barrier. Each read used a fresh STA after
the corresponding child had exited. There was no flush, retry, clear,
restoration, file transfer or product key activation.

| Stage | Sequence | First observation |
| --- | --- | --- |
| Baseline, then A publication and final sample | 442 → 447 → 447 | B had not yet published. |
| B published, then A exited | 452 → 452 | B retained ownership. Both the file list and Copy DWORD matched B. **Pass for this order.** |
| B exited after that read | 453 → 453 | No owner window. Acquisition succeeded but neither format passed the byte check. **Hold.** |

Both OleGetClipboard results were S_OK. The receipt does not distinguish
a failed GetData from a successful read with unexpected bytes. Do not
infer an individual format HRESULT, an empty clipboard, a guaranteed
race outcome or cold-exit behavior. A live OLE read before B's exit
did not establish persistence. Keep ADR-0104 activation blocked.

The private harness initially threw on a missing marshalled stream and
then opened a writer before pipe connection. Simulate the acquisition
failure explicitly and initialize the connected writer. The final
private COM, admission, negative controls and simulated process order
passed, including after extraction. All 199 entries matched. HERO
refused the live path. The receipt validator's time fixture was corrected
to compare UTC. The original real-device verdict remains HOLD.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-561-exit-20261226'
$e='D:/NeNeCommander/evidence/issue-561-exit07-20261226'
Get-Content "$d/preparation.txt"
pwsh -NoProfile -File "$d/verify.ps1" -SelfTest
pwsh -NoProfile -File "$d/verify.ps1" -Log "$e/first-exit.jsonl"
pwsh -NoProfile -File "$e/inspect.ps1"
~~~

The strict validator rejects the receipt. The separate inspection
checks the local digest, all eight rows and both observed outcomes.
The original receipt and kit remain local.

## December 26 — independent controller requests both formats before exit

Exit561-08 at `57284c0`, Windows build 26300, 20:54:59–20:55:00 JST.
The same barrier allowed B to replace A after A's final ownership
sample. The new diagnostic asked Windows for the two format handles
under one clipboard lock. It checked the owner after opening and never
dereferenced, freed, cleared, restored, republished or flushed the data.
The requests ran in the **controller**, outside the publishing STA.

| Stage | Sequence | First observation |
| --- | --- | --- |
| Baseline, A, then B | 466 → 471 → 476 | A's last sample was 471. The stale guard skipped both requests at 476 and closed the clipboard. |
| A exited | 476 | B retained ownership. The independent OLE read matched the exact file list and Copy DWORD. |
| Before B exit | 476 | Both handles were available. The owner stayed B and the clipboard closed successfully. |
| B exited | 476 | No owner window. The first independent OLE acquisition succeeded and both formats still matched B exactly. |

**Pass for this order.** The initial live OLE read and the explicit
format requests both preceded B's exit. Exit561-07 failed after the live
read alone. Keep that failure. One successful run neither establishes
causality nor proves that the publisher can do this alone. The next
boundary is one publishing STA, no prior consumer read and no controller
request for either format. A changed owner must prevent any such request.
No shortcut activation, Cut, file transfer or product change.

~~~powershell
$d='D:/NeNeCommander/outputs/issue-561-render-20261226'
$e='D:/NeNeCommander/evidence/issue-561-exit08-20261226'
Get-Content "$d/preparation.txt"
pwsh -NoProfile -File "$d/verify.ps1" -SelfTest
pwsh -NoProfile -File "$d/verify.ps1" -Log "$e/first-exit.jsonl"
~~~

Seven private request guards, 128 admission combinations, private COM
checks and simulated child ordering passed. The extracted 199 files
matched. HERO refused live execution. The validator rejected simulated
and incomplete evidence and accepted all ten real records. The retained
1,412 bytes matched the received file. No raw log was uploaded.

## December 26 — publisher-only exit and guarded Copy rendering

Exit561-09 used the normal STA loop at `41a0a68` with a diagnostic
callback between drain and OleUninitialize. Unlike 08, the controller
did not request either format or acquire the OLE object until **both**
publishers exited. It observed owner and sequence metadata only.
The diagnostic checked that the request ran on the thread that published.

Windows build 26300, 21:20:05 JST. Sequence 489 became 494 for A and
remained 494 at A's last sample. B published at 499 before A resumed.
A found the stale publication inside the lock, requested neither handle
and closed. B remained the owner. B's own STA obtained both handles and
closed successfully. After B exited there was no owner window. The first
independent acquisition returned S_OK. Both the exact file list and Copy
DWORD matched B. Sequence 499 held through the final read. **Pass for this
controlled order.** No Explorer paste, transfer, Cut or product shortcut.

~~~powershell
$kit='D:/NeNeCommander/outputs/issue-561-publisher-20261226'
$e='D:/NeNeCommander/evidence/issue-561-exit09-20261226'
Get-Content "$kit/preparation.txt"
pwsh -NoProfile -File "$kit/verify.ps1" -SelfTest
pwsh -NoProfile -File "$kit/verify.ps1" -Log "$e/first-exit.jsonl"
~~~

All seven rows passed. The retained copy matches the 1,040 received
bytes. Private guards, COM, ordering and negative receipt tests passed,
including a simulated result that must not count as live proof. The
199 extracted entries matched. HERO refused the live path.

### Incorporation into the existing publisher

The Windows adapter now supplies the guarded request operations for
the same OLE exporter. Only a confirmed Copy records the local window,
sequence and registered preference. A new submission discards this
state even if publication becomes uncertain. On drain the existing
publisher checks the exact COM object and stable sequence. A change
since publication vetoes both requests. Under a single open it checks
the sequence again, checks the local window around the requests and
closes in finally. A failed request stops further requests. There is
no flush, clear, re-publication, fallback transport, borrowed handle
access or additional worker. A positive close observation does not
guarantee what a consumer will receive later.

Run from the #561 worktree. The selected build covers the changed
adapter, its direct tests and existing publication, close and Cut
boundaries. Reuse unchanged decoding and transfer proofs.

~~~powershell
$o='D:/NeNeCommander/outputs/issue-561-retention-20261226'
dotnet test --project tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsClipboardCopyRenderingTests|FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardMoveAdmissionTests|FullyQualifiedName~WindowsCutOriginTests' --coverage --coverage-settings eng/coverage.settings --coverage-output-format cobertura --coverage-output "$o/close04.cobertura.xml"
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/FileOperations/IWindowsClipboardRenderSource.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardCopyRendering.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardPublisher.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardSource.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsClipboardCopyRenderingTests.cs
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
Push-Location tests/NeNeCommander.Infrastructure.Windows.Tests
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/FileOperations/WindowsClipboardCopyRendering.cs' --mutate '**/FileOperations/WindowsClipboardPublisher.cs' --test-case-filter 'FullyQualifiedName~WindowsClipboardCopyRenderingTests|FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardSequenceTests|FullyQualifiedName~WindowsCutOriginTests|FullyQualifiedName~WindowsClipboardMoveAdmissionTests' --break-at 90 --output "$o/render-mutation" --skip-version-check
Pop-Location
git diff --check
git diff --cached --check
~~~

Initial builds stopped on IDE0046, then test analyzer diagnostics
(IDE0028, IDE0058, CA2201, IDE0046, IDE0005) and CS0246 after the
wrong import was removed. Corrected without suppression. Release
passed 69/69, no skips. Whitespace verification passed. CS-013 passed
with no findings. The inspection reported 16,349 unresolved invocations.

The focused coverage report shows 24/24 lines in the rendering guard
and 69/69 in the publisher, both with all measured branches. The 13
executable lines in WindowsClipboardSource were not exercised against
the global clipboard. The prior diagnostic is evidence for the order,
not the new adapter binary. Keep native acceptance open until the real
adapter runs on a dedicated desktop. No shared clipboard test on HERO.

Stryker at the unchanged 90% threshold scored 71/72 (98.61%).
The guard killed 20/20 and the publisher killed 51/52. Twelve compile
errors and 13 ignored mutations in those files were outside scoring.
Survivor 819 changes the creation guard from AND to OR. The factory
initializes data to null and assigns it exactly when failure is null,
so the predicates agree for every normal return. Retain the survivor.
The new native calls still need dedicated proof and applicable review.
No file-list shortcuts, native host wiring or release acceptance.

## December 26 — incorporated Copy adapter and Explorer paste

**Exit561-10 passed on Windows build 26300, 21:59:19–21:59:41 JST.**
The isolated executable compiled the adapter sources at `1d6bff1`,
including WindowsClipboardSource, WindowsClipboardPublisher and
WindowsClipboardCopyRendering. The probe observed calls and held A at
its last sequence sample. It did not supply the rendering algorithm.
The eight recorded clipboard source hashes matched the worktree.

| Stage | Observation |
| --- | --- |
| A published and started closing | Baseline 512 became 517. B replaced A after A's last sample at 517. |
| A exited | At 522 the stale request obtained neither handle, closed the clipboard and reported Uncertain. B remained the owner. |
| B exited | The adapter requested both handles while B owned the offer, closed successfully and reported Published. No owner window remained. |
| First independent read | S_OK. Both the exact B file list and Copy DWORD matched. Sequence 522 was unchanged through the read. |
| Explorer paste | The operator confirmed the paste. The fixture check found the expected bytes in PasteHere/B.txt. Source files remained locked against writes and passed revalidation. |

The last timestamp includes manual interaction. The kit checked the
destination bytes, not the identity of the process creating the file.
This establishes one post-exit outbound Copy in the controlled order.
The earlier 07 failure remains recorded. The new native calls now have
direct evidence for this order. The private coverage report is unchanged.

~~~powershell
$kit='D:/NeNeCommander/outputs/issue-561-integrated-20261226'
$e='D:/NeNeCommander/evidence/issue-561-exit10-20261226'
Get-Content "$kit/preparation.txt"
pwsh -NoProfile -File "$kit/verify.ps1" -SelfTest
pwsh -NoProfile -File "$kit/verify.ps1" -Log "$e/first-exit.jsonl"
Import-Csv "$kit/clipboard-inputs.csv" | ForEach-Object {
    if ((Get-FileHash -LiteralPath $_.Path).Hash -ne $_.Hash) { throw 'source mismatch' }
}
git diff --check
git diff --cached --check
~~~

The verifier matched the distribution hash and accepted all eight rows.
The 1,173-byte retained receipt matched the download. The 200 extracted
files matched, private controls passed and the validator rejected a
missing or mismatched paste. HERO refused the live path. No raw data
was uploaded. This documentation change reuses the unchanged 69 tests
and targeted mutation results above.

Keep activation blocked. The Windows host and file-list keys were not
involved. The current inbound paste path, Cut and Move, cross-volume
cases, conflicts, cancellation, replacement during other phases,
notification ordering and native input still need separate evidence.

## December 26 — Explorer Copy into the current pane

**Paste561-11 passed on Windows build 26300 at 22:22 JST.** The
dedicated executable used the #561 sources at `51c7f48` (product
`1d6bff1`). The Domain, Application and Windows assemblies matched
the Release outputs. The fixture gate allowed only one exact Copy
from Sample into a new empty local folder. The source stayed open
against writes. The Windows adapter acquired one offer. The trial
passed it to DualPaneSession.PasteAsync and FileOperationGateway.

- Baseline 550 became 565. The single acquisition returned S_OK.
  All three samples were 565. The source and destination matched.
- The gateway reported success with one Copied and one Verified
  effect. The original retained its identity and contents. The
  destination matched the fixture bytes with a distinct file identity.
- The left listing held the copy, the right listing held the original
  and the left side stayed active. These are session observations.
  The kit did not test rendering or file-list key routing.
- Notification returned Refused as expected on the non-advisory
  transport. No completion notification was sent to Explorer.

~~~powershell
$kit='D:/NeNeCommander/outputs/issue-561-inbound-20261226'
$e='D:/NeNeCommander/evidence/issue-561-inbound11-20261226'
Get-Content "$kit/preparation.txt"
pwsh -NoProfile -File "$kit/verify.ps1" -SelfTest
pwsh -NoProfile -File "$kit/verify.ps1" -Log "$e/first-paste.jsonl"
Import-Csv "$kit/assemblies.csv" | ForEach-Object {
    if ((Get-FileHash -LiteralPath $_.Path).Hash -ne $_.Hash) { throw 'assembly mismatch' }
}
git diff --check
git diff --cached --check
~~~

An initial kit build failed on a missing test helper (CS0103).
The existing capacity factory fixed the fixture. Before and after
extraction, private COM and NTFS checks accepted Copy and rejected
a different path and Move with empty destinations. All 199 extracted
files matched. HERO refused the live entry. The verifier matched
the distribution hash and accepted all three receipt rows. The
538-byte retained copy matched the download. Logs remain local.

Together with Exit561-10, this covers one same-volume, single-file
Copy in each direction on the dedicated machine. It does not cover
Cut, Move, other volumes, conflicts, cancellation, disappearance,
completion notifications, UI or activation. No production input
changed for this record.

## December 26 — same-name Explorer Copy, Skip and Escape

**Paste561-12 passed on Windows build 26300 at 23:03:06 JST.**
The isolated kit used `edf3e06` (product code `1d6bff1`). One Explorer
Copy changed the sequence from 578 to 593. Two independent paste
attempts used separate new local folders. Each acquired the exact
request once with S_OK and three samples of 593. Each reached a Copy
conflict with Cancel initially focused and ordinary pane input frozen.

| Scripted choice | Result |
| --- | --- |
| Skip current | Succeeded with the source recorded as the sole item not transferred. No cancellation. |
| Escape | Cancelled without recording a successful skip. |

Neither operation reported file effects or a completion notification.
The source and each pre-existing fixture retained their respective
contents and file identities. The session retained the left active
pane and the expected entry on both sides. Both fixtures were held
against writes. This checks the decision paths and outcomes, not
unlocked replacement, physical keys, conflict UI or overwrite.

~~~powershell
$kit='D:/NeNeCommander/outputs/issue-561-conflicts-20261226'
$e='D:/NeNeCommander/evidence/issue-561-conflicts12-20261226'
Get-Content "$kit/preparation.txt"
pwsh -NoProfile -File "$kit/verify.ps1" -SelfTest
pwsh -NoProfile -File "$kit/verify.ps1" -Log "$e/first-conflicts.jsonl"
Import-Csv "$kit/assemblies.csv" | ForEach-Object {
    if ((Get-FileHash -LiteralPath $_.Path).Hash -ne $_.Hash) { throw 'assembly mismatch' }
}
git diff --check
git diff --cached --check
~~~

All seven rows passed the validator. The retained copy matched the
1,157-byte download. The four assembly hashes matched the kit record
and the three product DLLs matched the Release outputs. All 199 entries
matched after extraction. Private COM and NTFS tests passed both choices
and refused a foreign path and Move. HERO refused live execution.
Logs remain local. No product code changed for this record. Keep
shortcut activation, Cut, Move and remaining Explorer cases open.

## December 26 — local Cut source changes before and during a conflict

With the Release DLLs checked against Paste561-12, HERO exercised the
same-session Cut binding at `c36add7` on private NTFS fixtures. Each
trial used a fresh directory, real pane navigation, gateway and Windows
adapter. Only an in-process COM transport could publish or acquire.
The trial omitted the global clipboard implementation. The first
build included that unused class and failed CA1812. Removing it from
the local project resolved the failure without suppressing a rule.

| Source at the original path | Before Paste | After a Move conflict, then Keep Both |
| --- | --- | --- |
| Unchanged | Conflict, then Escape cancelled | Control only |
| New object, same bytes and last write time | IdentityChanged | IdentityChanged |
| Same object with appended bytes | IdentityChanged | IdentityChanged |
| Original parked outside the source folder | NotFound | NotFound |

All seven first attempts acquired once. Each resumed decision kept
that acquisition. The three late refusals reported zero provider
steps. All seven reported zero file effects and no notification.
A second Paste on the same offer returned InvalidOffer in every case.
The fixtures retained their expected identities and bytes, including
the parked originals. The pre-existing target and any source present
at decision time were held against writes. This proves the observed
refusals under those conditions. It does not establish successful
Move, unlocked races, Explorer Cut or another process's behavior.

~~~powershell
Set-Location 'D:/NeNeCommander/outputs/issue-561-cut-replacement-20261226'
$env:TEMP="$PWD/temp"
$env:TMP=$env:TEMP
dotnet build ./src/Cut.csproj -c Release -nr:false
dotnet ./src/bin/Release/net10.0-windows10.0.26100.0/NeNeCommander.Application.Tests.dll
dotnet build ./late/Late.csproj -c Release -nr:false
dotnet ./late/bin/Release/net10.0-windows10.0.26100.0/NeNeCommander.Application.Tests.dll
Get-Content result.log,late-result.log
~~~

Both builds passed with zero warnings. Local fixtures and logs remain
outside Git while #561 is open. No production or shortcut change.

## December 26 — same-session Cut through Move on private NTFS files

At `6d79dad` on HERO, the private COM transport returned the original
publisher through a unique wrapper on its owning STA. Only this trial
transport enabled Move. The session published from the left pane,
activated the right and pasted through the gateway and Windows adapter.
Each trial used a fresh directory. Pre-existing targets were read-locked.

| Trial | Observed outcome before replay |
| --- | --- |
| direct | A single move retained the NTFS identity. |
| keep | Keep Both preserved the existing target. Copy, verification and source removal completed in order under the offered new name. |
| batch | Select All moved both files atomically per item with both identities retained. |
| mixed | Skip current retained the first source. Keep Both transferred the second by copy, verification and removal. Both earlier targets remained. |
| cancel | Skip current then Escape on the second conflict cancelled without file effects. |
| escape | At progress 1 of 2 the observer sent Escape. Cancelled with exactly one atomic move. |
| locked | At progress 1 of 2 the observer held the second source against removal. PartiallyCompleted with Move failure and exactly one atomic move. |

Before replay the two listings matched disk and the right pane was
active. The first attempt acquired the offer once, including repeated
conflicts. Only the three fully transferred cases reported Refused
on this transport without advisory support. The others reported no
notification. After recreating each vacated source with new bytes,
the second Paste returned InvalidOffer in all seven cases. Final paths,
bytes and identities matched, including replacements and skipped files.

The first run passed direct, then the trial incorrectly required an
atomic rename for keep. TransferExecution only seeks that capability
without a conflict choice. The corrected check required the exact
three effects and a separate destination identity. Retain direct and
run the four remaining cases. The partial trial initially failed to
compile (CS0117 and CA1812). Use PartiallyCompleted and omit the unused
recording observer from that trial. Final builds had no warnings.

~~~powershell
Set-Location 'D:/NeNeCommander/outputs/issue-561-cut-move-20261226'
$env:TEMP="$PWD/temp"
$env:TMP=$env:TEMP
$bin='bin/Release/net10.0-windows10.0.26100.0'
$exe='NeNeCommander.Application.Tests.dll'
dotnet build ./src/Move.csproj -c Release -nr:false
dotnet "./src/$bin/$exe" direct keep batch mixed cancel
dotnet build ./src/Move.csproj -c Release -nr:false
dotnet "./src/$bin/$exe" keep batch mixed cancel
dotnet build ./partial/Partial.csproj -c Release -nr:false
dotnet "./partial/$bin/$exe" escape locked
Get-Content first-result.log,remaining-result.log,partial-result.log
~~~

The commands record the attempts across harness revisions. The three
product DLLs matched the Paste561-12 hashes before each execution.
Local logs and fixtures remain outside Git for open #561. No product
changes. This covers interruption between items only. Explorer Cut,
competing processes, cross-volume moves, interruption within one
file, external notifications and physical input remain open.

## December 26 — second consumer after both Move notifications

HERO, `32ebf8d`, private COM only. The first isolated reader passed one
Move to the gateway on fresh NTFS data. After the atomic move, the
publisher received PerformedDropEffect 0 then PasteSucceeded 2. Both
calls returned and the first lease was released before recreating the
same path with identical bytes and last-write time but a different ID.
The publisher remained alive and the simulated sequence stayed fixed.

| Second acquisition | Default policy | Isolated opt-in |
| --- | --- | --- |
| Before the first Move, retained until after recreation | InvalidOffer | Move decoded without Cut origin |
| After both notifications, release and recreation | InvalidOffer | Move decoded without Cut origin |

A fresh pane session received the second result exactly once after
recreation. It rejected all four attempts with InvalidOffer. No extra
callback arrived. The moved file, replacement and second target were
held against writes and retained their IDs and contents. The winner
was driven directly by the isolated gateway trial. This establishes
the session refusal and shows why a completed advisory cannot revoke
a path already read by another consumer. It does not demonstrate how
Explorer or another process treats such a path.

~~~powershell
Set-Location 'D:/NeNeCommander/outputs/issue-561-post-advisory-20261226'
$env:TEMP="$PWD/temp"
$env:TMP=$env:TEMP
dotnet build ./src/Post.csproj -c Release -nr:false
dotnet ./src/bin/Release/net10.0-windows10.0.26100.0/NeNeCommander.Application.Tests.dll
Get-Content result.log
~~~

ReadCut561-13 uses the same revision. A read-only probe counts entry
into the Move policy check and returns false. Require successful COM
acquisition, a stable Explorer owner and sequence, one policy query
and InvalidOffer for Cut. An arbitrary read failure cannot pass. Require
a separate new Copy from Explorer for exactly the sample. Only Copy
exposes the path to the probe. No gateway, paste, advisory or Move
execution is requested by the live probe.

~~~powershell
$kit='D:/NeNeCommander/outputs/issue-561-explorer-cut-read-20261226'
Get-Content "$kit/preparation.txt"
Get-Content "$kit/unpacked.log","$kit/guard.log"
pwsh -NoProfile -File "$kit/verify.ps1" -SelfTest
~~~

Seven private probe cases passed before and after extraction, all 198
files matched, and live mode refused HERO. The receipt self-test caught
a simulated record accepted by mixed boolean expressions. Grouping the
type checks fixed it. Negative cases now reject simulation, wrong order,
wrong policy counts, inconsistent sequences, changed flags and truncation.
No live ReadCut561-13 result yet. Logs and trial code stay on D for open
#561. The product and default Move refusal are unchanged.

## December 27 — Explorer Cut refusal followed by exact Copy

ReadCut561-13 at `32ebf8d` on Windows build 26300 completed on
FAMICOM at 00:04:21 JST. Each step acquired one Explorer object with
S_OK. The first sequence changed from 606 to 621. The port sampled
621 twice, reached the Move-only policy check once and returned
InvalidOffer. The final guard still read 621. This distinguishes
deliberate refusal from acquisition failure or conversion to Copy.
The refused request did not expose its source path to the probe.

After Ctrl+C the sequence changed from 621 to 636. Three port samples
and the final guard read 636. No Move policy query occurred. The Copy
request contained exactly the expected sample and destination. The
sample remained intact. This exercise acquired and released objects
only. It did not paste, transfer files, notify Explorer or exercise
product shortcuts. External Move remains unverified and disabled.

~~~powershell
$kit='D:/NeNeCommander/outputs/issue-561-explorer-cut-read-20261226'
$e='D:/NeNeCommander/evidence/issue-561-readcut13-20261227'
pwsh -NoProfile -File "$kit/verify.ps1" -Log "$e/first-readcut.jsonl"
foreach($file in (Import-Csv "$kit/assemblies.csv")+(Import-Csv "$kit/inputs.csv")){
    if((Get-FileHash -LiteralPath $file.Path).Hash -cne $file.Hash){throw 'input mismatch'}
}
git diff --check
git diff --cached --check
~~~

Both the 666-byte download and its retained copy passed all four
rows and matched by SHA-256. The kit archive, three assemblies and
five local probe inputs matched their records. Reuse the preceding
private cases and validator checks. Only the evidence record changed.
No log or binary was uploaded.

## December 27 — session-only Cut marker

[ADR-0107](../adr/0107-session-local-cut.md) narrows the initial Store
scope. Keep the ordinary policy on both sides. External Copy continues
to use the existing file offer. For local Cut, WindowsClipboardData
advertises only a four-byte constant on a distinct registered format.
Never serialize a file list for this marker. The publisher keeps the
bounded original paths, marker, origin and sequence private until the
first acquisition. Check exact ownership between sequence reads. A
replacement retires local state and may supply an ordinary Copy. Keep
the exact lease until release without any completion advisory.

### Focused evidence

- Release passed 45 format, admission and file-list cases. The ownership
  and lifetime selection initially passed 114/115. The new test compared
  two separately parsed destination objects by reference. Retaining the
  original input fixed the fixture. The corrected case and 38 additional
  reader and origin tests passed 39/39. Four subsequent cancellation and
  uncertainty cases passed 4/4. The two registered-range endpoints also
  passed during the final targeted mutation baseline.
- CS-013 reported zero findings with unresolved invocations retained.
  The changed-file whitespace check passed. Both inspections preceded
  the last two endpoint rows. No gate or exemption changed.
- The publisher and marker trial killed 93/98 mutants (94.90%). Four
  changed inclusive endpoints. With the new endpoint cases the two
  affected ranges killed 20/20. Keep the first report. The remaining
  publisher mutant 843 replaces the conjunction of successful creation
  and non-null data with a disjunction. WindowsClipboardData.Create
  sets data only on success, so the two predicates coincide on every
  return today. No suppression or threshold change.
- The private NTFS integration ran the same four groups of fixtures as
  the preceding movement and source-identity trials, with new files
  and the actual new local branch. The transport registered a distinct
  marker, left isolated Move off, required zero native acquisitions for
  the local request and one for the refused replay. Direct, Keep Both,
  batch, mixed, cancellation, interruption and partial failure passed
  7/7. Original or changed source before Paste passed 4/4. Changes
  during conflicts passed 3/3. Reuse unchanged session/provider proof.

~~~powershell
$out='D:/NeNeCommander/outputs/issue-561-local-marker-20261227'
$env:TEMP="$out/temp"
$env:TMP=$env:TEMP
$tests='tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj'
dotnet test --project $tests -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsClipboardDataTests|FullyQualifiedName~WindowsClipboardMoveAdmissionTests|FullyQualifiedName~WindowsFileDropTests' --timeout 60s --output Detailed
dotnet test --project $tests -c Release --no-restore -- --filter 'FullyQualifiedName~WindowsLocalCutTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardSequenceTests|FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsFileClipboardPortTests|FullyQualifiedName~WindowsClipboardCopyRenderingTests|FullyQualifiedName~WindowsPasteAdvisoryTests|FullyQualifiedName~WindowsPasteRaceTests' --coverage --coverage-output-format cobertura --coverage-output "$out/local-lease.cobertura.xml" --timeout 60s --output Detailed
dotnet test --project $tests -c Release --no-restore -- --filter 'FullyQualifiedName~AcquireAsyncWhenMarkerStillOwnedReturnsOriginalSelectionOnceAsync|FullyQualifiedName~WindowsCutOriginTests|FullyQualifiedName~WindowsFileDropReaderTests' --timeout 60s --output Detailed
dotnet test --project $tests -c Release --no-restore -- --filter 'FullyQualifiedName~PublishAsyncWhenCancelledOrUncertainCannotAcquireMoveAsync' --timeout 60s --output Detailed
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
dotnet format whitespace NeNeCommander.slnx --no-restore --verify-no-changes --include src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardData.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardSource.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsClipboardPublisher.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/IWindowsClipboardSource.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileClipboardPort.cs src/NeNeCommander.Infrastructure.Windows/FileOperations/WindowsFileDrop.cs tests/NeNeCommander.Infrastructure.Windows.Tests/TestClipboardSource.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsClipboardDataTests.cs tests/NeNeCommander.Infrastructure.Windows.Tests/WindowsLocalCutTests.cs
Push-Location tests/NeNeCommander.Infrastructure.Windows.Tests
$source='../../src/NeNeCommander.Infrastructure.Windows/FileOperations'
$body=[IO.File]::ReadAllText((Join-Path $PWD "$source/WindowsClipboardData.cs"))
$start=$body.IndexOf('internal static WindowsClipboardData? LocalMarker')
$end=$body.IndexOf('internal static FileOperationRequestFailureKind? Create')
if($start -lt 0 -or $end -le $start){throw 'span'}
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate '**/FileOperations/WindowsClipboardPublisher.cs' --mutate "**/FileOperations/WindowsClipboardData.cs{$start..$end}" --test-case-filter 'FullyQualifiedName~WindowsLocalCutTests|FullyQualifiedName~WindowsClipboardDataTests|FullyQualifiedName~WindowsClipboardCopyRenderingTests|FullyQualifiedName~WindowsClipboardCloseTests|FullyQualifiedName~WindowsClipboardPublicationTests|FullyQualifiedName~WindowsClipboardSequenceTests|FullyQualifiedName~WindowsCutOriginTests|FullyQualifiedName~WindowsClipboardMoveAdmissionTests' --break-at 90 --output "$out/marker-mutation" --skip-version-check
$publisher=[IO.File]::ReadAllText((Join-Path $PWD "$source/WindowsClipboardPublisher.cs"))
$low=$publisher.IndexOf('if (preference is < 0xC000')
$high=$publisher.IndexOf('WindowsClipboardData? marker')
if($low -lt 0 -or $high -le $low){throw 'boundary'}
dotnet stryker --config-file ../../stryker-config.json --project NeNeCommander.Infrastructure.Windows.csproj --mutate "**/FileOperations/WindowsClipboardPublisher.cs{$low..$high}" --mutate "**/FileOperations/WindowsClipboardData.cs{$start..$end}" --test-case-filter 'FullyQualifiedName~WindowsLocalCutTests|FullyQualifiedName~WindowsClipboardDataTests' --break-at 90 --output "$out/bounds-mutation" --skip-version-check
Pop-Location
Get-Content "$out/isolated-trials.txt"
git diff --check
git diff --cached --check
~~~

The trials did not use the system clipboard. Real OLE registration,
visibility, replacement, close and host interaction still require
dedicated proof. Keep shortcuts and native host composition off.
Release analysis and integration review remain open.

## December 27 — marker and replacement on the dedicated desktop

LocalCut561-14 at `312a039` passed on FAMICOM, Windows build 26300,
at 01:35:04 JST. The two publications took the sequence from 656 to
660 and 664. At both checks the marker was available while CF_HDROP
and Preferred DropEffect were unavailable. The first acquisition
returned the expected local Move request and origin, without reading
a native offer. No transfer was requested.

Explorer Copy then changed the sequence to 679. The next acquisition
read one native offer and returned exactly the sample as Copy without
a Cut origin. Close reported Replaced. After port disposal the probe
observed the same Explorer owner and sequence. The sample stayed intact.
This establishes replacement and close with the newer owner. It does
not prove local file movement or exit while owning the marker.

~~~powershell
$kit='D:/NeNeCommander/outputs/issue-561-local-cut-20261227'
$e='D:/NeNeCommander/evidence/issue-561-localcut14-20261227'
Get-Content "$kit/preparation2.txt"
pwsh -NoProfile -File "$kit/verify.ps1" -SelfTest
pwsh -NoProfile -File "$kit/verify.ps1" -Log "$e/first-localcut.jsonl"
foreach($file in (Import-Csv "$kit/assemblies.csv")+(Import-Csv "$kit/inputs.csv")){
    if((Get-FileHash -LiteralPath $file.Path).Hash -cne $file.Hash){throw 'file mismatch'}
}
~~~

The first packaging comparison stopped on different build revisions
from kit 13. The Application and Domain inputs matched the current
Release and private NTFS tests, with no source changes to those
projects. All 198 extracted files matched. The five receipt rows
passed on the 731-byte download and its retained copy. Both hashes
matched, as did the kit archive, three assemblies and five probe inputs.
Only the summary is tracked. Reuse the previous unchanged product tests.

### Dedicated session Move preparation

Move561-15 uses the same revision. A fresh child process runs the
session with one new file and a new empty target. Admit only the exact
bound local Move. Verify one atomic move, the same file ID, contents
and both listings, then create a different occupant at the old path.
Require a refused native replay. The guard will never dispatch a second
transfer, even if the native read unexpectedly returns a request. Drain
the STA before worker exit. On the dedicated desktop the parent then
checks for absence of CF_HDROP and Preferred DropEffect. It records
private format availability separately. No clipboard bytes are read
after process exit. This tests session commands without physical keys.

The first assembly comparison stopped on an old Windows DLL in the unit
test output matching a retained Stryker backup at `a082da7`. The kit,
current Release and all four earlier NTFS trial outputs agreed. Rebuild
the test project without rebuilding dependencies and check the DLL
before and after a focused rerun. All 22 cases passed. The packaging
comparison then passed without changing the matching criteria.

~~~powershell
$kit='D:/NeNeCommander/outputs/issue-561-local-move-20261227'
Get-Content "$kit/preparation.txt","$kit/refresh-record.txt"
Get-Content "$kit/pinned.log","$kit/unpacked.log","$kit/guard.log"
pwsh -NoProfile -File "$kit/verify.ps1" -SelfTest
git diff --check
git diff --cached --check
~~~

Private COM to owned NTFS passed before and after extraction. A
simulated sequence change stopped before movement. The 198 files
matched after extraction, HERO refused live mode, and the validator
rejected both offline receipts, invalid fields and missing exit.
The live Move and post-exit observation are pending. No product change.

## December 27 — Dedicated Move and clipboard input ownership

Move561-15 passed on FAMICOM (Windows build 26300, 312a039).
The original and retained six-event receipts agreed. The kit and
the four assembly and four input digests matched the preparation.
One live OLE publication advanced the sequence from 692 to 696.
The issuing session used its bound Cut without reading a native
payload. The single NTFS transfer kept the file ID and contents,
removed the source and refreshed both pane snapshots with the right
pane active. After a different file took the original path, a second
Paste read the marker once and the native port refused the request.
Both identities and contents remained intact. A separate test guard
also prohibited a second transfer. Refusal by that guard alone could
not pass. The worker drained its STA while owning the marker and
exited with code zero. The parent observed no marker, file list or
drop preference. The kit did not clear the clipboard.

The later CommanderSession change is independent of that live result.
Before publication or acquisition it checks the same modal conditions
as navigation, pane availability and the exact displayed active list.
It delegates to the existing pane actions. ADV-014 covers ten competing
scopes, stale and passive lists, pending publication, release and an
admitted Cut with its bound origin. No shortcuts or host wiring changed.

In a private combination of 358f441 and #536 at 54b177e, preserve
the search branch's non-closed selection test when extracting the
shared navigation condition. Run the earlier 18-case probe through
the new methods with the experimental preview precheck removed.
Both orders passed, including pending, draining and stopped selection.
The two documentation conflicts were outside this source-only trial.
Preserve this condition and the cross-feature cases at integration.

~~~powershell
$kit='D:/NeNeCommander/outputs/issue-561-local-move-20261227'
pwsh -NoProfile -File "$kit/verify.ps1" -Log 'D:/NeNeCommander/evidence/issue-561-move15-20261227/first-move.jsonl'
$out='D:/NeNeCommander/outputs/issue-561-commander-20261227'
Get-Content "$out/commands.txt"
Get-Content "$out/admission.log","$out/related.log","$out/joint.log","$out/admitCut.log"
Get-Content "$out/complexity.log"
Get-Content "$out/mut.log" -Tail 2
git diff --check
git diff --cached --check
~~~

Release passed 23 admission and session cases, 36 related ownership
and navigation cases, then one positive Cut case. The combined run
passed 30 cases including 12 overlapping tests. The four methods had
full line and branch coverage in admission.xml. Focused Stryker killed
19/19 tested mutants, with four redundant block mutations filtered.
Whitespace verification passed and CS-013 inspection found no findings.
This tests session ownership with an inert port. Physical key routing,
focus, IME, host lifetime, other volumes and remaining Explorer races
still require proof. No result file is part of the change.

## December 27 — Focus-qualified keyboard mapping in Draft #633

Based on d84a99a. ADV-014 requires the rendered active list and
CommanderSession.CanUseFileClipboard before returning a typed clipboard
action. Retain its exact snapshot for revalidation. F5/F6 still use
the passive pane. The Map signature adds optional session and focused
projection arguments. Existing source calls remain inert for file
clipboard input. Rebuild consumers with Presentation because the CLR
signature changed. No keyboard event handler supplies the two arguments
yet. The native probe rejects an unloaded, disabled or rendering list,
row source or selection drift, and focus outside the list or its exact
current container. It has build proof only.

Release App first lacked its assets file. Locked restore succeeded.
After simplifying the focus guard for IDE0046 the build passed with
zero warnings. The first test build reported IDE0072 and CA1062 in
the fixture. After correction, 95 mapper, translation, chord, modal
and binding cases passed, including eight new cases. The changed
clipboard decision branches, aliases and Shift check ran both ways.
The uncovered repeat-guard paths belong to nonclipboard keys and the
unreached Control-E alias is unchanged. A ninth clipboard test then
supplied recognized keys in the wrong context or with the wrong
modifier. All nine passed the Stryker initial run. Both mapper spans
together killed 15/15 tested mutants. Within those spans three failed
to compile and one redundant block was filtered. Stryker also reported
a compile rollback in unrelated WindowAdjustmentKeyHintPresenter.
These are focused results only.

The isolated source combination with #536 at 54b177e reused the
previous joint CommanderSession resolution (non-closed Selection
blocks input) and applied the current diff. Its 12 cases passed,
including eight overlapping mapper tests and four joint tests for
open, pending and cancelling selection and a preview keyboard context.
This does not exercise a physical key, focus change, IME or window.
The source branches and two documentation conflicts remain separate.
The existing publication, Cut and Paste paths and provider proof
remain unchanged. No live clipboard, host lifetime or release claim.

~~~powershell
$out='D:/NeNeCommander/outputs/issue-561-focus-20261227'
Get-Content "$out/commands.txt"
Get-Content "$out/app-fixed.log","$out/keys2.log","$out/joint-test.log"
Get-Content "$out/mut.log" -Tail 2
Get-Content "$out/format-source.log" -Tail 3
Get-Content "$out/complexity-final.log"
git diff --check
git diff --cached --check
~~~

The command record contains the original attempts and local inputs,
not a replay script. Solution whitespace verification reported a
workspace load warning. Folder verification checked all nine changed
C# files against .editorconfig. CS-013 reported zero findings.
Keep product activation blocked pending dedicated focus, key and IME
proof, native lifecycle and interoperation checks, presentation and
design acceptance under ADR-0104 and ADR-0107.

## December 27 — from the focused list to a real transfer

Focus561-16 at 8bc9470 reached COMPLETE with the expected 21 lines
on the dedicated desktop. The left list mapped Copy and Cut, the empty
right list mapped Paste, the address editor kept native cut and paste,
composition started and ended with the expected text, then the left
list mapped Copy again. No separate exit result was supplied. This
was a mapping trial only. It did not test chords during composition.

The next step joins that input contract to existing pane work.
FileClipboardInput retains one preview projection, rechecks the action
at dispatch and uses AsyncWorkOwner and CommanderSession. The session
keeps the final admission check. No new file provider, clipboard
transport, transfer authority or product event handler is introduced.
The first test build found an unused import. After its removal two of
six cases failed. Pending access displayed Idle and a rejected Paste
displayed a rename error. Both now have status keys in all three
resource sets. Wording and layout still need product review.

The Release App build passed with no warnings or errors. The focused
presentation, resource and work-owner run passed 121/121 and the
session run passed 13/13. Initial mutation testing of FileClipboardInput
killed 22 and timed out twice on the Copy/Cut choice. The closing test
now supplies an inspection for the unexpected Cut path and explicitly
checks Copy after drain. The refused Paste test also answers an
unexpected publication. All six affected cases passed again. The new
input class including closures and async code had full measured line
and branch coverage. Stryker killed 24/24 with no timeouts and filtered
five redundant mutations. It also reported a compile rollback outside
the target in WindowAdjustmentKeyHintPresenter. Whitespace passed for
eight changed C# files. CS-013 found no violations. The first commit
check matched the test probe's Result property under CS-016. Renamed
it to ReportedPublication and rechecked the six cases. No task was
being synchronously awaited. No policy or mutation input behavior
changed.

A separate local console probe supplied virtual keys and control
characters, a private COM source and two fresh same-volume NTFS
directories. It used the mapper, input adapter, pane owner, render
work, session and real FileOperationGateway. Copy retained the source
and produced a different file ID with the same bytes. Local Cut left
the source in place until Paste, then moved it atomically with the
same ID. Both listings matched disk after each transfer. After source
recreation, Paste failed as InvalidOffer and displayed the Paste
rejection. All four identities and contents were preserved. This
probe neither used the desktop clipboard nor drove a WinUI window.

~~~powershell
$out='D:/NeNeCommander/outputs/issue-561-key-transfer-20261227'
Get-Content "$out/commands.txt"
Get-Content "$out/private.log","$out/complexity.log"
Get-Content "$out/mut-final.log" -Tail 2
Get-Content D:/NeNeCommander/outputs/issue-561-focus-kit-20261227/TRIAL.md -Tail 18
git diff --check
git diff --cached --check
~~~

The local command record includes attempts and test filters. Retain
raw logs and the temporary probe locally. This evidence does not
combine physical input with native transfer. Keep product activation
blocked under ADR-0104 and ADR-0107. The remaining cases include
cross-volume transfer, conflicts, cancellation, shutdown races,
editor and composition isolation in the connected host, publication
feedback, localization and design acceptance.

## December 27 — conflict decisions and interrupted batches

Using the same private COM and same-volume NTFS setup as the preceding
trial, the mapper and pane owner submitted Copy or local Cut followed
by Paste. A scripted decision used the exact displayed conflict.
Each mode covered Skip, Cancel, Escape, Keep Both, Overwrite Contents
and target modification while awaiting overwrite consent. The first
seven cases passed. The eighth stopped on the probe's incorrect
expectation that Keep Both would preserve the Cut source ID.
TransferExecution excludes a conflict choice from atomic moves.
The remaining five cases passed with the corrected check for copy,
verification and source removal. The existing target kept its ID
on overwrite. Both stale overwrite decisions were rejected and
preserved the changed target. Replaying the decision did no work.
The consumed Cut could not be pasted a second time.

Skip left the source and target intact, yet the operation bar said
Copy or Move completed. Both new assertions reproduced this. The
shared presenter now names skipped items in all three locales when
a successful outcome has untransferred entries. Cancellation and
partial failure keep their own status even after skips. The gateway,
F5/F6 targets, effect counts and idle tone for a deliberate skip
are unchanged. The first build flagged IDE0046. The revised switch
passed 94 focused presentation and resource cases, including selective
directory Move. The Release App built without warnings or errors.

Six further private cases passed. For each mode the probe checked
the corrected Skip status, sent Escape through the pane owner after
the first of two files completed, or created the second target at
that boundary. Escape retained the first effect and stopped the
second. Late creation produced partial completion and preserved
the new target. Both listings matched disk. No second Cut paste
was admitted. These checks cover the boundary between files, not
an interrupt within a file or the interactive Explorer or WinUI path.

The focused Stryker span killed nine of nine tested mutations. Two
did not compile in that span. A compile rollback also occurred in
unrelated WindowAdjustmentKeyHintPresenter. CS-013 initially counted
47 logical lines in the expanded conflict test. Extracting the Skip
assertions left production and test behavior unchanged. Both affected
cases passed again. The first commit check rejected a Boolean
test mode under CS-002. The Copy and Move tests now supply their
respective typed intents and expected statuses directly.

~~~powershell
$out='D:/NeNeCommander/outputs/issue-561-conflict-20261227'
Get-Content "$out/commands.txt"
Get-Content "$out/private.log","$out/private2.log","$out/batch.log"
Get-Content "$out/fixed.log","$out/skip.log","$out/complexity-final.log"
Get-Content "$out/mut.log" -Tail 2
git diff --check
git diff --cached --check
~~~

The local command record includes the failed attempts. Keep all trial
files local. Product shortcuts, native activation and release remain
blocked under ADR-0104 and ADR-0107.

## December 27 — Escape during one file and during publication

On dc7f7ce a private console trial copied a 96 MiB file, then used
a separate 96 MiB source for local Cut with Keep Both. The trial
waited for destination creation and dispatched mapped Escape through
the pane owner. In both cases the task was pending and the new target
still denied a shared read immediately after Escape. Its apparent
length already equalled the source length. This proves an in-flight
request, not a particular byte offset. Under ADR-0018 the native copy
finishes before cancellation is observed. Each result was Cancelled
with one Copied effect, no verification and no source removal.
Independent byte comparisons and file IDs confirmed both originals
and the new targets. Both listings matched disk, the earlier target
stayed intact and a second Paste of the Cut was refused.

A separate regression test reproduced a late confirmation after Escape.
The port correctly reported Published for the marker. The session
declined Paste but had reported a usable Cut. The session now returns
CutNotRetained for this case. It still preserves Copy confirmation,
replacement and uncertainty. No extra clipboard call or file action.
The input callback selects one of six status keys in three locales.
Rendering the key in a connected product window remains open.

Release session tests passed 39/39 and focused presentation tests
22/22. The initial CS-013 reading of 11 exceeded the cognitive limit
of 10. After extracting CompletePublication, 39 session and 10 input
cases passed again. Release App built with zero warnings and errors.
Both changed decisions have full measured line and branch coverage.
The first session span killed five mutations with two compile errors.
The final method killed six with two ignored. The independent status
span killed seven. Stryker also logged a compile rollback outside the
target in WindowAdjustmentKeyHintPresenter. Final whitespace on six
C# files and CS-013 passed.

An additional private STA trial held the publication call until the
pane owner delivered Escape. Copy remained usable. The cancelled Cut
reported CutNotRetained and Paste left the source unchanged. A new
explicit Cut then moved the original exactly once. This exercised
neither Explorer nor the system clipboard. No cross-volume claim.

~~~powershell
$out='D:/NeNeCommander/outputs/issue-561-interrupt-20261227'
Get-Content "$out/commands.txt"
Get-Content "$out/private.log","$out/late.log","$out/complexity-final.log"
Get-Content "$out/session-final.log","$out/view-final.log","$out/app-final.log" -Tail 7
Get-Content "$out/app-mut-final.log","$out/status-mut.log" -Tail 2
git diff --check
git diff --cached --check
~~~

Keep the two probe sources, trial files and logs local. The command
record includes the initial failures and is not a replay script.

## December 27 — Keys561-17 and joint dispatch proof

Keys561-17 is a dedicated WinUI trial based on e280e77. The diagnostic
composition accepts generated samples only, a private COM source and
a five-action sequence. It never activates product shortcuts. The
published libraries passed a headless check for verified Copy, atomic
local Move, refusal of a repeated Paste and exclusion of an unexpected
source. All 523 packaged files matched after extraction. The receipt
validator rejected 21 malformed sequences.

The December 27 FAMICOM run returned all seven expected lines. The
operator's transcript and the saved receipt agreed. The verifier
checked the pinned ZIP and the exact build, host and event order.
The connected trial window reported copy-offer, copy-verified,
local-cut, atomic-move and replay-refused. COMPLETE followed private
clipboard disposal and the final environment check. It precedes the
end of process cleanup. The launcher exit code was not included in
the transcript. This proves the five steps with generated files in
the isolated trial. System clipboard exchange, Explorer, IME during
transfer and product shortcut activation remain outside this run.

A D-only diagnostic port reported atomic move unavailable while real
Windows file operations handled all other calls. Five cases passed.
Only an unchanged, verified transfer removed its source. Escape after
copy or after verification left both files in place. An edit to either
file after verification prevented removal and reported partial
completion. All five refused a second Paste. This does not exercise
two physical volumes or Explorer.

A temporary combined tree with #536 at 54b177e retained the non-closed
selection guard. The first probe used inferred types (IDE0008).
Explicit types exposed CS1643 in #561's synchronous test callback
against the other branch's asynchronous renderer. A diagnostic
adaptation and a missing XML summary fix (CS1591) allowed 27 input
and renderer tests to pass. The shared input test now observes the
pending status and awaits the actual work at its render callback.
It passed 10/10 on #561 and 13/13 on the combined source. The three
additional cases acquire search ownership after mapping and before
dispatch. Open, pending and draining search each blocked Copy, Cut
and Paste without calling the port. No changes to the product or
#536. The same three merge conflicts remain.

~~~powershell
$out='D:/NeNeCommander/outputs/issue-561-key-kit-20261227'
Get-Content "$out/TRIAL.md","$out/commands.txt"
Get-Content "$out/offline.log","$out/fallback.log","$out/unpack.log"
Get-Content "$out/standalone.log","$out/joint-shared.log" -Tail 7
$ev='D:/NeNeCommander/outputs/issue-561-keys17-20261227'
$receipt=Get-ChildItem -LiteralPath $ev -Filter 'Keys561-17-*.txt' -File
pwsh -NoProfile -File "$out/verify.ps1" -Log $receipt.FullName
git diff --check
git diff --cached --check
~~~

## December 27 — two Copy conflicts before execution

Paste561-18 at 83852db uses the real paste session and gateway with
two generated NTFS files. The private COM run admitted both orders.
One acquisition served both prompts, each with Cancel initially
focused. Skip then Overwrite Contents changed only the second file
and reported the first as skipped. Overwrite Contents then Escape
changed neither file. Both listings, the active side, bytes and all
four file identities matched. A wrong path, too few or too many
items, Move and loss of admission all stopped before any decision.

A separate private run moved one fixture aside while the second
decision was pending, after choosing overwrite for the first item.
Each source and target disappeared in turn. Four more cases recreated
the missing name with different bytes. The second overwrite decision
was rejected in all eight cases with no transfer effects. The moved
files, untouched files and replacements retained their data. The
initial build flagged CA1812. Removing the unused native clipboard
source from this private probe resolved it.

The Release references match the diagnostic project inputs. The
launcher measured exit 0 for the offline child. HERO refused the live
entry. The initial receipt check used a retired field. The corrected
check rejected offline output, flag changes, missing rows, an
incomplete conflict count, sequence drift and a nonzero exit. All
200 extracted files matched the distribution. Only launcher line
endings changed after the offline run. This trial scripts decisions
and does not exercise the product window or activate shortcuts.

~~~powershell
$out='D:/NeNeCommander/outputs/issue-561-batch-20261227'
Get-Content "$out/TRIAL.md","$out/commands.txt"
Get-Content "$out/unpacked.log","$out/guard.log","$out/exit.log","$out/drift.log"
pwsh -NoProfile -File "$out/verify.ps1" -SelfTest
git diff --check
git diff --cached --check
~~~

## December 27 — first Explorer batch stopped before the first decision

Paste561-18 returned HOLD on FAMICOM. Explorer supplied exactly the
expected two paths as Copy. The sequence changed from 765 to 780.
One acquisition returned S_OK with all three samples at 780. The
first attempt recorded zero decisions, InvalidDataException 80131501
and exit 3. The kit had prepared its targets but had not submitted
Skip or Overwrite Contents. The second attempt never started. The
validator rejected the incomplete result. The retained 569-byte
receipt matches the original.

A private run of the original distribution reproduced that pattern
with an extra NTFS stream on the first generated test input. A
separate diagnostic build reported StreamsUnconfirmedReason and
refused before any decision. The FAMICOM receipt lacks the failing
check, so this is one possible cause. No metadata was removed and
the overwrite requirements are unchanged.

Paste561-19 at ac89d2a creates both source files in a new folder
after consent and records the stage and failed check on HOLD.
The first build reported CS0273. Removing a redundant setter modifier
fixed it. All 198 packaged files matched after extraction. Private COM
passed both orders and five negative cases. The offline child exited
with code 0. The validator rejected the stopped diagnostic run.
HERO refused live admission.

The first FAMICOM run of Paste561-19 passed on Windows build 26300
at 20:42:16 JST. One Explorer Copy changed sequence 798 to 813.
Each of two paste attempts acquired the exact pair once with S_OK
and all three samples at 813. Each reached two conflict decisions.

- Skip then Overwrite Contents skipped the first source and copied
  and verified only the second. Only its destination contents changed.
- Overwrite Contents then Escape cancelled before execution. Neither
  target changed and the operation recorded no transfer effects.

Both attempts preserved all four file identities and the source
contents. The listings, active pane and absence of a completion
notification matched expectations. The launcher and console both
reported exit 0. The verifier accepted all eight rows, and the retained
1,191 bytes matched the download. This covers scripted decisions for
an incoming same-volume Explorer Copy. It does not establish the cause
of the earlier HOLD, the reverse direction or product conflict UI.

~~~powershell
$prev='D:/NeNeCommander/outputs/issue-561-batch-20261227'
$ev='D:/NeNeCommander/evidence/issue-561-batch18-20261227'
# Expected HOLD for the incomplete receipt
pwsh -NoProfile -File "$prev/verify.ps1" -Log "$ev/first-batch.jsonl"
$out='D:/NeNeCommander/outputs/issue-561-batch19-20261227'
Get-Content "$out/TRIAL.md","$out/commands.txt","$out/repro18.jsonl"
Get-Content "$out/diagnostic-bin/Offline-*.jsonl","$out/unpacked.log","$out/exit.log"
pwsh -NoProfile -File "$out/verify.ps1" -SelfTest
$ev19='D:/NeNeCommander/evidence/issue-561-batch19-20261227'
pwsh -NoProfile -File "$out/verify.ps1" -Log "$ev19/first-batch.jsonl"
git diff --check
git diff --cached --check
~~~

## December 27 — Explorer561-20 outgoing Copy after publisher exit

The first FAMICOM run at 69eeb9d passed at 21:45:39 JST on Windows
build 26300. Publication changed sequence 831 to 836. Both formats
were available before exit. After the publisher exited, an independent
reader matched the ordered three-path list and Copy preference at 836.
The operator confirmed the Explorer paste. Alpha20.txt and Beta20.txt
matched the replacement contents, Gamma20.txt was new, no extra names
appeared and all three sources were unchanged. The launcher recorded
exit 0. The verifier accepted all six rows. The retained 930 bytes
matched the download by SHA-256.

This dedicated trial covers the reverse direction from Paste561-19.
It relies on operator confirmation for the Explorer interaction. It
does not identify the writing process or capture the conflict dialog.
Product shortcuts, host shutdown and interruption remain unverified.

~~~powershell
$out='D:/NeNeCommander/outputs/issue-561-explorer20-20261227'
$ev='D:/NeNeCommander/evidence/issue-561-explorer20-20261227'
pwsh -NoProfile -File "$out/verify.ps1" -Log "$ev/first-explorer.jsonl"
~~~

## December 27 — private file clipboard between distinct NTFS volumes

HERO, 22:12:39–22:12:56 JST. Product inputs at c881627 (unchanged
since 69eeb9d). hide authorized only newly generated fixtures under
E:/NeNeCommander/issue-561-volume-test. Work and evidence stayed on D.
Get-Volume confirmed different volume IDs, both fixed NTFS. An initial
build failed with CS1503 because the earlier probe used the previous
publication callback type. The revised probe checks the actual localized
status key. Release built with zero warnings and errors. No product
changes. All five cases passed via synthetic key data, FileClipboardInput,
CommanderSession, the private COM source and the Windows gateway.

- One 1 MiB Copy in each direction retained the original identity, produced
  a distinct copy, verified the bytes and reported no removal.
- One session-local Cut in each direction resolved a same-name conflict
  with Keep Both. The recorded effects were Copied, Verified, SourceDeleted
  in order. Both pane listings, the existing target identity and contents
  and the new target bytes matched. A second Paste was refused after
  recreating the source name. The replacement and both targets survived.
- D to E, 128 MiB local Cut with Keep Both. After Escape the target was
  still locked and the operation pending. It ended Cancelled with one
  Copied effect and no verification or source deletion. Both complete
  byte sequences, the existing target, identities and listings matched.
  Replay was refused.

This covers actual cross-volume transfers with private clipboard data.
No Explorer, shared desktop, physical keyboard or product host was used.
The dedicated FAMICOM trials below use a different transport boundary.

~~~powershell
$vol='D:/NeNeCommander/outputs/issue-561-volume-20261227'
Get-Content "$vol/initial-build.log","$vol/build.log","$vol/volume.log","$vol/private.log","$vol/commands.txt"
# Original commands from $vol, with fresh fixture roots only
dotnet build ./probe/KeyTransfer.csproj -c Release -nr:false
dotnet ./probe/bin/Release/net10.0-windows10.0.26100.0/NeNeCommander.App.dll
~~~

## December 27 — isolated trial preparation for Explorer and shutdown

Kits 21 and 22 use the 69eeb9d product inputs. Live results require
the first FAMICOM receipts. Neither offline success counts as live proof.

Paste561-21 requires one exact Explorer Copy. It requests Escape during
a 128 MiB copy, then replaces the generated source during a second
attempt's conflict. The private first harness shut down admission between
attempts and failed before the second acquisition. Moving shutdown to the
end fixed the harness. Private COM and NTFS confirmed cancellation with
one Copied effect, refusal after replacement with no effects, and four
negative cases. All 198 extracted files matched.

Close561-22 reverses the Exit561-10 shutdown order. The newer publisher
exits first. A reader holds its three-file Copy across the displaced
publisher's exit, refuses advisory calls before and during close, and
releases the offer before shutdown finishes. Private COM and simulated
owners passed. All 197 extracted files matched. Both kits refused live
operation on HERO, exited 0 in offline mode and rejected offline receipts
in their validators. See each local TRIAL.md and commands.txt.

~~~powershell
$root='D:/NeNeCommander/outputs'
foreach ($name in 'issue-561-interrupt21-20261227','issue-561-close22-20261227') {
    Get-Content "$root/$name/TRIAL.md","$root/$name/commands.txt","$root/$name/exit.log"
    pwsh -NoProfile -File "$root/$name/verify.ps1" -SelfTest
}
~~~

## December 27 — FAMICOM interruption, replacement and shutdown

Both first receipts passed on Windows build 26300 at kit revision
69eeb9d. Both launchers recorded exit 0. The retained 1,089 and 1,160
bytes respectively matched the downloads byte for byte and by SHA-256.

**Paste561-21, 22:23:39 JST, eight rows.** The Explorer Copy changed the
sequence from 868 to 883. Both paste attempts independently read the
exact one-file Copy once with S_OK and three stable samples at 883.

- After Escape during the 128 MiB transfer, the target was still locked
  and the operation pending. Cancellation retained one Copied effect.
  The complete source and destination bytes matched. No verification
  effect or source deletion followed.
- At the next conflict the fixture saved the original under another
  name and recreated its former path with different contents. Keep Both
  was rejected with zero effects. The saved original, replacement and
  destination survived. Both attempts checked identities, contents,
  listings and absence of a notification.

**Close561-22, 22:24:33 JST, seven rows.** Publication changed the sequence
from 888 to 893 and then 898. The newer publisher rendered both formats
and exited first. A reader held its three-file Copy while the older
publisher exited as Replaced without requesting either format. The
reader refused advisory calls before and during close. Shutdown waited
for release. A final independent read matched the ordered list and
Copy preference at 898.

These are dedicated trials. The first uses scripted Escape and conflict
resolution. The second proves refusal on the non-advisory transport,
not notification delivery. Explorer across volumes, intermittent read
failures and connected product input and shutdown remain separate.

~~~powershell
$root='D:/NeNeCommander'
pwsh -NoProfile -File "$root/outputs/issue-561-interrupt21-20261227/verify.ps1" -Log "$root/evidence/issue-561-interrupt21-20261227/first-interrupt.jsonl"
pwsh -NoProfile -File "$root/outputs/issue-561-close22-20261227/verify.ps1" -Log "$root/evidence/issue-561-close22-20261227/first-close.jsonl"
~~~

## December 27 — preserve gg until clipboard admission

An initial Ctrl+C/X/V character can map while the pane work slot is
occupied. Mapping used to discard the first g even if the owner then
refused the action. The new busy-owner regression failed on 13a52a4
with KeyboardAwaitingChord instead of FocusFirst. FileClipboardInput
now clears the originating mapper's prefix inside the admitted work,
before any port call. An admitted Paste still clears it when the offer
turns out to be invalid. Mapping alone and refusal leave it intact.

The Release app built with zero warnings and errors. All 27 clipboard
input, binding and chord tests passed. Cobertura covered the changed
executable lines and branches. The empty derivation guard and unrelated
mapper paths remain outside this proof. Stryker killed all eight runnable
mutants selected for the mapper's clipboard block. Its report separately
records ignored and noncompiling mutations, including a compile warning
in WindowAdjustmentKeyHintPresenter. The first draft hit IDE0046 and
then the 300-line type limit by one line. The final conditional and
inline callback passed CS-013 inspection with zero findings. Whitespace
verification exited 0 with a workspace load warning.

A separate D copy applied these five file changes to the existing
#536 joint fixture. A single mapper received g and all three clipboard
candidates before search acquired input. Open, pending and draining
search each refused all three, preserved the prefix and made no port
call. Those cases and the busy-owner regression passed 4/4. This was
an isolated composition, with no integration branch change.

Private COM trials on 13a52a4 also injected CLIPBRD_E_CANT_OPEN at
acquisition, file-list read, preference query and preference read.
All four refused once without transfer. Only the next explicit Paste
copied and verified the replacement. See the local recovery TRIAL.md.
The unchanged transport and gateway evidence does not establish the
cause of intermittent contention. No live clipboard or keyboard was
used. Product bindings, Explorer across volumes and host proof remain open.

~~~powershell
$root='D:/NeNeCommander/outputs'
$chord="$root/issue-561-chord-20261227"
Get-Content "$chord/commands.txt","$root/issue-561-recovery-20261227/TRIAL.md"
Get-Content "$chord/final.log","$chord/joint-test.log","$chord/final-complexity.log"
~~~

## December 29 — preserve input ownership when combining the Drafts

At efed89c and search 682ebde, Git reported conflicts in CommanderSession,
PROJECT_STATE and SECURITY_MODEL. Navigation and clipboard admission still
use one AnotherScopeOwnsInput predicate. Moving its unchanged definition
next to NavigateAsync lets Git carry the search branch's guard into that
predicate. Keep the separate clipboard checkpoint and directory snapshot
threat mapping. Neither Draft imports the other branch's implementation.

Both merge orders produced the same tree (6d5ce3bf before this record and
the checkpoint link). The combined predicate requires SelectionClosed.
The first inspection script indexed the single output line as a string
and tried to read object 6. Wrapping the output in an array fixed the
inspection. No source repair or manual merge was needed.

CommanderClipboardTests passed 13/13 on the clipboard Draft (19:22:13–39
JST, 26 s including build) and 13/13 on the exported combination
(19:24:00–15, 15 s). Ten competing owners prevented clipboard calls and
direct navigation. The left listing stayed identical with one initial read.
The combined UI fixture passed 4/4 (19:24:15–27, 12 s). It extends the
December 27 fixture only in the exported test copy. After mapping Copy,
Cut and Paste, an open picker, pending action, cancelling picker or stopped
selection rejected dispatch and direct session calls. No publication,
acquisition or additional directory read occurred. The second g still
mapped to FocusFirst. Completing cancellation restored list admission.

The declaration moved without changing the expression or call sites.
Reuse the December 27 mapper mutation and binding evidence for unchanged
inputs. Focused Release tests cover the merged ownership boundary.
No native keyboard, clipboard, IME, packaging or activation claim.
Recheck the combined predicate if either Draft changes.

~~~powershell
$r = 'D:/NeNeCommander/outputs/issue-561-admission-20261229'
Get-Content "$r/commands.txt","$r/merge.txt","$r/extra.cs.txt"
Get-Content "$r/standalone.log","$r/joint-app.log","$r/joint-ui.log"
git merge-tree --write-tree 682ebde HEAD
git merge-tree --write-tree HEAD 682ebde
~~~

## December 29 — show the publication result after pane rendering

The session restores the earlier operation when publication ends. A test
host writing the rendered status to the same field as the publication
callback exposed four failures on 866a3ee. Idle overwrote confirmed Copy,
local Cut, uncertain delivery and a cancelled Cut that was not retained.
The existing pane owner now awaits rendering before reporting the result
of the same publication task. Paste renders its own status as before.
No second publication or additional clipboard acquisition occurs.

FileClipboardInputTests and CommanderRenderWorkTests passed 25/25 in
Release. Cobertura reported full line and branch coverage for
FileClipboardInput. The Release app built with no warnings or errors.
The first Stryker range used line numbers and selected nothing. With
character offsets 2168..3451 the tests killed 10/10 runnable mutations.
Three redundant blocks were ignored. The separate compile warning in
WindowAdjustmentKeyHintPresenter remains outside this scope.
Admission, keyboard mapping, the native transport and gateway did not
change. Reuse their earlier evidence. This is a presentation fixture,
not verification of a live window, activation or a release package.

~~~powershell
$r='D:/NeNeCommander/outputs/issue-561-status-20261229'
Get-Content "$r/commands.txt","$r/red.log","$r/green.log","$r/app.log","$r/targeted.log"
~~~

## December 29 — connect the window clipboard route

hide accepted [ADR-0108](../adr/0108-explorer-volume-proof.md) for the
first release. The separate Explorer and D/E evidence has the limits
described there. The native adapter now exposes its production constructor
using WindowsClipboardSource. Its codec, transfer policy, worker, release
and persistence logic did not change. The session checks the same active
listing and scope through its bound CommanderClipboardCommands. The
window samples focus before scroll restoration, consumes the preview once
and invalidates it on focus loss, composition, activation or stop. Only
admitted work resolves the single application-owned port. The operation
bar clears old transfer detail and uses the existing localized publication
status and semantic tone. Window and startup work drain before the port.
Gateway disposal remains in a finally block.

The #561 Release build and the private composition with #536 at 363622a
passed with zero warnings and errors. Standalone session tests passed
13/13, input and mapping 21/21, window composition 36/36 and port,
external Move refusal and close 35/35. The first attempts exposed missing
public documentation, a test return-type diagnostic and missing restored
architecture assets. Restored with locked dependencies. Both final CS-013
inspections reported zero findings after separating scope ownership and
the binding lookup. An intermediate expression body failed IDE0022.
No live clipboard or global keyboard input was used on HERO.

For the private joint build, retain one CommanderKeyboardRoute from #561,
one window route property and the #561 input methods. Preserve search
composition, its IME guard and _selection.Pane as the only pane work owner.
In TransientScopeOwners.OwnsInput use Selection.Current is not SelectionClosed
in place of the old palette check. The shared gate must also control
direct navigation. Joint session tests passed 13/13. The additional four
input cases refused all three actions while search was open, pending,
draining or stopped. No port resolution, transfer or navigation occurred.
The exported copy is evidence only. Resolve both Drafts at integration
and verify the actual merged tree.

Connected561-23 uses that joint window with a scripted port, settings,
listings, file inspections and launcher. The nonactivating local run
set the query and dispatched translated control characters. All 27
stages passed with exit 0. The final Copy held the window drain until
cancellation and late completion. The simulated Paste was deliberately
refused. The first build had a duplicate using in the fixture. After
correction all 523 archived files matched staging. The verifier rejected
offline data, missing or nonzero exit, extra input and 28 changed rows.
The launcher records the process exit. Keep the first receipt private
and do not repeat. Native keys and IME require that receipt. This probe
does not exercise live OLE, Explorer or real disk transfers. No installed
package, final visual, deep-review or release claim.

~~~powershell
$r='D:/NeNeCommander/outputs/issue-561-host-20261229'
$k='D:/NeNeCommander/outputs/issue-561-connected23-20261229'
Get-Content "$r/commands.txt","$r/build-final.log","$r/complexity-final.log"
Get-Content "$r/session.log","$r/ui-final.log","$r/composition.log","$r/port.log"
Get-Content "$r/joint-build4.log","$r/joint-cs4.log","$r/joint-session.log","$r/joint-input.log"
Get-Content "$k/commands.txt","$k/archive.json","$k/Offline-*.run"
pwsh -NoProfile -File "$k/verify.ps1" -SelfTest
~~~

## December 29 — Connected561-23 first manual receipt

hide observed PASS on FAMICOM and launcher exit 0. The first JSONL matched
all 27 manual stages and the separate process exit row. Its private
1,725-byte evidence copy matched the original byte for byte and by SHA-256.
Keep this receipt local. Do not repeat this trial.

The connected joint window published Copy for the focused sample. F3
focused the search query. Japanese composition and commitment preserved
one result without launching a file. Clearing the query restored both
rows. Escape returned list focus. Local Cut carried an origin and the
intentionally invalid Paste offer was refused and released once. The
last Copy was still pending when window stop cancelled it. Stop waited
for the late result. The samples were intact and the final checks passed.

This trial used the scripted clipboard, inspection, listing and launcher.
It did not test Windows OLE, Explorer, actual file transfers or a system
close through the application shutdown owner. It does not certify an
installed build. No code changes or additional product test runs were
needed for the receipt. Reuse the connected host evidence above.

~~~powershell
$kit='D:/NeNeCommander/outputs/issue-561-connected23-20261229'
$ev='D:/NeNeCommander/evidence/issue-561-connected23-20261229'
$log=Get-ChildItem -LiteralPath $ev -File -Filter 'Connected561-23-*.jsonl'
if (@($log).Count -ne 1) { throw 'Expected one first receipt' }
pwsh -NoProfile -File "$kit/verify.ps1" -Log $log.FullName
~~~

## December 30 — Host561-24 first manual receipt

On FAMICOM hide observed PASS and launcher exit 0. The first receipt
matched all 13 manual stages and a separate process exit of 0. The private
763-byte copy matched the original byte for byte and by SHA-256. Keep
the first receipt local and do not repeat this trial.

The connected trial window used the real Windows clipboard adapter with
a guard allowing one Copy of the generated sample. After Ctrl+C confirmed
publication, Alt+F4 initiated system close. The application drained once,
the window stopped and the gateway was released. The adapter reported
Published after drain. Both samples remained intact.

The trial used controlled listing, inspection, settings and launch services.
It did not read back the clipboard after exit, paste through Explorer,
transfer files, induce a stalled foreign owner or exercise an installed
package. Pending cancellation is covered separately by Connected561-23.
This receipt changes documentation only. Reuse the connected build and
focused tests above.

~~~powershell
$kit='D:/NeNeCommander/outputs/issue-561-host24-20261229'
$ev='D:/NeNeCommander/evidence/issue-561-host24-20261229'
$log=Get-ChildItem -LiteralPath $ev -File -Filter 'Host561-24-*.jsonl'
if (@($log).Count -ne 1) { throw 'Expected one first receipt' }
pwsh -NoProfile -File "$kit/verify.ps1" -Log $log.FullName
~~~

## December 30 — clipboard live status

OperationBarView uses the existing localized publication outcomes,
ClipboardPending and PasteRequestRejected. Other operation captions replace
the live text silently. Fast restoration of the previous pane activity must
not announce an old error before a new Copy result. The work owner, port,
focus, clipboard policy and file effects are unchanged.

The combined nonactivating HERO fixture used generated files and a scripted
port. A UI Automation listener was limited to the fixture window after
checking its process ID. It cached the event source and accessible name.
The app displays text immediately. The shared LiveStatusText restarts a
one-shot dispatcher timer on changes so only a settled caption is announced
after 150 ms. Repeated identical renders do not restart the timer. Keep the
identical App class once when combining the two branches.

The first Japanese search probe reported duplicate counts before coalescing.
The first English and Chinese fixture overrides reverted to Japanese on
render. Initializing the actual session settings corrected the fixture.
The three final traces matched all 11 events per locale in order, including
Copy, local Cut, refused Paste and pending access. A separate Japanese
trace matched 15/15, including a pending Copy after refusal followed by
success without repeating the previous error. The earlier coarse tally
misclassified two extra preview events. Use the exact source and catalog
comparison. No live clipboard access, physical keys or actual speech were
tested. This does not resolve intermittent acquisition, design, installed
behavior or release acceptance.

~~~powershell
$out='D:/NeNeCommander/outputs/issue-536-561-status-20261230'
pwsh -NoProfile -File "$out/verify-events.ps1"
Get-Content "$out/proof-ja/observer.received","$out/locale-en/observer.received","$out/locale-zh/observer.received","$out/extra-ja/observer.received"
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
$tests='tests/NeNeCommander.Presentation.WinUI.Tests'
dotnet build "$tests/NeNeCommander.Presentation.WinUI.Tests.csproj" -c Release --no-restore -nr:false
& "$tests/bin/Release/net10.0-windows10.0.26100.0/NeNeCommander.Presentation.WinUI.Tests.exe" --filter 'FullyQualifiedName~FileClipboardInputTests' --timeout 5m --output Detailed
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
~~~

Both Release builds had zero warnings and errors. FileClipboardInputTests
passed 12/12 in 40.116 s. The unchanged port and gateway results above
remain applicable. See 561-direct.log and commands.txt in the same folder.

## December 30 — distinguish a failed clipboard open during Paste

The port, bounded medium reader and preference enumeration preserve
CLIPBRD_E_CANT_OPEN (800401D0) through the existing request refusal.
Only Paste projects ClipboardOpenFailed. The localized operation bar
and its existing live region ask for content confirmation before the
next explicit Paste. This status cannot identify the competing process
or promise success on retry. All other refusals keep their prior policy.
No new read, automatic retry, fallback transfer, permission or retention
is introduced. Successful noncanonical media still require release.
Failed calls still leave borrowed outputs with the provider.

Release builds of App and both affected test projects passed with no
warnings or errors. CS-013 had zero findings. The selected Windows cases
passed 59/59, covering read failure, cancellation, replacement, ownership,
inconsistent formats and external Move refusal. Input and localization
passed 15/15 including three languages for the new failure. No write path
or transfer contract changed. Reuse prior gateway and publication evidence.

The December 27 recovery fixture initially failed to compile because
the port is now public (CS0122 and CS0436). In the private project only,
link WindowsClipboardSource and alias the platform reference. Pass the
private source explicitly, use the current port factory and assert the
new typed failure. The corrected build passed. All four D-only NTFS
trials passed using injected failures at acquisition, file list,
preference query and preference read. No target on failure or replacement.
Only a second explicit Paste copied and verified the new file once.
Both source identities and bytes were intact. No source deletion.

The display fixture applied the new PRI text to its existing visible
status control for layout only. All nine locale and size combinations
were untrimmed at scale 1.25. Input tests establish the mapping separately.
No system clipboard, desktop input, actual speech or new Explorer
observation. The original intermittent cause and installed behavior remain
open. Earlier InvalidOffer observations describe the older revision.

~~~powershell
$out='D:/NeNeCommander/outputs/issue-561-open-failure-20261230'
Get-Content "$out/commands.txt","$out/probe-run.log"
pwsh -NoProfile -File "$out/display/verify-width.ps1"
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
~~~

The local commands include the exact build, runner filters and probe
preparation. The earlier security analysis does not cover this change.

## December 30 — Announce repeated Paste refusals

On 2ae2b69 two explicit Paste attempts with the same immediate open
failure showed the right text twice but produced just one polite
OperationStatus event. The existing timer deduplicated by text alone.
Each failed Paste creates its own OperationRequestRejected. Use its
reference to distinguish a fresh refusal from redraws of that same
snapshot. Keep the existing settling delay and notification path.

The private fixture uses the branch's Release dependencies, WinUI
views, mapped input, injected clipboard, scripted file port and
synthetic files. Observe UI Automation event 20024 on the test HWND
and process only. Compare the live peer and the ordered event names
with the shipped ja-JP, en-US and zh-Hans resources.

- Submit two immediate open failures, one invalid offer and a Copy.
  Redraw the same session twice after each refusal. Before the fix
  each language had four correct captions but only three events.
  After the fix all 12 expected events matched in order.
- Repeat the invalid offer as well. Hold the next Paste until the
  pending notice settles, redraw twice, then release it with an open
  failure and follow with Copy. All 21 expected events matched.
  No duplicate on redraw. Each Paste acquired and released once.
  No transfer, launcher call or change to the synthetic source bytes.
  All nine measured processes drained and exited successfully.

The initial combined search fixture did not build against the separate
clipboard branch. During setup one launch used normal app startup and
was closed normally without test input. Exclude it from the evidence.
The corrected runs check the offline entry, nonactivating offscreen
window and test port before observation. No physical keys, live
clipboard operations, Explorer or spoken output were tested.

The first product build reported CA1062. Add a null guard to the public
progress callback. The final Release build passed with zero warnings
and errors. The three tested view sources match apart from that guard,
which does not affect these non-null snapshots. CS-013 reported zero
findings. This change only affects view notification. Clipboard access,
admission, transfer and ownership are unchanged. Reuse the earlier
port and input results. The cause of intermittent access remains open.

~~~powershell
$trial='D:/NeNeCommander/outputs/issue-561-paste-status-20261230'
Get-Content "$trial/commands.txt"
pwsh -NoProfile -File "$trial/verify-paste.ps1"
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --cached --check
~~~

## December 30 — Interrupted format enumeration on Paste

The earlier trial covered acquisition, file list, preference query and
preference read. This extends ADV-016 through the same port when
QueryGetData returns DV_E_FORMATETC. A provider can still fail while
listing its formats. Only a complete, consistent enumeration establishes
that Preferred DropEffect is absent and permits the default Copy.

Inject CLIPBRD_E_CANT_OPEN during EnumFormatEtc or during Next after
zero, one or 256 descriptors. The final case fails on the 257th call
that would normally establish the end of the list. All four port cases
returned ClipboardOpenFailed, released the COM wrapper before returning,
made one acquisition and read no preference bytes. The next explicit
Paste used a new offer and accepted only its source after a complete
enumeration, even with the same sequence sample.

The separate private COM and D-only NTFS trial used mapped Paste input
and a replacement Copy with an explicit preference. In all four runs
the first failure left the destination empty. Replacement alone caused
no transfer. Only the next explicit Paste copied and verified the new
file once. Both original files kept their identities and contents.
The target had a distinct identity. No source was deleted.

The Release test build and trial build had zero warnings or errors.
The new port test passed 4/4, the private trial passed 4/4 and CS-013
reported zero findings. Only tests and evidence changed. No desktop
input or system clipboard access. Injecting the failure establishes
how it is handled. The cause of intermittent live failures remains open.

~~~powershell
$trial='D:/NeNeCommander/outputs/issue-561-read-stage-20261230'
$tests='tests/NeNeCommander.Infrastructure.Windows.Tests'
$testName='NeNeCommander.Infrastructure.Windows.Tests'
dotnet build "$tests/$testName.csproj" -c Release --no-restore -nr:false
& "$tests/bin/Release/net10.0-windows10.0.26100.0/$testName.exe" --filter 'FullyQualifiedName~AcquireAsyncWhenEnumerationIsInterruptedReleasesBeforeFreshPasteAsync' --timeout 3m --output Detailed
Get-Content "$trial/commands.txt","$trial/probe-run.log"
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --cached --check
~~~

## December 30 — Clipboard changes during Paste

The two existing sequence comparisons now return ClipboardChanged when
nonzero samples differ. The localized operation bar and its polite live
region explain why Paste stopped and ask the user to check the contents.
A changed sequence alone cannot identify the writer. An unavailable
sample still refuses the offer without claiming a change. A failed open
keeps its own status. No extra clipboard query, retry, transfer authority,
publication, Cut policy or change to a retained conflict is introduced.

- Windows acquisition, sequence checks and external Move admission passed
  28/28. The five change cases covered acquisition, file list, preference
  query, preference read and absent-format enumeration. Require two
  samples for a change at acquisition and three for a later change.
  Refuse notification, release the original wrapper and admit only the
  fresh path on the next explicit Paste. Missing samples still fail closed.
- Input and resource tests passed 19/19. The App and both affected test
  projects built in Release with zero warnings and errors. Corrected
  IDE0046 and IDE0061. CS-013 flagged the expanded sequence test at 46
  and then 41 logical lines. Separate the discarded offer and fresh Copy
  checks. The final five affected cases passed again with zero CS-013
  findings. These five are included in the 28 above.
- Inject a replacement in a private COM source at acquisition, file
  list, preference query or preference read. All four mapped Paste
  trials on isolated NTFS stopped with ClipboardChanged. No target
  or early read of the replacement. The next explicit Paste copied and
  verified only the new file. Both source identities and bytes remained.
- At 800 × 600 a nonactivating offscreen WinUI fixture used an injected
  port. Each of ja-JP, en-US and zh-Hans showed two changes, two failed
  opens, pending, change and Copy success. All 21 captions and ordered
  UI Automation events matched the shipped resources, including repeated
  attempts and redraws. All three processes exited successfully.

This scope checks the changed reason and presentation at existing veto
points. No system clipboard, physical keys, Explorer or spoken output
were tested. The intermittent live failure remains unexplained.
Earlier analysis does not cover this revision.

~~~powershell
$trial='D:/NeNeCommander/outputs/issue-561-paste-change-20261230'
Get-Content "$trial/commands.txt","$trial/probe-run.log"
pwsh -NoProfile -File "$trial/verify-events.ps1"
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --cached --check
~~~

## December 30 — Distinguish local Cut expiry from external Move

Under ADR-0107 a Paste consumes the private batch before confirming its
marker. If confirmation fails or the sequence is unstable, reuse the
localized Cut cancellation notice asking for another Cut. A decoded
external Move refused by the ordinary port now explains that the files
must be cut in this window. A confirmed replacement Copy remains eligible.
The two refusal sites keep the same conditions and return distinct
request failures. Neither can grant a Move, downgrade it to Copy or
authorize a retry. The live region recognizes a Paste rejection by its
operation kind and still coalesces redraws of the same rejection.

- Windows ownership, Move admission, sequence and origin checks covered
  46 cases. One isolated Move test still expected InvalidOffer for the
  changed sequence handled in 53c9caa. Require ClipboardChanged and
  refusal of notification there. All seven cases of that method passed
  including the revised case. The other 39 results stand.
- The 22 input and resource cases passed across the selected scope.
  CS-013 initially flagged the origin test method and input test class.
  Separate the replay setup and move publication resource checks into
  FileClipboardStatusTests. Check distinct messages for the refusal
  reasons in each catalog. The affected seven origin and three resource
  cases passed after the split. Final CS-013 findings were zero.
  App and test Release builds passed with zero warnings and errors.
- Private COM with mapped Cut and Paste on D-only NTFS passed 5/5.
  Simulate uncertain ownership, unavailable sequence, changed sequence,
  a change during confirmation and an external Move replacement.
  The first four never acquired a fallback offer. All five refused Paste
  and refused again after restoring the original sequence. Both source
  identities and bytes survived. No destination file appeared.
- In nonactivating offscreen WinUI at 800 × 600, compare two local
  refusals, two external refusals, pending, local refusal and Copy with
  ja-JP, en-US and zh-Hans resources. All 21 captions and ordered UI
  Automation notifications matched. No extra events on redraw.

The scope follows the changed refusal reasons and feedback. Transfer,
clipboard access, publication and ownership policy are unchanged. No
system clipboard, physical input, Explorer or speech was tested. The
intermittent access issue and analysis of this revision remain open.

~~~powershell
$trial='D:/NeNeCommander/outputs/issue-561-cut-steps-20261230'
Get-Content "$trial/commands.txt","$trial/probe-run.log"
pwsh -NoProfile -File "$trial/verify-events.ps1"
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --cached --check
~~~

## December 30 — Announce recorded Paste outcomes

At e86c5a6 three mapped Paste copies displayed the localized completion
caption but raised no OperationStatus live events for those completions.
The subsequent clipboard publication did raise its event. The settled
Paste result now carries its origin independently of the optional
advisory. Render that result through the existing polite live region.
Track the last result by weak reference so redraws do not keep a
completed transfer's file list alive. Ordinary F5 and F6 operations
keep their previous behavior.

- App and Application test builds passed in Release with zero warnings
  and errors. CS-013 reported zero findings. The 33 selected tests
  covered Paste, conflict resolution, cancellation, advisory uncertainty,
  retirement and the direct Copy and Move boundary. Check the origin
  for uncertain Copy and Move, skipped conflict items and cancellation
  before notification. Direct Copy and Move carry no Paste origin.
- The private WinUI fixture uses mapped input, a scripted provider and
  a test clipboard. Initially the fixture reconstructed the destination
  path, which the session correctly declined, and then lacked a second
  pane refresh. Use the original destination reference and queue both
  pane refreshes. Exclude those setup failures from the comparison.
- Observe only the nonactivating fixture window and process at 800 × 600.
  For three successful copies, return Refused, Uncertain and Delivered
  from the source advisory in turn. After each success redraw twice.
  Before the fix the Japanese listener received one event for four
  captions. After the fix add a denied inspection and follow it with
  a clipboard publication. In ja-JP, en-US and zh-Hans all 15 events
  matched the five captions per locale in order. Only three copies
  and three advisories per run. No additional events on redraw.

The scope follows result provenance and UI feedback. No transfer,
ownership, advisory or retry policy changed. No physical input, live
clipboard, Explorer or speech was tested. These observations do not
establish a cause for intermittent clipboard access failures.

~~~powershell
$trial='D:/NeNeCommander/outputs/issue-561-paste-completion-20261230'
Get-Content "$trial/commands.txt","$trial/test.log"
pwsh -NoProfile -File "$trial/verify-events.ps1"
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --cached --check
~~~

## December 30 — Close during the last format read

Exercise the ordinary clipboard port with a private COM source. Confirm a
Copy, then report a replacement. Hold the second Next call after the file
list descriptor, while checking for an absent Preferred DropEffect.
Request close before returning either CLIPBRD_E_CANT_OPEN or the normal
end of enumeration. Both close and acquisition must stay pending until
the held call returns. A new publication must be refused.

Both cases passed. The late error retained ClipboardOpenFailed. The
normal end after cancellation produced InvalidOffer. Neither delivered
a transfer request, read preference bytes or allowed notification.
The offer's COM reference count returned to baseline before the final
owner check, which observed the replacement. One acquisition, one
publication and no retry. No system clipboard, Explorer, real files
or installed process were involved. This covers shutdown timing and
does not establish the cause of the intermittent live failure.

The first test exceeded CS-013's method limit (48 logical lines).
Extract the held enumerator setup. Both tests passed again after
the split. Release build had zero warnings and errors. Final CS-013
findings were zero.

~~~powershell
$tests='tests/NeNeCommander.Infrastructure.Windows.Tests'
dotnet build "$tests/NeNeCommander.Infrastructure.Windows.Tests.csproj" -c Release --no-restore -nr:false
& "$tests/bin/Release/net10.0-windows10.0.26100.0/NeNeCommander.Infrastructure.Windows.Tests.exe" --filter 'FullyQualifiedName~DisposeAsyncWhenEnumerationEndsLateDrainsBeforeCheckingOwnerAsync' --timeout 1m --output Detailed
pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect
git diff --cached --check
~~~

## December 30 — Combined desktop acceptance

The maintainer reported all requested checks passed on the dedicated
FAMICOM PC using the unpackaged 0.1.0-beta.6 build from local integration
commit `727c37f`. It combined search `24c3a3e` and clipboard `b3b6e6a`.
The operator confirmed both external Cut refusals were spoken, the
Explorer-to-app Paste result was visible and spoken, and the reverse
Copy announcement and selection were correct. Both directions preserved
the sample contents. The application closed normally after Copy.

The returned form matched the empty template byte for byte. The evidence
is the maintainer's separate explicit report for B2 through B4. The
maintainer confirmed 3840 × 2160 at both 100% and 150% scaling. No audio
capture, independent byte inventory or process exit code was supplied.
This check covers the unpackaged window. It does not establish the cause
of earlier intermittent failures, cross-volume Explorer behavior or
installed shutdown. No product code changed.
