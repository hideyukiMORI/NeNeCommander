# 非同期所有の参照解放プロトコル試作 — 2026-12-07

Issue: #536 の設計レビュー。Status: 隔離試作の限定的な互換証拠。製品採用ではない。

## 検討した仮説

[契約比較](../design/2026-12-07-async-work-lifetime-contracts.md) の一件所有を分離する前に、
子の完了が親の通常／Escape 枠を書き換える必要があるかを調べた。既存 AsyncWorkOwner を
D 側の実験へ複写し、次の一つの所有プロトコルだけを変更した。

- 親は通常／Escape の直近の run 参照を保持し、受付時だけ置き換える。
- 子の CompleteRun は自分の Work / Cancellation 参照を解放し、自分の Completion を終える。
  親の `_run` / `_interrupt` への二つの参照同一性判定と null 代入をなくす。
- 所有中かどうかは参照の有無ではなく、その run の既存 Completion で判定する。
  先に実 Task が終わったときの同期観測、開始前の予約、終端 Stop、既存の例外保持は変えない。

親に残る run は最大二件である。完了後に Task や CTS を保持し続けないよう、通知の終了後、
Completion を解放する同じ finally 内で両参照を外す。これはソース上の参照所有の説明であり、
ヒープ到達性全体・割当量・処理速度を計測した結果ではない。

## 結果と照合

| 単位 | 実行結果 |
| --- | --- |
| 86 準備 | 既存 owner / WindowShutdownOwner、既存18テスト・補助ソース、固定 SDK / 解析設定を隔離配置。製品ファイルは変更していない |
| 87 初回 | SDK確認・restore成功。試作用 project の RootNamespace と配置が一致せず IDE0130 が20件。テスト実行前に停止。元の project / ログを保存 |
| 88 配置修正 | 試作の RootNamespace と tests → Tests のディレクトリ表記を合わせる。owner と既存テストの内容、依存を変更しない |
| 89 検証 | 試作 build は警告0・エラー0。既存75ケース成功、失敗0・スキップ0。build process 3.036秒、test process 4.019秒、runner表示593ms |
| 90 照合 | PDB内の20ソースの SHA-256 と実ファイルが一致。18テスト・補助ソースが現在の repository と同一。実行 DLL 自体に試作 owner と shutdown 型が存在し、通常 Presentation assembly を参照していない |
| 90 依存・本体 | Domain / Application の通常 producer と試作 consumer の2組が既存79と一致。repository の2,024工程入力は79から不変。元 owner と候補の差分、DLL/PDB/TRX、全入力を保持 |

実験用 assembly に試作の owner と既存 shutdown source を含めている。通常の Presentation
project や App をビルド・実行したという証拠ではない。フィルターは
`FullyQualifiedName~AsyncWorkOwner|FullyQualifiedName~WindowShutdown`。
既存のテスト本文を候補に合わせて書き換えていない。

開始中の Stop、取消中の再入、両枠の drain、元の通知 context、observer の throw、古い
完了通知、実 Task 完了直後の受付、独立した二件の失敗を含む既存の確認範囲では、子から親の
枠を消さなくても同じ期待結果を満たした。これらの過去の成功試験を無理由で繰り返したのでは
なく、所有プロトコルが変わった候補に対する新しい比較単位である。

## この結果で決めないこと

これは B 案全体の実装ではない。親の Fault 保持、Stop の例外、callback が残るロック、
開始中／実行中／観測中の区別はそのままである。UserIntent の受付責任もまだ分かれていない。
型数・総状態数・CS-013 complexity・性能が改善したと主張しない。
新しいバグの再現や、main の小修正としての受理でもない。

この候補を先に製品へ入れて、後で入力調整や結果契約を足す方針は採らない。
一件所有へ閉じ込められる範囲の比較材料として用い、即時 fatal 通知と drain 結果の重複、
起動／window／shutdown／検索 Draft の呼出し側、ADR-0030/0058/0071 を含む一つの変更案を
先に完成させる。完成した案で必要な検証を選び、旧経路を同時に取り除く。

## 実行コマンドと保存先

