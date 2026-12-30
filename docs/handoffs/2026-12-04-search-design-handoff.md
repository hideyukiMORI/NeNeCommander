# Search and shared preview handoff — December 4, 2026

Status: paused at00:04JST at hide's request. Complete closing records/save only; resume
implementation only on a new hide instruction. The prior continue-until-Stop instruction is superseded.
Issue536/533/534remain open; ADR0097is proposed. Do not infer product/design acceptance.

## Current work and evidence

Worktree D:/NeNeCommander/worktrees/issue-536-search-design, branch docs/536-search-design.
DraftPR613 publishes the completed source unit874e2d7, confirmed by798; main8f1c0f5 is unchanged.
Normal hooks797 pass112conformance/security24. The coherent
Presentation lane/host and async render join unit has34passing cases/0skips, clean test/App builds,
no new CS-013findings, and exact readback796. Closing documentation is saved through the normal
branch/PR path without repeating tests. No implementation resumes until hide instructs it.
See [quality](../quality/2026-12-04-selection-host-migration.md) and
[report](../reports/2026-12-04-search-design-daily-report.md).

Evidence D:/NeNeCommander/evidence/search-preview-20261203;
outputs D:/NeNeCommander/outputs/search-preview-20261203. Normal current product artifacts are
product-migration-733. All prior source/results and failures remain. ExperimentalApp692/port690
stay retained comparison sources, not product dependencies. Previous context and detailed reuse
are in [December3handoff](2026-12-03-search-design-handoff.md).

## After hide resumes

1. Implement App's concrete IPreviewImageRenderer adapter and
   immutable lease-free content/view projection, removing all experimental hashes/timing/holds.
   Preserve the same private RGBA conversion, awaited bitmap preparation, exact-current attachment,
   detach-before-dispose and existing host callbacks. Final visual design is still pending.
2. Bind the actual App composition and affected framework boundary only. Reuse successful unchanged
   ranking/preview/model/native guarantees; do not reprove a guarantee without identifying its
   changed input/contract first. No additional tests or independent review merely for save/review.
3. Final localized input/view entry, source/test/threat/conformance migration and impact-required
   canonical/security proof precede ADR0097/product acceptance. No main merge or Issue closure yet.

## Pending external decisions and execution constraints

Claude /design Canvas destination remains pending the already-asked question. The unrelated
browser inspection was automatically rejected; do not retry another route or repeat the question.
Use the prepared December3Canvas brief/access record. CLI/design was not Canvas.
Physical keyboard/focus/IME requires an identified isolated desktop/session/VM; no shared input
injection. Final scrolling/scaling/accessibility/localization and approved design remain.

hide's21:04JST instruction remains: reuse established guarantees unless changed inputs or contracts
invalidate them; explain that loss before extra verification. Consolidate code/proof/records into
coherent units and prioritize product integration over fragmented experiments. Standing normal
repository publication authorization is in DEVELOPMENT_WORKFLOW. Implement in one current agent.
No cleanup approval hold exists. All536work is unfinished: preserve worktree/output/unique evidence.
