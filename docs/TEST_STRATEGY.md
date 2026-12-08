# Test Strategy

Status: normative

Tests are executable specifications. Production code is not accepted because it appears correct; its applicable positive, negative, boundary, failure, concurrency and adversarial behavior must be proved at the owning layer. Applicability follows the [development workflow](DEVELOPMENT_WORKFLOW.md) and ADR-0061/0099; these categories do not require every feature to exercise unrelated operations.

Execution cadence follows QLT-015 and ADR-0061: select only the affected behavior and boundary tests, retain local Commit checks, and request full validation for substantial/shared changes when focused evidence cannot establish the wider impact. Documentation starts no CI or product tests. Tooling changes use tool-specific proof. Full-layer mutation is explicitly requested for necessary security integration or release proof, with no periodic run. Reuse successful proof whose relevant inputs are unchanged. Protected mutation thresholds remain unchanged; coverage acceptance follows ADR-0101 and the workflow's gap review.

### TST-001 — Every behavior has an owning test tier

- Status: **active**
- Enforcement: project layout, test mapping, and canonical gate.

Domain invariants use unit and deterministic property tests. Application orchestration uses command, reducer, cancellation, and failure-injection tests. Every provider implements one shared contract suite. Presentation uses mapper, view-model, accessibility-state, and resource tests. Live OS behavior uses isolated integration tests.

### TST-002 — Positive and negative paths are inseparable

- Status: **active**
- Enforcement: review and threat-case mapping.

Every accepted input class has a successful example and every rejected invariant has a minimal counterexample. A feature test set that proves only success is incomplete.

ADR-0073 proves public record closure with the pinned compiler against the actual
four non-host Release assemblies. External abstract derivation and known-case
copy usage must compile; external concrete ordinary/copy/override attempts must
fail for the expected diagnostics. Public abstract requirements are implemented
in probes, so their omission cannot falsely establish closure. The checker also
rejects deliberately reopened fixtures and unrelated compiler errors. Existing
factory/behavior tests and focused root/concrete `with`, equality/hash and payload
tests establish runtime compatibility without calling the structural member.

### TST-003 — Tests are deterministic

- Status: **active**
- Enforcement: forbidden-API scan and repeated deep test.

Tests use injected clocks, identifiers, schedulers, providers, and seeded data. Wall time, sleeps, network state, random seeds, machine order, test order, and user directories are prohibited. A flaky test is a product defect and may not be retried into success.

hide's 2026-11-21 input-isolation instruction also governs separate native
verification and performance observations. Run background test runners or existing
interfaces without injecting keyboard/mouse input into hide's shared interactive
desktop. Do not use shared-desktop Computer Use, global input simulation or
focus-dependent automation for testing. Python does not itself provide isolation.
Native keyboard/focus proof requires a separately isolated desktop/session or VM,
identified in the evidence before collection. Direct command/API proof does not
establish native key routing or focus behavior. Preserve interrupted/uncertain
attempts under their declared stop rules; never retry them into success.

### TST-004 — Property cases use one deterministic generator

- Status: **active**
- Enforcement: test utilities and seed reporting.

Boundary-heavy types use the project-owned deterministic case generator with a fixed default seed and an explicit replay seed in failure output. A second property-testing framework or hidden random source is prohibited.

### TST-005 — Provider contracts are shared

- Status: **active**
- Enforcement: provider contract suite.

Local Windows, UNC, and WSL adapters run the same capability-aware contract. Provider-specific tests add behavior; they do not replace the common contract.

### TST-006 — Concurrency and cancellation are controlled

- Status: **active**
- Enforcement: deterministic scheduler tests and adversarial cases.

Race tests advance explicit barriers rather than relying on timing. They prove reentrancy rejection, cancellation at every operation boundary, active-pane changes during work, stale enumeration results, and late provider completion.

### TST-007 — Failures are injected at every side-effect boundary

- Status: **active**
- Enforcement: port fakes and command tests.

Each changed port or operation supports deterministic failure at the boundaries it
actually owns. For a transfer these include applicable preflight, first/middle item,
verification, source deletion, progress and cancellation boundaries. A read/query port
instead proves its input/enumeration/publication/cancellation/error boundaries; it
does not acquire source-deletion tests. Tests prove the exact typed outcome and any
completed effects. Shared-boundary changes also select the operations that consume them.

### TST-008 — Mutation testing measures assertion strength

- Status: **active**
- Enforcement: pinned Stryker.NET in explicitly requested deep review.

