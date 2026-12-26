# Search design daily report — November 30, 2026

Status: paused at hide's November30,13:31JST request. Local engineering proposal only; Issue536 remains open. Resume only on instruction.

While directory-merge native28 was running on frozen inputs, read-only discovery
checked current Issue536 and related533/534/538, the official Telescope README,
main75d22c9 and the existing filter/palette/navigation owners. No GitHub milestone
was assigned to536; its issue describes a future picker/preview experience without
mandating a library or silently scanning all drives.

The source review confirms loaded-name AND filtering, palette substring matching,
exact captured palette validation, a100-location per-pane history and direct-only
bounded directory reads. Search/content-preview production owners do not yet exist
in the inspected Application/Infrastructure source. FS-011 retains the OS-blocking
UNC cancellation limitation. Candidate discovery and preview therefore need explicit
ownership and capability decisions; the existing file mutation route must remain sole.

[The proposal](../design/2026-11-30-search-picker-proposal.md) records staged scope,
canonical integrations, generation ownership, shared preview lifetime, deterministic
ranking questions, bounds, required focused proof and the visual handoff brief.
It distinguishes engineering proposals from current behavior and accepted decisions.
No implementation, accepted ADR, dependency, final key binding, provider scan, file
content read, product build/test, CI, external consultation or input injection ran.

Read-only path guesses for CommanderCommandId/DualPaneSession were corrected using
rg --files and the actual owners; the initial broad text search was bounded before
reading individual relevant source files. The later Search/Preview source search
found bookmark search only, not a shared file-content preview boundary.

Worktree creation command:
`git -C C:/Users/info/WORKS/NeNeCommander worktree add -b docs/536-search-design D:/NeNeCommander/worktrees/issue-536-search-design 75d22c9b102c36a75a905c8869e7d5bd6af24281`.
The shared main was clean and remains unchanged. Existing .githooks configuration
is inherited. Initial observation01 is retained in
D:/NeNeCommander/evidence/search-design-20261130. No disposable output was created.

Validation is text/source/link review plus normal lightweight commit hooks; product
verification is inappropriate for this documentation-only change. Exact commit command, hook output and result are retained in evidence/save-02.json
and save-02.log. There is no publication or integration claim.

Keep the unfinished worktree and unique evidence. Cleanup is not due. After eventual
integration, inspect exact paths, ignored/untracked files, unique artifacts, links
and running references, preserve branches/commits and unrelated work, then clean.
## Synthetic ranking experiment — November 30, 09:52 JST

The standalone BCL-only helper03/05 passes15,837 checks, including7,905 exhaustive
pairs of binary-alphabet candidates up to7 characters and queries up to4. The
independent oracle enumerates every increasing matching position sequence; the
candidate algorithm instead keeps the latest prefix start in a descending dynamic
programming row. This checks the minimum enclosing span and earliest-start tie,
including a later compact occurrence that a first-match greedy scan would miss.

Hand cases cover exact/prefix/substring/subsequence priority, repeated characters,
empty/no-match, Japanese/Chinese, supplementary scalars, combining text elements,
invalid UTF-16, explicit bounds, ordinal ID tie ordering and four current cultures.
The prototype compares Unicode text elements using OrdinalIgnoreCase without
normalization: decomposed/precomposed accents and an unaccented component inside
a combining sequence deliberately differ. These are documented candidate semantics,
not an accepted UX or filesystem-identity rule.

The provisional per-name4096 and query128 UTF-16-unit limits reject oversized text
before tokenization. The maximum admitted example performs524,288 DP cells, equal
to4096*128. This proves a per-candidate computation bound for the helper, not a safe
whole-list size, real UI latency or production memory budget. Its returned start/gap
describes an enclosing window, not individual highlight alignment. Candidate ID
uniqueness is assumed. Full Unicode exhaustive proof, filesystem/provider work,
query-generation cancellation and preview lifecycle are outside this experiment.

Preparation03 initially failed to hash its file list because a PowerShell pipeline
received a hashtable instead of a scriptblock. The original incomplete artifact is
retained; explicit foreach04 records all4 actual source/config inputs. Source did
not change for that correction. Offline restore05 and Release build05 then pass
with0warnings/errors; execution05 exits0. All four source hashes remain identical.

