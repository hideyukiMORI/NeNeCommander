# Continuous development handoff — December 7, 2026

Status: active under hide's continue-until-stopped instruction. Work in one current agent.

## Current bounded product correction

Issue617 is technically accepted locally in `D:/NeNeCommander/worktrees/issue-617`,
branch `fix/617-concurrent-work-faults`, based on main6606e75. The existing AsyncWorkOwner
retains independently observed ordinary/Escape failures together under its existing lock.
The first exception and each observer argument stay original. Success/cancellation of a
sibling, admission closure, observation/disposal and Stop draining are preserved.

Original02 has4intended failures and4passing controls. Fixed03 passes78cases/0skips,
build0warnings/errors, owner96/96branches and RecordFault10/10. Static04's LF-only failure
is retained and normalized05; behavior is unchanged, so reuse03. Canonical CS-013 has
0findings with unresolved-invocation limits. Binding06 matches1788inputs and3normal
consumer pairs. Exact tested bytes and original logs remain in
`D:/NeNeCommander/evidence/concurrent-work-faults-20261207`.

Final correction: commit08 rejected Boolean mode parameters; build10/format11 rejected
three missing test argument null guards. Original failures remain. Final13 passes only
the8changed cases/0skips and RecordFault10/10;70unchanged cases from03are reused. Final14
format/CS-013 pass, and15matches1788inputs with only the test changed since06 and3normal
consumer pairs unchanged. Use accepted-final-15 as the current binding. Earlier96/96
coverage stays labelled with03's original test source; do not combine reports.

Next: normal-hook save, exact diff/evidence review, Draft -> Ready -> squash integration,
clean main synchronization, permanent raw retention and bounded completed-work cleanup.
Do not repeat unchanged successful tests or run unrelated App/native/provider/fullCI.
Keep branches/commits/evidence and unfinished work. No cleanup approval hold exists.
See [quality](../quality/2026-12-07-concurrent-work-faults.md) and
[report](../reports/2026-12-07-development-daily-report.md).

## Completed earlier unit

Help614 product PR615 and closing PR616 are integrated; main6606e75 is the clean base.
Its completed worktree was removed by verified cleanup14. All442raw/generated files /
134,830,391bytes remain under `D:/NeNeCommander/evidence/help-labels-20261207/completed-raw-10`.
No Help cleanup remains. Do not revive the older pending614 closing record.

## Unfinished feature work

Search536/shared previews533/534 stay in `D:/NeNeCommander/worktrees/issue-536-search-design`,
branch `docs/536-search-design`. Draft613 last published4457bd1 contains renderer and
localized projection preparation. The subsequent ordinary-dispatch checkpoint332fffd is
local:17cases pass, while the additional dual-fault case38reproduces the common owner loss.
After617integration, compose the exact corrected owner and rerun only that dependent unit.
The detailed source/reuse/limits remain on the search branch. No normal search input/view
activation or final ADR0097/design acceptance is claimed. Keep all failed originals/output.

Canvas consultation still needs its already-requested destination and an available browser
host; the dedicated tab attempt failed before a tab/brief was created. Physical input needs
an identified isolated environment; no shared keyboard/mouse injection. Existing clipboard561,
AppSDK514 and F6 comparison work remains unfinished with its own restrictions. No new
authorization is inferred from old reports, and no rejected action is retried.
