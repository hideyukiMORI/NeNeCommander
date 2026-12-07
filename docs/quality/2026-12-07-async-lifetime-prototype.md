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
