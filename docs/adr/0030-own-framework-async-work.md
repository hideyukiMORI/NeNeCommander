# ADR-0030: Own framework asynchronous work through one lifecycle mechanism

Status: accepted

Date: 2026-09-05

## Context

WinUI launch and input events cannot directly await their asynchronous work. `CommanderApplication` and `CommanderWindow` retained raw `Task` fields, but neither field observed a completed fault or closed in-flight work. A gateway defect also left `DualPaneSession` in `OperationRunning` with a cancellation delegate targeting a disposed `CancellationTokenSource`. The next Escape then threw `ObjectDisposedException`, and later work remained frozen.

Expected provider failures are already closed outcomes. This decision addresses unexpected defects and framework lifetime only; it does not turn expected failures into exceptions or invent recovery behavior.

## Decision

Add one framework-neutral `AsyncWorkOwner` in Presentation and use it for both application startup and window pane work. It:

- owns exactly one `CancellationTokenSource` and task at a time;
- rejects overlapping work and any replacement after an observed defect;
- observes the exact task defect once and publishes it through the composition root's defect callback;
- closes in-flight work in cancel, await, dispose order; and
- permits replacement only after successful completion, disposing the prior token owner first.

The App composition root supplies one defect callback that rethrows the preserved exception through the framework context. `CommanderWindow` passes the owner's token through `DualPaneSession`, instead of `CancellationToken.None`, and exposes only `StopAsync` for the application close handler. The close handler awaits window work, then startup work, and releases the gateway in nested `finally` blocks.

`DualPaneSession.StartAsync` separately owns operation state. Its gateway await now resets the cancellation delegate in `finally`; an unexpected defect returns operation state to `Idle` before rethrowing. Successful, expected-failure, confirmation, cancellation, progress, and refresh behavior remain on their existing canonical paths.

## Consequences

- Launch and pane tasks have the same ownership and defect-publication mechanism.
- A fault cannot be mislabeled as success, silently replaced by later work, or leave a disposed cancellation callback reachable.
- Closing a window waits for pane cleanup before the mutation gateway is disposed.
- Input received while pane work is active is rejected by the owner, matching the session's existing freeze invariant without starting overlapping render continuations.
- Framework event forwarding remains the only permitted `async void` boundary.
- ADR-0058 adds one exception to the overlap rejection: while work runs, `TryStartIntent` admits a single `Escape` interrupt beside it, with its own token, and rejects every other overlap; `StopAsync` cancels and awaits both, and a defect in either blocks every later start.
- ADR-0071 makes Stop terminal and corrects the host lifetime assumption above: ordinary `AppWindow.Closing` is synchronously cancelled, one `WindowShutdownOwner` uses this same ownership mechanism to drain, and the final `Window.Close` runs only afterwards. Starting the drain from the final window's `Closed` event did not guarantee message-loop survival.

## Starting ownership clarification — November 30, 2026 (Issue 601)

The existing owner reserves each ordinary or Escape run before calling its cancellation
source factory or work factory. Its existing completion barrier includes that starting
phase. Stop during cancellation allocation prevents unstarted work from being invoked;
Stop reentered by an already invoked work factory retains and drains the actual returned
task. Synchronous throw/null rejection stays with the synchronous caller while releasing
the reservation and any allocated resource. No proxy task delays actual completion or
fault observation, and no caller-specific gate or second ownership route is introduced.

Completion already claimed by the owner is not pending work: cleanup reentry cannot
cancel a disposed source or use the completing ordinary run to admit a new Escape.
Both admission routes recheck terminal Stop after prior completion callbacks. The same
Completion is released only after observation/disposal and reference release. This
clarifies the guarantees above and ADR-0071 without changing their public signatures.

The [focused evidence](../quality/2026-11-30-async-starting-ownership.md) records original
negative regressions, failed intermediate cleanup cases, actual-task/context compatibility,
and directly affected consumers. Execution cadence follows ADR-0061; the historical
full-gate sentence below does not require unrelated tests for this bounded correction.
Actual current-host reachability and physical system-close behavior are separate evidence.

## Rejected alternatives

- Retain raw task fields and inspect them only at process shutdown: defects could remain unobserved for the entire session.
- Add `ContinueWith` calls at each event: this creates unowned continuation tasks and multiple lifecycle mechanisms.
- Catch defects and convert them to typed provider failures: defects are not expected business outcomes.
- Add cancellation sources independently to App and Window handlers: cancellation, await, and disposal ordering would remain duplicated and inconsistent.

## Verification

`DualPaneSessionTests` injects a gateway defect and proves the exact exception is rethrown while operation state and cancellation ownership are released. `AsyncWorkOwnerTests` deterministically prove immediate asynchronous fault observation, synchronous factory-defect propagation and token cleanup, overlap rejection, successful replacement, and cancel → await → dispose shutdown ordering. Application, Presentation, Architecture, conformance, security, and the canonical gate remain required.

## Independent run-fault retention clarification — December 7, 2026 (Issue 617)

The ordinary run and its admitted Escape interrupt can fail independently. The existing
Fault observation retains the exact first defect and, if the other run also faults,
one aggregate containing both original per-run defects. A per-run multi-failure aggregate
is preserved as that run's original observation. Each observer call still receives only
its run's defect. Success/cancellation of a sibling cannot clear or wrap the retained fault.
Admission remains closed after the first observed defect. This clarifies the existing
no-lost-defect guarantee without a second registry or dispatch route. Stop continues to
await observation/disposal; it does not rethrow these already-observed worker defects.
See the [focused evidence](../quality/2026-12-07-concurrent-work-faults.md).

## Terminal drain refinement — December 7, 2026 (Issue 620)

[ADR-0098](0098-terminal-drain-state-and-run-ownership.md) revises the terminal contract
atomically with its callers. Stop returns one WorkDrainState after observation/cleanup;
normal close requires NoObservedTaskDefect. Observed worker defects retain their existing
immediate notification and diagnostics without being republished by an outer owner.
Independent cancellation callback failures still propagate after both admitted runs drain.
Completed runs release their own Task/CTS references; the parent retains at most two
completed handles until replacement/release and admission uses their completion boundary.
All other ordering, reentry, cancellation and host-lifetime guarantees above remain.
