# ADR-0102: Review nondefect CodeQL findings without hiding analysis

Status: accepted

Date: 2026-12-08

Issue: #631; originating feature #536. hide explicitly approved adoption on
2026-12-08 after reviewing PR #632's proposed acceptance boundary. This decision
addresses the search/preview candidate's concrete acceptance conflict; it does
not accept that feature or any unresolved finding.

## Context

SEC-013 allows a fix or constitutional decision for lower-severity findings, while
ADR-0031 and the release procedure require zero open owned CodeQL alerts. The existing
security-and-quality suite reports both potential defects and optional style changes.
Some warnings can contradict established callback/resource contracts:

- Alerts 162/163 call repeated stopped checks constant. Existing ordinary/Escape
  disposal-reentry tests reach those exact checks and prove Stop can occur between
  them, including exact resource-disposal counts.
- Alert 164 concerns the check after label callbacks. Its original test attribution
  was wrong; the new source-label reentry test reaches the actual warned position
  with Stop active. The earlier preview-retirement test belongs to a different guard.
- Alert 166 suggests using for a lease deliberately transferred to the result.
  Unconditional using would invalidate that result. The simpler catch/rethrow
  alternative fails the protected CA2000 build rule, so it was restored. Successful
  native pixel-oracle tests show the returned lease must remain live. Failure cleanup
  within result construction remains a direct source-ownership argument, not a
  claim that native wrapper-failure tests exercised that branch.

The [current task record](https://github.com/hideyukiMORI/NeNeCommander/blob/7f62743f608e50d3984fa71a31e9ab36f80906d9/docs/quality/2026-12-08-pane-preview-connection.md#codeql-location-review-and-source-label-reentry--december-8-1125-jst)
owns the raw analysis, exact source, counterexamples, independent review and rejected
experiment. Adoption does not close an alert, represent a new analysis, or turn a
failed build/deep review into success. Individual findings need the review below.

A blind raw-zero requirement can encourage deletion of necessary guards or changes
that only obscure code from a query. Conversely, treating every warning as optional
can conceal real defects. The acceptance boundary rejects both outcomes.

## Decision

Keep the existing CodeQL configuration, all owned source, security-and-quality suite,
successful analysis requirement and API alert readback. Accept the selected CodeQL
unit only when every owned finding in the applicable analysis/readback is either
fixed with applicable proof and analysis or has
an explicit evidence-backed nondefect disposition in the existing task/PR review.
Unknown, partially understood and actual security/resource/ownership defects remain
blocking at every severity. A nondefect disposition is not accepted residual risk
or permission to postpone fixing a known defect. Account for findings outside the
task's edited files too; task scope, severity or age alone cannot exclude an owned
finding from disposition in a selected CodeQL unit.

For each nondefect claim, the existing record must identify the alert/query and
analysis revision, exact affected behavior and consumers, why the query's assumption
is false or its suggested style is unnecessary, meaningful counterexample/ownership
proof, and the reviewer conclusion. A stylistic suggestion needs a concrete
semantics/resource/readability assessment; its note severity alone is insufficient.
Equivalent examples elsewhere, aggregate coverage or green unrelated tests cannot
establish a disposition. Add independent review for concrete unresolved high-impact
ownership/security questions, as this task did; do not add a mandatory routine stage.

Keep raw findings visible and report raw open, fixed-but-not-yet-reanalyzed,
reviewed-nondefect and unresolved counts separately. Do not dismiss alerts, disable
queries, change severities, add source exclusions, create a baseline/allowlist or
rewrite safe code merely to evade detection. A populated review field does not
mechanically prove the assessment is true. Existing PR review owns that judgment.

Fixed-but-not-yet-reanalyzed findings remain pending for CodeQL acceptance; they are
neither resolved findings nor reviewed nondefects. Acceptance requires successful
analysis applicable to the accepted owned-source inputs and complete API readback
for that analysis/ref. A persisting alert is assessed from that result. Unchanged
evidence reuse remains governed by ADR-0061/0099. Candidate/default-branch observations
stay distinct. ADR-0110 removes any fixed expiry or blanket requirement for
a report. This decision governs findings and the interpretation of selected results.

Reuse only a disposition whose relevant code, tests, contracts and query semantics
remain unchanged. Changed behavior or contradictory evidence reopens it. New findings
are reviewed on their own facts; this ADR does not pre-accept a rule or a source path.
Use one task record, without a permanent per-alert exemption registry or extra
reporting Issue. If an upstream analysis fix becomes available, use the existing
pinned-tool update path and affected proof; no ad hoc alternate scanner substitutes
for canonical analysis.

This decision supersedes only ADR-0031's raw-zero interpretation for
proved nondefects and the matching release wording. For a selected CodeQL result require
successful applicable analysis plus zero unresolved/actionable owned findings,
with every retained raw alert visible and specifically accounted for. Actual defects,
vulnerability advisories, compiler/analyzer/nullable rules, destructive safety,
and mutation thresholds remain unchanged. ADR-0110 governs release evidence.

## Rejected alternatives

- Delete a post-callback guard or dispose a successfully transferred result to obtain
  zero alerts: violates behavior and resource ownership.
- Hide findings through query/source configuration, dismissal or a baseline: loses
  current evidence and permits defects to survive without review.
- Ignore notes or accept all claimed false positives: severity and a claim establish
  neither semantic equivalence nor safety.
- Add a custom analyzer/model or retry unrelated deep suites for each finding:
  increases mechanism and execution scope without proving the disputed behavior.
- Automatically accept the originating alerts by adopting this ADR: the final
  candidate still needs applicable analysis and individual dispositions.

## Consequences

Review must distinguish scanner execution, raw findings and semantic acceptance.
The principal risk is an incorrect nondefect assessment. Exact-location proof,
concrete ownership analysis and independent review where the risk warrants it are
required defenses; uncertainty remains blocking. Raw findings stay available for
later contradiction. Normal release/native/design acceptance remains separate.

## Migration and removal

Automatic approval initially rejected adoption because continuing development
authorization did not explicitly cover this security acceptance change. hide then
approved the concrete PR #632 boundary with "承認！" on December 8. The existing
[task record](../quality/2026-12-08-codeql-policy.md) preserves both events.

Adoption aligns SEC-008/013, ADR-0031's precedence, release wording and the existing
workflow/index/current-state references in one PR. This is the sole current CodeQL
acceptance path; prior raw-zero wording records its historical decision only.
Record individual dispositions in the same feature task evidence and inspect its
actual applicable analysis/readback. The index's ADR-0061/0099 cadence and reuse
precedence remains in effect.

This policy change accepts no #536 finding, failed check, native/design proof or
feature integration. It changes no scanner configuration, executable checker or
alert state. Those separate unfinished boundaries remain explicit in Draft #613.

## Executable proof

This adoption changes no executable checker and selects text/link/diff review plus
the normal Commit checks only. The current security-check/prove-security protection
of suite, build mode and generated-only exclusion remains unchanged. Existing
behavioral counterexamples are linked above; no new product run is selected merely
for prose. If an executable check is later changed, its positive/negative fixtures
must be changed and run through the existing canonical mechanism before activation.