Stryker.NET runs at `Complete` mutation level with no baseline. Domain and Application
must score at least 95%; Infrastructure and Presentation must score at least 90%.
Investigate relevant survivors: missing behavior assertions require meaningful tests
or simpler code. Proven equivalent or unobservable mutants remain in the report and
score with their rationale; they are not excluded to satisfy the threshold. Passing
the required score does not demand zero survivors or an open-ended campaign against
unrelated mutants. Select mutation only for a concrete assertion-strength gap,
applicable trust-boundary change or release requirement; reuse unchanged successful
units. A focused diagnostic score is never presented as a whole-layer score.

Stryker.NET runs with `test-runner: vstest` declared once in `stryker-config.json`, and every mutation test project references `Microsoft.NET.Test.Sdk` so the isolating VSTest host is present (ADR-0048). The pinned MTP runner reuses one host across mutants and does not isolate static mutants, so its verdicts depend on process scheduling rather than on assertion strength. Canonical test execution stays on Microsoft.Testing.Platform under ADR-0006; only the mutation tier uses the isolating host.

### TST-009 — Coverage measures execution and exposes missing proof

- Status: **active**
- Enforcement: canonical report-integrity checks and acceptance review.

Collect raw branch coverage for Domain, Application, Infrastructure and Presentation
through their owning test projects; retain uncovered lines as well as branch counts.
The collector and report checks establish measurement integrity, not assertion quality.
ADR-0101 removes the former package percentage cutoffs. The workflow's
[coverage gap review](DEVELOPMENT_WORKFLOW.md#coverage-gap-review) decides the changed
behavior from critical-case proof, actual reachability and explained residual risk.
A passing test total or mutation score never substitutes for a missing critical case.

Keep tests focused on observable contracts at their owner. Do not manufacture invalid
private state, call compile-time structural members or duplicate suites only to reach
100%. Useful trusted-producer fail-closed tests remain valuable. Existing central
exclusions under ADR-0008 are unchanged; a new exclusion requires an ADR and cannot
hide product logic. Original failed measurements remain historical facts.

### TST-010 — Adversarial cases are first-class tests

- Status: **active**
- Enforcement: `eng/adversarial-cases.json` mapping and filtered test run.

Every registered threat ID appears in at least one test using `TestProperty("ThreatId", "ADV-NNN")` and category `Adversarial`. Removing or renaming a case without updating the threat model fails conformance.

### TST-011 — Destructive tests prove containment first

- Status: **active**
- Enforcement: test harness and cleanup assertions.

Mutation tests use a unique resolved OS temporary root. Live WSL and UNC tests require explicit dedicated roots. No live UNC tier is wired into the canonical gate; gate tests prove the UNC reader through an injected enumerator and never touch the network (TST-003). The separately requested [Issue #291 observations](reports/2026-10-18-unc-measurement-fixture-daily-report.md) use a dedicated NAS and a read-only public-API fixture; they are scoped environment measurements, not a live UNC gate, mutation proof or complete WinUI/release proof. The follow-up [Issue #297 host observations](reports/2026-10-18-unc-window-close-daily-report.md) exercise actual WinUI system close and process exit with the existing owners; they remain independent host evidence rather than full product composition or release proof. Setup and cleanup both reject roots, homes, repositories, mount roots, ancestors, links that escape the root, and ambiguous provider identity.

### TST-012 — Test output is complete evidence

- Status: **active**
- Enforcement: CI logs and deep-review report.

A failed seed, threat ID, provider, capability set, operation step, and typed outcome are emitted without secrets. Deep-review reports record tool versions, commit, start time, conclusion, and every skipped environmental tier.

## Applicable test matrix for a changed command

Check which of these contracts the command or changed shared dependency actually has:
valid success; validation rejection; provider capability denial; empty/multi-item
selection; cancellation before/during/after effects; collision decisions; partial
completion; progress ordering; repeated invocation; active-pane changes; normalized
adapter failure. Prove affected contracts and reuse unchanged successful cases.
For read-only search/preview, select result/input bounds, stale results, cancellation,
provider errors and applicable parser/resource/input ownership; collision resolution,
overwrite consent and source deletion apply only if the change reaches those mechanisms.
Document a non-obvious exclusion or dependency uncertainty; do not add an irrelevant
case merely to fill a matrix cell. Keep destructive safety and shared-contract proof
complete within the actual impact.

## Deep-review cadence

`.github/workflows/security-deep-review.yml` runs only on explicit manual dispatch for a justified security-integration or release need. It includes the canonical gate, adversarial tests three consecutive times, vulnerability review and mutation testing, so the same full gate is not requested a second time. Any single failure fails the workflow; there are no automatic retries that convert failure into success.