Exact entry: `pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261130/run-ranking-05.ps1`.
Expanded restore/build/run arguments, timestamps and exits are in ranking-stages05;
original stdout/error and input hashes are retained. Sources remain in the evidence
ranking-source03 directory; binaries/intermediates/temp are in
D:/NeNeCommander/outputs/search-design-20261130/ranking-03. No product/package change,
filesystem or Clipboard read, host input or network dependency restore occurred.
The primary native28 was still running, so elapsed helper time is not a representative
performance measurement. No performance threshold/default is accepted.
## Measured candidate comparison — November 30, 10:19 JST

[The ranking investigation](../quality/2026-11-30-search-ranking.md) records the
four immutable helper candidates, controlled/uncontrolled measurements, exact
commands, all failures and limits. The latest scalar-offset/fast-path candidate14
passes117,140 checks, including the7,905-pair brute oracle and22,800 mixed-Unicode
BCL comparisons. Matching scalar spans preserves literal lookup inside combining
sequences; final highlights remain a separate unimplemented grapheme-safe projection.

For10,000 representative candidates, candidate/query preparation allocation falls
from about25.4MB to4.6MB. The latest measured prefix/substring query medians are
0.4614/1.3479ms with no query allocations. Genuine gapped matches retain cost:
16.7072ms/0.8MB for the representative10,000 case and269.9859ms for100 maximum-length
gapped candidates. These are local synthetic observations, not product responsiveness
or memory acceptance. Counts/bytes/DP/fast comparisons and each original tradeoff
remain visible. Provisional text bounds do not become product defaults here.

Next, prove exact query/candidate generation retirement and bounded retained work,
then choose the owner migration and shared preview boundary through the required ADR.
No recursive scan, content read, production code, visual decision or publication
occurred. Keep the original failed preparation and all output until eventual acceptance
and integration; the independent560 publication question remains pending.

## Bounded generation lifetime — November 30, 10:29 JST

[Lifetime source18/run19](../quality/2026-11-30-search-lifetime.md) builds without
warnings/errors and exits 0. It checks 248,832 serialized event traces (depth five),
seven targeted scenarios including 10,000 replacements and four intentional defects.
The documented bounds are one active worker, one latest pending request, at most two
owner-reachable request/snapshot tokens and one live fake payload. Every actual worker
completion is observed before token disposal or drain completion. Old generations and
duplicate submissions are refused using exact object ownership.

The result does not establish actual UI/thread scheduling, arbitrary cancellation or
disposal failures, native preview, external callback memory bounds, provider latency
or a product performance/default. Current host overlap admission and shared preview
integration remain architectural decisions. No product changes or verification ran.
Exact command and stage times are in the linked record and the original19 artifacts.
Original ranking results are reused. Minor read-only path-discovery errors and their
correction are recorded there. Independent read-only review21 finds no required code
correction within the serialized scope. Its limits are incorporated in the quality
record: post-event owner references only, externally supplied final completion,
no-op traces, incomplete current-pane/membership integration and no equivalence to
the existing production AsyncWorkOwner.

## Proposed ADR and related display/preview proof — November 30, 10:43 JST

Proposed [ADR0097](../adr/0097-bounded-search-selection-and-preview.md) consolidates
source, ranking/highlight, action admission and shared preview ownership decisions.
0096 remains reserved to local directory merge560. This is a proposed decision with
explicit acceptance prerequisites; no product types, owner migration, new setting,
provider/decoder or final key/visual values are activated.

Independent read-only design review27 identifies a missing synchronization between
candidate acceptance, preview drain, final dispatch and pane-preview resumption.
The revision chooses drain-before-dispatch: the existing ordinary work owns one
PendingSelectionAction, closes lane admission before starting both stops, observes all
cleanup, rechecks current pane/source/settings/catalog ownership and synchronously
enters the existing action owner once. Cancellation/Stop invalidate it. Pane preview
resumes only after the terminal action/cleanup and actual drain. History Append's
forward-branch truncation and same-location behavior are also explicit. Follow-up
review30 finds the high-priority proposal gap resolved with no new required correction;
no implemented race proof is implied.

[Highlight23/24](../quality/2026-11-30-search-highlights.md) passes44,812 checks,
including7,905 exhaustive binary alignment pairs,15 explicit Unicode/gap cases and
two split-cluster negative controls. It uses the unchanged ranking logic; previous
measurements are reused. Restore/build/run pass with0warnings/errors. This proves
only the documented synthetic alignment/grapheme range behavior, not native display.

