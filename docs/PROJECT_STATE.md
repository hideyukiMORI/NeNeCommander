# Project State

Status: normative

Updated: 2026-12-12, Issue #635. This is the current checkpoint and navigation map.
Historical work, failed attempts and original results remain in the linked task
records and the [complete prior state archive](PROJECT_STATE_HISTORY_2026-12-07.md).
Do not append an entire session log here or treat an old pending entry as current.

- Stage: `implementation`
- Production code: `permitted`
- Canonical gate: `pwsh -NoProfile -File ./eng/check.ps1`
- Project codename: `NeNe Commander`
- Repository: https://github.com/hideyukiMORI/NeNeCommander

## Current checkpoint

The product baseline before this documentation audit is main `f63f2fc`.
Issue #620's terminal-drain contract is integrated through PR #621; its closing
records are integrated through PR #622. The completed #620 worktree was removed
at 16:57 JST on December 7; permanent evidence and branches/commits remain. The
[terminal-drain record](quality/2026-12-07-terminal-drain-state.md) and
[handoff](handoffs/2026-12-07-terminal-drain-handoff.md) retain selected proof and
native limits. Final cleanup is confirmed by the existing task's cleanup receipt,
superseding that handoff's earlier pending-closing-document sentence.

The rule audit completed through PR #624, main `75bb180`. Its
[audit record](quality/2026-12-07-rules-audit.md) owns that completed scope.
hide resumed milestone development on December 8. Search/shared preview #536 is
connected for a bounded trial in Draft #613, including F3 and ordinary-pane F4;
this does not make it a feature on main or change the published package.