証拠は `D:/NeNeCommander/evidence/search-preview-20261207`。
隔離作業物は `D:/NeNeCommander/outputs/search-preview-20261207/lifetime-prototype-86`。
未完成の設計レビューに使うため、元の失敗・候補・実行物を保持する。

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-prototype-87.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-prototype-89.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/record-lifetime-prototype-90.ps1
```

87 は初回失敗の原記録で、再実行を求めるコマンドではない。89 は配置だけを直した後の
`dotnet build ... -c Release --no-restore -p:ArtifactsPath=... -nr:false` と上記 filter の
既存 runner 実行。各 stages JSON に全引数、cwd、開始・終了・所要時間・exit を保存した。
90 はソースと結果の照合で exit 0。ソース差分取得の `git diff --no-index` は差分があるため
期待どおり exit 1 であり、検証失敗ではない。

`lifetime-prototype-plan-86.json`、`lifetime-prototype-stages-87.json`、
`lifetime-prototype-layout-88.json`、`lifetime-prototype-stages-89.json`、
`lifetime-prototype-binding-90.json` が経緯と範囲を保持する。
原ソースは `lifetime-prototype-source-86`、確定した実験入力・DLL/PDB/TRX は
`lifetime-prototype-accepted-90`。原ビルド失敗の配置情報とログも削除していない。

製品コード・テスト・依存・既存ADR受理状態を変更していない。App/native入力、全件gate、
CI、coverage、mutation はこの仮説比較に選んでおらず、成功扱いしない。検索536の採用と
公開55の承認待ちは別の未完了事項で、拒否された公開操作は再試行していない。

## 第二試作: 停止後の続行可否を一回の await で返す（93–98）

第一試作の入力・実行物は accepted-90 に保持したまま、同じ隔離作業物で結果契約を比較した。
Stop の既存終端 Task を Task<WorkDrainState> にし、両 run の Completion 後に既存 Fault から
NoObservedTaskDefect / TaskDefectObserved を投影する。取消失敗は従来どおり cleanup 後に
同じ Task から伝わる。WindowShutdownOwner は状態を消費し、観測済み worker defect を
投げ直さずに正常 close を止める。新しい失敗履歴や通知済み状態は持たない。

これは Stop の戻り値と drain delegate を変える提案であり、製品には適用していない。
結果は業務の成功、通知の成功、全例外の収集、fatal 通知後の生存を表さない。
全原因の例外統合・全 owner を通じた通知重複除去を新しい責務にしない判断は
[契約比較](../design/2026-12-07-async-work-lifetime-contracts.md) に記録した。

| 単位 | 結果 |
| --- | --- |
| 93 / 94 | 型付き停止結果、消費側、4境界ケースを隔離試作。元の first prototype は source/DLL/PDB/TRX とともに恒久保持 |
| 初回95 | 戻り値を新たに持つ await 18箇所と新 assertion 1箇所が IDE0058。テスト実行前に停止し、元ソース・ログを保持 |
| 96 | 18箇所の結果と1assertion値を明示的に破棄。既存の期待結果、例外確認、解析規則を削除しない |
| 97 | build 警告0・エラー0。79ケース成功、失敗0・スキップ0。build process 2.493秒、test process 2.298秒、runner表示403ms |
| 98 | PDBの22ソースを実ファイルと照合。既存18テスト・補助ファイルは14同一、4は型付き fixture / discard の許可した変換と完全一致。新しい4ケースは別ソース。通常依存2組と本体の2,024入力は不変 |

4つの新しいケースは実際の試作 owner と shutdown consumer を結び、worker defect の
再通知なしの close 抑止、worker + 取消の独立した原因、協調取消後の close、null結果を
異常として扱う境界を確認する。記録する observer を使用した限定的な実行であり、
production の ReportDefect が投げた後にアプリが生き続ける証拠ではない。

98の画面出力にある旧ラベル unchangedTestSources=18 は、照合した既存ファイル数を指す。
JSONの existingTestAdaptations と unchangedExistingTestFiles=14 /
adaptedExistingTestFiles=4 が正確な分類であり、18ファイル全て同一とは扱わない。
この表示上の訂正は試験の再実行を必要としない。

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-drain-state-95.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-drain-state-97.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/record-lifetime-drain-state-98.ps1
```

