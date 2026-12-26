# Search development daily report — December 7, 2026

Status: paused at hide's request after the approved Draft publication completed. No further development until instructed.

## 停止時点の要約 — 2026年12月7日 18:32 JST

hideの「承認。区切りのいいところで、止めて日報と引き継ぎ書を書いて」に従い、
承認された公開を読み戻しまで終え、この日報・引き継ぎの保存を区切りとして停止する。

- mainはf63f2fcb17abb73bd824cb16c3729b5a6c65fff7で変更なし。
  独立した停止契約のIssue620/PR621/622は統合・恒久証拠保存・完了worktree整理まで完了。
- [Draft PR613](https://github.com/hideyukiMORI/NeNeCommander/pull/613)へ、承認済みの固定HEAD
  f8121aec64a17ae2a6e83df90a71d99bc4b6a1ce（未公開だった20コミット・62ファイル）と
  body217を反映。218の読み戻しでHEAD、4,910文字の本文の完全一致、OPEN/Draftを確認した。
  旧publication139の保留は今回の明示承認と公開で解消。Ready・mergeは行っていない。
- GitHub連携の本文更新は403（Resource not accessible by integration）だったため、
  同じ承認済み本文を既存CLIで反映した。これはサービス権限エラーで、今回の自動承認拒否ではない。
- 検索側はaccepted ADR0098の一つの停止結果契約へ統一。通常構成の対象31件が成功。
  追加のホスト依存表示14件は13件の成功を再利用し、旧停止例外の期待1行を修正して残る1件も成功。
  描画再入は変更非依存11件を再利用し、所有者依存3件を現行構成で確認した。
- 隔離した実ウィンドウ接続候補197は、実App/nativeビルド警告0・エラー0、7シナリオ・156条件成功。
  実close4件と障害通知・後処理後のclose拒否3件を区別。候補6ソースは通常製品へ未収載。
- 最終214は2,027入力中の差分がテスト1行だけで、173テストPDBソース、7consumer、
  5つの不変製品DLL/PDBペアを確認。元の失敗・修正・再利用範囲は下記の記録とD側に保存済み。

検索機能・共有プレビューのIssue536/533/534は未完了。ADR0097とCanvas設計相談・受理、
通常画面と入力の接続、隔離した物理キー/フォーカス/IME、最終のthreat/conformanceと
影響範囲に必要な機能・安全性検証が残る。今回の成功を製品全体の受理やrelease証拠とはしない。

この停止記録3文書はローカル保存する。承認された217の固定公開内容に後から混ぜてpushしない。
保存後のローカルHEADはD側のclosing-save-220.jsonを正本とし、公開HEADとの差を引き継ぐ。
再開時にこの文書差分の扱いを先に確認し、既に完了した製品pushや不変入力の試験を繰り返さない。

主な品質記録: [停止consumerと追加表示14件](../quality/2026-12-07-async-drain-consumers.md)、
[描画再入](../quality/2026-12-07-render-cycle-preparation.md)、
[実ウィンドウ候補](../quality/2026-12-07-selection-window-composition.md)。
各記録に正確な試験コマンド・原失敗・開始/終了・所要時間と環境上の限界を残している。
今回の公開コマンドは次のとおりで、両方exit0。公開や停止記録のための製品再試験は行っていない。

```powershell
git push origin f8121aec64a17ae2a6e83df90a71d99bc4b6a1ce:refs/heads/docs/536-search-design
gh pr edit 613 --repo hideyukiMORI/NeNeCommander --body-file D:/NeNeCommander/evidence/search-preview-20261207/pr613-body-217.md
```

未完了のD:/NeNeCommander/worktrees/issue-536-search-design、同outputs/search-preview-20261207、
同evidence/search-preview-20261207と以前の全検索成果物を保持する。620の完了整理はreceipt23で確認済み。
実行中の検証コマンドはなく、新たな削除は不要。後片付けの承認待ちはない。

以下は各時点の試行と判断の履歴で、古いactive/head/publication-hold記述はこの停止要約で更新される。

## 開始時点の記録

Status: resumed under hide's December 7 instruction to continue milestone work until stopped.
Issue #536 and shared preview #533/#534 remain unfinished. Draft PR #613 is open at
8b6b47f157b5e12102b28af85fb97c15846bb1e9; main remains 8f1c0f5. ADR-0097 remains proposed.

## Resumption and selected work

The saved search worktree is clean. GitHub readback confirms the Draft head and open work items.
The December 4 handoff identifies the next coherent unit: App's concrete image renderer and
immutable lease-free view projection, followed by actual composition and affected framework proof.
Existing SelectionSession and AsyncWorkOwner retain state and task ownership. Image preparation
must finish before qualified attachment; detach precedes disposal. Diagnostic hashes, clocks,
held-test seams and experimental dependencies must not enter the product.

Reuse the completed ranking, text, PNG, native lifetime and shared-host guarantees while their
relevant inputs remain unchanged. The App framework adapter/source migration needs its own build
and directly affected native rendering checks; no unrelated whole-layer execution is selected.
Final shared-contract/security adoption remains a separate required integration scope.

## Exploration and limitations

Read the repository constitution, project charter/state and applicable architecture, command,
layout, language, verification, workflow, security and design contracts. Compared main with the
saved search branch and read the current handoff, migration plan and host proof. The oversized
historical state/remote outputs were initially truncated; bounded follow-up reads recovered the
relevant content. Initial Git status failed on ownership under the restricted execution identity;
per-command safe.directory for the exact repository permits inspection without changing global Git.
The user ignore file reports access denied under that identity. No product test, build or CI ran.

The prior Claude /design capability investigation distinguishes CLI access management from actual
Canvas advice. The intended Canvas destination remains unresolved. Do not retry the rejected
inspection of an unrelated browser window. Today's explicit design instruction authorizes another
appropriate consultation when the required surface is identified. Shared-desktop keyboard/mouse
injection remains prohibited; normal settings and unrelated sessions stay preserved.

Permanent resumption evidence: D:/NeNeCommander/evidence/search-preview-20261207/resume-preflight-01.json.
Prior current product artifacts: D:/NeNeCommander/outputs/search-preview-20261203/product-migration-733.
All unfinished source, outputs, original failures and prior evidence remain retained. No cleanup hold.

## App renderer and observation preparation

The next coherent migration unit is implemented: three actual App image-rendering sources,
fifteen immutable observation types, host Observe methods and one owning test source. The
existing selection/session/lane owners and command routes remain unchanged. The unit has
17 current observation cases (16 unchanged 07 + corrected 09), clean normal App/test builds,
actual-DLL pixel conversion for all 65,536 component/alpha pairs, and five native boundary
cases/15 conditions in 17. No UI input or final visual activation is claimed.

The original analyzer/test and diagnostic-host failures remain, including the unsupported
picker-movement test assumption, pre-OnLaunched native crash, XAML resource conflict and
incorrect terminal-disposal probe assumption. The corrected native observation compares
bitmap closure with direct framework disposal and observes detach while still live. No
product code changed during the native probe corrections. Details, external source context,
exact commands, durations and reuse are in [the quality record](../quality/2026-12-07-preview-renderer-migration.md).

Record18 binds the current engineering inputs, source/binary snapshots, seven normal consumer
pairs and exact native consumers. Compared to796 only the existing host changes, with19new
engineering files. CS-013 measures198sources: no changed-code finding, existing Help nesting1,
unresolved invocations2. No unrelated tests, independent review, full gate, mutation or CI.
Normal hooks and publication to existing Draft613 follow without repeating successful proof.
Main8f1c0f5/ADR0097 remain unchanged; continued composition is the next work.

Evidence D:/NeNeCommander/evidence/search-preview-20261207 and its accepted-source-18 snapshot;
outputs D:/NeNeCommander/outputs/search-preview-20261207. Earlier536source/results and unique
failures are retained. All work remains unfinished, so no cleanup is due or blocked.

## Localized projection preparation

Renderer commit 8b6b47f is published in the same Draft PR613. The GitHub connector returned
403 for metadata; normal gh updated the prepared body and readback22 confirms Draft/head.
The dedicated Claude tab attempt could not connect to a browser host, so no design brief
was sent. The prior pending destination question and unrelated-window rejection remain.

The next coherent unit adds lease-free preview captions and exact-candidate command
projection. It keeps the current owners, catalog, command execution and native rendering.
Twenty current cases/zero skips use seven unchanged caption cases25, four affected cases26
and nine final command/classification cases28. Actual App and owning test builds have zero
warnings/errors. Resource29 checks 32 keys in each of three catalogs, existing values
unchanged and equal format argument order. Record30 binds 1,999 inputs and seven normal
consumer pairs. Metric28 has no new-code finding; the existing Help nesting finding and
four unresolved invocation observations remain explicit.

The original new nesting4 finding in26 is retained and corrected to a flat switch. English
byte-count wording and the exact affected retest scope are recorded. No failed behavior
case, unrelated suite, independent review or CI. See
[the projection quality record](../quality/2026-12-07-selection-localized-projection.md)
for exact commands, durations, source/binary retention and limits. Normal save/publication
follows; main/ADR/design/input acceptance remains unchanged. Continue the remaining
composition preparation under the same active instruction.

## Original callback preparation and common-owner defect

The main614Help correction and closing records are reconciled from6606e7; cleanup14 confirms
the separate614worktree/output absent with all442files preserved. Original callback preparation
now passes17cases/0skips and a clean owning build; metrics201sources has0findings/4unresolved.
One additional ordinary-plus-Escape failure reproduces loss of the earlier exception through
the unchanged common owner. Keep this unit incomplete and correct that owner in a separate
main-based Issue before acceptance. No new view/input/design is activated. Original metadata,
diagnostic-output and timestamp-comparison attempts are retained and explained in the
[quality record](../quality/2026-12-07-selection-ordinary-dispatch.md).

## Main617 reconciliation and completed ordinary callback unit

The independent main-based617correction now retains both ordinary/Escape run failures.
ProductPR618/mainc28fe0a and closingPR619/main5c29c03 are exactly tree-equal to their
reviewed candidates. All1522files/423119807bytes are permanently retained; verified
cleanup25 removes only completed617worktree/output, keeping branches/commits/evidence.
The initial closing24helper mis-replaced an evidence-date string and failed before
any integration stage; its original and bounded correction are retained and described
in the ordinary-dispatch quality record. No product retest followed that tooling typo.

Search reconciliation40 preserves both state histories and imports exactly617's owner
and one owning-test file. All other2013non-document inputs are unchanged. Dependent41
passes18cases/0skips and a clean owning build; the original dual-fault regression now
retains both exceptions and finalizes once. Binding42records2015currentinputs,3normal
consumer pairs,9source files,4normal binaries and the TRX. Original17pass/1failure remain.

This accepts only callback preparation. Actual window/view/input composition, design,
final ADR0097/security adoption and isolated native-key/focus/IME proof remain unfinished.
Normal-hook save and Draft613publication follow; no searchReady/merge or added Preview.

## Query-caption preparation — 10:36 JST

The original callback unit is saved/published through00fd867 in Draft613. The next bounded
unit now distinguishes waiting, failure, completed empty/count and five whole-query limits
using the existing exact-current host observation. Eleven cases/zero skips and owning/App
builds pass. Nine keys in each shipped catalog preserve all old values and count placeholders.
Canonical subset metrics:202sources,0findings,4unresolved observations. Binding53matches2017
inputs and7normal consumer pairs, with sources/DLLs/resource index/TRX preserved. Original48
style and50test-API compile failures remain; final52passes without repeated successful tests.

Exact commands, original attempts, durations and reuse limits are in
[query-caption quality](../quality/2026-12-07-selection-query-captions.md). Normal hooks and
Draft publication follow; this does not connect the actual window or activate an input/view,
accept Canvas/ADR0097 or replace final shared/security adoption. Continue the remaining actual
composition preparation. Retain every unfinished search output; no cleanup hold or due deletion.

## Rendering cycle and publication hold — 10:50 JST

Query-caption5fadfc8 is saved locally with112conformance/security24/message checks passing.
Automatic review55rejects its push/PR-body update before execution, citing missing specific
payload/destination approval despite the standing normal-publication authorization. The pending
question names that9-file commit/body55 and existing Draft613 destination. No alternate retry.
Draft613 remains00fd867; current local development is not a successful public update.

Independent render-cycle preparation adds one internal ordering class and three test files.
Eleven cases/0skips pass with a clean owning build. Current snapshot capture follows reconcile;
finite reentry coalesces; every deferred caller retains the exact frame outcome; existing work
ownership survives immediate/held success/held failure and reentrant Stop. Static58:203sources,
0findings/4unresolved. Binding61:2021inputs, all2017old inputs unchanged,3normal consumer pairs.
Original57ignored-return and59assertion-order build failures remain;60is the first behavior run.

See [render-cycle quality](../quality/2026-12-07-render-cycle-preparation.md) for commands,
durations, source bindings and limits. The actual window is still unconnected, and unchanged
App/native tests are not repeated. Normal local saving follows; publication stays pending.
Keep all unfinished work/output. No cleanup rejection or deletion is due.

## Final render-cycle preparation — 11:01 JST

Normal save62rejects the initial broad catch underCS-017 before any commit.63replaces it with
the existing completed-Task exception-boundary approach; original synchronous error/aggregate
identity and existing render-cancellation semantics remain. Conformance64passes112rules.
Current proof is13cases64plus1new aggregate-container case67,0skips, clean builds. All2021inputs
for64and its3normal production DLLs remain unchanged, so its13cases are reused. Metric68has
203sources/0findings/4unresolved;69binds2022inputs with2017pre-unit inputs unchanged and5newfiles.
The console's old4-file label is separate from the verified5-entry JSON/source snapshot.
Original57/59/60/61/62and pre-change63sources remain; old11-case source is not current evidence.

[The updated quality record](../quality/2026-12-07-render-cycle-preparation.md) owns exact commands,
durations and limits. Local save follows. Publication55is still held without retry, Draft613
still00fd867; actual window/input/design/ADR0097/security acceptance and cleanup state are unchanged.

## Captured source captions — 11:16 JST

The local Issue #536 preparation now describes all four captured source kinds. Visible-item
text uses the unchanged PaneCountsLine and exact retained active-pane identity; it distinguishes
shown/loaded and partial/previous listings, names the source location and excludes subtree
search. Query edits do not relabel source counts as matches. Four keys per locale preserve
all 745 prior values.

Original 73's IDE0046 failure and 74's three incorrect test-literal expectations remain.
Final proof is ten unchanged passes from 74 plus three corrected cases from 76, zero skips;
owning/App builds pass without warnings/errors. Binding 79 matches 2,024 inputs and seven
normal consumer pairs; the only test correction and identical three product DLLs justify reuse.
Canonical subset 77 has 204 sources and no findings. Diagnostic 78b explains all five unresolved
observations as nameof syntax, without diagnostics; original diagnostic output-path failure 78
is retained. See [source-caption quality](../quality/2026-12-07-selection-source-captions.md).

Normal local save follows. Publication 55 remains held without another attempt, and the earlier
pending question covers only query-caption 5fadfc8/body55. Render-cycle ed3dbab and this new unit
are additional local work. Actual window/input/design/ADR-0097/security acceptance remains
unfinished; no native or full-gate success is inferred. Keep the search worktree and outputs.

## Async lifetime architecture review — 11:26 JST

hide relays Claude's concern that #601 → #604 → #607 → #617 indicates excessive lifetime
complexity. Investigation now takes priority over further window/search connection. The
[design review](../design/2026-12-07-async-work-lifetime-review.md) groups #601/#607 as ownership
composition and #604/#617 as independent-failure retention; #607 changed the caller, not the
AsyncWorkOwner class. No observed production incidence rate is asserted.

Main and Draft owner hashes match. Record81 binds the13read inputs and both heads. The review
identifies generic run ownership, Escape-specific admission and split Stop/Fault/observer
outcomes in one mechanism. Preferred comparison separates one-run lifetime from Presentation
input admission while preserving a single execution/ownership path. A state/ownership/error
contract comparison precedes any replacement ADR or implementation. Existing fixes remain.
No product changes or build/test/CI reruns are made for this review. New source-caption work
is saved as1e0ff13 with normal112/security24/message checks passing. Publication55remains held
without retry; prior pending approval does not include later local commits. Search536is still
unfinished and its worktree/evidence remain retained.

## Lifetime state and contract comparison

The [contract comparison](../design/2026-12-07-async-work-lifetime-contracts.md) maps the
current run phases, two-slot admission, callback/lock boundaries and distinct failure
channels to existing sources and named tests. It favors separating one-run ownership
from Presentation input admission, conditional on reducing repeated decisions across
callers; a file split alone is not an improvement. Real-task completion admission stays
in the initial proposal because the current window does not queue a rejected input.
Immediate fatal notification remains separate from the final diagnostic result, with
no duplicate notification inferred from reading that result. No incidence measurement,
new reproduction, product edit, build/test/CI, accepted ADR or publication is claimed.
Record83 binds the inspected inputs and main/Draft heads; engineering inputs remain
unchanged from79. Next specify the candidate API/result/lock contract before a separate
implementation Issue and replacement ADR. Publication55 remains held without retry.

The exact document check was
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/record-lifetime-contract-83.ps1
(exit 0):30 inspected inputs,2,024 unchanged engineering inputs,6 named test declarations
and9 local links. This checks correspondence, not execution of those tests. Local save85
uses the normal commit hook (eng/check.ps1 -Mode Commit); its receipt records the result.

Original preflight84 rejected trailing spaces in these two record paragraphs before
starting the commit hook. The original documents are retained;85 removes those spaces.

## Isolated lifetime ownership prototype

The [isolated prototype](../quality/2026-12-07-async-lifetime-prototype.md) tests whether
completion must clear its parent's ordinary/Escape references. The candidate retains
at most two completed run handles, clears Work/CTS after observation, and uses the
existing Completion for ownership. It removes the two parent-reference release paths.
Existing75cases pass with zero skips and a clean prototype build. Original87's20IDE0130
layout errors remain;88 fixes only lab namespace/directory placement. Binding90 verifies
20PDB source checksums,18unchanged test/helper files,2normal dependency pairs and2,024
unchanged repository engineering inputs. This is no normal App/Presentation build,
new defect reproduction, performance result or final architecture acceptance.
The candidate still retains the current input policy, locks and Fault/Stop split; do not
merge this small delta alone. Use it to complete one ownership/admission/result proposal
and caller migration with ADR-0030/0058/0071. Keep the unfinished lab and original evidence.
Publication55 remains held without retry; no new public payload or accepted ADR exists.

## Terminal-state contract comparison

The [contract proposal](../design/2026-12-07-async-work-lifetime-contracts.md) narrows the
initial all-causes result idea to one await that reports whether an owned task defect was
observed. Cancellation failures still fault the same terminal Task after cleanup. It adds
no failure history, delivered flag or global deduplication registry. The isolated shutdown
consumer withholds normal close without rethrowing the already observed worker defect.
This deliberately changes the Stop/delegate types and behavior under a recording observer;
it is not a compatible product refactor or proof of survival after production fatal reporting.
Original95unused-result build failure remains.97passes79cases/0skips with0warnings/errors;
98binds22PDB documents,14unchanged and4mechanically adapted existing test/helper files,
2normal dependency pairs and2,024unchanged repository inputs. Four new boundary cases are
separate. Existing assertions remain. The old18file console label is explicitly corrected.
[Quality](../quality/2026-12-07-async-lifetime-prototype.md) retains both candidate versions.
Actual App/selection caller migration, single-run/input separation and replacement ADR remain.
Publication55remains held without retry; no product/dependency or accepted ADR changed.

## December 7, 12:30 JST — responsibility split compared, recommendation narrowed

The isolated three-class candidate passes 79 cases with zero failures/skips and a clean
build. Original102's IDE0032 failure remains;103 changes only the same stopped-state
property form. Binding105 matches24 PDB sources,19 unchanged test/helper files from98,
two normal dependency pairs and2,024 unchanged repository engineering inputs.

The split confines Task/CTS behavior but removes no lifecycle states, adds a shared scope
and references, and retains the caller-held lock protocol. Physical lines316->352 are
labelled source size, not complexity or performance. Do not adopt the full extraction
only because it passes. The recommendation now favors the typed terminal contract and
retained-run reference protocol together with actual caller migration, in one bounded
replacement decision. Actual App/selection consumer proof and the implementation
Issue/replacement ADR remain necessary before product adoption.

See [contract comparison](../design/2026-12-07-async-work-lifetime-contracts.md) and
[prototype evidence](../quality/2026-12-07-async-lifetime-prototype.md).
All three accepted experiments remain separately retained. The mutable lab now contains
the split candidate; do not infer earlier source from it. Product/main are unchanged;
publication55 remains held without retry. No native input, additional CI or cleanup.

## December 7, 12:49 JST — actual selection drain consumers

The isolated candidate now migrates the actual selection lane/lanes/failure boundary/
action coordinator/host to typed drain results over98's owner. It removes two post-drain
Fault reads and prevents dispatch after an observed worker defect without republishing it.
Independent cancellation/finalization causes remain on the cleanup exception path.

Distinct successful proof is37cases:28unchanged110 +8unchanged113 +1corrected115, all0skips.
Original113's assertion-order failure is retained. Binding120 matches224Compile/PDB inputs,
230unchanged prior source/configuration files,2normal dependency pairs and2,024unchanged
repository engineering inputs. Canonical CS-013 inspects202sources with0findings;
all5unresolved observations are nameof syntax, without candidates or semantic diagnostics.

[Evidence](../quality/2026-12-07-async-drain-consumers.md) records the exact tests,
intentional contract/assertion changes, commands, original failures and limits.
Failed helper116 briefly created four empty C-side output directories; checked nonrecursive
cleanup confirms all absent. No cleanup hold exists.119's recording-only JSON key failure
is corrected by120 after verifying the retained snapshot hashes; no behavior test repeats.

All sources and results remain on D; normal product/main are unchanged. Actual App/window
consumer migration and normal App/native close proof, implementation Issue/replacement
ADR and final public-record closure proof remain. Keep the architecture review ahead of
additional feature connection. Publication55 remains held without retry.

## December 7, 13:18 JST — actual App trial and proposed replacement

The bounded candidate now compiles the actual App project with source substitutions:
202 Presentation and52 App handwritten sources,0warnings/errors. Window returns pane
state inside existing session cleanup; App combines window/startup states after its
nested finally disposal. Existing ownership architecture case passes1/0skips. New
WorkDrainState closure proves abstract-copy/known-copy allowed and3concrete attempts
rejected, with2sealed known cases. No native window/shutdown execution is claimed.

Binding133 matches254Compile/PDB inputs,224prior consumer sources,2,024unchanged repo
engineering inputs and4normal producer/App/Architecture pairs. Snapshot133 retains289
files. Dependency131 records source/method/field correspondence despite distinct binary
hashes; it is not whole-PE identity. Helper132's automatic-variable mismatch occurs
before snapshot creation;133 corrects the helper only. Original130/132 and annotation134
remain. No successful behavior test is repeated for helper or document changes.

[ADR-0098](../adr/0098-terminal-drain-state-and-run-ownership.md) is now proposed, not
accepted. It keeps one owner, adopts retained-run completion and typed terminal state
as one coherent migration, and rejects the full extraction/global notification ledger.
Actual host shutdown proof, complete caller inventory, the separate implementation Issue
and final adoption remain. Main must not import unfinished search sources; reconcile
Draft selection callers with the same contract before feature activation.

See [App evidence](../quality/2026-12-07-async-drain-app-proposal.md) for exact commands,
original corrections and limits, including unchanged App cleanup exception precedence.
Normal local document save follows. Product/main stay unchanged. Publication55 remains
held without retry; earlier pending approval does not cover these later commits. Keep
all unfinished work/output. No cleanup hold or completed-task deletion is due.

## December 7, 13:44 JST — actual host shutdown candidate verified

Native build142 passes0warnings/errors using the existing fixed native-host lock.
Six143 owned-window processes pass124facts: two actual final closes return the application
loop; four worker/cancellation failures finish cleanup and withhold normal close before
fixture cleanup. Every case receives2cancelled system-close events, starts1drain and
saves1final settings document. Pane/settings/startup barriers preserve the ordering.
Exact worker/cancellation causes are observed once, including cancellation containers.

The actual candidate ShutdownAsync/StopAsync/final-close/Dispose methods are unchanged.
Only test entry/construction/composition/observation differ; ports and observers are
controlled. No normal production startup/settings/fatal-survival/physical-input claim.
Source inventory140 records13flows/24lexical hits and3cleanup-only discards. Binding145
matches64PDB sources,213host inputs,207unchanged mapped copies and every native consumer;
2,024repository inputs remain unchanged.21native files plus permanent source141 are kept.
Original144path comparison and146duration annotation change recording only; no test repeats.

[Native evidence](../quality/2026-12-07-async-drain-native-proposal.md) owns commands,
per-case outcomes and limits. All6processes exited0; none pending. ADR0098 stays proposed;
normal implementation Issue/migration and final acceptance remain. Publication question139
is still unanswered and covers exact11d3397/body139 only; these later records remain local
and must not be silently added to that payload. No publication retry or cleanup hold.

## December 7, 13:58 JST — main-based migration prepared

The isolated main5c29c03 candidate now limits product migration to five files, preserving
main's palette/composition and excluding unfinished search sources. Seven test files are
prepared, including two main-specific signature/result adaptations found outside the earlier
prototype. Original assertions remain. Patch149 passes apply-check without changing main.

150 verifies six project Compile/output mappings.151 builds actual main App and Presentation
tests with0warnings/errors;86focused cases pass,0failed/skipped. This run is justified by
main's different Application/dependency inputs. Binding153 matches954handwritten PDB sources,
seven normal consumer pairs and1,786current engineering hashes;26accepted files are retained.
App Stop/Shutdown method text matches native143's candidate after newline normalization,
but its different dependencies mean143remains separate candidate runtime evidence.

[Main preparation](../quality/2026-12-07-async-drain-main-proposal.md) owns commands, scope and
reuse limits. A concrete implementation Issue draft152 exists locally, with no Issue yet
created. Final main/Draft adoption, normative reconciliation and selected branch/mutation
proof remain. Both product trees stay unchanged; only research documentation is saved.
Publication139 stays fixed to11d3397/body139 and does not cover this later record/new Issue.
No external retry, active process, cleanup hold or completed-task deletion is pending.

## December 7, 14:23 JST — selected lifetime measurement completed

The main-based candidate remains outside both product trees. It is now13files:5product and
8tests.157owner114/114 and shutdown4/4branches pass; its missing Combine0/4 prompts5newcases159,
allpassing0skips and Combine4/4.86unchanged cases are reused.160's case-sensitive XML attribute
error remains;161corrects derived counts only. No product source changed during this unit.

Complete/VSTest mutation163 reports123/125=98.40% at original90aggregate threshold:
107Killed/16Timeout/2Survived, with20selectedCompileError/42Ignored and zero scored outside
three selected sources.166 explains the reachable equivalent coalescing order and duplicate
null guard without removing either survivor.76initial VSTest entries are not relabelled as
91MTPcases. Normal producer/consumer hashes restore;762inputs are unchanged at that point.

167format fails on new-test LF endings;168corrects CRLF only and passes the affected file.
Referenced production projects were skipped by that test-project formatter, explicitly
leaving final product format/conformance for adoption.170binds150current test PDB inputs,
5unchanged normal product DLLs,761unchanged mirror inputs and1newline-only change;31files
are permanently retained. No successful behavior/mutation test repeats for that correction.

[Main candidate evidence](../quality/2026-12-07-async-drain-main-proposal.md) owns raw outcomes,
per-file subtotals, commands and limits. Local Issue draft152 is updated; no Issue is created.
Read-only165 confirms Draft613still00fd867/main5c29c03. Publication139 remains exact11d3397/
body139, unanswered and excluding later records/new Issue. Formal atomic main/Draft adoption
still remains; ADR0098 is proposed. All unfinished sources/outputs stay; no cleanup hold.

## December 7, 14:34 JST — formal Issue publication blocked

Measurement documents are saved asae08923 with the normal112conformance/security24/message
checks passing. The separate main-based implementation Issue was prepared as the exact
lifecycle-implementation-issue-payload-174.json and submitted through GitHub create_issue.
Automatic approval rejected it before creation: internal project details and evidence-derived
claims require explicit trusted approval of this specific external payload/destination.
This was a distinct main implementation Issue under the standing publication authorization,
not a retry of the denied query-caption push/PR update. No Issue was created or alternate
submission attempted. The14:27:43JST question for this exact payload is still unanswered.

Question139 remains separately fixed to11d3397/body139 for existingDraft613. Approval of174
alone does not authorize pushing later research HEAD; approval of139 alone does not create
the new Issue. Neither pending payload has been changed after its question. All later local
records remain outside139. Once174is approved, read back for duplicates and create only the
fixed Issue, then use its actual number for the normal main-based implementation branch.
Do not apply product changes on main or invent an Issue number while creation is blocked.

Unaffected static work completes:175 directly checks the three lifecycle product sources.
App176/177 return0but reveal four absentDebugdependencyDLLs, so they are not clean workspace
proof.178 selects the already-builtReleaseconfiguration, resolves those four references and
returns0. Five duplicate generatedXAMLdocument observations remain explicit. No source,
behavior/native/mutation test or build is changed/repeated for these static checks.179verifies
all five normal product DLLs still match153. Final normal migration/conformance/ADR adoption
remains separate; no overall acceptance or new release is inferred.

Retain the unfinished worktrees, all candidate/mutation outputs, original failures and permanent
snapshots. There is no active command, cleanup rejection or completed-task deletion due.

## December 7, 17:10 JST — accepted main contract reconciled with search consumers

hide approved the fixed implementationIssue174; Issue620/PR621/622 are complete at
mainf63f2fc. All1,641raw/generated files/313,508,326bytes are retained, and620worktree/output
are removed with zero active references. No cleanup hold remains. Research publication139
is independent and still held; do not send this later HEAD under that fixed approval request.

Reconciliation183 imports acceptedADR0098 and all main callers/tests, preserving both state
histories. Migration184 moves five selection callers/seven test-helper files to that same
contract. Normal App/owning test builds pass0warnings/errors.185passes31selected cases with
0failures/skips across the real production/test assembly boundary; six generic trial cases
remain owned by main's existing state tests.186format passes both actual workspaces.
Binding187 matches2,027inputs,1,176handwritten PDB sources and7normal consumer pairs;
17sources/sixDLL-PDBpairs/TRX are retained. Five product files reuse byte-identical118metrics.

[Consumer quality](../quality/2026-12-07-async-drain-consumers.md) records exact commands,
original failures, source mapping and limits. Main core/source proof is reused; no broad
suite, native execution, full CI or release proof is inferred. Normal local merge-save189
records its own result. No external research publication is attempted.

The whole-lifetime review is adopted; the remaining search work can use this single result
contract. Actual window/view composition still requires its selected proof and ADR0097/design
prerequisites before ordinary activation. Physical input needs the previously requested
isolated destination. Keep all unfinished search sources/output/evidence; no cleanup is due.

## December 7, 17:38 JST — actual window composition candidate verified

The normal consumer migration is saved locally as e55e5da, with112conformance/security24/message
checks passing and a clean search worktree. Main remains f63f2fc. The next unit changes no
repository engineering source: isolated App candidate197 composes the existing pane/selection/
render mechanisms and preserves original command callbacks and typed terminal drain.

Current actual-project build200 and dedicated native build202 pass without warnings/errors.
Seven203owned-window processes pass156conditions: four actual closes and three controlled
worker-defect refusals after cleanup. Held preview blocks dispatch; Escape/failure prevents it;
real bitmap retirement, both-work drain, final settings and reentrant paint/read fault ownership
are verified. No physical input or normal view activation is inferred.

Original191nullable/XAML build failure,196four complexity findings and199stale-plan preflight
are retained. The revised window is296logical lines, constructor40;198has55sources/0findings
with six generated-XAML/nameof observations.204format retains five generated duplicates.
Binding205 matches2,027unchanged repository inputs,1,006normal/68native handwritten PDB sources,
12consumer pairs and all55App source mappings; candidate/binaries are permanently retained.

[Window composition quality](../quality/2026-12-07-selection-window-composition.md) owns exact
commands, elapsed times, original/current scopes and limits. Native source201 uses test entry,
scripted ports and recording observers. Final design/ADR0097, normal activation, native input
and feature/security adoption remain. Separate research publication139 is still held; no push
or PR-body update is attempted. Keep all unfinished search evidence/output. No process or
cleanup hold is pending.

## December 7, 17:44 JST — direct render-owner dependency refreshed

Accepted main620 changed a direct dependency of the three existing render-cycle ownership
cases.209 runs only those three against the already-built normal185test DLL:3passed,0failed,
0skipped, process3.588s/runner762ms. Eleven unchanged standalone cases reuse64/67; no rebuild,
other suite or native rerun.210 verifies2,027engineering inputs, test DLL/PDB and three normal
consumer pairs against187, and retains the original TRX. [Render-cycle quality](../quality/2026-12-07-render-cycle-preparation.md)
records the command and reuse boundary. Separate research publication remains held; a new
fixed payload is being prepared because the earlier139request excludes these later commits.
All unfinished search work and evidence remain retained; no cleanup is due.

## December 7, 17:53 JST — remaining presentation consumers reconciled

Final review identifies14existing host-dependent presentation cases outside185/209.212passes13
and reproduces1old stop-exception expectation. A one-line test correction uses the existing
helper to require typed TaskDefectObserved and the actual original owner notification; no
product changes.213format/build pass0warnings/errors and the corrected1case passes0skips.
Thirteen unchanged212successes are reused.214binds2,027inputs with one test-line delta,
173test PDB sources, five unchanged productDLL/PDBpairs and7normal consumers. Raw failure,
original/final TRX and current source/binary are retained. [Consumer quality](../quality/2026-12-07-async-drain-consumers.md)
records the exact commands.185/209/203remain valid within their scopes; no broad/native rerun.
Prepare a fixed updated Draft613payload after local save. Earlier139does not cover this HEAD;
no external publication, final activation or cleanup is performed.