hide then requested the Canvas consultation procedure in Issue #625. The
[design handoff](DESIGN_HANDOFF.md#claude-canvas-consultation) owns the interactive,
skill-enabled route and links the actual proposed Canvas. A successful design
consultation is separate from final design acceptance and feature integration.

Issue #627 aligns the Git lifecycle with the NeNe family through
[ADR-0100](adr/0100-guarded-git-lifecycle.md) and the workflow's
[standard sequence](DEVELOPMENT_WORKFLOW.md#standard-git-lifecycle). Normal integration
uses the guarded expected-head squash entry. Verification scope/reuse and retained
branches/commits remain unchanged; search/preview #536 stays unfinished in Draft #613.

Issue #629 changes coverage acceptance under
[ADR-0101](adr/0101-responsibility-based-coverage-review.md): the existing tool validates
and preserves measurements/gaps; the existing PR review accepts behavior from its
actual risk and required proof. Package percentage cutoffs are removed. Mutation
thresholds, exclusions, critical boundaries and manual-only full/deep cadence remain.
The [task record](quality/2026-12-08-coverage-policy.md) owns implementation evidence.
The original #536 89.80% failure is retained and this policy does not accept that
unfinished feature or its native/design limits.

Issue #631 adopts [ADR-0102](adr/0102-evidence-based-codeql-disposition.md) after
hide's explicit approval of PR #632. Selected CodeQL acceptance requires successful
applicable analysis, complete readback and zero unresolved/actionable owned findings.
Raw alerts remain visible; a nondefect needs exact behavioral evidence and review.
The [task record](quality/2026-12-08-codeql-policy.md) preserves authorization and
verification. This adopts no #536 finding or feature, waives no failed mutation/native/
design proof, and changes no query, source exclusion, scanner setting or alert state.

## Product and release boundary

The latest published Preview is
[v0.1.0-beta.6](https://github.com/hideyukiMORI/NeNeCommander/releases/tag/v0.1.0-beta.6),
from main `e251867` on November 28. Its [release record](quality/2026-11-28-preview-beta6.md)
owns package, startup, CodeQL and public-download proof. Later main changes are outside that package.

On December 30 hide retired mandatory Deep Review, CodeQL and separate
dependency audit reports for integration and release, including their expiry
([ADR-0110](adr/0110-optional-review-evidence.md), Issue #650). Keep applicable
checks, actual findings and release evidence tied to the relevant inputs.
Neither Draft is accepted by this policy change alone.

Main includes the charter's dual-pane/file-operation MVP, bookmarks/settings,
pointer/context-menu entry, display transfer, visible-name filtering and qualified
Windows-local NTFS file overwrite. Qualified directory merge is integrated through
PR #598 (Issue #560 closed), followed by the accepted ownership/lifecycle corrections.
Provider-specific restrictions remain in [filesystem boundaries](FILESYSTEM_BOUNDARIES.md).
UNC mutations, recursive filesystem search and content preview are not accepted
features on main. A source file, prototype or draft PR is not a usable or released feature.

The one-time #94 screen confirmation was reported by hide on November 19. Its
[manual record](quality/2026-11-19-manual-screen-and-f6-check.md) retains the limits,
including the unrecorded exact scale and absence of independent captures. It is not
an unperformed mandatory matrix; later affected native/UI proof is selected by impact.

The pinned .NET SDK moved from 10.0.404 to 10.0.405 (runtime 10.0.16) on December 12
through Issue #635, after the installed SDK on the development machine was replaced.
[ADR-0002](adr/0002-dotnet-10-csharp-14-winui-3.md) records the update; the pin mechanism,
thresholds and package versions are unchanged.

## Unfinished work and retained context

- Search/preview #536 with #533/#534 remains in
  [Draft PR #613](https://github.com/hideyukiMORI/NeNeCommander/pull/613), on
  `docs/536-search-design`. Its ADR-0097 accepts bounded connection trials in the
  Draft. Direct control/component proof does not establish physical keyboard/IME,
  final design, complete feature acceptance or release. Continue from the current
  Draft task record and reuse unchanged relevant proof under the current rules.
- Retain `D:/NeNeCommander/worktrees/issue-536-search-design` and its unfinished
  outputs. Other retained worktrees/older PRs are not an automatic development queue:
  inspect their actual source/Issue/PR state before use or cleanup. Open PR metadata
  alone does not mean an already integrated product behavior is absent from main.
- The manually launched beta.6 trial and its settings/output are user work. The audit
  neither stops that process nor changes the trial or its settings. Shared-desktop
  input restrictions in TEST_STRATEGY remain; no blue-frame computer operation.
- No new cleanup approval hold exists for completed #620 or this audit checkpoint.
  Retain any unfinished/active work; the workflow defines bounded completed-task cleanup.

## Microsoft Store candidate tooling (Issue #646, updated 2026-12-30)

On December 30 hide accepted [ADR-0109](adr/0109-store-release-candidate.md).
The [publisher](release/PUBLISHING.md#store-candidate) replaces the fixed-version
trial option with opt-in checks for reviewed source, stable version, package
history, identity and artwork. The current beta remains ZIP-only.
The intended first stable version is 1.0.0, subject to submission history. No
installation or submission has occurred. Prior trial evidence remains historical.

On December 26 hide made both search/preview #536 (Draft #613) and
file clipboard #561 (Draft #633) required for the first Microsoft Store
release. On December 27 hide limited Cut to the originating session.
Explorer Copy in both directions remains required. The listing and
[privacy policy](../PRIVACY.md) reflect that scope. [Issue #640](quality/2026-12-26-store-trial.md) records the
optional local MSIX packaging trial from main 28bd793 and remaining
acceptance. The ZIP remains the default. The December 26 trial contains neither
required feature and is not authorized for installation or submission.
[Store copy](release/STORE_COPY.md) is a review draft. No public release,
production package activation or certification occurred.
The December 29 [four-Draft rehearsal](quality/2026-12-26-store-trial.md#december-29--four-draft-packaging-rehearsal)
packaged the combined code and approved icon without list clipboard keys.
The later [connected rehearsal](quality/2026-12-26-store-trial.md#december-29--connected-packaging-rehearsal)
included those keys. Both unsigned packages are for inspection only.
The two feature Drafts still need acceptance and integration.

## Rules to apply now

Use [AGENTS.md](../AGENTS.md), the [development workflow](DEVELOPMENT_WORKFLOW.md)
and the normative documents for the affected area. [ADR-0061](adr/0061-impact-scoped-verification.md)
and [ADR-0099](adr/0099-complete-bounded-work-with-impact-scoped-evidence.md) govern
verification selection and reuse within layers, bounded completion and concise evidence.
Full/deep workflows are manual-only; documents start no CI or product tests. Keep
compiler/nullable/analyzer guarantees, one owner/path, dependency direction, typed
boundaries, destructive safety, positive/negative checker proof and protected mutation thresholds.
ADR-0101 governs coverage gap review; ADR-0102 governs CodeQL finding disposition.

CS-013 remains enforced by review and its standalone measurement tool, not a global
CI gate. Historical census counts and completed refactor plans are not current findings.
An unrelated old finding is recorded, not silently waived or automatically added to a
feature. Normal repository publication/integration authorization is recorded in the
[workflow](DEVELOPMENT_WORKFLOW.md#standing-publication-authorization); historical
one-off holds and permissions do not replace current applicable instructions.

## Implementation transition

The implementation stage was activated on 2026-09-02 atomically with the accepted
project graph, all declared projects, canonical build/test/architecture/conformance
execution, custom-check positive/negative proof, adversarial mappings, coverage,
dependency audit, CodeQL and mutation execution. Full canonical and deep proof
preceded the change to the markers above. Those markers remain a safety interlock;
never change them alone or revert them to conceal failing implementation gates.