[Preview API feasibility](../quality/2026-11-30-shared-preview-api.md) records official
Microsoft source links and limited engineering inferences. Decoder28/29 passes835
checks across236 split positions and11 invalid EOF cases, with all113 incomplete
prefixes nevertheless reporting completed=true under flush=false. Actual reader EOF
must therefore remain an independent typed fact. No file-content read or BOM/binary
classifier, native image decode or product integration ran. Exact commands, hashes,
stdout/stderr and stage times remain in the corresponding artifacts.

Read-only GitHub readback26 confirms536,533,534 and538 are open;536 has no comments
or milestone. It changes no Issue/PR. Source inspection confirms qualified row-open,
bookmark direct versus manager-only navigation, and ordinary history Append semantics.
Original lookup errors are retained, including a guessed DualPaneSession location and
unsupported wildcard paths; inventories/source reads corrected them before writes.
All unfinished worktrees/output/evidence remain; publication560 still awaits its
explicit answer and no cleanup is due.

## Native preview feasibility — November 30, 10:48 JST

[Source33/run34 and readback35](../quality/2026-11-30-shared-preview-api.md) now exercise
the built-in PNG codec on authored in-memory images only, at most16pixels. Complete
1x1/2x3/4x2 fixtures reproduce their pixels; restore/build/run pass0warnings/errors.
Of91 truncated prefixes of the91-byte2x3 fixture,42 reject,28 return different pixels
and21 reproduce the full pixels. An altered header CRC is also accepted. These altered
inputs are observation cases, not asserted malformed-file rejection tests. Original
outcomes, native stderr and116 asserted-condition successes remain retained.

The ADR adds no-byte-cap-truncated-image decoding and explicitly requires a recovery
or validation contract before accepting native decoding. Stream/image counters97/97
and3/3 prove only explicit disposal; projected decoder/provider types have no IDisposable.
Whole native lifetime/memory is unproved. Wrong-codec stderr is recorded as a future
privacy/diagnostic acceptance gap. No filesystem image, URI, UI input/rendering or
product test/build/dependency change ran. Unchanged earlier proof is not rerun.
The original missing optional cache-path read is recorded; offline framework restore
used the existing SDK cache. All generated artifacts stay under the known D roots.

## Explicit native image reference ownership — November 30, 11:00 JST

[WIC source39/run40/readback41/review42](../quality/2026-11-30-shared-preview-api.md)
adds an isolated comparison using the repository's existing unique COM wrapper pattern.
The 202 attempts pass 1,174 conditions, with 514 acquired wrappers and 514 completed
FinalRelease calls. Six managed exception points for each fixed codec unwind acquired
references in reverse order. ABI/source review requires no correction within the tiny
single-threaded fixture scope. All six immutable input hashes match; restore/build/run
exit 0 and build is warning/error-free. Original stages, source and stderr are retained.

These are wrapper-call counts, not native memory/refcount/leak observations. Injection
occurs after acquisition/processing, not within the native call or cleanup. Both codecs
retain the original partial-input recovery behavior; decoded does not mean valid PNG.
No product/API selection, content-provider/desktop access, image integrity validation,
native memory acceptance, external write or redundant product verification occurred.
The exact command and primary API sources are in the linked quality record.

A read-only shell probe initially encountered Git's owner mismatch under the restricted
identity; per-command safe.directory for the already-known owned worktree resolved the
inspection without changing global configuration. A large raw-result read was truncated;
readback41 instead aggregates original JSON and hashes all inputs. No result was lost
or rerun to hide the reporting issue. Main and accepted directory-merge payload83eaaab
remain unchanged, with its previously rejected publication still awaiting the answer.

## Bounded ranking and lossless labels — November 30, 11:14 JST

[Scheduling44/45](../quality/2026-11-30-search-scheduling.md) completes771,346 assertions,
including7,905 independent-oracle pairs at four slice sizes,132 Unicode pairs and72
serialized cancellation positions. It preserves exact ranks/comparison counts. Readback46
confirms six input hashes and the original13 baseline except two declaration edits.
Independent review49 finds no required correction; completed jobs still need external
current-generation qualification. In27 local rounds, Advance allocates0B, with job/result
allocation measured separately. The detailed record retains the observed scheduling
overhead and excludes preparation, sort, UI, concurrent cancellation and peak memory.

Total-work47/48 then passes68,222 assertions:465 pairs,2,790 completed and2,790 limited
combinations. It stops exactly at a positive total-tick cap and exposes no incomplete
ranking. The10,000-tick batch stops after1,428 of10,000 candidates. Whole-source count,
name/query length and cumulative units are checked before preparation; all values remain
experimental. Readback50 preserves original results and six hashes. No accepted product
limit, latency or memory claim follows. The ADR chooses a distinct work-limit outcome
and completed-query publication, with numerical/host/UX work still pending.

