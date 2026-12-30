# Search and shared preview handoff — December 7, 2026

Status: paused at hide's request after approved publication. Resume development only on hide's instruction.

## 再開時に最初に読む状態 — 2026年12月7日 18:32 JST

hideは公開217を承認したうえで、区切りで停止し日報と引き継ぎを書くよう指示した。
公開と読み戻しは完了し、この停止記録のローカル保存を最後の作業とする。

| 対象 | 確定状態 |
| --- | --- |
| main | f63f2fcb17abb73bd824cb16c3729b5a6c65fff7、変更なし。Issue620/PR621/622完了 |
| 公開Draft613 | f8121aec64a17ae2a6e83df90a71d99bc4b6a1ce、OPEN/Draft、body217完全一致を218で確認 |
| 検索worktree | D:/NeNeCommander/worktrees/issue-536-search-design、branch docs/536-search-design |
| 停止記録 | このhandoff・日報・PROJECT_STATEの3文書のみローカル追加保存。HEADはclosing-save-220.json参照 |
| 証拠 | D:/NeNeCommander/evidence/search-preview-20261207、番号付き原本を全て保持 |
| 未完了出力 | D:/NeNeCommander/outputs/search-preview-20261207と以前の検索成果物を保持 |

218のpublication-approval/push/body/readback記録が今回の公開の正本。旧139の保留は解消済み。
GitHub連携は本文更新403のため同じ承認済み内容だけをCLIで反映した。今回の自動承認拒否はない。
停止記録は固定した217に含まれないため未push。再開時にこの文書差分を確認し、既存の公開を
やり直したり、後続HEADを今回の固定承認と同一扱いしたりしない。

守る不変条件は、SelectionSessionが選択状態を所有し、実行直前の再確認と実行は既存CommanderSession
経路だけを通ること。非同期処理は既存AsyncWorkOwner/SelectionWorkLaneが実drainまで所有する。
accepted ADR0098の型付きWorkDrainStateを一つの停止結果とし、既に通知した障害を停止時に再送しない。

再利用する証拠は185の通常consumer31件、209の描画所有者3件と不変の独立11件、212/213の表示14件
（13件再利用＋旧期待1行の修正1件）、203の実ウィンドウ7シナリオ/156条件。214はテスト1行以外の
2,027入力・製品DLL/PDBの不変と173テストPDBソース/7consumerを確認した。修正前の212失敗を残す。
実ウィンドウ候補197は通常製品コードではなく、D側に6ソースを保持。200/202ビルド、205のsource/PDB/
consumer照合、207の古い結果ラベル注記をまとめて読む。原191/196/199失敗を新しい成功で上書きしない。
正確なコマンドと制約は[consumer品質](../quality/2026-12-07-async-drain-consumers.md)、
[描画品質](../quality/2026-12-07-render-cycle-preparation.md)、
[実ウィンドウ品質](../quality/2026-12-07-selection-window-composition.md)にある。

再開後の残作業は次の順で条件を確認する。今は着手しない。

1. hideからの再開指示とローカル停止文書の扱いを確認する。
2. Claudeの/design Canvas相談先と隔離した物理入力環境の未解決条件を確認する。
   相談や実キー/IME検証を済んだものとして扱わず、既に失敗した経路を根拠なく繰り返さない。
3. 設計とproposed ADR0097を整合し、実ウィンドウ候補と通常画面/入力の最終接続を選定する。
4. 実際に変わる境界のthreat/conformanceと必要な機能・安全性検証を選び、Draftの最終受理へ進む。
   既存成功は関連入力が変わらなければ再利用し、試験工程が変わるだけでは再実行しない。

検索Issue536/533/534は未完了、Ready/merge・通常検索有効化・releaseなし。main620の証拠/cleanup23は完了。
停止に伴う新しい削除は行わない。未完了worktree/output/原失敗/バイナリを保持する。
実行中の検証コマンドと後片付けの承認待ちはない。[日報](../reports/2026-12-07-search-design-daily-report.md)も参照。

以下は各時点の履歴。古いactive/head/held記述は上の停止状態を優先する。

## 開始時点の記録

Status: active under hide's December7 continue-until-stopped instruction. This supersedes the
December4pause. Issue536/533/534 and DraftPR613 remain open; ADR0097 remains proposed.
Main is now5c29c03 after independent617integration; this Draft imports that base. Worktree D:/NeNeCommander/worktrees/issue-536-search-design,
branch docs/536-search-design. Renderer8b6b47f and localized4457bd1 are published in Draft613. The accepted ordinary callback preparation follows through normal Draft publication.

## Current unit

App PreviewBitmapRenderer/PreviewBitmapPresentation now implement the existing preparation/
attachment/retirement boundary, with one private in-place RGBA-to-BGRA copy. The existing
host returns immutable lease-free query/content observations.17current observation cases,
all65,536alpha/component pairs and five actual-DLL native boundary cases/15conditions pass
within their recorded scope. Product and owning test builds have0warnings/errors. Source18
binds current inputs, seven normal consumers and actual native consumers. CS-013: no new
findings, existing Help nesting1/unresolved2. Original failures remain. See
[quality](../quality/2026-12-07-preview-renderer-migration.md) and
[daily report](../reports/2026-12-07-search-design-daily-report.md).

