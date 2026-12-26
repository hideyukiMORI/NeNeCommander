# Selection captions and command projection — December 7, 2026

Status: selected preparation proof completed locally at 08:32 JST for Issue #536
and preview #533/#534. The existing Draft PR #613 remains unfinished. This unit adds
inactive Presentation projection and resource inputs, not a new window or input route.
ADR-0097 is still proposed; final design and shared-contract/security adoption remain.

## Invariant and canonical path

SelectionSession retains selection state. CommanderSelectionCommands and the existing
CommanderSelectionHost qualify the original candidate; CommanderSession remains the
sole final executor. SelectionCommandProjection captures existing CommandPaletteCaption
and CommandPaletteFeedback once, preserving the exact CommandCandidate, availability,
reason, shortcut and automation name/identity. It adds no catalog or executor.

The retained experimental projection is migrated from
app-marshalling-source-692/Presentation/Commands/SelectionCommandProjection.cs.
Its search label remains the localized title, followed by U+0009 and the shortcut when
present. That is an explicit single ranking string: subsequence matching may span those
fields, and the separator contributes to the existing rank offsets. This unit does not
change that proposal, invent field weighting, or accept final highlight/layout behavior.
A copied record or another source's candidate is refused despite an equal ordinal/title.

SelectionPreviewPresenter receives the existing immutable lease-free observation and
returns only three localized caption strings. It acquires no image, file content,
exception, worker or ownership. Read EOF/cap and text display Full/Characters/Lines stay
independent. A complete display cannot claim EOF, and EOF cannot hide display truncation.
Empty text after a capped incomplete scalar does not claim an empty file. Refused content,
target exclusion, filesystem refusal, waiting and worker failure stay distinct. The view
receives no diagnostic type name or exception message.

Three production types and two owning test files are new. The three shipped resource
catalogs receive 32 keys each. Existing catalog values, Application/Infrastructure code,
host/lane/renderer implementations, packages and normal window/input routes are unchanged.

## Selected verification and reuse

The selected scope is the changed projection and its real owning consumers. The current
20 cases have zero skips:

- Seven unaffected caption cases from 25 retain refusal, absence/wait/defect and immutable
  language-change facts.
- Four read/display cases from 26 verify the revised English count wording and independent
  EOF/cap/display facts through the actual shipped catalogs.
- Nine cases from 28 contain six command-projection cases and three filesystem-refusal
  classification cases after the flat-switch correction.

Command cases use the real CommanderSelectionHost and ranker with all three shipped locales,
find the original command by title and shortcut with one label capture, reject copied and
foreign candidates, preserve old localized rows, retain unavailable-command refusal, and
execute SelectAll once through the canonical path. No content read or file launch is added.

Both real owning test and App builds pass with zero warnings/errors. Record 30 binds
1,999 engineering inputs, exactly three changed resource files and five new source/test
files relative to renderer record 18, plus seven identical normal producer/consumer DLL
pairs. It retains accepted source, normal binaries and the generated resource index.
Resource record 29 verifies all 32 keys in all three catalogs, equal placeholder order,
no duplicates and every previous resource value unchanged. This is resource/projection
proof, not actual window localization or a visual acceptance result.

The unmodified canonical CS-013 engine measures 201 sources. It finds no new-code violation;
the existing KeyboardHelpPresenter nesting finding remains, with four unresolved invocation
observations. Its exit 1 is not a whole-project pass. The exact metric sources/hashes match
record 30. No rule, baseline, suppression or threshold changed.

Prior model/ranking/native read/parser/lease/lane/host/render-join guarantees and renderer
17 are reused because the responsible implementations are unchanged. The normal assemblies
now include new projection/resource inputs, so no new native execution is claimed by their
new hashes. The original renderer sources/binaries and actual-DLL proof remain retained in
record 18. No additional independent review, unrelated regression, coverage, mutation, full
gate or CI was selected. Final substantial shared-contract/security adoption still needs
its already-planned canonical/deep-review scope.

## Exact commands and iterations

Permanent evidence: D:/NeNeCommander/evidence/search-preview-20261207.
Normal outputs: D:/NeNeCommander/outputs/search-preview-20261207/product-renderer-05.

preview-caption-stages-25/26.json and selection-localized-stages-28.json retain every
argument, working directory, environment, start/end, duration, exit and raw log. Commands
use the normal pinned SDK and existing locked restore from renderer 05:

~~~powershell
dotnet format NeNeCommander.Presentation.WinUI.csproj --no-restore --include <exact changed sources> --verbosity minimal
dotnet format NeNeCommander.Presentation.WinUI.Tests.csproj --no-restore --include <exact changed test> --verbosity minimal
dotnet build tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -nr:false
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
~~~

UseArtifactsOutput=true, ArtifactsPath=.../product-renderer-05 and
UseSharedCompilation=false. The recorded dotnet test-DLL invocations use exact class/method
filters and write TRX to that output's results directory. 25 passes 14 cases; 26 executes
only four affected cases after two English count templates and one expected string change.
The other ten were not repeated for that wording change. 28 executes only the six new
command cases and the three classification cases affected by the structural correction.

Before 25, caption text was refined to describe display truncation alone, and the capped
empty-text fixture was made a valid one-byte-prefix case. 26 replaces English quantity
phrases with a count label that works at one byte as well as larger values. The original
25 source is retained. Metric 26 reports a new nesting depth 4 at FailureKey; 27 replaces
that conditional chain with a flat guarded switch and preserves the original file.
Metric 28 retains only the pre-existing Help finding. There were no failed behavior cases.

Formatting in 28 takes 130.58 seconds and 78.39 seconds; both exit 0. The final test build,
nine-case execution and App build take 22.08, 3.05 and 58.38 seconds. These are engineering
command durations, not product responsiveness measurements. A read-only source search was
too broad and was interrupted; later reads used the exact retained source. A metadata
inspection without the normal shell profile could not locate Python and was repeated as
native PowerShell JSON inspection. Neither changed source or verification results.

## Publication, design access and remaining work

Renderer commit 8b6b47f is published to the existing branch. The connector's PR-body update
returned GitHub API 403, not an automatic-approval rejection. The same prepared body was
updated with normal gh pr edit and read back in pr613-readback-22.json: Draft true, exact
8b6b47f head, main 8f1c0f5. No Ready/merge or new CI was requested.

Today's dedicated Chrome tab request for https://claude.ai could not create a tab because
the browser host was unavailable. No brief was sent and no unrelated window was inspected.
The existing Canvas-destination question remains pending. The earlier unrelated-window
automatic rejection is not retried by another route.

Normal commit hooks and publication of this coherent projection unit follow. Actual
CommanderWindow callbacks, source/query/result view, input activation, approved Canvas
design, isolated physical keyboard/focus/IME, final threat/conformance reconciliation and
required canonical/security adoption remain. No search/preview Issue or release is complete.
All unfinished worktree/output and original evidence remain retained; no cleanup is due.