Inspection then finds that FileSystemPath has no blanket unpaired-surrogate rejection,
while prototype47 rejects such labels. [Lossless51/52](../quality/2026-11-30-search-highlights.md)
keeps each valid scalar intact and each unpaired original unit as an opaque exact token.
It passes65,028 assertions: directly affected44,812 highlight checks,11,137 independent
raw-token oracle pairs, nine explicit cases and six actual pure-parser cases. U+FFFD
and isolated units stay distinct; an isolated query unit never splits a valid pair.
Readback53 matches all five helper files, the existing normal Domain DLL, and matching
FileSystemPath source across the two worktrees. No new product build or native file test
was run. Original paths and product binaries remain unchanged. Content decoding stays
strict and separate from filename matching. Numerical performance was not remeasured.

All three standalone offline restore/build/run sequences exit0, each build0warnings/errors.
Exact commands, input hashes, outputs, stage timestamps and limitations are in the linked
records and original45/48/52 artifacts. No product dependency, UI/IME, native rendering,
external publication, CI or cleanup occurred. The #560 public-push approval remains
pending for unchanged83eaaab; this independent work does not change its payload.

Independent review54 requires no correction in47/48 or51/52 within scope. The reports
now explicitly preserve the next-Advance observation at an exact work cap, standalone
Admit not being wired into SliceJob, candidate-only text totals, and the absence of
a combined lossless/budget pipeline. These are remaining composition proof, not a
claim that the independent experiments establish production admission.

Final diff review initially reported extra blank lines at EOF in the highlight and
daily report documents. Both are corrected before staging; the original check was not
a product failure and no product verification was repeated.

## Same-source ranking composition — November 30, 11:31 JST

[Pipeline59/60](../quality/2026-11-30-search-scheduling.md) now connects admission,
lossless preparation, query plan, ranking, full stable sort and exact-generation
installation over one immutable candidate capture. It passes409,821 assertions,
430 complete oracle runs and110 cancellation positions spanning all17 phases.
Total-work limits cover16 post-start phases and exact/one-short completion. Original
candidate identity and all matches survive ordering; stale A/B/A, equal-label new
sources, retired generations and duplicates cannot install results.

Three cold pipeline datasets produce27 measurement rows. At2,048 ticks per slice,
10,000 representative prefix/gapped medians are5.5635/49.3911ms, and100 maximum-length
gapped names take624.1213ms. Source capture and UI remain excluded. Largest observed
slice across all rounds is2.5072ms, not a time guarantee; array initialization, GC and
scheduling remain. Allocation is cumulative, not peak memory. All numeric limits are
experimental, and4096 label units must be reconciled with long history paths before
product use. No source-cache/performance acceptance is implied.

Initial57/58 failed compilation with CS9124 before execution. Original failure61 and
all inputs remain;59 changes one Count property reference only. Offline restore/build/run60
then pass, build0warnings/errors. Readback62 matches all ten inputs and exact correction;
independent review63 requires no correction within scope. Exact commands, timing and
limits are in the linked record. No product code/build/test, native UI/provider access,
dependency, CI, public push or cleanup occurred. Existing AsyncWorkOwner source/tests
have been inspected for the next actual async composition proof; no such success is
claimed yet. #560 publication remains pending for unchanged83eaaab.

## Actual owner corrections and canonical reproduction — November 30, 12:16 JST

Original66/67 added actual AsyncWorkOwner composition and passed its 10 cases /
104 assertions. Independent review68 nevertheless found early preview eligibility
with pane Escape still active and lost individual failures from direct Window Stop.
Both originals remain. Immutable70/71 corrects these in the experimental coordinator,
passing 13 cases / 135 assertions with clean builds. Three added cases isolate held
and faulted interrupts plus all three Stop callback failures. Control72/73 reinstates
the exact original coordinator and detects both intended defects with expected exit1.
Read-only review78 finds both corrections closed within this limited scope.

Direct canonical-owner experiment74/75 separately reproduces starting ownership gaps:
Stop inside ordinary factory, nested ordinary TryStart, and Stop inside Escape factory.
Three findings / 14 assertions demonstrate the defects; all held work is subsequently
released and token disposal verified. Main d6ab04a's owner matches the experiment bytes.
This is no host reachability or product acceptance claim. Issue601 records the required
common-owner correction; external admission TCS gates remain experimental only.

