# Quality Gates

Status: normative

ADR-0061/0099 select verification by change impact through the single [development workflow](DEVELOPMENT_WORKFLOW.md). `eng/check.ps1` (default `Merge` mode) remains the single full validation definition, requested for substantial features/shared changes when focused proof is insufficient. It is not required for every PR. Documentation starts no CI; isolated changes use affected tests; executable tooling changes use the affected tool's proofs. `-Mode Commit` remains local conformance/security/whitespace validation and does not claim product-test coverage. The obligations below define applicable proof, not a requirement to replay every tier for every change.

## Gate sequence

The ADR-0075 CS-013 checker is a standalone measurement tool, not a gate stage.
`pwsh -NoProfile -File ./eng/measure-complexity.ps1 -Mode Inspect` measures every
in-scope working-tree C# source. It returns 0 for conformity, 1 for retained
findings and 2 for input/tool failure; inspect both the exit code and the fresh
`artifacts/complexity/Inspect/result.json`. `-Mode SelfTest` runs only its own
boundary/negative fixtures. It uses the pinned SDK compiler without restoring or
building product projects. Global adoption requires resolving current findings
and a separate change through the existing gate, with its own negative proof.
Use it when the changed responsibility needs complexity proof or a census is explicitly
requested; its whole-tree default is not a mandatory step for an unrelated change.
Follow CS-013 and ADR-0099 when separating affected findings from unrelated debt.

The canonical gate stops at the first failing stage:

1. pinned SDK and repository-state validation;
2. policy and conformance validation;
3. deterministic theme-import parity, then locked dependency restore evaluated with the Release build configuration;
4. formatting verification;
5. Release build with warnings as errors;
6. external record-case compiler proof, then deterministic unit and contract tests;
7. architecture and conformance tests;
8. coverage collection, report integrity and uncovered-location evidence;
9. clean generated-output and dependency-lock proof.

Both modes run secret, script-safety, workflow-supply-chain, NuGet-audit-policy and adversarial-registry checks. Full negative proofs/build/tests/coverage run only when the selected scope requires the full gate. Mutation and CodeQL run through explicitly requested `eng/deep-review.ps1` when supplemental review is selected under ADR-0110. There is no periodic run. Deep review includes the full gate and satisfies it for unchanged inputs.

In `policy-foundation`, stages 3–9 are not silently skipped: production code is prohibited and the conformance gate proves that no solution or implementation is being represented as complete. The atomic transition described in `docs/PROJECT_STATE.md` activates all implementation stages.

### QLT-001 — One gate everywhere

- Status: **active**
- Enforcement: `eng/check.ps1` and CI workflow.

Local verification and CI share one full script and the same mode definitions. ADR-0061 determines when the full gate is required; targeted evidence is sufficient for a bounded change when its recorded scope establishes the impact. Commit mode alone does not prove behavior. Successful proof is reused while its relevant inputs remain unchanged.

### QLT-002 — Compiler and analyzer findings fail the build

- Status: **active**
- Enforcement: `Directory.Build.props`, `.editorconfig`, and conformance scan.

Nullable analysis, compiler warnings, .NET analyzers, and adopted style diagnostics are errors. Warning suppressions, severity downgrades outside the root configuration, and warning baselines are prohibited.

### QLT-003 — Formatting is verified, not repaired by CI

- Status: **active**
- Enforcement: `dotnet format --verify-no-changes` during implementation.

Formatting is deterministic from the root `.editorconfig`. Contributors format before committing; the gate never mutates source to obtain success.

### QLT-004 — Dependencies are reproducible

- Status: **active**
- Enforcement: pinned SDK, central package versions, package lock files, and locked restore.

The SDK is exact. Package sources are cleared and explicitly declared. Every package is allowlisted by project and centrally versioned. Lock-file drift fails the gate.

### QLT-005 — Behavior is proved at its owner

- Status: **active**
- Enforcement: matching unit, property, contract, and integration tests.

Every behavior change adds proof at the lowest owning layer. Bug fixes include a test that fails without the fix. Tests assert observable contracts, not private implementation details.

### QLT-006 — Architecture is executable

