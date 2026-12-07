# ADR-0099: Complete bounded work with impact-scoped evidence

Status: accepted

Date: 2026-12-07

Issue: #623. Accepted under hide's explicit instruction to audit and reset the rule
documents while preserving AYANE's architectural and mechanically enforced guarantees.

## Context

ADR-0061 and hide's 2026-11-28 clarification already select proof within a layer and
reuse unchanged successful units. Other normative text still required every UI state,
every transfer failure for every command, a full gate at readiness, and repairs to
unrelated findings. Old ADR cadence and an approximately 383 KB PROJECT_STATE mixed
current work with completed tasks, expired approvals and obsolete model assignments.
Repeated source/binary censuses, measurement loops and duplicated closure records
also grew beyond the decisions they supported. This delayed usable feature completion.

The problem is conflicting execution guidance, not weak compiler, ownership, type,
dependency, destructive-operation or gate requirements. Read-only work can still
introduce malformed-input, resource, credential and lifecycle risks; its actual
boundaries must be proved without automatically inheriting unrelated mutation suites.

## Decision

The existing [development workflow](../DEVELOPMENT_WORKFLOW.md) is the single owner
of work-unit selection, verification execution/reuse, stop conditions and reporting.
Entry files link to it. It requires one coherent usable outcome, the smallest proof
that establishes all its affected contracts, and completion when that proof and
required review are resolved. A new concrete gap is required before expanding scope.

This decision clarifies and supersedes conflicting execution wording in QLT-010/011,
TST-007/008 and the command matrix, CS-013 measurement guidance, compatibility entries
and earlier ADR proof-cadence statements. It does not remove their applicable behavior
obligations. Historical initial-implementation results remain historical. ADR-0061
still controls the full/deep/manual-only cadence; no second orchestrator or gate exists.

Reuse is justified by a successful result, tested revision and relevant input/dependency
comparison. Date, commit identity, base movement, publication or a different reviewer
alone do not invalidate it. Normal source-controlled work does not require a complete
repository hash/PDB/binary census. Stronger binding is selected for concrete stale-build,
copied/native-artifact or uncommitted-input risks. Release manifests, 96-hour deep-proof
freshness, dependency audit, CodeQL alert readback and applicable environmental proof
remain required by their existing owners.

PROJECT_STATE holds only the current checkpoint, stage interlock and links to the
active work/evidence. The former text is retained as a dated historical archive in
the same directory so its relative links retain their meaning. Reports and ADR
implementation ledgers do not become today's authorization or mandatory work queue.
One linked task record normally carries attempts, results, remaining work and cleanup;
separate reporting Issues/PRs or four duplicate documents are not mandatory.

## Protected invariants

AYANE remains: one canonical mechanism; one mutable-state owner and immutable
snapshots; enforced dependency direction; validated boundary types and closed states;
external effects only through their declared adapters; UI forwarding rather than
business decisions; positive and negative checker proof; no suppression/baseline;
explicit ADR/waiver rules and truthful execution claims. Coverage and mutation
thresholds, Complete mutation level, compiler/nullable/analyzer policy, destructive
confirmation/identity/containment and the canonical full gate are unchanged.

An unrelated failure is neither waived nor repaired automatically. A required
candidate failure still blocks acceptance; security findings retain SEC-013's rule.
Proven equivalent/unobservable mutants remain counted and explained. Passing the
required score does not create a zero-survivor obligation.

## Alternatives rejected

- Weakening gates or declaring read-only features risk-free would lose applicable proof.
- Requiring all suites or all native states for every change repeats unrelated evidence.
- Introducing a test-selection platform, mandatory model team or new reporting framework
  adds another mechanism without an established need.
- Deleting old failures or rewriting historical results would destroy traceability.
- Keeping contradictory instructions behind a general reminder leaves agents with
  multiple competing procedures.

## Rationale from external literature

OpenAI's [harness engineering](https://openai.com/index/harness-engineering/) describes
a short repository entry map, linked knowledge and mechanical architectural constraints.
We adopt that context structure, not its autonomous review loops or merge policy.
Anthropic's [context engineering](https://www.anthropic.com/research/effective-context-engineering-for-ai-agents)
supports concise relevant context and clear instructions rather than accumulating
all historical material in the active prompt. Neither source establishes a speedup here.

[The Practical Test Pyramid](https://martinfowler.com/articles/practical-test-pyramid.html)
supports proving behavior at an appropriate low layer and avoiding duplicated higher-tier
coverage. [Optimizing Test Placement for Module-Level Regression Testing](https://www.microsoft.com/en-us/research/wp-content/uploads/2017/02/cloudtestoptimizer.pdf)
shows why coarse module dependencies can select irrelevant tests. We apply dependency
reasoning within existing projects; we do not implement that paper's algorithm or
claim automated safe test selection.

## Migration and proof

Update the conflicting normative text and ADR index in one documentation change.
Retain the old PROJECT_STATE body exactly beneath an explicit historical header.
Preserve the current stage markers and every protected rule ID/status. Inspect the
actual scripts/workflows to distinguish review procedure from executable enforcement.
Record the full file inventory and dispositions in the linked audit.

Selected verification is text/link/diff review and normal Commit checks. No executable
checker, workflow, source, test, dependency, threshold or package changes, so no product
build/tests, full CI, coverage, mutation or new tool fixtures are justified. Verify the
archive preservation, index status/link agreement and unchanged protected declarations.

## Consequences

The current agent must explain actual impact and uncertainty instead of following a
universal checklist. Completion state distinguishes a component, a usable trial,
technical/user acceptance, main integration and release. Future rules stay concise
and reference the single procedure. This changes neither pending feature acceptance
nor authorization to resume paused development, and asserts no measured time saving.
