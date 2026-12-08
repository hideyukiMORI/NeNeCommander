# Proposed CodeQL acceptance boundary — December 8, 2026

Issue: #631. Base: main daf08b4. Status: proposal only; permanent adoption blocked.

## Reviewable outcome

ADR-0102 proposes keeping every query, owned source and raw alert visible while
allowing an evidence-based nondefect disposition through the existing PR review.
The proposed requirement is applicable successful analysis and complete API readback
with zero unresolved/actionable owned findings. Actual defects, vulnerability
advisories, compiler/nullable/analyzer rules, mutation, destructive safety and release
freshness remain unchanged. No alert dismissal, exclusion, baseline or query hiding.

A necessary independent read-only policy review at 11:33:25 JST identified two
ambiguities. The proposal now explicitly keeps fixes pending until applicable
successful analysis, and accounts for all owned findings in that analysis/readback,
including outside edited files. Candidate/default-branch evidence and the existing
release freshness remain distinct. The reviewer edited no files or ran tests.

The source ownership review and original failed CA2000 alternative remain in the
[exact originating candidate record](https://github.com/hideyukiMORI/NeNeCommander/blob/7f62743f608e50d3984fa71a31e9ab36f80906d9/docs/quality/2026-12-08-pane-preview-connection.md).
This proposal does not individually accept those findings or #536's unfinished feature.

## Automatic approval rejection

At 11:35 JST automatic approval rejected the intended permanent adoption across
ADR-0102, SEC-008/013, ADR-0031, release procedure, workflow/index and current state.
Its reason was that this changes the security acceptance boundary, and continuing
development authorization alone was insufficient evidence of explicit approval for
that change and scope. The rejected command never started: the #631 tree remained
clean and its preparation script did not exist. No normative rule, executable gate,
scanner setting or product source was changed by that attempt.

The safe follow-up only publishes this inactive proposal and its review corrections.
It does not retry adoption through another mechanism. Permanent adoption requires
hide's specific approval, followed by the normal reviewed PR path. Until then,
ADR-0031's existing raw-zero requirement and blocked feature acceptance remain.

## Selected proof and retention

This change contains only an inactive ADR proposal, its proposed-index entry and this
record. Select text/link/diff review and normal Commit checks; no product suite,
coverage, mutation, build or CI is applicable. No analysis or alert state is changed.
Exact verification results will be added after execution.

Worktree: D:/NeNeCommander/worktrees/issue-631-codeql-policy.
Output: D:/NeNeCommander/outputs/codeql-policy-20261208.
Retain both while approval and this task remain unfinished. The #536 worktree/output
and hide's beta.6 trial remain untouched. No completed-task cleanup is due.

Text/link review checks all three proposal documents and 105 local link targets;
the exact count is retained in proposal-review.json. The first diff check reported
one extra ADR-index EOF blank line; normalizing that one EOF produces exit 0.
No product input or accepted rule changes. The proposed state, fixed-pending clause,
all-owned scope, candidate/default distinction and release freshness are explicit.

The first commit reaches successful conformance/security scans but stops on the
staged new ADR's extra EOF blank line. The earlier unstaged diff did not inspect
that untracked file. A premature publication attempt then pushes only the unchanged
base branch; GitHub refuses PR creation because no commits differ. Neither result
is claimed as a completed commit or PR. All three proposal files are now normalized
before staging and the cached whitespace check is selected explicitly.