The scheduling quality section records all exact runner names, outcomes, negative
controls, original failures, input hashes and remaining acceptance. Readback77 verifies
15/16/17/9 input sets for66/70/72/74. Original66's two DLL references use the permanent
relocation map after560 cleanup; new experiments reference those exact preserved DLLs.
No product build/test, UI/provider, dependency, accepted ADR or visual change occurred.
Issue601 creation is the only external write in this search segment. Search docs remain
local; normal hooks and document checks are the only repository verification.

Separately, hide approved560 publication. PR598 merged the exact accepted83eaaab into
main1d24810; PR600 records completion as main d6ab04a. The560/599 worktrees and original
560 output paths are removed after permanent raw preservation; no cleanup hold remains.
All search536 and clipboard561 unfinished artifacts remain. The main handoff records
that completed task and must supersede earlier pending-publication statements here.

## 停止時の日報 — 2026-11-30 13:31 JST 指定

hideの「区切りいいところで止めて日報と引き継ぎを書いて」に従い、新しい作業を止めた。
実行済み証拠の照合・進行中の読取レビュー・この文書保存だけを締め、再開指示まで待つ。
以下が停止時点の現在地であり、上の時刻付き履歴にある古い公開待ち・未修正記述を更新する。

- フォルダー統合560はPR598、完了記録599はPR600でmainへ統合済み。44,079ファイル/
  2,529,925,727バイトと22リンク定義を恒久保存し、対象worktreeと元4出力rootを整理済み。
- 開始中の所有修正601はPR602でmain6bcd619へ統合済み。通常58件＋追加1件、owner88/88
  branches、Complete mutation95/95（Killed85/Timeout10、別分類16/34は母数外）、正常Appの
  build・4層consumer一致、独立reviewを受理。実UI到達性/頻度・OS closeは未証明のまま。
  原本2,868ファイル/389,067,574バイトを14個の元directoryとして保存し、元worktree/output
  を整理済み。製品のcleanup待ちはない。新Previewは作成していない。
- 検索536は設計と隔離実験のみ。最新87/88は601の実ownerへ直接接続し、外側の作業gateを
  外した27ケース/216確認が成功。対照85の2件は元不具合を検出し、Escape1件の未検出は原本
  保存。実tokenの取消をfactory内で確認する試験へ訂正し、90で元ownerを検出した。
  readback93で4組の各17入力一致、独立review92は限定範囲で追加必須訂正なし。
- 早い検索実験の順位/Unicode/世代・寿命/予算/全体pipeline/PNG回復/WIC解放の成功と限界は
  本文と各品質記録に保持。最新の成功で実host・coalescing pump・native・数値上限・visual
  を受理しない。ADR0097はproposed、Issue536はopen。clipboard561はa678ce4から変更なし。

### 保存場所と残作業

検索の保存先はD:/NeNeCommander/worktrees/issue-536-search-design、branch docs/536-search-design。
前保存834faa5から今回の5文書更新を通常hookで保存する。実験原本は
D:/NeNeCommander/evidence/search-design-20261130、生成物は同outputs/search-design-20261130。
原失敗、対照未検出、出力は未完了の固有証拠として保持する。未完了taskの削除は行わない。
正確なコマンド・結果は[品質記録](../quality/2026-11-30-search-scheduling.md)、再開順序と全pathは
[引き継ぎ](../handoffs/2026-11-30-search-design-handoff.md)に記録した。

601の完了4文書はD:/NeNeCommander/worktrees/issue-601-completion、branch docs/601-completion。
fcb5eb5の後に停止状態をローカル追記して保存する。新しい完了Issueへの詳細情報公開は
自動承認レビューが13:16に拒否した。理由は具体的な公開先/payloadへの承認不足と既存PR
統合範囲外。別経路再送はせず、具体的な4文書への公開・PR・条件付き統合の質問は未回答。
13:31の停止指示は公開承認ではない。この文書worktreeは未統合なので保持する。

Claude /designの相談は週次利用100%による429で助言を取得できず、記録上のresetは
12月1日01:00 JST。超過利用やデザイン承認はない。次回も現在の利用状況と承認境界を確認する。
通常文書checks/hooks以外の製品検証/CIや新しい開発は停止後に開始しない。
後片付けの実行待ちはなく、保持するものは未完了成果物と恒久証拠である。
