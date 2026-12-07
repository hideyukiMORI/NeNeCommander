# ADR-0098: Return one terminal drain state and keep run completion local

Status: proposed

Date: 2026-12-07

Research Issue: #536. A separate implementation Issue is still required.
This does not accept or activate the search/preview proposal in ADR-0097.

If accepted, this decision revises the terminal return/reference-release clauses of
ADR-0030, the two-run drain composition in ADR-0058, and the successful-close condition
in ADR-0071. Their other guarantees remain. Until adoption, those accepted decisions
and current production behavior continue to govern; no existing ADR is superseded now.

## Context

The #601/#607 corrections concern ownership established before external work and complete
caller composition. The #604/#617 corrections concern independent failure retention.
They justify reviewing the whole lifetime contract, without claiming an operational
failure frequency or treating every correction as a defect in the same class.

AsyncWorkOwner remains the canonical framework-task owner. Its consumers currently need
to understand worker notification, diagnostic Fault and cancellation faults separately.
The search Draft adds post-drain Fault reads/rethrows to decide whether to proceed.
Completion also clears the parent's ordinary/Escape references, coupling child cleanup
to slot replacement. These are concrete reduction targets.

The invariant is that every admitted task remains owned through actual completion,
observation and cleanup; callers must not dispatch new actions or perform normal close
after an owned worker defect. Cancellation is a request, not completion. This decision
changes neither expected provider outcomes nor the fatal observer contract.

## Decision

Keep one AsyncWorkOwner and its existing single-lock admission protocol. Revise its
reference and terminal contracts together with all applicable callers:

1. Reserve a run before cancellation/work factories. Each run releases its own Work/CTS
   references and completion barrier; it does not write its parent's ordinary/Escape
   slots during completion. The parent may retain at most two completed handles until
   replacement or parent release. Admission consults the existing completion boundary.
2. Preserve immediate observation of actual completed tasks, ordinary/Escape admission,
   terminal Stop, observer-before-drain completion and existing reentry guarantees.
   Do not introduce input queuing, another lock order or an extra scheduling layer.
3. StopAsync returns the same terminal Task<WorkDrainState> to repeated/reentrant callers.
   After cleanup and the observation attempt complete, it returns one closed state:
   NoObservedTaskDefect or TaskDefectObserved. The result states whether a worker defect
   was observed; it does not mean business success or successful fatal notification.
4. Independent cancellation callback failures still fault that terminal Task after both
   owned runs drain. Keep their original single/multiple causes. Already observed worker
   defects remain in diagnostics and the existing immediate observer; do not add them to
   the cancellation exception or rethrow them through an outer owner.
5. WorkDrainState.Combine is the single combination rule. Either observed-defect input
   produces TaskDefectObserved. Continuing actions and normal close must consume the
   result. Discarding/upcasting a typed drain is allowed only in a cleanup path which
   immediately terminates; it is not proof that continuation is safe.
6. Keep Fault for diagnostics and live admission. Remove post-drain Fault rereads as a
   terminal control channel. Do not add exception history, notification-delivered flags,
   global deduplication or per-cause ownership registries.

A null result is a programming defect. Public record cases use the existing CS-002 /
ADR-0073 closure mechanism. No new dependency, framework exception adapter or gate is added.

## Caller migration

| Caller | Required result consumption and cleanup |
| --- | --- |
| CommanderWindow.StopAsync | Return pane state while always performing existing session/settings cleanup in finally |
| CommanderApplication.ShutdownAsync | Combine window/startup states; preserve window then startup cleanup and gateway disposal in nested finally |
| WindowShutdownOwner | Request final close only for NoObservedTaskDefect; cancellation/drain/final-close task faults retain existing ownership |
| SelectionWorkLane.StopAsync | Return the owner's state; remove the later Owner.Fault rethrow |
| SelectionWorkFaults / SelectionWorkLanes | Await both lanes; retain independent cleanup failures and combine successful terminal states |
| SelectionActionCoordinator | Cancel pending selection or return before ordinary dispatch when a drained defect is reported |
| CommanderSelectionHost.StopAsync | Combine pane/lane states, always finalize, retain independent cleanup causes and remove pane.Fault recollection |

The selection rows currently exist only in the unfinished search Draft. Main adoption
must migrate every main caller in one implementation PR; it must not import unfinished
search sources. Reconcile the Draft with the same contract before any further feature
activation. Old and new production owners never coexist. Raw Task upcasts and drain
delegates must be included in the consumer inventory, not just methods named StopAsync.

This is not a redesign of every cleanup exception policy. App's existing nested-finally
exception precedence remains, so the proposal makes no new all-causes guarantee across
separately failing window/session/startup/dispose stages. Expanding that contract needs
its own explicit scope. The current owner and selection guarantees remain mandatory.

## Rejected alternatives

