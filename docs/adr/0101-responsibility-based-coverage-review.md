# ADR-0101: Review coverage gaps by behavioral responsibility

Status: accepted

Date: 2026-12-08

Issue: #629. hide requested an expert-persona assessment of the coverage policy,
then instructed: "最適な運用条件に整えて". This decision activates the reviewed
operating model; it does not accept unfinished search/preview work.

## Context

The #536 Application run at revision 5471bb0 passed 1,738 tests in 9.204 seconds
but measured 3,091/3,442 branches (89.80244044160371%), below the then-required
100%. That result remains a historical failure under its original policy. Later
Preview tests do not create a new whole-Application percentage.

QLT-008/TST-009 applied package-wide numeric cutoffs: 100% for Domain/Application
and 90% for Infrastructure/Presentation. A branch's risk does not follow its layer
or its contribution to that fraction. Coverage establishes execution, not assertion
strength, combinations of event ordering or physical input correctness.

The independent QA/test-design consultation and source inspection found both
valuable missing behavior proof and structurally constrained defenses. A new
arbitrary percentage would not distinguish them. A permanent per-branch exception
ledger would add maintenance and baseline risk while still requiring semantic
review of every rationale.

## Decision

Use the existing coverage entry to collect and validate raw evidence; use the
existing task record and PR acceptance review to decide the changed behavior.
Remove the four package-wide coverage percentage cutoffs. This explicitly replaces
their mechanical pass/fail guarantee with a reviewed behavioral acceptance rule.
Do not describe the new mechanism as equivalent automated enforcement.

