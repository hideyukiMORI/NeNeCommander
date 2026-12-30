# Search keyboard ownership — December 3, 2026

Status: bounded isolated prototype373 verified. Issue536 remains open and ADR0097 proposed.
No production search, final entry/submit binding, accepted design or new Preview is enabled.

## Invariant and canonical mechanism

The Application selection scope remains the only owner. While it is open, pending an action,
or cancelling, normalized native input must not fall back to FileList commands. Composition
owns its Enter/Escape/arrows/characters. A held Escape must not close a replacement picker or
clear the underlying pane selection after cancellation. Existing palette and pane-filter
bindings keep their canonical mapper, single repeat guard and command routes.

The isolated actual CommanderWindow now supplies its existing TextEntry context while those
three selection states own input. This is a conservative native-input fence, not a final
picker key map: unbound keys pass through, and no picker Enter-submit or focus cycle is added.
Its existing IsTextComposing predicate includes the neutral picker control's composition
state. Cancellation Escape is observed by the existing KeyboardIntentMapper repeat guard
before forwarding changes the owner. No second mapper, guard, command or dispatcher exists.

The two native event handlers call extracted routing methods. Test bridges supply normalized
KeyboardInput through those same methods and current scope context. The native translator,
physical event delivery, pointer reset/focus prelude and OS IME remain outside this seam.
Only fixture source changes; repo product/test/tooling still match main d628c61.

## Trials and results

| Attempt | Observed result |
| --- | --- |
| 370 | Extracts shared routing without changing its decisions, exposes composition state, and adds tests. Both original cases fail at condition1: picker falls back to file-list context; composition Escape closes its exact owner. |
| 371 | Changes only CommanderWindow's scope context, composition predicate and Escape observation. Scope/repeat/stop case passes3groups/29conditions; composition/repeat/stop passes3/11. |
| 372 | Adds tests for pending/cancelling real-read drain and existing key routes. Pending passes2/8; cancelling passes1/6. Legacy case fails condition6 because the fixture sends Enter immediately after assigning Text, before native TextChanged has delivered the searched selection. The original failure remains. |
| 373 | Test-only correction waits for the one native palette row with exact SelectAll intent before Enter. Existing pane character, Ctrl+P/palette action, held Enter and slash/filter cases pass2/10. Runtime/routing/picker source is exact371. |
| 374 | Removes only the picker Escape press observation from373. Scope case fails condition27: a held Escape after cancellation clears original pane marks. This is a causal comparison, not a mutation score. |

Current selected proof is11groups/64conditions across five successful processes. Reuse371's
40conditions and372's14 because373 changes only tests/wording; their runtime and routing
inputs are unchanged. Do not count passing prefixes of failures or unrelated earlier units.
All five builds370–374 have zero warnings/errors. Original370/372/374 outcomes are retained.

The waiting cases hold an actual fixture file read, enter PendingSelectionAction or
SelectionCancelling through the existing coordinator, and verify no mapped pane command,
duplicate submission, launch or fabricated release. Fresh Escape cancels; only releasing the
actual read permits final drain. Scope/compose cases preserve exact pane/selection identity
across cancellation, held keys, reopening and terminal Stop. Legacy character/query events use
the original routes; the palette query TextChanged comes from a real native property change.

## Evidence, commands and review

Evidence: D:/NeNeCommander/evidence/search-preview-20261203.
Output: D:/NeNeCommander/outputs/search-preview-20261203.
Current immutable source: app-key-source-373.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 371 -Source app-key-source-371
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 371 -Attempt 371-keys-scope
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 371 -Attempt 371-keys-compose
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 372 -Attempt 372-keys-pending
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 372 -Attempt 372-keys-cancelling
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 373 -Attempt 373-keys-legacy
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-app-key-375.ps1
~~~

The same build entry runs370/372/373/374 against matching app-key-source directories.
The same run entry records370-keys-scope/compose,372-keys-legacy and374-keys-scope failures.
app-selection-stages-* and app-probe-stages-* retain every exact command, start/end and exit.
Each run uses fresh synthetic D fixtures and an offscreen, nonactivating owned window. No
shared-desktop keyboard injection is used. Original370/371 result scope text incorrectly said
the image panel was attached only in notice cases;372 corrects it to notice/key cases. The
panel was attached by ProbeAttachPicker in these key cases, with no new visual proof.

Readback375 verifies5,116input observations over6sets (362 and370–374), all five complete file
deltas,60nonself reference/consumer DLL pairs and9binary-bound outcomes. Application,
Presentation and Checks inputs remain exact362. No owned executable remains; product diff0.
Root direct source/evidence review376 finds no further required correction in this finite
input-fence experiment. No independent verdict or product/full-gate acceptance is claimed.

Physical keyboard/IME/clipboard, actual translator/modifier delivery, focus traversal/restore,
accessibility, native row activation and accepted key/layout decisions remain separate.
Unbound/pass-through means only that this handler does not consume the key; it does not prove
what the native control ultimately does. The explicit composition handlers are not a real
IME session. Existing native/resource limits, full-pipeline numerical budgets and the unsent
Canvas consultation remain open. Earlier publication/current-painting proof stays separately
scoped and is not included in64. No unchanged product test or CI is repeated for these docs.
