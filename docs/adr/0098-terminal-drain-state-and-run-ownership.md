# ADR-0098: Return one terminal drain state and keep run completion local

Status: accepted

Date: 2026-12-07

Accepted by the project design owner for the authorized main-based implementation.

Implementation Issue: [#620](https://github.com/hideyukiMORI/NeNeCommander/issues/620).
The lifecycle comparison originated in #536; this decision does not accept or activate
its separate search/preview feature.

## Context and invariant

The #601/#607 corrections establish ownership before external work and complete caller
composition; #604/#617 preserve independent cancellation and worker failures. They prompted
review of the whole lifetime contract, without establishing an operational failure rate.

Keep AsyncWorkOwner as the sole framework-task owner. Every admitted task remains owned
through actual completion, observation and cleanup. Cancellation requests completion; it
does not prove completion. Continuing actions and normal close must not proceed after an
owned worker defect. Existing fatal reporting and typed provider outcomes remain unchanged.

## Decision

Revise the terminal contract and every main caller atomically:

1. Reserve each run before cancellation/work factories. Completion releases that run's
   Task/CTS references and completion barrier without clearing the parent's ordinary or
   Escape slot. The parent retains at most two completed handles until replacement or
   parent release. Admission uses the existing completion boundary and single lock.
2. Preserve immediate actual-task observation, ordinary/Escape admission, terminal Stop,
   observer-before-drain completion and synchronous reentry guarantees. No input queue,
   additional lock order or scheduling layer is introduced.
3. StopAsync returns the same terminal Task<WorkDrainState> to repeated/reentrant callers.
   After cleanup and the observation attempt, it returns NoObservedTaskDefect or
   TaskDefectObserved. This describes worker defects, not business success or delivery
   of fatal notification. A null state is a programming defect.
4. Independent cancellation callback failures still fault that task after both runs drain,
   preserving original single/multiple causes. Already observed worker defects remain in
   Fault diagnostics and immediate observation; do not rethrow them through another owner.
5. WorkDrainState.Combine is the sole result combination rule: either defect refuses
   continuation. Public record cases use CS-002/ADR-0073 closure and retain value equality.
   Discarding/upcasting the typed task is allowed only when cleanup immediately terminates,
   never as proof that a subsequent action or normal close is safe.
6. Keep Fault for diagnostics and live admission. Do not use a later Fault reread as a
   second terminal control channel or add notification history/deduplication registries.

## Callers and ownership

| Main caller | Contract |
| --- | --- |
| CommanderWindow.StopAsync | Return the pane result and always perform existing session/settings cleanup in finally |
| CommanderApplication.ShutdownAsync | Combine window/startup results, preserving window then startup cleanup and gateway disposal in nested finally |
| WindowShutdownOwner | Invoke final close only for NoObservedTaskDefect; own cancellation/drain/close exceptions through the existing owner |

The implementation has one owner, one typed terminal result and one combination rule.
No unfinished search source or dependency is imported. The search Draft's lane/selection
callers must adopt this same contract before further feature activation; their separate
migration must include raw Task upcasts and delegates, not only StopAsync name matches.

App's existing nested-finally exception precedence remains. This decision does not add an
all-causes aggregate across separately failing window/session/startup/disposal stages.
Production fatal reporting can terminate the process; withheld normal close is not recovery
or a survival promise. OS shutdown, process kill and dispatcher loss remain outside ADR-0071.

## Normative reconciliation

This decision replaces only the terminal return/reference-release clauses of ADR-0030,
the two-run drain composition in ADR-0058 and the successful-close condition in ADR-0071.
Their other guarantees remain, including ownership before factories, actual-task observation,
independent cause retention, cleanup ordering and the sole final-close callback.

## Alternatives and consequences

A three-class extraction isolated Task/CTS operations but removed no lifetime state and
still depended on the caller-held lock; its extra shared references did not justify it.
Rethrowing every worker defect from Stop republishes an already observed defect through
an outer owner. Keeping post-drain Fault reads makes every caller reconstruct the terminal
contract. Moving callbacks outside the lock or adding a scheduler requires a different
start/cancel/dispose protocol without an established benefit. Starting/completing states
and actual-task admission express existing guarantees and cannot simply be removed.

Task<T> can still upcast to Task, so source inventory and consumer tests remain necessary.
Completed handles are bounded and heavy references are released; no memory or performance
improvement is claimed. The caller must still include all render work in its owned task.
Removing this contract requires an atomic owner/delegate/caller/test/normative replacement.

## Verification and adoption

The [Issue620 quality record](../quality/2026-12-07-terminal-drain-state.md) binds the final
migration to the prepared main candidate, affected behavior, branches, mutation, actual-host
observations, public record closure and normal builds. Original failures remain retained.
Focused proof under ADR-0061 must account for every affected consumer; otherwise the full
canonical gate is required. Successful units with unchanged relevant inputs are reused.
No gate/threshold is changed, and no full CI, release or physical-input proof is inferred.
