# Rule audit and impact-scoped execution — 2026-12-07

Issue: [#623](https://github.com/hideyukiMORI/NeNeCommander/issues/623).
Decision: [ADR-0099](../adr/0099-complete-bounded-work-with-impact-scoped-evidence.md).
Product baseline: f63f2fc. Documentation only; no source, test, dependency, workflow,
checker, threshold or feature-activation change.

## Scope and method

hide requested an end-to-end audit of rule Markdown and a reset that lets the current
agent complete useful work efficiently while retaining AYANE. The audit reads all
repository entry/compatibility files, normative documents, ADRs, waiver/template
files, gate registry and publishing instructions, plus the two linked historical
CS-013 plans. The inventory below records every original file and disposition.
The global agent instructions were also read and retained; no global or other-project
rules were changed. Dated design/evidence/daily records are historical task evidence,
not a second current rule set. Unmerged proposed ADR-0097 remains in Draft PR #613;
its migration/acceptance is outside this documentation change.

The review uses three perspectives directly in one agent: agent context and completion
control; dependency-based regression selection; and architectural/data-safety invariants.
No specialist persona is represented as an independent reviewer or additional agent.
The actual check.ps1/Commit hook and conformance stage/rule declarations were inspected
to avoid claiming that new prose is a new executable gate.

## Findings and dispositions

| Finding | Resolution |
|---|---|
| Copilot compatibility entry requires a full gate at readiness despite ADR-0061 | Link the single workflow and select full/deep proof only by impact. |
| QLT-011 requires every UI state; TST-007 and command matrix impose transfer boundaries on every port/command | Select actual changed contracts and direct consumers; retain applicable negative/native proof. Read-only work does not inherit unrelated deletion/overwrite suites. |
| QLT-010 can turn any old finding into a feature blocker | Required candidate failures still block; unrelated debt remains recorded, without suppression, baseline or automatic repair detour. |
| TST-008 can imply an endless zero-survivor campaign | Keep Complete and 95/90 thresholds; investigate relevant survivors, retain equivalent/unobservable cases in score, and stop after required proof. |
| Evidence and work expand after success | Workflow names usable outcome, acceptance boundary, reason for expansion and stopping condition; reuse successful independent units. |
| Whole-repository hashes/PDB/binary correspondence and repeated reports become a default | Revision/diff plus relevant dependencies normally establish reuse. Stronger provenance needs an actual artifact/stale-build risk; release manifests remain. One linked task record owns results and cleanup. |
| PROJECT_STATE mixes current instructions with approximately 383 KB of old approvals, stops and work | Preserve the original body in a dated same-directory archive; replace the active file with a compact checkpoint and relevant links. |
| ADR index duplicates accepted decisions under proposed and keeps obsolete reservations | Rebuild from actual Status declarations; reserve unfinished 0097, list 0025 as superseded and add accepted 0099. |
| Earlier ADR proof lists still demand Ready/full/scheduled runs | Explicit precedence notes and corrected scheduled-tier wording retain original implementation scope while applying ADR-0061/0099 to later changes. |
| README/keyboard/security/command docs describe completed behavior as pending | Align file launch, live language, theme picker, overwrite and directory merge with accepted source/PR state. Preserve all capability, consent, identity, effect and residual-race contracts. |
| QLT-009/ADR-0054 still say #94 never ran; test-tier table implies a mandatory Narrator/DPI matrix | Record hide's reported one-time confirmation and its limits; later UI proof follows actual change. Preserve release freshness/CodeQL/artifact obligations. |
| Historical CS-013 census and next-step list appear current | Mark them historical and keep current ceilings, review enforcement and standalone-tool status explicit. |
| Gate registry still says active implementation rules activate in the future | Correct descriptive status only; no check or fixture changes. |

## Protected behavior

One execution path and state owner, immutable snapshots, strong/closed types,
dependency direction, boundary validation and adapter-only effects remain. The mutation
gateway, destructive consent/containment/identity and truthful partial outcomes remain.
Compiler/nullable/analyzer failures, suppressions/baselines prohibition, exact dependency
pins, coverage/mutation thresholds and positive/negative checker proof remain unchanged.
No successful full/deep run is invented and no paused feature is activated.

## Research and application limits

[OpenAI harness engineering](https://openai.com/index/harness-engineering/) supports a
short repository map and mechanically enforced architecture; its multi-agent review
loops and merge policy are not adopted. [Anthropic context engineering](https://www.anthropic.com/research/effective-context-engineering-for-ai-agents)
supports concise relevant context and clear instructions, motivating separation of
current state from history. These are engineering reports, not measured Commander gains.

[The Practical Test Pyramid](https://martinfowler.com/articles/practical-test-pyramid.html)
supports appropriate low-layer behavior proof without duplicating all cases at higher
tiers. [Optimizing Test Placement for Module-Level Regression Testing](https://www.microsoft.com/en-us/research/wp-content/uploads/2017/02/cloudtestoptimizer.pdf)
explains waste from coarse module dependencies. The application here is explicit
dependency reasoning within existing projects, not a new automated selector or a claim
that its published savings transfer to this repository.

## Verification and limitations

Selected scope: changed text, local links, final diff, preserved historical body,
ADR index/status agreement, stable protected rule declarations and normal Commit checks.
No product build/tests, coverage, mutation, full/deep CI or new checker fixture is selected.
The documentation verification passed with the following commands/results:

- `python D:/NeNeCommander/outputs/rules-audit-20261207/verify-documents.py`:
  126 original files accounted for; 45 changed Markdown files and zero executable
  changes; all 112 normative rule ID/status pairs preserved; 98 indexed ADRs agree
  with their declarations (97 accepted, one superseded); no missing local files or
  heading anchors. The archived original state body compares equal after newline
  normalization. Current-state UTF-8 text is 5,921 bytes versus 382,334 before.
- `git diff --check`: passed.
- Final direct diff review: accepted the selected documentation scope, including
  preserved thresholds/safety, actual Commit-mode wiring and the four literature
  sources. No independent-agent review is claimed.

Normal saving uses `git commit` with the repository's unmodified pre-commit
`pwsh -NoProfile -File ./eng/check.ps1 -Mode Commit` and commit-message hook.
The actual hook result and final integration/cleanup receipt are recorded on the
same Issue/PR; they do not require a separate reporting Issue or closure PR.
Detailed verification output is retained under
`D:/NeNeCommander/evidence/rules-audit-20261207` at task completion.

Preparation attempts retained: one apply_patch context mismatch made no edit; the
state/index utility preserved the archive/current state then rejected two historical
Status spellings while constructing the index. The corrected parser accepts those
existing spellings and produces 98 records: 97 accepted and one superseded, including
the new 0099. No original result or status was silently converted into a pass.

Current source/remote reads confirm PR #622 merged as f63f2fc, Issue #560 closed,
Draft #613 still open and the latest public tag v0.1.0-beta.6. The existing #620
cleanup receipt confirms removal at 16:57 JST; user trial processes/settings and other
unfinished worktrees remain outside this task. No measured development speedup or
complete future Store-release readiness is claimed.

## Full original-file inventory

Each file below was read throughout; unchanged means the current contract was retained,
not that its historical proof was rerun. Original PROJECT_STATE's body is preserved in
the new historical archive. ADR-0099 and this audit are new and are reviewed separately.

Original inventory: 126 files.

| File | Disposition |
|---|---|
| [.github/copilot-instructions.md](../../.github/copilot-instructions.md) | Corrected/clarified |
| [.github/pull_request_template.md](../../.github/pull_request_template.md) | Corrected/clarified |
| [AGENT.md](../../AGENT.md) | Retained |
| [AGENTS.md](../../AGENTS.md) | Corrected/clarified |
| [CLAUDE.md](../../CLAUDE.md) | Retained |
| [README.md](../../README.md) | Corrected/clarified |
| [docs/ARCHITECTURE_CONSTITUTION.md](../../docs/ARCHITECTURE_CONSTITUTION.md) | Retained |
| [docs/CODING_RULES.md](../../docs/CODING_RULES.md) | Corrected/clarified |
| [docs/COMMAND_MODEL.md](../../docs/COMMAND_MODEL.md) | Corrected/clarified |
| [docs/COMMIT_CONVENTIONS.md](../../docs/COMMIT_CONVENTIONS.md) | Corrected/clarified |
| [docs/DESIGN_HANDOFF.md](../../docs/DESIGN_HANDOFF.md) | Retained |
| [docs/DEVELOPMENT_WORKFLOW.md](../../docs/DEVELOPMENT_WORKFLOW.md) | Corrected/clarified |
| [docs/FILESYSTEM_BOUNDARIES.md](../../docs/FILESYSTEM_BOUNDARIES.md) | Retained |
| [docs/GLOSSARY.md](../../docs/GLOSSARY.md) | Corrected/clarified |
| [docs/KEYBOARD_MODEL.md](../../docs/KEYBOARD_MODEL.md) | Corrected/clarified |
| [docs/PROJECT_CHARTER.md](../../docs/PROJECT_CHARTER.md) | Retained |
| [docs/PROJECT_LAYOUT.md](../../docs/PROJECT_LAYOUT.md) | Corrected/clarified |
| [docs/PROJECT_STATE.md](../../docs/PROJECT_STATE.md) | Corrected/clarified |
| [docs/QUALITY_GATES.md](../../docs/QUALITY_GATES.md) | Corrected/clarified |
| [docs/SECURITY_MODEL.md](../../docs/SECURITY_MODEL.md) | Corrected/clarified |
| [docs/TEST_STRATEGY.md](../../docs/TEST_STRATEGY.md) | Corrected/clarified |
| [docs/adr/0000-template.md](../../docs/adr/0000-template.md) | Corrected/clarified |
| [docs/adr/0001-strictness-is-mechanically-enforced.md](../../docs/adr/0001-strictness-is-mechanically-enforced.md) | Retained |
| [docs/adr/0002-dotnet-10-csharp-14-winui-3.md](../../docs/adr/0002-dotnet-10-csharp-14-winui-3.md) | Corrected/clarified |
| [docs/adr/0003-communitytoolkit-mvvm-generators.md](../../docs/adr/0003-communitytoolkit-mvvm-generators.md) | Retained |
| [docs/adr/0004-wsl-provider-boundary.md](../../docs/adr/0004-wsl-provider-boundary.md) | Retained |
| [docs/adr/0005-layered-project-graph.md](../../docs/adr/0005-layered-project-graph.md) | Retained |
| [docs/adr/0006-microsoft-testing-platform.md](../../docs/adr/0006-microsoft-testing-platform.md) | Corrected/clarified |
| [docs/adr/0007-issue-driven-public-repository.md](../../docs/adr/0007-issue-driven-public-repository.md) | Corrected/clarified |
| [docs/adr/0008-framework-ui-coverage-boundary.md](../../docs/adr/0008-framework-ui-coverage-boundary.md) | Retained |
| [docs/adr/0009-release-configuration-restore.md](../../docs/adr/0009-release-configuration-restore.md) | Retained |
| [docs/adr/0010-directory-read-port.md](../../docs/adr/0010-directory-read-port.md) | Retained |
| [docs/adr/0011-windows-integration-test-root.md](../../docs/adr/0011-windows-integration-test-root.md) | Retained |
| [docs/adr/0012-pane-session-navigation.md](../../docs/adr/0012-pane-session-navigation.md) | Retained |
| [docs/adr/0013-dual-pane-activation.md](../../docs/adr/0013-dual-pane-activation.md) | Retained |
| [docs/adr/0014-windows-local-file-operation-adapter.md](../../docs/adr/0014-windows-local-file-operation-adapter.md) | Retained |
| [docs/adr/0015-move-through-dual-pane-session.md](../../docs/adr/0015-move-through-dual-pane-session.md) | Retained |
| [docs/adr/0016-confirmed-permanent-deletion.md](../../docs/adr/0016-confirmed-permanent-deletion.md) | Retained |
| [docs/adr/0017-copy-through-shared-transfer-path.md](../../docs/adr/0017-copy-through-shared-transfer-path.md) | Retained |
| [docs/adr/0018-cancel-running-operation.md](../../docs/adr/0018-cancel-running-operation.md) | Retained |
| [docs/adr/0019-operation-progress-through-session.md](../../docs/adr/0019-operation-progress-through-session.md) | Retained |
| [docs/adr/0020-create-directory-through-name-entry.md](../../docs/adr/0020-create-directory-through-name-entry.md) | Retained |
| [docs/adr/0021-rename-through-name-entry.md](../../docs/adr/0021-rename-through-name-entry.md) | Retained |
| [docs/adr/0022-color-scheme-through-settings.md](../../docs/adr/0022-color-scheme-through-settings.md) | Retained |
| [docs/adr/0023-direction-c-shell-layout.md](../../docs/adr/0023-direction-c-shell-layout.md) | Retained |
| [docs/adr/0024-hidden-item-visibility.md](../../docs/adr/0024-hidden-item-visibility.md) | Retained |
| [docs/adr/0025-merge-time-full-gate.md](../../docs/adr/0025-merge-time-full-gate.md) | Retained |
| [docs/adr/0026-prune-generated-proof-inputs.md](../../docs/adr/0026-prune-generated-proof-inputs.md) | Corrected/clarified |
| [docs/adr/0027-schedule-windows-local-io.md](../../docs/adr/0027-schedule-windows-local-io.md) | Corrected/clarified |
| [docs/adr/0028-incremental-pane-projection.md](../../docs/adr/0028-incremental-pane-projection.md) | Retained |
| [docs/adr/0029-report-partial-copy-target.md](../../docs/adr/0029-report-partial-copy-target.md) | Retained |
| [docs/adr/0030-own-framework-async-work.md](../../docs/adr/0030-own-framework-async-work.md) | Retained |
| [docs/adr/0031-exclude-generated-obj-from-codeql.md](../../docs/adr/0031-exclude-generated-obj-from-codeql.md) | Retained |
| [docs/adr/0032-windows-local-atomic-move.md](../../docs/adr/0032-windows-local-atomic-move.md) | Retained |
| [docs/adr/0033-win32-file-identifier-identity.md](../../docs/adr/0033-win32-file-identifier-identity.md) | Retained |
| [docs/adr/0034-wsl-distribution-catalog.md](../../docs/adr/0034-wsl-distribution-catalog.md) | Retained |
| [docs/adr/0035-wsl-directory-read-provider.md](../../docs/adr/0035-wsl-directory-read-provider.md) | Retained |
| [docs/adr/0036-wsl-same-distribution-mutations.md](../../docs/adr/0036-wsl-same-distribution-mutations.md) | Retained |
| [docs/adr/0037-wsl-same-distribution-transfer.md](../../docs/adr/0037-wsl-same-distribution-transfer.md) | Retained |
| [docs/adr/0038-cs010-ambient-clock-imports.md](../../docs/adr/0038-cs010-ambient-clock-imports.md) | Retained |
| [docs/adr/0039-single-transfer-conflict-resolver.md](../../docs/adr/0039-single-transfer-conflict-resolver.md) | Retained |
| [docs/adr/0040-atomic-settings-write-and-session-editor.md](../../docs/adr/0040-atomic-settings-write-and-session-editor.md) | Retained |
| [docs/adr/0041-category-bookmarks-through-settings-and-navigation.md](../../docs/adr/0041-category-bookmarks-through-settings-and-navigation.md) | Corrected/clarified |
| [docs/adr/0042-bound-raw-and-canonical-path-length.md](../../docs/adr/0042-bound-raw-and-canonical-path-length.md) | Corrected/clarified |
| [docs/adr/0043-own-live-wsl-test-root.md](../../docs/adr/0043-own-live-wsl-test-root.md) | Corrected/clarified |
| [docs/adr/0044-address-input-through-pane-navigation.md](../../docs/adr/0044-address-input-through-pane-navigation.md) | Retained |
| [docs/adr/0045-bounded-pane-location-history.md](../../docs/adr/0045-bounded-pane-location-history.md) | Corrected/clarified |
| [docs/adr/0046-launch-windows-local-files-through-shell-association.md](../../docs/adr/0046-launch-windows-local-files-through-shell-association.md) | Corrected/clarified |
| [docs/adr/0047-search-and-dispatch-existing-commands.md](../../docs/adr/0047-search-and-dispatch-existing-commands.md) | Corrected/clarified |
| [docs/adr/0048-mutation-tier-test-execution.md](../../docs/adr/0048-mutation-tier-test-execution.md) | Retained |
| [docs/adr/0049-wsl-9p-entry-identity.md](../../docs/adr/0049-wsl-9p-entry-identity.md) | Retained |
| [docs/adr/0050-window-adjustment-mode.md](../../docs/adr/0050-window-adjustment-mode.md) | Corrected/clarified |
| [docs/adr/0051-commander-session-scope-owners.md](../../docs/adr/0051-commander-session-scope-owners.md) | Corrected/clarified |
| [docs/adr/0052-ui-release-evidence-harness.md](../../docs/adr/0052-ui-release-evidence-harness.md) | Corrected/clarified |
| [docs/adr/0053-pane-sort-order.md](../../docs/adr/0053-pane-sort-order.md) | Retained |
| [docs/adr/0054-right-size-ui-release-confirmation.md](../../docs/adr/0054-right-size-ui-release-confirmation.md) | Corrected/clarified |
| [docs/adr/0055-locations-picker.md](../../docs/adr/0055-locations-picker.md) | Retained |
| [docs/adr/0056-entry-metadata-sort-keys.md](../../docs/adr/0056-entry-metadata-sort-keys.md) | Retained |
| [docs/adr/0057-unc-directory-read-provider.md](../../docs/adr/0057-unc-directory-read-provider.md) | Corrected/clarified |
| [docs/adr/0058-abandon-loading-pane-read.md](../../docs/adr/0058-abandon-loading-pane-read.md) | Retained |
| [docs/adr/0059-windows-to-wsl-copy.md](../../docs/adr/0059-windows-to-wsl-copy.md) | Corrected/clarified |
| [docs/adr/0060-wsl-extended-length-win32-paths.md](../../docs/adr/0060-wsl-extended-length-win32-paths.md) | Corrected/clarified |
| [docs/adr/0061-impact-scoped-verification.md](../../docs/adr/0061-impact-scoped-verification.md) | Corrected/clarified |
| [docs/adr/0062-wsl-to-windows-transfer.md](../../docs/adr/0062-wsl-to-windows-transfer.md) | Retained |
| [docs/adr/0063-windows-recycle-boundary.md](../../docs/adr/0063-windows-recycle-boundary.md) | Retained |
| [docs/adr/0064-wsl-file-shell-handoff.md](../../docs/adr/0064-wsl-file-shell-handoff.md) | Retained |
| [docs/adr/0065-unc-file-shell-handoff.md](../../docs/adr/0065-unc-file-shell-handoff.md) | Retained |
| [docs/adr/0066-wsl-cross-distribution-transfer.md](../../docs/adr/0066-wsl-cross-distribution-transfer.md) | Retained |
| [docs/adr/0067-persist-pane-sort-order.md](../../docs/adr/0067-persist-pane-sort-order.md) | Retained |
| [docs/adr/0068-palette-scope-entry-commands.md](../../docs/adr/0068-palette-scope-entry-commands.md) | Retained |
| [docs/adr/0069-verified-move-source-deletion.md](../../docs/adr/0069-verified-move-source-deletion.md) | Retained |
| [docs/adr/0070-attempt-scoped-settings-temporary-files.md](../../docs/adr/0070-attempt-scoped-settings-temporary-files.md) | Retained |
| [docs/adr/0071-drain-before-normal-window-close.md](../../docs/adr/0071-drain-before-normal-window-close.md) | Retained |
| [docs/adr/0072-mapped-network-drive-boundary.md](../../docs/adr/0072-mapped-network-drive-boundary.md) | Retained |
| [docs/adr/0073-close-record-cases-with-inaccessible-abstract-members.md](../../docs/adr/0073-close-record-cases-with-inaccessible-abstract-members.md) | Retained |
| [docs/adr/0074-natural-name-ordering.md](../../docs/adr/0074-natural-name-ordering.md) | Retained |
| [docs/adr/0075-standalone-cs013-measurement.md](../../docs/adr/0075-standalone-cs013-measurement.md) | Retained |
| [docs/adr/0076-keyboard-help-surface.md](../../docs/adr/0076-keyboard-help-surface.md) | Retained |
| [docs/adr/0077-settings-editor-keyboard.md](../../docs/adr/0077-settings-editor-keyboard.md) | Retained |
| [docs/adr/0078-frameless-window-caption-bar.md](../../docs/adr/0078-frameless-window-caption-bar.md) | Retained |
| [docs/adr/0079-first-preview-before-screen-confirmation.md](../../docs/adr/0079-first-preview-before-screen-confirmation.md) | Corrected/clarified |
| [docs/adr/0080-bookmark-manager-keyboard.md](../../docs/adr/0080-bookmark-manager-keyboard.md) | Retained |
| [docs/adr/0081-check-literal-localization-keys.md](../../docs/adr/0081-check-literal-localization-keys.md) | Retained |
| [docs/adr/0082-footer-key-hint-visibility.md](../../docs/adr/0082-footer-key-hint-visibility.md) | Retained |
| [docs/adr/0083-operation-specific-inspection.md](../../docs/adr/0083-operation-specific-inspection.md) | Retained |
| [docs/adr/0084-open-current-location-in-other-pane.md](../../docs/adr/0084-open-current-location-in-other-pane.md) | Retained |
| [docs/adr/0085-create-empty-text-file.md](../../docs/adr/0085-create-empty-text-file.md) | Retained |
| [docs/adr/0086-next-launch-interface-language.md](../../docs/adr/0086-next-launch-interface-language.md) | Retained |
| [docs/adr/0087-closed-theme-catalog.md](../../docs/adr/0087-closed-theme-catalog.md) | Retained |
| [docs/adr/0088-live-interface-language.md](../../docs/adr/0088-live-interface-language.md) | Retained |
| [docs/adr/0089-persist-window-placement.md](../../docs/adr/0089-persist-window-placement.md) | Retained |
| [docs/adr/0090-pointer-pane-interaction.md](../../docs/adr/0090-pointer-pane-interaction.md) | Corrected/clarified |
| [docs/adr/0091-context-menu-through-command-selection.md](../../docs/adr/0091-context-menu-through-command-selection.md) | Retained |
| [docs/adr/0092-display-transfer-through-window-adjustment.md](../../docs/adr/0092-display-transfer-through-window-adjustment.md) | Retained |
| [docs/adr/0093-visible-selection-controls.md](../../docs/adr/0093-visible-selection-controls.md) | Retained |
| [docs/adr/0094-pane-name-filter.md](../../docs/adr/0094-pane-name-filter.md) | Retained |
| [docs/adr/0095-qualified-transfer-replacement.md](../../docs/adr/0095-qualified-transfer-replacement.md) | Retained |
| [docs/adr/0096-qualified-directory-merge.md](../../docs/adr/0096-qualified-directory-merge.md) | Retained |
| [docs/adr/0098-terminal-drain-state-and-run-ownership.md](../../docs/adr/0098-terminal-drain-state-and-run-ownership.md) | Retained |
| [docs/adr/README.md](../../docs/adr/README.md) | Corrected/clarified |
| [docs/quality/GATE_PROOFS.md](../../docs/quality/GATE_PROOFS.md) | Corrected/clarified |
| [docs/quality/cs013-measurement-2026-10-18.md](../../docs/quality/cs013-measurement-2026-10-18.md) | Corrected/clarified |
| [docs/quality/cs013-readiness-2026-10-18.md](../../docs/quality/cs013-readiness-2026-10-18.md) | Corrected/clarified |
| [docs/release/PUBLISHING.md](../../docs/release/PUBLISHING.md) | Corrected/clarified |
| [docs/waivers/0000-template.md](../../docs/waivers/0000-template.md) | Retained |
| [docs/waivers/README.md](../../docs/waivers/README.md) | Retained |
