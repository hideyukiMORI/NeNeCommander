# Real text content through the shared preview host — December 3, 2026

Status: isolated connection proof for Issue536/proposed ADR0097. No product activation.
This composes [reader19](2026-12-03-search-content-reader.md) and
[text13](2026-12-03-search-text-boundary.md) with the prior
[shared host109](2026-12-02-search-shared-preview.md).

## Canonical ownership and the small connection

The exact ContentSelection.Target.Entry supplies its original typed WindowsLocalPath to the
existing bounded reader. No label/path-string lookup, direct action dispatch, Shell launch or
new native file-opening implementation is introduced. Actual Application/Domain/Infrastructure
binaries remain the accepted604 normal consumers; actual AsyncWorkOwner remains unchanged.

Payload gains one optional immutable PreviewReadState observation/rejection. Dispose sets
Content=null before invoking its existing cleanup callback. The sole pump, selection/surface/
view checks, pending-action/quiescence, shared pane/picker lane and Stop/settings sequence stay
byte-identical to109. readback43 reconstructs the original PumpLane exactly after removing only
the new content constructor/property/clear operations. The old test entry is merely renamed.

The adapter returns Observed(TextObservation) or Rejected using the existing canonical
FileOperationFailureKind vocabulary. Non-local/non-file selection is unavailable without
content I/O. Expected UnauthorizedAccessException/IOException uses WindowsFileFailureNormalizer;
a nested native Win32 error is converted through the existing HRESULT form. Missing native
entry is NotFound. The current generic held-facts refusal is conservatively ProviderUnavailable,
not an accepted distinct Changed UI state. There is no retry or provider fallback.
Cancellation and unexpected non-I/O exceptions continue through the existing owning pump.

The fixture supplies listed entries through the existing scripted directory port and uses
actual CommanderSession for selection/actions, with scripted launcher and settings storage.
Its text files are newly owned children of D:/NeNeCommander/outputs/search-preview-20261203.
No external user files, Shell applications, settings disk store or UI are accessed.

## Current proof

Source35 passes14cases/81assertions, restore/build/run exit0,0warnings/errors:

- Pane and picker read the exact current target and carry its original path into the native
  observation. Bounded text remains explicitly truncated; preview creates no action.
- Query retirement clears old content immediately. Pane-to-picker replacement shares one lane,
  admits ranking while the old read path is held, and retains only the latest pending target.
- A/B/A delays delivery after an actual old read completes and its handle closes. The owned
  alpha fixture is then rewritten, and only fresh alpha bytes publish; stale payload is
  disposed once despite equal path/candidate text.
- Selected Open waits for read ownership/handle close, then reaches the exact canonical
  Application target. Fresh pane content returns only after the held scripted launch completes.
- Ordinary Open plus Escape waits for owned read cleanup and dispatches no cancelled action.
  Window Stop waits for the real reader lease, then the actual SettingsSession queue.
- Unexpected worker and payload-cleanup faults retain their exact exception once through
  complete drain and prevent successful close/action. Content clears before failed cleanup.
- A missing file publishes typed NotFound without faulting the lane; a later valid target
  succeeds. Actual attribute-change refusal publishes unavailable, never changed text.
- Changed pane authority immediately disqualifies old text. Pure focus movement and Tab
  progress while the old read path is held and only the new focus starts after its drain.

HoldRead is a scripted gate inside the I/O callback BEFORE Native.ReadAsync. It holds an
actual accepted lease/handle. Cancellation followed by releasing that gate reaches the native
wrapper's pre-cancel check, so these cases prove actual ownership/await/close, not cancellation
of an already-running kernel I/O request. The actual completed-read A/B/A case does not have
that limitation: its retained observation contains bytes returned by the native reader.

Test ContentDriver retains Runs/State/Payload observations outside the host. Content=null is
owned field/authority retirement, not a whole-process/GC proof that no reference to the string
remains. The prior native/byte/output bounds and unvalidated EOF-probe distinction still apply.
No numerical defaults or visual wrapping/grapheme policy is accepted by this connection.

Controls36–41 each compile clean and fail the intended assertion: replacing the selected
target with the first source item, skipping selected-action drain, ignoring the current
request generation, failing to clear Content, swallowing unexpected exceptions as ordinary
I/O refusal, and losing the nested Win32 NotFound reason. The generation control is detected
by retained stale-payload disposal, while the host's independent selected-publication guard
also exists; it is not claimed to isolate every possible stale-visibility path.

Independent review44 finds no required correction in target/authority/error/lifetime scope
and confirms14/81. Its native-call gate limitation is stated above. No earlier whole host,
product or decoder suite is rerun: the behavior-owning host/reader/decoder inputs are unchanged,
with the added payload ownership and adapter boundaries directly exercised here.

## Commands, source bindings and retention

Permanent root: D:/NeNeCommander/evidence/search-preview-20261203.
Current source: content-host-source35; outputs content-host35 and owned host-fixtures35.

Command:
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-content-host.ps1

The same runner with Attempt36–41 and corresponding content-host-control sources preserves
the planned negative outcomes. Every exact dotnet argument, timestamp and exit is in stages.
Readback43 matches all seven source/reference input sets, all seven clean builds and three
accepted DLL copies for each, unchanged reader23/text13 and original/reconstructed109 files.
Original attempts, controls, logs, fixtures and the earlier reader/decoder failures remain.

The repository delta is documents only. No product build/test, full gate, CI, native renderer
or Preview distribution is started. Normal conformance/security commit hooks still apply.
Search remains unfinished; no worktree/output cleanup is due or blocked.

## Remaining work

The source projection is scripted and derives no historical listing OS identity. Private
bookmark/atomic product SelectionSession migration, other source adapters, concurrent public
entry, actual dispatcher/input/IME, true in-flight native cancellation, failure-state design,
image integrity/native memory and approved UI remain open. Reader observations do not promise
an atomic filesystem snapshot or every local filesystem. ADR0097 remains proposed and536 open.

Next investigate the image-content integrity and native resource/allocation contract, keeping
the known truncated/corrupt PNG recovery observations. Do not treat decoder success as integrity
or activate a native image provider before a complete accepted policy and focused proof.