The single owner of execution and acceptance procedure remains
[Development Workflow](../DEVELOPMENT_WORKFLOW.md#coverage-gap-review).
QLT-008/TST-009 declare this division; no new task system, per-branch allowlist,
persistent waiver registry or alternative integration route is introduced.

### Machine responsibility

The canonical coverage entry still runs the four owning test projects and retains
their raw Cobertura reports. A fresh output directory for each invocation prevents
fallback to a previous successful file. Test failure, missing/duplicate package,
malformed XML, invalid or inconsistent rates/counts and missing current reports
fail the tool. Validate the owning package separately from incidental coverage of
its dependencies.

Save a companion summary with raw line/branch counts, rates and uncovered source
locations, including unexecuted lines with no conditional branch. Preserve partial
successful reports if a later package fails. CI retains the raw reports and summaries.
A summary always says behavioral acceptance requires review, even at 100%.
Successful collection is never reported as proof that all critical boundaries pass.

### Review responsibility

For the changed responsibility and directly affected consumers:

- Prove all applicable critical success, refusal and boundary cases with meaningful
  assertions. These include destructive consent/identity/containment/verification,
  untrusted input and resource limits, ownership, cancellation, stale completion and
  affected input/focus correctness. Any missing critical proof blocks acceptance,
  regardless of percentage, test count or mutation score.
- For structurally unreachable defenses, identify the actual type, invariant or
  call restriction and its evidence. Preserve a useful fail-closed test where it
  catches a meaningful trusted-producer defect. Do not fabricate runtime states or
  remove a guard just to make a number rise.
- For other uncovered code, explain the observable behavior, existing proof and
  why the residual risk is acceptable. An unexplained or uncertain relevant gap
  remains unresolved. Group gaps governed by the same invariant or behavior;
  do not create one record per line or an all-repository census.

Keep the rationale in the existing task record with the measured revision and
commands. Reuse only after comparing relevant source/test/dependency/tool inputs.
A prior review is not a permanent exemption. Raw counts, original failures,
compiler guarantees, coverage exclusions, mutation thresholds and release/native
requirements remain unchanged.

### Concrete #536 consequences

| Responsibility | Required disposition |
|---|---|
| Foreign or stale pane receipt | Prove rejection without reading/dispatching through an obsolete authority. |
| Ranking cancellation and resource limits | Prove applicable cancellation, limits and publication outcome at the owner. |
| Invalid UTF/read/display observations | Keep meaningful positive, negative and cross-fact contract tests. |
| Unknown closed ReadEnd case | Use ADR-0073 compiler closure plus the existing trusted-friend fail-closed proof; no call merely to exercise a structural member. |
| History identity following exact immutable pane identity | Examine actual reachability before claiming redundancy or deleting a condition; currently not proven unreachable. |

Neither the consultation nor this policy makes #536 ready. Its relevant gaps,
security findings, native input and design acceptance remain separately accountable.

## Rejected alternatives

- Keep fixed 100% indefinitely: easy to enforce, but it can force tests of
  implementation accidents without establishing the real behavioral obligations.
- Replace 100% with 90% or 95%: a percentage cannot distinguish a missing deletion
  safeguard from a structurally unreachable fallback.
- Accept 89.80% because all tests passed: existing tests can omit required behavior.
- Keep exact-source branch exemptions in a permanent JSON ledger: a checker can
  validate the presence of an explanation, not its truth; stale approvals risk
  becoming an implicit baseline.
- Remove coverage collection: this would hide useful evidence of missing tests.
- Use mutation as a substitute for boundary/native proof: assertion mutation has
  its own scope and cannot establish those environmental or semantic facts.

## Consequences

Review judgment becomes an explicit part of coverage acceptance. Its main risk is
a missed or incorrectly classified gap. Visible raw reports, named critical
contracts and a recorded rationale make that risk reviewable; they do not eliminate
it. No measured speedup is claimed. Stop when the required behavior and affected
gaps are resolved, rather than iterating toward a package percentage.

The changed responsibility defines the review scope, not the project directory.
ADR-0061/0099 evidence reuse and manual-only full/deep execution remain. Changed
tooling selects its focused positive/negative proof, not unrelated product suites.

## Migration and removal

Atomically update AGENTS, QLT-008, TST-009, the workflow, current state and the
existing coverage runner. Remove its numeric cutoff table and threshold-success
messages. Keep the same collector, projects, settings, canonical invocation and
coverage exclusions. Wire focused QLT-008 proofs into the existing proof entry and
retain reports in the existing manual workflows.

This supersedes the coverage-cutoff/ratchet wording of QLT-008/TST-009 and the
preservation of those numeric cutoffs in ADR-0008/0061/0099. It does not supersede
their exclusion boundaries, execution scope, provenance or no-suppression rules.
QLT-010 still prohibits baselines; reviewed current behavior with visible gaps
does not grandfather a failed test, unknown safety condition or prior percentage.
Protected mutation scores and all other gates are unchanged.

Do not relabel old runs. New acceptance uses this decision's explicit review while
retaining old results as measured. Product changes still require their own owning
proof; this policy/tool change does not rerun or accept them.

## Executable proof

`eng/prove-gates.ps1 -Rule QLT-008` exercises report parsing and collection with
fixed synthetic reports and injected runner outcomes: raw counts and gap identity,
0%/100% without an acceptance shortcut, dependent-package separation, invalid and
inconsistent metadata, missing/current/stale outputs, failed tests and preserved
partial reports. Wiring/retention fixtures cover the canonical entry and manual CI
artifact steps. The full gate invokes the same proof. Existing real report parsing
checks collector-format compatibility without rerunning product tests.

Normal Commit checks and text/link/diff review complete this tooling unit.
Full/deep CI, product builds/tests and mutation are not selected merely to change
this gate. No runtime dependency or package is added.

## Sources

[Google Testing Blog, Code Coverage Best Practices](https://testing.googleblog.com/2020/08/code-coverage-best-practices.html)
describes coverage as an indirect signal and recommends examining uncovered behavior
in context rather than imposing a universal number.
[Martin Fowler, Test Coverage](https://martinfowler.com/bliki/TestCoverage.html)
likewise uses coverage to locate missing tests rather than certify test quality.
These sources support the decision method; neither establishes a safe percentage
or proves this repository's acceptance.