95は元の失敗記録。97の対象filterは既存 owner / shutdown に WorkDrainStateTests を加えたもの。
展開した全引数と所要時間は lifetime-prototype-stages-95/97.json に記録した。
93計画・94初期ソース・96 fixture修正・98照合をそれぞれ保持する。確定した第二試作の
全ソース・設定・lock・DLL/PDB/TRX は lifetime-drain-state-accepted-98 にある。

一件所有と二枠受付の責任分離、実際の App / selection caller の移行、public record の
本番採用時の閉包証明、ADR-0030/0058/0071 の置換は未完了。79ケースを最終設計や
通常 product build / native UI / 全gateの受理へ拡張しない。製品・テスト・依存の本体は未変更。

## Third prototype: separate responsibilities without adding lifecycle states (101–105)

The third isolated candidate extracts OwnedWorkRun and WorkLifetime from the second
prototype. AsyncWorkOwner now selects the ordinary/Escape slots and reserves a run
before Start. OwnedWorkRun alone reads the actual Task and CTS, claims observation,
disposes, publishes, clears its heavy references and releases Completion. WorkLifetime
holds the single shared lock, ordered fault observation and terminal stop/drain policy.

This is a concrete comparison, not a product replacement. All internal mutable operations
still require the same shared-lock protocol. Moving fields into classes does not eliminate
reentry or make the core independently reusable. The candidate does not move external
callbacks outside the lock, add a child lock or add a per-run stopped flag.

| Unit | Result |
| --- | --- |
| 101 | Three candidate sources and the previous accepted-98 baseline retained; no test changes |
| Initial 102 | Build stops on one IDE0032 automatic-property diagnostic before tests; original source and logs retained |
| 103 | Expresses the same stopped state as a private-set automatic property; no additional lifecycle state or assertion change |
| 104 | Build: zero warnings/errors, process 2.414 seconds. Tests: 79 passed, zero failures/skips, process 2.141 seconds, runner 365ms |
| 105 | Actual DLL defines all five candidate/consumer types and does not reference normal Presentation. All 24 PDB sources match; all 19 test/helper files and two unchanged lifecycle consumer/result files match accepted-98 |
| 105 | Both normal dependency pairs and all 2,024 repository engineering inputs remain unchanged |

The comparison keeps one shared stopped state, fault reference, terminal task, lock and
two admission slots. Each run still needs its CTS reference, actual Task reference,
completion barrier and completing state. No mutable lifecycle state is removed or added.
It adds one WorkLifetime instance, one coordinator-to-lifetime reference and one
run-to-lifetime reference per run. These are source-structure facts, not a measured heap
or performance result.

Physical source lines, including comments and blanks, change from 316 in the second
prototype's owner to 352 across the three extracted files (111 + 128 + 113).
They are not CS-013 logical lines or a complexity score; different comments alone can
affect this count. The useful change is confinement of Task/CTS handling, while total
state and the caller-held lock convention remain.

The 79 cases preserve the previous assertions unchanged. This is new verification
because the actual lifecycle implementation changed. It does not establish actual App
or selection caller migration, native close, arbitrary scheduling, public record closure,
full gate, coverage, mutation or a performance improvement.

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-split-102.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-split-104.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/record-lifetime-split-105.ps1
```

102 is the original failed build, not a request to rerun it. Expanded commands, timing and
exit values are in lifetime-prototype-stages-102/104.json. Candidate inputs101, style
change103 and binding105 remain under the existing permanent evidence root. Accepted
source/configuration/lock/DLL/PDB/TRX are in lifetime-split-accepted-105. Earlier accepted-90
and accepted-98 remain intact; the mutable lab now contains this third candidate.

The resulting design recommendation is recorded in the contract comparison: do not adopt
the three-class extraction merely because its tests pass. Prefer a bounded change to the
terminal consumer contract and reference-release protocol, migrating callers coherently.
The full extraction has not shown a reduction in total coordination cost.
