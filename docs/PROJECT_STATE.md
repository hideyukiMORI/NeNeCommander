# Project State

Status: normative

Updated: 2026-12-30, Issue #652. This is the current checkpoint and navigation map.
Historical work, failed attempts and original results remain in the linked task
records and the [complete prior state archive](PROJECT_STATE_HISTORY_2026-12-07.md).
Do not append an entire session log here or treat an old pending entry as current.

- Stage: `implementation`
- Production code: `permitted`
- Canonical gate: `pwsh -NoProfile -File ./eng/check.ps1`
- Project codename: `NeNe Commander`
- Repository: https://github.com/hideyukiMORI/NeNeCommander

## Current checkpoint

The accepted first-release scope is integrated on main. Version 1.0.0 is a
Store candidate. It has not been submitted, certified or published.

- [PR #613](https://github.com/hideyukiMORI/NeNeCommander/pull/613) integrates
  the bounded F3 search and F4 read-only text and PNG preview. The
  [descendant source](adr/0103-descendant-name-source.md) searches names
  in eligible fixed local NTFS folders. It does not open or preview a result.
- [PR #633](https://github.com/hideyukiMORI/NeNeCommander/pull/633) integrates
  two-way Explorer Copy and [single-session Cut](adr/0107-session-local-cut.md).
  External Move is refused. Clipboard operations and search cannot claim
  input together. The six joint cases cover admission in both directions.
- The maintainer accepted the unpackaged UI on the dedicated desktop at
  3840 × 2160, 100% and 150%. Keep installed behavior, package verification
  and certification separate. See the [clipboard trial](#file-clipboard-trial-issue-561-updated-2026-12-30)
  and the [release procedure](release/PUBLISHING.md#store-candidate).

### Earlier search checkpoints

Draft references and pending decisions below describe the named trials.
Use the current checkpoint for integration status.

On December 25, Draft #613 added a second identity check after a descendant's
parent listing, before any pane or history change. The [task record](quality/2026-12-08-pane-preview-connection.md#december-25--recheck-a-descendant-after-the-parent-read)
retains the failing same-name case and its correction. Pane loading now owns
the read before a synchronous provider callback can start a newer navigation
or deliver Escape. The Windows adapter now lists a search result's parent
through its held no-follow directory handle. The descendant picker now
describes its own scope and Enter action in all three languages, including
the query's automation help. A pending reveal and cancellation now have
distinct messages while identity validation drains. Search now distinguishes
length limits and unsupported filesystems from read failures. A source admits
one walk even across reentry and query edits. Descendant capture and reveal
preserve independent provider failures even when cancellation arrives first.
A pane also retains failures from multiple abandoned reads until the next
entry and reports them once. The December 25 CS-013 inspection now has
zero findings after simplifying the tests and separating menu precedence
from control classification. The offscreen check passed 26 facts per locale.
Descendant walks reuse directory pages by depth. The owned NTFS trial
verified 10,000 entries, cancellation, recovery and refusal at 10,001.
Local work after 5b3e6ba retains owned ranked rows under fresh result
authority and reuses session scratch space for exact membership checks.
DirectoryListing now bounds the observed entries and orders the exact
validated rows even if an adapter would change a second enumeration.
Caller-supplied search results stop at the first excess row. The
[publication checks](quality/2026-12-08-pane-preview-connection.md#bounded-publication-measurements)
include a one-million-row stream and the ordinary owned path.
The [measurement record](quality/2026-12-08-pane-preview-connection.md#paired-publication-measurements)
includes the small-result slowdown and full-size gains. On December 26
a joint trial with the clipboard branch exercised the new listing during
a private NTFS copy. Service analysis remains pending. Local CodeQL covers
64e6d46 with seven retained reviewed findings and no new local finding.
Main and beta.6 are unchanged.

On December 12 hide accepted [ADR-0103](adr/0103-descendant-name-source.md).
Draft #613 now includes a bounded fixed-local-NTFS descendant source in the
Search menu, alongside the F3 visible list. See the [task record](quality/2026-12-08-pane-preview-connection.md).
The [first manual receipt](quality/2026-12-08-pane-preview-connection.md#december-29--preview536-01-first-manual-receipt)
matched 27/27 stages, including F4, native scrolling, F3 query focus,
PNG/text switching and both focus returns. The launcher's process exit
was not recorded. Do not repeat Preview536-01. The separate
[Japanese IME trial](quality/2026-12-08-pane-preview-connection.md#december-29--searchime536-02-first-manual-receipt)
passed all 18 manual stages and recorded process exit 0. Committing
the query kept the picker open without launching a file. Clearing it
restored both rows and Escape returned focus to the list. The maintainer
accepted [display scaling, speech, focus and design](quality/2026-12-08-pane-preview-connection.md#december-30--combined-desktop-acceptance)
on the combined unpackaged build. The reported display was 3840 × 2160 at 100% and 150%.
Packaged behavior and integration review remain open.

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

## Resumed connected trial

hide requested a stop on December 12. The [current handoff](handoffs/2026-12-12-milestone-handoff.md) and [daily report](reports/2026-12-12-milestone-daily-report.md) record that checkpoint. hide explicitly resumed #536 later the same day. The
[current task record](quality/2026-12-08-pane-preview-connection.md) owns F4's exact
receipt, shared content-view connection and selected proof. It now also owns the
actual six-board Canvas, the original native long-path failure and its corrected
45-condition geometry/tooltip/peer result. Main now includes the app icon at `25b6e8b`; F3/F4 trial
behavior remains on Draft #613 and the beta.6 package is unchanged.

The preceding F3/source-entry and threat mapping results remain in the
[connection record](quality/2026-12-07-search-connection.md). The earlier 01:07 stop,
[daily report](reports/2026-12-08-search-connection-daily-report.md) and
[handoff](handoffs/2026-12-08-search-connection-handoff.md) are historical checkpoints,
not an active pause or claim that F4 is still unimplemented.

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
UNC writes and full-text search remain outside the first release. The
current checkpoint describes the integrated name search and preview scope.

The one-time #94 screen confirmation was reported by hide on November 19. Its
[manual record](quality/2026-11-19-manual-screen-and-f6-check.md) retains the limits,
including the unrecorded exact scale and absence of independent captures. It is not
an unperformed mandatory matrix; later affected native/UI proof is selected by impact.

The pinned .NET SDK moved from 10.0.404 to 10.0.405 (runtime 10.0.16) on December 12
through Issue #635, after the installed SDK on the development machine was replaced.
[ADR-0002](adr/0002-dotnet-10-csharp-14-winui-3.md) records the update; the pin mechanism,
thresholds and package versions are unchanged.

## File clipboard trial (Issue #561, updated 2026-12-30)

On December 27 hide selected bidirectional Explorer Copy and Cut only
within the originating NeNe Commander session for the initial Store
release. Search and preview remain required. External Cut is follow-up.
[ADR-0107](adr/0107-session-local-cut.md) records the boundary. Draft
#633 publishes a path-free OLE marker and consumes a confirmed private
batch once. LocalCut561-14 on FAMICOM confirmed two publications
without a file list or drop preference. The first yielded a bound local
Move request and the second gave way to Explorer Copy. The newer Copy
survived port disposal. Move561-15 confirmed one same-volume move,
refusal after source recreation and marker disappearance on worker
exit. A later internal CommanderSession check rejects stale or
inactive file lists and competing input scopes. It passed a combined
search trial with the non-closed selection check retained.

hide accepted [ADR-0104](adr/0104-file-clipboard-lifetime.md) for Issue #561 on
December 12. [Draft #633](https://github.com/hideyukiMORI/NeNeCommander/pull/633)
owns the [file clipboard work and evidence](quality/2026-11-30-file-clipboard.md).
On December 25 the private submission and close checks were tightened to
reject unstable or unavailable sequence samples around a positive ownership
answer. An uncertain submission retains no Cut origin. A changed sequence
at acquisition also retires the origin, even for the same exporter.
Neither check authorizes persistence. Repeated close requests now share the same release
even during a synchronous paste callback. Paste retains the observed advisory
when refresh fails and reports independent retirement defects together.
Each operation state now declares whether Escape requests cancellation.
Paste keeps ordinary input frozen across posted continuations until release.
The owner hands Escape to a visible conflict without an intervening turn.
An earlier Escape no longer pre-cancels the post-paste reads. A private
NTFS trial verified both listings after a completed copy. This change
was verified with the search branch in a private NTFS copy trial on
December 26. The joint check used an injected left read failure and
confirmed the right listing still updated. Failure of one
post-operation read no longer skips the other pane. The original
exception still reaches the caller. Pending publication and acquisition
also prevent settings, color and address entry. The combined source
probe with #536 confirmed that a file-list owner check must precede
the internal pane call when handling shortcuts.
Ordinary Copy, Move and Delete also honor Escape before a queued decision
and return the same decision they publish.
Synchronous STA startup failure releases the allocated signals before
returning the original fault. Successful startup retains them through drain.
On December 25 the private import trial also corrected one retained COM
reference per rejected noncanonical success. The same reader refuses
failed outputs without acquiring their borrowed references.
On December 26 the isolated Read561-06 probe read one Explorer copy
request on its first attempt. It did not paste or transfer the file.
In Exit561-07, a replacement Copy survived the original publisher's
exit. After the replacement publisher exited, neither format passed
the exact readback check. Exit561-08 passed both checks when a separate
controller requested both format handles before the replacement publisher
exited. Exit561-09 passed on the publishing STA with no prior reader
in the trial. The draft now requests the two Copy formats on that STA
after drain, only when the original owner and sequence still match.
Exit561-10 passed with the incorporated Copy adapter. After A lost
ownership and both publishers exited, the first read matched B's
file list and Copy preference. The Explorer paste matched B's bytes.
Paste561-11 verified the other direction. A single Explorer Copy
reached the current pane through the gateway. The original remained
intact, the copy had a distinct identity and both listings refreshed.
Notification was refused on the non-advisory transport as expected.
Paste561-12 passed same-name Explorer Copy conflicts with scripted
Skip and Escape. Both preserved the source and existing target without
file effects or completion notifications. Physical input remains open.
A private same-session Cut trial rejected replacement, rewrite and
disappearance before Paste and on Keep Both after a conflict. All
seven cases including the unchanged control refused a second Paste.
Seven further private trials covered single and batch moves, Keep
Both, Skip, cancellation and partial completion. Both listings matched
disk and replay left recreated files intact. ReadCut561-13 on
December 27 reached the Move policy check and refused Explorer Cut.
The following Copy offered exactly the sample. No paste was attempted.
External Move remains disabled. After both private completion notifications
and release, a second session rejected all four attempts to reuse
a path naming a recreated file. The isolated reader could still
decode that path. Do not rely on notification to revoke it.
Focus561-16 verified list shortcuts at mapping time, native address
editing, IME composition and return to the list in a dedicated window.
Draft #633 now passes mapped actions through the pane work owner to
CommanderSession. A separate private probe verified same-volume NTFS
Copy, local Cut and Paste, both listings and refusal after source
recreation. Pending clipboard access and a refused Paste now have
distinct status text. The operation bar identifies skipped items for
Copy and Move. Private trials checked conflict decisions, changes
while awaiting overwrite, Escape between files and partial completion.
Private trials also interrupted single-file transfers. Escape stopped
after the native copy and before verification or source removal.
The publication callback now distinguishes a usable local Cut from
a marker confirmed after cancellation. Paste561-19 and Explorer561-20 confirmed
multi-file Copy conflicts in both directions with dedicated fixtures.
Five private D/E trials covered cross-volume Copy and session-local Cut
both ways, including one interrupted move. Paste561-21 confirmed Explorer
Copy cancellation during a 128 MiB write and rejection after source
recreation. Close561-22 retained the newer Copy when its publisher exited
first and the reader waited for release.

On December 29 hide accepted [ADR-0108](adr/0108-explorer-volume-proof.md)
for the first release. The real same-volume Explorer exchange and private
D/E tests are separate evidence. Direct cross-volume Explorer use remains
unmeasured. Draft #633 connects list Ctrl+C/X/V to the existing work owner,
resolves one Windows port on demand and awaits its shutdown before final
close. This is a Draft connection, not release acceptance. The combined
test copy with #536 uses the selection pane owner and refuses clipboard
work unless selection is closed. The branches still need merge resolution.
See the [host checks](quality/2026-11-30-file-clipboard.md#december-29--connect-the-window-clipboard-route).
The [Connected561-23 first receipt](quality/2026-11-30-file-clipboard.md#december-29--connected561-23-first-manual-receipt)
passed all 27 manual stages and recorded process exit 0. It covers
connected list keys, Japanese composition and pending window drain with
a scripted port. The [Host561-24 first receipt](quality/2026-11-30-file-clipboard.md#december-30--host561-24-first-manual-receipt)
passed all 13 manual stages and recorded process exit 0. One real OLE
Copy followed by Alt+F4 drained the connected trial application with
publication still reported as successful. The maintainer confirmed
[spoken results, both Explorer Copy directions and normal close](quality/2026-11-30-file-clipboard.md#december-30--combined-desktop-acceptance)
in the combined unpackaged build. Installed behavior remains unverified.

## Unfinished work and retained context

- On December 30 hide accepted the [clipboard refusal behavior](quality/2026-11-30-file-clipboard.md#december-30--distinguish-a-failed-clipboard-open-during-paste)
  for the first release. If the clipboard cannot be opened, Paste reports
  failure without starting a transfer or retrying. Check the contents before
  an explicit new Paste. The intermittent cause remains open under #561.
  Keep the cross-volume limitation in [ADR-0108](adr/0108-explorer-volume-proof.md).
- Preserve original observations and user-owned files. Inspect retained
  worktrees and their evidence before cleanup.
- The manually launched beta.6 trial and its settings/output are user work. The audit
  neither stops that process nor changes the trial or its settings. Shared-desktop
  input restrictions in TEST_STRATEGY remain; no blue-frame computer operation.
- No new cleanup approval hold exists for completed #620 or this audit checkpoint.
  Retain any unfinished/active work; the workflow defines bounded completed-task cleanup.

## Microsoft Store candidate tooling (Issue #646, updated 2026-12-30)

On December 30 hide accepted [ADR-0109](adr/0109-store-release-candidate.md).
The [publisher](release/PUBLISHING.md#store-candidate) replaces the fixed-version
trial option with opt-in checks for reviewed source, stable version, package
history, identity and artwork. The published beta remains ZIP-only.
hide confirmed the reserved display name and zero previous package
submissions. Version 1.0.0 maps to 1.0.0.0 for the first MSIX.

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
Both features were subsequently integrated as described above.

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