- Status: **active**
- Enforcement: `eng/architecture.json`, `eng/conformance.ps1`, and architecture tests.

Project existence, references, package use, forbidden APIs, source form, presentation boundaries, and token use are machine checked. A prose-only architecture rule is incomplete unless marked impossible with an explicit review proof.

### QLT-007 — Every custom gate has a negative proof

- Status: **active**
- Enforcement: `eng/prove-gates.ps1` and `docs/quality/GATE_PROOFS.md`.

A custom check is not trusted until a minimal invalid fixture makes it fail for the intended rule and a valid fixture passes. Gate changes update both proofs in the same change.

The ADR-0073 record-closure check runs after Release build through
`eng/verify-record-closure.ps1`. Its positive and deliberately reopened fixtures
run through `eng/prove-gates.ps1 -Rule CS-002` and the full proof entry. These use
the SDK-bundled compiler without a new package or project; Commit mode stays
lightweight and does not invoke product builds or external compilation.

### QLT-008 — Coverage exposes gaps for acceptance review

- Status: **active**
- Enforcement: canonical report-integrity checks and PR acceptance review (ADR-0101).

The four owning projects retain raw branch/line counts and uncovered source locations.
Coverage percentage is a diagnostic, not a package-wide pass/fail threshold.
`eng/verify-coverage.ps1` fails on failed test execution, missing current reports,
missing/duplicate packages and invalid or inconsistent measurements. It reports
measurement success separately from behavioral acceptance; even 100% requires review.

Follow the workflow's [coverage gap review](DEVELOPMENT_WORKFLOW.md#coverage-gap-review)
for the changed responsibility and directly affected consumers. Unproved critical
success/refusal/boundary behavior or an unexplained relevant gap blocks acceptance.
Concrete type/invariant proof may explain an unreachable defense; ordinary gaps need
an explicit behavioral rationale. Keep that review in the existing task record and
reuse only while relevant inputs remain unchanged. No per-branch permanent allowlist,
baseline or arbitrary replacement percentage is introduced.

This replaces the former numeric coverage enforcement; semantic sufficiency is a
review responsibility, not an equivalent automated guarantee. Existing central
coverage exclusions remain unchanged and require an ADR to alter. Mutation thresholds,
compiler/analyzer guarantees and applicable native/release proof remain protected.

### QLT-009 — Environmental proof is named honestly

- Status: **active**
- Enforcement: CI job separation and release checklist.

Live WSL, UNC, removable-drive, high-DPI, high-contrast, and packaged-app checks are explicit environment tests. A unit-test pass does not claim those behaviors were exercised. A check that has not run is recorded as not run, never as passed. No live UNC tier is wired into the gate; its reader tests use an injected enumerator. The dedicated NAS/public-API and independent WinUI host observations in Issues #291/#297 are bounded environmental evidence, not a complete live UNC gate or full product proof.

The Windows UI release confirmation is defined by ADR-0054: hide uses the product daily at the development scale and, before a release is declared, on a day hide is present, sets one monitor to 100 or 200 percent and switches high contrast on once, exercises the panes, address, status, key hints, the `Ctrl+W` helper, and the `F2`/`F7`/`F8` modals, and restores the settings. Issue #94 tracks that single confirmation. When evidence is recorded it is taken with `eng/ui-evidence/Invoke-UiEvidence.ps1` in `-Mode Observe`, which sends no input; the launcher is not part of `eng/check.ps1` or CI, never establishes merge readiness, and records every skipped cell with its reason (ADR-0052). Narrator speech evidence, 150 and 300 percent cells, the taskbar seam, the eight-scheme matrix at every scale, and a dedicated environment are not release requirements.

ADR-0079's first-Preview exception is historical. hide reported completing the one-time
#94 confirmation on 2026-11-19; the [manual record](quality/2026-11-19-manual-screen-and-f6-check.md)
states its limits, including the unrecorded exact scale and absence of independent
captures. Do not mark that check pending again from an old report or repeat it for
every PR. Recheck an affected visual/input behavior when a later change requires it;
automatic release requirements remain unchanged.

### QLT-010 — Greenfield means no baseline


- Status: **active**
- Enforcement: repository scan.