- Three-class extraction as the primary change: the concrete trial isolates Task/CTS
  operations but removes no lifecycle state, adds a shared scope/references and still
  depends on a caller-held lock protocol. Passing the same tests is not sufficient benefit.
- Return/rethrow every worker fault from Stop: already observed defects become new outer
  task failures and can be published again. A notification ledger to repair that adds
  responsibilities instead of removing the duplicated terminal decision.
- Keep post-drain Fault reads as the public recipe: every caller must reassemble the
  terminal contract and can choose a different notification or continuation rule.
- Move all callbacks outside the lock or add a scheduler: this requires a new start,
  cancellation and disposal protocol; the comparison has not established its benefit.
- Simplify by dropping starting/completing states or actual-task admission: these are
  existing guarantees, including observable host behavior, not removable test artifacts.

## Consequences

The public return/delegate types deliberately change. Task<T> still upcasts to Task,
so the type system alone does not enforce consumption; caller review/tests remain needed.
A recording observer now causes normal close to be withheld after a worker defect.
Production fatal notification may terminate the process; no recovery or survival is promised.
Retaining completed handles is bounded and releases the heavy Work/CTS references, but no
memory/performance improvement is asserted. The #607 requirement to include render work
in a caller's owned task remains: an owner cannot discover an omitted child task.

## Migration and removal

Create one main-based implementation Issue covering the owner, result, applicable callers,
tests and normative reconciliation. Do not ship each laboratory delta as a separate small
main fix. Remove the obsolete parent-slot completion writes and post-drain Fault control
reads in their owning branches. Keep original diagnostics and failed evidence. Reject
adoption if any caller can continue after discarding TaskDefectObserved.

The laboratory sources are comparison inputs, not a second product mechanism. Reuse their
unchanged evidence only within its recorded source/dependency boundaries. Removing an
accepted revision requires changing owner, delegates, callers, tests and normative result
contract together; it cannot leave a state-returning owner behind Task-only consumers.

## Executable proof and acceptance boundary

The [comparison](../design/2026-12-07-async-work-lifetime-contracts.md),
[owner trials](../quality/2026-12-07-async-lifetime-prototype.md),
[selection consumers](../quality/2026-12-07-async-drain-consumers.md) and
[actual App compilation](../quality/2026-12-07-async-drain-app-proposal.md) retain the evidence.
The trials establish 79 owner/shutdown cases in their candidate, 37 distinct selection
consumer successes by explicit reuse, an actual App project build, one ownership
architecture case and the new record's five external compiler probes. These are separate
observations, not a combined final-product test run or whole-product acceptance.

Before acceptance, bind the reviewed source-level consumer inventory to the final main/Draft product migration.
Prove the affected starting/admission/completion/cancellation/fault paths at the owner,
worker-defect continuation refusal at each action/close consumer, and preservation of
independent cleanup exceptions within the stated contracts. Run changed-source format,
normal affected builds, canonical conformance and new-record closure. Apply existing
branch/mutation thresholds to the selected owner/consumer impact without suppressions.

The [actual host trial](../quality/2026-12-07-async-drain-native-proposal.md) now covers six
scoped App/window shutdown cases and124facts through real system-close events. Held pane,
settings and startup barriers, normal/cooperative close, observed worker defects and each
independent cancellation failure pass. Two cases use actual final close; four refusal cases
are subsequently closed by fixture cleanup. Recording observers and scripted ports remain
explicit; production startup and fatal survival are not inferred. Bind this evidence to the
final normal migration and reuse it while relevant inputs match. No shared keyboard injection,
OS shutdown or process-kill test is required by this proposal.

Select verification under ADR-0061 for a shared public contract. Focused proof must account
for every affected consumer; if it cannot establish the wider impact, run the canonical
full gate. This document starts no CI, changes no gate/threshold and does not claim normal-product native
close, fatal-callback survival, release acceptance or an accepted replacement.

## Main-specific migration preparation

The [main-based preparation](../quality/2026-12-07-async-drain-main-proposal.md) now isolates
five production and seven test files against main5c29c03. Normal main project compilation
succeeds with86affected boundary cases;954handwritten PDB sources and seven normal consumer
pairs are bound. This leaves main's palette and unrelated composition intact. The previous
native proof remains separate because the main dependencies differ, even though both shutdown
method texts match. A local implementation Issue draft is prepared; no Issue or final product
adoption is claimed. This proposed decision remains unaccepted.

The subsequent focused measurement adds five combination/close/null cases, retains86unchanged
cases, and proves the selected owner/shutdown/result branches. Complete mutation reports
123/125=98.40% at the original90aggregate threshold; two source-equivalent survivors remain
scored. A test-only CRLF correction is recorded without rerunning behavior/mutation. These
are still isolated research units, with final main/Draft adoption and normative validation
pending; neither a full-layer score nor accepted replacement follows from them.
