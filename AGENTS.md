# NeNe Commander Agent Constitution

Status: normative

This file is the mandatory entry point for every human or AI development session in this repository. The project codename is `NeNe Commander`.

## Non-negotiable operating rule

The repository is governed as code. Follow the normative documents and select verification from the actual change impact before running it (hide, 2026-10-12; ADR-0061). Documentation/comment-only work starts no CI and needs no build, product tests, coverage or mutation. Ordinary behavior changes need the affected build/tests and directly impacted boundaries. A substantial feature or shared-contract change needs the full canonical gate when focused proof cannot establish its wider impact:

```powershell
pwsh -NoProfile -File ./eng/check.ps1
```

Full quality and deep-review CI run only through explicit `workflow_dispatch`; no push, PR readiness or schedule starts them. Dependency review runs at readiness only when dependency inputs change. Record the selected scope and why it is necessary in the PR. [ADR-0110](docs/adr/0110-optional-review-evidence.md) makes supplemental Deep Review, CodeQL and separate audit reports optional for integration and release. Evidence has no fixed expiry. Release artifacts and environmental checks remain required. A successful deep review already includes the full gate, so do not repeat quality for the same inputs.

Keep work in a draft PR until review-ready; Ready does not request full testing. Issue PRs may target main directly, with integration branches optional. Main still requires a PR and squash merge and blocks force pushes/deletion, but has no unconditional required CI check. Use the workflow's standard Git lifecycle and `eng/merge-pr.ps1` for normal integration (ADR-0100). Verify the applicable evidence before merging. Reuse successful evidence when its relevant code/tests/dependencies/tooling inputs are unchanged; commit, push, base movement or merge alone is not a reason to repeat it. Use QLT-008's measured-gap review for coverage, preserve the protected mutation thresholds and never suppress failures. Local commit hooks retain `eng/check.ps1 -Mode Commit`. See ADR-0061 and `docs/DEVELOPMENT_WORKFLOW.md`.

After a fresh clone, run `pwsh -NoProfile -File ./eng/bootstrap.ps1` once to verify the pinned SDK and enable the repository-owned Git hooks.

## Required reading order

Read this file, the current `docs/PROJECT_STATE.md` and `docs/DEVELOPMENT_WORKFLOW.md` completely. Then read the documents governing the affected area in the order below. This is an index, not an instruction to reread every ADR, report or unrelated rule for each task. Follow relevant links when a decision or dependency requires them; reuse unchanged context within the session.

1. [Project charter](docs/PROJECT_CHARTER.md) — product intent and non-goals.
2. [Project state](docs/PROJECT_STATE.md) — what may truthfully be changed now.
3. [Architecture constitution](docs/ARCHITECTURE_CONSTITUTION.md) — dependency and ownership law.
4. [Command model](docs/COMMAND_MODEL.md) — the sole execution paths for behavior.
5. [Project layout](docs/PROJECT_LAYOUT.md) — where every kind of code belongs.
6. [C# coding rules](docs/CODING_RULES.md) — mandatory language subset and design rules.
7. [Quality gates](docs/QUALITY_GATES.md) — executable definition of done.
8. [Test strategy](docs/TEST_STRATEGY.md) — mandatory behavioral, adversarial, coverage, and mutation proof.
9. [Security model](docs/SECURITY_MODEL.md) — threats, explicitly requested diagnostics, and response law.
10. [Development workflow](docs/DEVELOPMENT_WORKFLOW.md) — change procedure and evidence.
11. [Commit conventions](docs/COMMIT_CONVENTIONS.md) — Issue, branch, commit, and PR law.
12. [Keyboard model](docs/KEYBOARD_MODEL.md) — Vim-first navigation contract.
13. [Filesystem boundaries](docs/FILESYSTEM_BOUNDARIES.md) — Windows, UNC, and WSL safety.
14. [Design handoff](docs/DESIGN_HANDOFF.md) — boundary with Claude Design and ChatGPT design tools.
15. [Glossary](docs/GLOSSARY.md) — canonical terms; synonyms are not invented.

Architectural decisions live under [docs/adr](docs/adr/README.md). Temporary exceptions live under [docs/waivers](docs/waivers/README.md). Neither an ADR nor a waiver may disable compiler errors, nullable analysis, warnings-as-errors, the canonical gate, destructive-operation safety, or dependency-direction checks.

## Session protocol

1. Read this file and `docs/PROJECT_STATE.md` completely.
2. Read the normative documents relevant to the requested change.
3. Inspect the current tree and existing changes before editing; preserve unrelated work.
4. State one usable outcome, its acceptance boundary, the invariant and the single canonical mechanism affected. Finish that unit before expanding into adjacent improvements.
5. Add or update the affected behavior and conformance proof in the same change. For documentation alone, review the text, links and diff. For factual updates, cite the supporting evidence in the PR. [Zero CI checks are expected](docs/DEVELOPMENT_WORKFLOW.md#verification) and do not block readiness or merge.
6. Run affected behavior and dependency-impact tests. Before merge, verify the evidence required by the selected ADR-0061 scope; request the full canonical gate only when the wider impact requires it.
7. For security-sensitive behavior, update and run the affected threat cases. Additional deep review is optional under ADR-0110. Do not run all-layer mutation for minor changes or tooling-only edits.
8. Report the exact commands run, their result, and any remaining environmental proof that cannot run locally.
9. When automatic approval blocks cleanup of completed work, follow [the cleanup handoff procedure](docs/DEVELOPMENT_WORKFLOW.md#blocked-cleanup-and-daily-reports): end the daily report and its delivery summary with `! hide実行待ち：後片付け`, exact targets and one ready-to-run command for hide. Carry the pending record into the handoff until deletion is confirmed; do not retry a rejected action through another mechanism.

The [workflow](docs/DEVELOPMENT_WORKFLOW.md) is the single owner of execution scope, evidence reuse, stop conditions and completion reporting (ADR-0099). Keep one current task/evidence record and link it; do not create a new reporting Issue, four parallel reports, a whole-repository hash census or another review loop at every step. Add stronger provenance or independent review only for a concrete unresolved risk. Read-only features still prove their actual input, resource and lifecycle boundaries; unrelated destructive suites are not inherited by proximity.

Work directly as the current agent by default. Follow the workflow's
[agent operation and token efficiency](docs/DEVELOPMENT_WORKFLOW.md#agent-operation-and-token-efficiency):
preserve quality, then choose the lowest expected total token cost using the capabilities
available for the task. Do not fix model names, versions or role assignments in
standing rules. Historical state, old approvals and completed evidence are context,
not new authorization or today's work queue.

## Absolute prohibitions

- Do not add production code while `docs/PROJECT_STATE.md` says `Production code: prohibited`.
- Do not introduce a second way to perform an existing operation.
- Do not access files, shell APIs, settings, time, randomness, or process-global state outside their declared boundary.
- Do not put domain or application decisions in XAML code-behind.
- Do not add a dependency, suppression, baseline, generated artifact, or broad utility module without its prescribed approval path.
- Do not claim a gate is active unless it executes in `eng/check.ps1` and CI.
- Do not add an unpinned GitHub Action, suppress a vulnerability advisory, commit a secret, or send repository content to an external review service without an accepted security ADR.
- Do not treat `\\wsl.localhost`, `\\wsl$`, UNC, removable media, or network paths as if they had local NTFS semantics.
- Do not hard-code final visual styling before an approved design handoff. Use semantic resources and tokens.

If a requested change conflicts with this constitution, stop that part of the change and propose an ADR. Convenience and deadlines are not exceptions.
