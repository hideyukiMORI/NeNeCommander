# File clipboard investigation daily report — November 30, 2026

Status: ongoing investigation under hide's continuous-development instruction.
Issue#561; no product implementation, accepted clipboard ADR, visual handoff,
publication or Explorer acceptance. The separate#560final native acceptance28is
running with unchanged inputs. All original failures and unique evidence are retained.

The invariant is that a clipboard offer exchanges bounded paths and an explicit
intent, never overwrite consent or verified-copy/source-deletion authority. Paste
captures the active listed destination and must use the existing operation gateway.
The [boundary proposal](../design/2026-11-30-file-clipboard-contract.md) details
capture, cancellation, exact offer lifetime and whole-source completion reporting.

| Work | Recorded result |
| --- | --- |
| Public Issue/code/official API investigation | Existing F5/F6 path and missing clipboard boundary identified; transport/lifetime must be selected by ADR. |
| Claude design consultation | Detailed export01automatically refused. Public-only02approved, then HTTP429weekly100%; resetDecember1,01:00JST. No model output, cost or design approval. |
| Isolated station04/08 | Offline builds pass. Named runs06/07stop at creation(error5); null create-only09stops(error183). No clipboard API ran. Two read-only source reviews require no correction. |
| Memory codec12/13 | Both builds0warnings/errors.13records38managed checks including50000seeded corruptions and6native comparisons, then the preserved header-gap count failure.12/13remain failed runs. |
| Native characterization14 |21fresh ownedHGLOBALinputs exactly read back;3canonicaloffset20forms match,18other-offset forms disagree. Completed measurement exit0is not all-case compatibility success. |
| Read-only reviews16/19 | No required correction in codec measurement/conclusions or capture/completion proposal. No executions or product changes by the reviewer. |
| Documentation checkpoints11/17 |7d58644/eab9fd6saved through normal hooks;112rules/security24pass. Only text/diff review is required for these repository edits. |

The unexpected native offsets remain limited to this observed environment and known
synthetic payloads. No Windows internals/root cause/other-build compatibility is
claimed. All native allocations belong only to the helper. No user's clipboard or
file is read, saved, overwritten, restored, copied or deleted by the experiments.

The sole code involved is diagnostic source outside production in the D evidence
root plus a copied normal Domain assembly. Candidate bounds are proposals, not a new
product restriction. Exact hashes, original failures, structured commands, result
rows and environmental limits are indexed in the
[quality record](../quality/2026-11-30-file-clipboard.md) and
[handoff](../handoffs/2026-11-30-file-clipboard-handoff.md).
Evidence: D:/NeNeCommander/evidence/file-clipboard-20261130.
Outputs: D:/NeNeCommander/outputs/file-clipboard-20261130.
Worktree: D:/NeNeCommander/worktrees/issue-561-clipboard.

The next implementation depends on#560acceptance/base reconciliation and one selected
transport/lifetime ADR. Actual Explorer proof needs an isolated environment or
separately authorized controlled clipboard testing. The failed station experiment
must not be relaxed to reuse an existing station. Requested design advice remains
usage-limited; hide's acknowledgement of the approval explanation is not a new
external-data permission. Continue unaffected technical work without retries that
consume unavailable Claude allowance. No cleanup is due for this unfinished work.
