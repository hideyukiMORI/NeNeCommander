# Project State

Status: normative

Updated: 2027-01-02, Issue #675. This is the current checkpoint and navigation map.
Historical work, failed attempts and original results remain in the linked task
records and the [complete prior state archive](PROJECT_STATE_HISTORY_2026-12-07.md).
Do not append an entire session log here or treat an old pending entry as current.

- Stage: `implementation`
- Production code: `permitted`
- Canonical gate: `pwsh -NoProfile -File ./eng/check.ps1`
- Project codename: `NeNe Commander`
- Repository: https://github.com/hideyukiMORI/NeNeCommander

## Current checkpoint

**Version 1.0.0 is available on [Microsoft Store](https://apps.microsoft.com/detail/9NVCD1269MQR).**
The annotated [v1.0.0 tag](https://github.com/hideyukiMORI/NeNeCommander/tree/v1.0.0)
points to `30eb85e84f3ec8f74ac42d3511a677ab1aadf052`, the source of the submitted
Windows 11 x64 package 1.0.0.0. The package version, source tag and Store listing
describe the first release. Subsequent changes on main do not update Store installations.

- December 30, 2026. [Search and preview](https://github.com/hideyukiMORI/NeNeCommander/pull/613),
  [file clipboard](https://github.com/hideyukiMORI/NeNeCommander/pull/633) and
  [release version](https://github.com/hideyukiMORI/NeNeCommander/pull/653) integrated.
- December 31. Submission accepted for certification with automatic publication enabled.
  A signed test copy passed the local Windows App Certification Kit overall and all
  13 mandatory checks. Optional checks 58 and 88 reported findings. The signed test
  copy and the submitted package shared the application and manifest.
- January 1, 2027. The maintainer confirmed certification. An anonymous request to
  the [Japanese storefront](https://apps.microsoft.com/detail/9NVCD1269MQR?hl=ja-jp&gl=JP)
  returned HTTP 200 and advertised NeNe Commander as a free download. This records
  observation dates. Exact publication time and a fresh Store installation were not verified.

### 1.1.0 update preparation

[Issue #675](https://github.com/hideyukiMORI/NeNeCommander/issues/675) tracks
the 1.1.0 source and Store update. The maintainer confirmed the combined trial
on January 2. The subsequent drag fix checks mounted volumes on hover and
drop. See [the guide](release/README.txt) for new controls and the settings
format change, and [the listing draft](release/STORE_COPY.md) for update notes.
The previously submitted x64 package is 1.0.0.0. A local build or main
integration alone does not establish submission, certification or availability.

## Product and release boundary for 1.0.0

- [Keyboard model](KEYBOARD_MODEL.md) and [user guide](release/README.txt). F3 searches
  visible entries. F4 previews the focused entry on explicit request. The Search menu
  also finds descendant names on eligible fixed local NTFS drives and reveals the result
  in its parent folder. Full-text search and UNC writes are outside this release.
- Explorer Copy works both ways. Cut is limited to one paste attempt in the originating
  session under [ADR-0107](adr/0107-session-local-cut.md). External Move is refused.
  If the clipboard cannot be opened, Paste starts no transfer and does not retry.
- [v0.1.0-beta.6](https://github.com/hideyukiMORI/NeNeCommander/releases/tag/v0.1.0-beta.6)
  is the older GitHub Preview from `e251867`. See the [beta release record](quality/2026-11-28-preview-beta6.md).
  The [publishing procedure](release/PUBLISHING.md) distinguishes the ZIP and MSIX outputs.

## Unfinished work and retained context

- [#564](https://github.com/hideyukiMORI/NeNeCommander/issues/564) tracks remaining installed
  behavior and privacy checks. A test installation, update from a version-only test copy,
  settings retention and removal were exercised. Final file states alone do not prove
  the interaction sequence. Retain the separate limits on recovery data, diagnostics,
  installed UI, live file operations and [cross-volume Explorer coverage](adr/0108-explorer-volume-proof.md).
- [#561](https://github.com/hideyukiMORI/NeNeCommander/issues/561) tracks the intermittent
  clipboard access failure. Preserve user-owned files, settings, trial processes and
  private evidence. Follow [test strategy](TEST_STRATEGY.md) for desktop isolation.
- Work outside 1.0.0 includes [pane sizing](https://github.com/hideyukiMORI/NeNeCommander/issues/540),
  [following preview](https://github.com/hideyukiMORI/NeNeCommander/issues/657),
  [centering](https://github.com/hideyukiMORI/NeNeCommander/issues/654) and
  [Snap layouts](https://github.com/hideyukiMORI/NeNeCommander/issues/655).
  [Drag and drop](https://github.com/hideyukiMORI/NeNeCommander/issues/532),
  [global activation](https://github.com/hideyukiMORI/NeNeCommander/issues/552) and
  [the application launcher](https://github.com/hideyukiMORI/NeNeCommander/issues/656)
  have their own scopes. Check the live Issues and PRs for integration status.

## Historical evidence

The [December 30 checkpoint at v1.0.0](https://github.com/hideyukiMORI/NeNeCommander/blob/v1.0.0/docs/PROJECT_STATE.md)
preserves the earlier trial chronology. The [preview](quality/2026-12-08-pane-preview-connection.md),
[clipboard](quality/2026-11-30-file-clipboard.md) and [Store trial](quality/2026-12-26-store-trial.md)
records preserve the original measurements and limitations. Earlier descriptions of
drafts, submission status and review requirements apply to their recorded dates.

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