Normal artifacts: D:/NeNeCommander/outputs/search-preview-20261207/product-renderer-05.
Permanent evidence: D:/NeNeCommander/evidence/search-preview-20261207, including
renderer-record-18.json and renderer-accepted-source-18. Native output15 is a separate proof
host loading the normal App DLL, with no copied product behavior. Original alpha result15
is reused by native17; original07's16unchanged cases plus corrected09 support17current cases.
All previous experimentalApp692/port690, accepted product733 and December3evidence remain.

## Localized projection unit

Selected local proof completes at08:32JST. Three new production projection types, two test
files and32new keys in each shipped catalog preserve existing ownership/canonical actions.
Current20cases/0skips reuse7from25,4from26 and9from28; finalApp/tests build clean. Record30
binds1,999inputs,7normal consumer pairs, unchanged existing resource values and all3locale
placeholder orders.201metric sources have0new-code findings, existingHelp1/unresolved4.
Originalnesting4from26 is retained and fixed. Accepted sources/binaries are saved in
selection-localized-accepted-source-30. See
[quality](../quality/2026-12-07-selection-localized-projection.md).

## Next coherent work

Connect the actual CommanderWindow host callbacks and localized lease-free projection through
the existing selection host. Preserve exact-current attachment, detach-before-dispose,
serialized ownership, both-lane drain, action revalidation and window/settings finalization.
No normal input/view activation or main integration before remaining ADR/design prerequisites.
Final localized input/view and affected composition proof, threat/conformance reconciliation
and required canonical/security adoption still precede product acceptance.

Reuse successful unchanged ranking/models/native read/parser/lanes/host/render-join guarantees.
Only changed inputs invalidate their corresponding proof; explain that loss before another
run. Do not add tests/reviews because a commit, push or handoff occurred. Use one current agent.
Standing normal repository publication authorization remains in DEVELOPMENT_WORKFLOW.

## External and cleanup constraints

Claude /design Canvas destination is still pending the already-asked question. Today's dedicated Claude Chrome tab request failed because the browser host was unavailable;
no brief/tab/unrelated read. The earlier unrelated browser inspection was automatically rejected: do not retry it by another route. Appropriate
consultation is authorized when the actual destination is identified; CLI access management
was not Canvas advice. Physical keyboard/focus/IME requires an identified isolated desktop,
session or VM. No shared input injection. Final layout, scrolling, DPI, accessibility and
approved design remain unproved. All536work is unfinished: retain its worktree, outputs,
unique failures and permanent evidence. No cleanup approval hold exists.

## Latest callback checkpoint — 09:25 JST

Main6606e7 is incorporated with both state histories preserved. Mandatory original dispatch
callback preparation changes only CommanderSelectionHost/SelectionActionCoordinator and their
direct tests.17cases pass, owning build clean; metric38b has0findings in201sources/4unresolved.
The additional SelectionOrdinaryFailureTests case fails: ordinary and Escape both fault,
observer sees both, but common AsyncWorkOwner.Fault keeps only the latter and final Stop loses
the earlier error. That owner source is identical to main. Correct it as a separate focused
main-based unit; preserve red38b and accepted17/source snapshots. Do not accept the complete
callback boundary yet, and do not repeat unchanged ranking/native/parser/view-caption proof.

No command is running at this checkpoint. The next commit only saves this coherent Draft and
main reconciliation through normal hooks; no Ready/merge/design acceptance. Detailed plans,
originals, successful17and failed1are in evidence/search-preview-20261207 and the
[ordinary dispatch quality record](../quality/2026-12-07-selection-ordinary-dispatch.md).

## Latest accepted callback unit — 10:14 JST

Main617is complete throughPR618/619, main5c29c03;1522files/423119807bytes retained and
completed617worktree/output removed. The closing24helper's initial path typo stopped
before any integration stage and is recorded in the current quality/daily report.

Reconciliation40resolves onlyPROJECT_STATE, preserving both exact histories. Imported
owner/newtest hashes equal617final15. Dependent41passes18cases/0skips, owningbuild0warnings/
errors; original38bdual-fault failure now keeps both originals and finalizes once.
Binding42matches2015inputs and3normal consumer pairs, with9sources/4binaries/TRX retained
in ordinary-main-source-42. Only one existing owner changed and one accepted test was
added since the clean332fffdcheckpoint. Reuse unrelated source proof within its recorded
consumer limits; do not infer current App/native binary equivalence from these test DLLs.

Next: save this completed main reconciliation and callback unit with normal hooks,
publish to existing Draft613, then continue the actual window/view composition preparation.
The prior09:25owner-blocked state is superseded. Search remains unfinished; no normal input
activation, design/ADR0097acceptance, native-key proof or final shared/security gate is claimed.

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