Analyzer, formatting, architecture, dependency, coverage, and test-failure baselines
are prohibited. A failure in the selected change or its required gate blocks acceptance
until corrected; do not suppress it or describe a failed gate as passed. An existing
unrelated finding is recorded with its ownership and impact, not silently accepted as
a new baseline and not automatically added to the current task. Under ADR-0061/0099,
it does not require unrelated repairs or broad reruns for a bounded change. Evidence
that it affects the candidate or a protected invariant changes that scope; SEC-013
still governs security findings. CS-013's standalone/review status remains explicit.

### QLT-011 — UI changes prove interaction states

- Status: **active**
- Enforcement: presentation tests and design review.

Every UI change selects from keyboard focus, selection, inactive-pane rendering,
busy, cancellation, error, high contrast, localization expansion and design-token
states according to the changed behavior and shared consumers. Prove every affected
state; reuse successful unchanged proof and explain any uncertain boundary before
expanding. A label/layout correction does not automatically require every modal,
provider and command state. Snapshot images alone cannot prove interaction, and
mapper/unit tests cannot establish native focus or physical input. Apply QLT-009
to the environmental evidence actually needed for this change or release.

### QLT-012 — The verified tree is reproducible

- Status: **active**
- Enforcement: clean-tree comparison in CI.

Restore, generation, build, and test must not modify committed sources or lock files. Build output stays in ignored locations. Generated differences fail CI.

### QLT-013 — Deep review is requested for the applicable risk

- Status: **active**
- Enforcement: `eng/deep-review.ps1` and manual CI.

[ADR-0110](adr/0110-optional-review-evidence.md) makes Deep Review optional for integration and release. Evidence does not expire on a timer. Assess relevance using the changed inputs and the behavior under review. A successful deep review includes full canonical validation. Reuse that result for unchanged inputs. No schedule runs these tiers.

### QLT-014 — Restore and build evaluate the same configuration

- Status: **active**
- Enforcement: `eng/check.ps1`, `eng/conformance.ps1`, and negative gate proof.

The canonical gate performs its single locked restore with `Configuration=Release` before the Release build. Configuration-conditional runtime and build packs must be resolved on a clean runner; a default-configuration restore followed by a Release `--no-restore` build is prohibited.

### QLT-015 — Verification follows the actual change impact

- Status: **active**
- Enforcement: `eng/conformance.ps1`, focused negative fixtures, CI workflows, PR evidence and the main ruleset.

Follow ADR-0061. Quality CI is `workflow_dispatch` only and always runs the unchanged full command when explicitly requested. Deep review is also manual-only. Dependency review runs at PR readiness only for the protected dependency-path set. Documentation-only changes start no CI. Do not substitute skipped jobs or synthetic success for actual evidence.

Main retains required PRs, squash-only integration, resolved threads, no bypass actors and force-push/deletion protection. It has no unconditional required status check: review the selected evidence before merging. Record the chosen scope and justification in the PR. Only relevant input changes invalidate evidence; workflow stage, new commit identifiers or unchanged docs do not. No daily integration or Draft-to-Ready full run is mandatory.

## Test tiers

| Tier | Runs in the explicitly requested full gate | Purpose |
|---|---:|---|
| unit and property | yes | domain values, reducers, policies, key mapping |
| provider contract | yes | every adapter against the same behavioral contract using isolated fakes/temp roots |
| Windows local integration | yes on Windows CI | real filesystem and shell behavior in a test-owned temp root |
| WSL live integration | no; separate opt-in tier | selected declared cells in a registered distro and dedicated `NENE_COMMANDER_WSL_TEST_ROOT` |
| UNC/removable hardware | no; selected environment proof | capability/failure behavior on controlled infrastructure when the changed scope requires it |
| WinUI accessibility/visual | no; selected environment proof | affected native focus/layout/input states; the one-time release confirmation is ADR-0054, not a mandatory Narrator/DPI/theme matrix |

## Changing a gate

A gate change requires an ADR, updated documentation and positive/negative proof of the affected tooling. Under ADR-0061, use the bounded proof tools and local Commit checks; do not run unrelated product suites merely because a gate changed. Changing test expectations to conceal a failure in unrelated work is prohibited.
