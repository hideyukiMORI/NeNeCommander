# Async Stop cancellation failures — December 2, 2026

Issue: [604](https://github.com/hideyukiMORI/NeNeCommander/issues/604).
Status: selected technical proof complete; local save, publication, integration and cleanup pending.

## Problem, invariant and canonical mechanism

The search536 host investigation independently reproduces a defect in accepted main
AsyncWorkOwner: ordinary and Escape cancellation callbacks both throw, both actual
runs and their token cleanup finish, but the finally exception replaces the earlier
failure. No real user operation or native UI is used for this reproduction.

Extend the same AsyncWorkOwner.StopAsync. Reserve one terminal task before invoking
callbacks, close admission synchronously, request both cancellations synchronously,
and retain each cancellation failure. The reserved task always waits for both starting,
running or completing runs and their observation/disposal. Reentrant and repeated Stop
calls receive the same outcome; they cannot take the other cancellation away. Ordinary
work overlap and the sole Escape interrupt remain unchanged. Worker faults continue
through the existing observer and last-fault latch, not a new error-history mechanism.

Cancel catches only AggregateException and ObjectDisposedException, the documented
[CancellationTokenSource.Cancel exceptions](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtokensource.cancel?view=net-10.0).
Single failures retain their original exception; dual failures retain both original
causes. Empty aggregates and callback OperationCanceledException remain failures.
A task reservation can post a continuation even for an idle owner; synchronous Stop
completion was never promised. Controlled tests confirm completion under a pumped
caller context and preservation of the original work-observation/disposal context.

## Impact selection and results

This is a shared lifetime mechanism, so selection includes every AsyncWorkOwner case
and direct WindowShutdown/OtherPaneNavigationHost consumers. It changes no provider,
filesystem, command, dependency, native adapter or input mapping. No full/deep CI,
all-layer mutation, unrelated product suite or new Preview is requested.

| Unit | Result |
| --- | --- |
| Original product03 | Three new cases fail at the intended assertions: lost dual cancellation, separate reentrant outcome, lost callback set. Build has zero warnings/errors. |
| Initial correction04 |58 selected owner/WindowShutdownOwner cases pass, zero skips. |
| Boundary05 and context06 | Five exception/admission boundaries and two caller/observation-context cases pass. |
| Static07 | Formatting passes; conformance rejects broad catch under CS-017. Original failure is retained. |
| Specific cancellation08 | Twelve affected Stop cases pass, including injected premature source disposal plus interrupt callback failure. |
| Static09 | Targeted formatting,112-rule conformance and24-case security registry checks pass. Complexity retains only the preexisting Help nesting4/3 finding. |
| Coverage11/readback12 |70 selected cases pass, zero skips. Owner98/98 and direct shutdown2/2 branches; all1,779 inputs unchanged. |
| Independent read-only review12 | No additional required correction in final product delta and four new test files. No reviewer execution or editing. |
| Mutation13/readback15 |106/107=99.06542056074767% at original90. Killed92, Timeout14, Survived1; CompileError20 and standard block-filter35 remain outside score. All inputs and report source reconcile, normal DLLs restored. |
| Normal App14 | Locked restore/build pass with zero warnings/errors. Four normal layer DLLs match App consumers; Presentation matches the accepted mutation/restoration hash. No UI execution. |

The unchanged successful earlier cases are reused unless their actual dependency changed.
Coverage is a separately selected proof of the shared Stop branches, not a whole-layer
percentage. Original03 source is retained at its exact recorded hash: baseline owner
plus the original new test bytes. Initial source-recovery checks10/10a failed to match
uniform line endings;10b restored mixed trailing endings and matched the original hash.
No failed source candidate was represented as an original. Final changed source is
snapshotted in source11 together with the accepted base and input manifest.

## Commands and retained evidence

The permanent root is `D:/NeNeCommander/evidence/stop-faults-20261202` and generated
output is `D:/NeNeCommander/outputs/stop-faults-20261202`. Each stages file records exact
expanded command arguments, timestamp and exit; raw stdout/stderr and TRX remain.
The initial search reproduction is source19/run21 in search-design-20261202.

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/stop-faults-20261202/run-selected.ps1 -Attempt 03-original -ExpectedTestExit 2 -Restore
pwsh -NoProfile -File D:/NeNeCommander/evidence/stop-faults-20261202/run-selected.ps1 -Attempt 04-fixed -Filter 'FullyQualifiedName~AsyncWorkOwner|FullyQualifiedName~WindowShutdownOwner'
pwsh -NoProfile -File D:/NeNeCommander/evidence/stop-faults-20261202/run-selected.ps1 -Attempt 05-boundaries -Filter 'FullyQualifiedName~AsyncWorkOwnerStopBoundaryTests'
pwsh -NoProfile -File D:/NeNeCommander/evidence/stop-faults-20261202/run-selected.ps1 -Attempt 06-contexts -Filter 'FullyQualifiedName~AsyncWorkOwnerStopContextTests'
pwsh -NoProfile -File D:/NeNeCommander/evidence/stop-faults-20261202/run-selected.ps1 -Attempt 08-cancel-boundary -Filter 'FullyQualifiedName~AsyncWorkOwnerStop'
pwsh -NoProfile -File D:/NeNeCommander/evidence/stop-faults-20261202/run-static-07.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/stop-faults-20261202/run-static-09.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/stop-faults-20261202/run-coverage-11.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/stop-faults-20261202/run-mutation-13.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/stop-faults-20261202/run-app-14.ps1
```

These are evidence references, not commands to overwrite prior attempts. The code/tests
have no test-clock/sleep dependency, native input or user-file access. Controlled injected
sources do not claim actual CTS misuse occurs in the production host.

## Publication and completion state

hide explicitly approved the saved new-Issue body and destination, then instructed
continuation. This supersedes the initial automatic publication refusal. The connector
returned403; the same approved payload was created through the existing GitHub CLI as
Issue604. The approval/creation receipt is issue-approval01. No approval is pending for
that Issue. Selected technical acceptance is complete. Product PR publication, main integration and
cleanup have not yet been claimed by this checkpoint.

The search branch separately corrects three experimental bugs and retains its failed
originals. This product change alone does not accept search536 or ADR0097. After its
acceptance, the exact corrected owner must be composed into the search experiment.
Native UI close, process termination, real search validators/settings/native preview,
resource-byte limits and visual/input handoff remain distinct unproved scopes.

## Final selected acceptance

Mutation13 completes in167.12seconds. The remaining1686 swaps two pure local references
in null-coalescing order only after the both-nonnull case has already been handled.
The remaining null/null, A/null and null/B states are identical under that swap.
Independent read-only review confirms this equivalence. It remains Survived in the
107 denominator; no test, exclusion, threshold or score is altered to hide it.
The raw whole-project instrumentation includes an outside-scope compile warning before
Stryker applies its mutation filter; readback15 verifies zero scored mutants outside the
changed owner. Compiler errors and standard filter records are not counted as detections.

App14 completes under successful13/restoration/input guards. Its normal four-layer DLL
parity and Presentation proof binding pass. All1,779 inputs match. Required local selected
proof is complete; native UI/release proof remains unclaimed. Repository save/publication,
main integration and completed-work retention/cleanup are the remaining lifecycle steps.
## Save-time whitespace correction

The normal commit hook rejected one trailing blank line in the new StopFailure test.
Save-whitespace17a retains the refusal and before/after hashes. Only trailing newline
bytes changed after the1,779-input proof; test tokens and behavior are identical, so
successful proof is reused. Source11 preserves the exact originally tested bytes.

## Integrated product and permanent raw evidence

hide explicitly approved the exact10-file3ae2a0f payload, prepared PR body and GitHub
destination, including normal squash integration. This supersedes automatic push refusal18;
approval19 records it. hide then gave continuing authorization for similar normal work,
recorded in standing-approval20 and the normative development workflow. The Issue-body
approval and later code/document approval are distinct and both resolved.

PR605 is squash-integrated as main2de7dbdd163be5b264396dacac30f056fe0b239a, exactly
tree-equal to accepted3ae2a0f. Main-sync22 confirms clean local synchronization. Draft,
readiness and exact-head merge receipts20–22 are retained; no full/deepCI or successful
product-test repetition was needed. The connector's403 write limitation used the existing
CLI with the same approved payload; no automatic refusal was bypassed.

Cleanup-preflight23 inventories8,471files/2,335,165,859bytes,0links,0untracked and0active
references;1,619ignoredfiles are generated inputs/outputs. Raw-preservation24 retains
all6,176generated/rawfiles/2,321,619,130bytes by14same-volume directory renames under
`D:/NeNeCommander/evidence/stop-faults-20261202/completed-raw-24`. The original output
root is absent. Every old-to-new prefix and count/byte check is in raw-relocation24.
Tracked source remains in product branches/commits and original verified source11;
unique failed sources/results are retained. Search source30/31 binds permanent source11,
so this relocation does not invalidate its owner input. Search independently proves42
host/pump cases plus one nine-error shutdown case, retaining old-owner control32's8/9
failure; this is local search evidence, not production search acceptance.

The now-clean604 worktree is reused only for this completion documentation and will be
removed after this documentation PR is integrated. Its removal receipt is kept beside
main-sync22/retention24. Source branches and permanent evidence remain. No cleanup
approval rejection is pending; unfinished search and other worktrees are retained.
