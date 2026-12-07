# ADR-0027: Schedule synchronous Windows local I/O through one execution boundary

Status: accepted

Date: 2026-09-05

Verification precedence: [ADR-0061](0061-impact-scoped-verification.md) and
[ADR-0099](0099-complete-bounded-work-with-impact-scoped-evidence.md) supersede this
record's original Ready/full-gate, scheduled-tier and repeated-proof cadence.
The proof lists below describe the original implementation boundary; later changes
select affected contracts and reuse unchanged successful evidence through the workflow.

## Context

`IDirectoryReadPort` and `IFileOperationPort` are asynchronous contracts, but their Windows local implementations performed synchronous `System.IO` work before returning `Task.FromResult`. Because `CommanderWindow` invokes pane and operation work on the UI thread, a slow enumeration, inspection, tree copy, verification, deletion, directory creation, or rename could prevent input and rendering until that step returned. ADR-0010 and ADR-0014 deliberately recorded this limitation and require a scheduling decision before it changes.

The filesystem operations themselves have no naturally asynchronous BCL API. Mutation serialization, provider identity revalidation, typed failures, cancellation observation between atomic provider steps, and UI-thread continuation ownership must remain unchanged.

## Decision

Add `WindowsLocalIoExecutionBoundary` in Infrastructure.Windows as the single scheduling mechanism for synchronous Windows-side filesystem work. It schedules a supplied synchronous operation with `Task.Factory.StartNew`, `TaskScheduler.Default`, `DenyChildAttach`, and no scheduler-level cancellation. `WindowsLocalDirectoryReader`, the WSL directory reader added by ADR-0035, every method of `WindowsLocalFileOperationAdapter`, and the WSL mutation adapter added by ADR-0036 delegate their provider work to this boundary.

The App composition root creates one boundary and gives the same instance to the read and mutation provider routers. Application ports remain unchanged. `PaneSession`, `DualPaneSession`, and `FileOperationGateway` continue to await the returned tasks; therefore the caller owns completion and fault observation, the captured UI context owns presentation callbacks, and the gateway semaphore remains the only mutation serialization mechanism.

ADR-0063 extends this same boundary with `ExecuteShellAsync` for Windows recycle capability inspection and execution. Its scheduler owns one STA thread and awaited task per call, including COM initialization and release. Ordinary filesystem methods keep the existing pool scheduler. This specific apartment requirement supersedes the dedicated-thread rejection below only for Shell work; it adds no serialization owner or long-lived worker.

The scheduler does not cancel a queued provider step. Cancellation remains a typed provider/application concern: a directory read observes its token before and during enumeration, and the gateway observes cancellation before starting each atomic mutation step and immediately after relevant steps. This preserves ADR-0014 and ADR-0018 rather than introducing a new partially executed provider outcome.

## Rejected alternatives

- Put `Task.Run` in each adapter method: duplicates scheduling policy across eight entry points and permits cancellation and options to drift.
- Add scheduling to `PaneSession` and `FileOperationGateway`: makes Application know that one provider is synchronous and risks a second execution path when UNC or WSL adapters arrive.
- Own a dedicated thread or serialize all reads and mutations in the execution boundary: adds lifetime and shutdown state and would make unrelated queries wait behind large copies. The existing gateway alone serializes mutations.
- Dispatch completion from Infrastructure.Windows: UI affinity belongs to the App owner and its captured context, not to a filesystem adapter.

## Consequences

- Calls return an incomplete task before queued synchronous filesystem work executes, so the UI owner can yield instead of running that I/O inline.
- The default thread pool may run independent directory reads concurrently. Existing pane supersession discards stale results; mutations remain serialized by `FileOperationGateway`.
- One large provider step still occupies one worker until it completes and remains atomic for cancellation reporting.
- A provider step whose read was abandoned (ADR-0058) runs to completion on its pool thread and its result is dropped; no thread, timeout, or `LongRunning` option is added for it.
- Required argument validation remains synchronous before scheduling. Unexpected defects fault the returned task and must be observed by its existing owner; lifecycle cleanup is tracked separately by Issue #59.

## Migration and removal

This decision supersedes only the synchronous-caller portions of ADR-0010 and ADR-0014. Their port, provider, identity, failure, and cancellation decisions remain active. Future synchronous Windows-side adapters use this boundary; naturally asynchronous providers await their native APIs and do not wrap them in it.

## Executable proof

`WindowsLocalIoExecutionBoundaryTests` uses a deterministic manual scheduler to prove both directory reads and mutation inspection return before provider work runs and use the same boundary. The complete Infrastructure.Windows, Application, and Architecture suites prove adapter outcomes, gateway serialization/cancellation, and dependency ownership. The final canonical CI gate remains the merge-readiness proof.
