# Coverage acceptance by behavioral responsibility

Issue: #629. Date: 2026-12-08. Base: main `6067c4366587bd5f69e607afbdef67fcd22b1f21`.
This is the single task/evidence record for the policy and tooling change.

## Outcome and boundary

hide first requested an expert-persona assessment of the 1,738-pass/89.80%
Application result, then instructed: "最適な運用条件に整えて".
[ADR-0101](../adr/0101-responsibility-based-coverage-review.md) records the decision.
The independent QA/test-design consultation recommended report integrity plus
behavioral gap review over a permanent branch-exemption ledger.

The existing coverage entry retains the same collector, four owning projects,
settings and canonical-gate call. Numeric coverage cutoffs are removed. Strict
report checks and uncovered-line/branch summaries make the evidence reviewable;
the existing task/PR review owns semantic acceptance. This intentionally changes
the mechanical guarantee; it does not claim the former cutoff still executes.

Critical success/refusal/boundary proof remains mandatory, and unexplained relevant
gaps block acceptance. No production/test source, package, suppression, exclusion,
mutation threshold, native/release condition or automatic full/deep trigger changes.
The only new source files are the bounded coverage report/collection and tool-proof
scripts. No persistent per-branch allowance registry or additional reporting workflow
is introduced.

## Selected verification

Tooling proof covers collection/result failure, current versus stale report files,
exact package/count/rate consistency, gap identity, 0%/100% without a behavioral
acceptance shortcut, dependent-package separation, preserved partial evidence and
canonical/CI artifact wiring. Normal Commit checks cover current conformance/security/
whitespace. Text/link/diff review covers the normative transition and approval.

| Unit | Command | Result |
|---|---|---|
| Initial parser/collection proof | `pwsh -NoProfile -File eng/prove-gates.ps1 -Rule QLT-008` | 40/40; December 8 10:46:26.002–10:46:28.073 JST, 2.070 s, exit 0; proof-01. |
| Added wiring/retention proof | Same focused command after the wiring fixtures changed | 47/47; 10:51:50.628–10:51:52.410 JST, 1.782 s, exit 0; proof-02. |
| Final partial-result proof | Same focused command after adding the later-project-failure fixture | 48/48; 10:54:15.092–10:54:17.290 JST, 2.197 s, exit 0; proof-03. |

Each invocation's exact command, start/end/duration, exit and log is retained under
`D:/NeNeCommander/outputs/coverage-policy-20261208/`. The tool fixtures create no
product objects and execute no product suite. Successful disposable fixture roots
are cleaned only after an exact resolved-root check.

The original #536 Application XML was read with the new parser without running tests.
The retained compatibility-01 read took 3.076 s at 10:55:25.279–10:55:28.355 JST. It reconciles the original 3,091/3,442 branches and retains 1,034 uncovered line/branch locations with requires-review status;
that is format/integrity evidence, not acceptance of #536. The original failed
threshold verdict and later separate Preview evidence remain in #536's own record.
No synthetic updated whole-Application percentage is claimed.

## Scope and reuse

Product, dependency, mutation and exclusion inputs are unchanged from the base.
Their successful evidence is not re-executed merely for this policy/tool change.
Full/deep CI and product build/tests/coverage/mutation are not selected. The two manual
CI workflows gain only pinned coverage-artifact retention, including partial output
after failure; no new trigger or action version is introduced. Their readiness
dependency-review path remains applicable under the existing workflow rules.

The workflow records the changed responsibility, relevant gaps and concrete rationale
in one task record. Useful cases stay; unknown reachability is not a structural proof.
A percentage or a green collector is not a quality certificate, and no old review
becomes a permanent baseline for changed code.

## Remaining acceptance

Final focused proof passes 48/48. The independent read-only review at 10:54:15 JST found no blocking issue in the policy, implementation, evidence distinction or canonical/CI wiring. It ran no tests and made no edits. Text/diff review and 151 local Markdown link checks pass. Normal Commit checks, PR state and guarded integration results will be recorded on the existing Issue/PR after execution; integration remains blocked until those required results are observed. #536, physical keyboard/IME, Canvas
acceptance and release remain outside this policy unit. Preserve this unfinished
worktree and output until integration and evidence retention complete; then use the
existing bounded cleanup procedure, retaining branch/commit history.
