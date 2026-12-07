# 非同期処理の所有・受付・失敗の契約比較 — 2026-12-07

Status: review / proposal。Issue #536 接続前レビューの続き。製品変更・ADR 受理ではない。

[最初のレビュー](2026-12-07-async-work-lifetime-review.md) を、現行ソースと既存テストへ
対応する表にした。結論は、**所有と入力受付を分離する案を優先するが、ファイル分割だけでは
複雑さは減らない**。必要な開始予約・完了観測・drain は残る。減らす対象は、同じ状態を
呼び出し側が読み直す箇所と、失敗を後から寄せ集める手順である。

## 現行の一件の状態

これは `AsyncWorkOwner.OwnedRun` の実装を説明する分類であり、新しい製品 enum ではない。
各行は `_run` または `_interrupt` 一件についての状態。Stop の終端性と Fault は別の軸である。

| 状態 | 現行ソース上の条件 | 外部コードへ制御が渡る箇所 | Stop の扱い |
| --- | --- | --- | --- |
| 空き | 枠の参照が null | なし | 新規受付を閉じる。待つ run はない |
| 取消元を生成中 | 枠を予約済み、Work / Cancellation が null | cancellationFactory。製品では固定の CTS 生成、任意の再入は内部テスト注入点 | 予約の Completion を待つ。戻った後に Stop を再確認し、work factory を呼ばない |
| work factory を実行中 | Cancellation を保持、Work はまだ null | work(token)。async メソッドの最初の未完了 await より前もここ | CTS を取り消す。factory が返す実 Task または同期失敗の後始末まで待つ |
| 実行中 | Work が存在し未完了、IsCompleting は false | Task 自体と取消登録 callback | 取消を要求し、Completion を待つ。取消要求だけで解放しない |
| 実 Task 完了・未観測 | Work.IsCompleted、IsCompleting は false | queued awaiter callback、または次の受付から CompleteRun | 再取消しない。予約済み観測が完了するまで待つ |
| 観測・破棄中 | IsCompleting は true、枠の参照はまだ残る | CTS 破棄後のテスト通知、次に defectObserver | 再取消しない。observer が戻るか投げるまで待つ |
| 解放済み | CompleteRun の finally が該当参照を外し Completion を完了 | 遅れて来た同じ run の callback は二重観測しない | その一件の待ちは終わる。Stop 後の新規受付は永久に閉じたまま |

通常は「生成中 → factory 中 → 実行中 → 実 Task 完了 → 観測・破棄 → 解放」。
factory の同期失敗、null、または生成中の Stop は、実 Task を得ずに観測・破棄へ進む。
既に完了した Task を factory が返す場合、実行中の行を飛ばす。
`IsPending` は「所有中」ではなく、**IsCompleting でなく、Work が未設定または未完了**を表す。
したがって `HasOwnedWork` と `IsPending` と `Task.IsCompleted` は置換可能ではない。

Stop は最初の呼出しで `_stopped` と `_stopTask` を確立してから取消 callback を実行する。
普通／Escape のどちらの取消が失敗しても、もう一方を試し、両方の Completion を待つ。
繰り返しと同期再入は同じ Task を受け取る。この Task は idle でも同期完了を約束しない。

## 現行の二枠の受付

先に Stop または観測済み Fault があれば全て拒否する。下表の「未観測完了」は、
CompleteRun して初めて成功・取消・失敗が確定する。そこで失敗や再入 Stop を見つければ
新規 work は呼ばない。`TryStartIntent` は通常枠が pending でなければ `TryStart` に委譲する。

| 通常枠 | Escape 枠 | TryStart / 通常 intent | Escape intent |
| --- | --- | --- | --- |
| 空き | 空き | 通常枠に開始 | 通常枠に開始 |
| 生成中・factory 中・実行中 | 空き | 拒否 | Escape 枠に一件だけ開始 |
| 生成中・factory 中・実行中 | 未観測完了 | 拒否 | 旧 Escape を同期観測・解放してから受付を再判断 |
| 生成中・factory 中・実行中 | pending または観測・破棄中 | 拒否 | 拒否 |
| 空きまたは未観測完了 | pending | 拒否 | 拒否。Escape だけが長く残っても第三の処理は始めない |
| 未観測完了 | 空きまたは未観測完了 | 旧 run を同期観測・解放してから通常枠を予約 | 同じ通常枠の経路 |
| いずれかが観測・破棄中 | pending がない場合も参照が残る | 重複 CompleteRun は何もせず、残った参照により拒否 | 拒否 |
| 空き | 未観測完了 | 旧 Escape を同期観測・解放してから通常枠を予約 | 同じ通常枠の経路 |

現行ソースの RecordFault は faulted Task のみを記録するため、Stop していない canceled
Task も観測後の置換を妨げない。ADR-0030 の「successful completion」より広い条件であり、
これは静的な照合結果である。新しい利用者向け保証として受理したり、実行で再現したと
主張したりしない。置換 ADR では cancellation の意味を明文化する。

## 外部 callback とロック

| 呼出し | 現在ロックが残るか | 契約上の意味 |
| --- | --- | --- |
| cancellationFactory / work factory | TryStart または TryStartIntent のロック内 | 予約は済んでいるが、同期再入は可能。排他ロックだけで「開始処理を割り込まれない」とは言えない |
| CancellationTokenSource.Cancel | Stop のロック内 | callback から Stop へ再入できる。共有 Stop Task の先行確立が必要 |
| cancellationDisposed | CompleteRun のロック内 | 内部テスト注入点。実製品の通知先は空処理。CTS 自体の破棄とは区別する |
| defectObserver | awaiter callback 経由では CompleteRun 内のロックを抜けた後 | ただし次行の経路もあり、常にロック外とは言えない |
| 次の受付が旧 run を CompleteRun したときの defectObserver | TryStart / TryStartIntent の外側のロックが残る | 通知を単純に移動すると、同期例外・再入・受付の順序が変わる |

Stop は観測 context を移さない。停止後に拒否する新規受付も旧 run の callback を横取りしない。
一方、Stop 前の成功置換は、次の受付側で旧 run を同期観測できる。既存テストは元の
SynchronizationContext とは別の受付 caller でもこの経路を使っている。「全公開操作は
一つの UI context 限定」へ変える案は、既存の公開契約の縮小を含むので単なる内部整理ではない。

## 失敗の出口

| 発生元 | 現在の受け取り先 | drain / 他の失敗との関係 |
| --- | --- | --- |
| work / CTS factory の同期 throw または null | TryStart 系の同期 caller | 予約と割当済み CTS を解放。実 Task の Fault には記録しない |
| 一件の実 Task の fault | Fault と、その一件の defectObserver | Task の外側の aggregate が一要素なら元例外、複数なら元 aggregate。Stop はこれを再 throw しない |
| 通常／Escape が独立して fault | 各 callback は各 run の例外、Fault は両方の元例外を保持 | #617。成功や取消の sibling は既存 Fault を変えない |
| Cancel callback の失敗 | 共有 StopAsync Task | #604。両方を取消・drain してから元の失敗群を返す。Fault と observer には合流しない |
| defectObserver 自体の throw | callback の実行 context、または同期観測した受付 caller | Completion は finally で解放。Fault は worker の元例外のまま。observer の失敗を worker の失敗へ置換しない |
| 内部の cancellationDisposed 注入 callback の throw | CompleteRun の caller / context | finally の解放はする。元の worker defect が記録済みでも、その後の observer 呼出しへ到達しない場合がある。製品の任意の破棄 callback とは扱わない |
| 初期描画と既に開始した session work の失敗 | CommanderRenderWork の結合 Task → owner | #607。Task.WhenAll で両方を待ち、複数の元例外を保つ。owner が factory の返却 Task だけを所有しても、caller が子 Task を取り落とせば守れない |

`await Task.WhenAll` という構文だけを使って、複数の元例外を保持したとは言わない。
現行 CommanderRenderWork は結合 Task の Exception を検査してこの契約を実現している。
検索 Draft の SelectionWorkFaults は flatten・参照同一性の重複除去を別途行い、
SelectionWorkLane は Stop 後に Owner.Fault を読み直す。CommanderSelectionHost も
pane の Stop と Fault を合流させる。異なる集約方針を機能ごとに増やすことが負担である。

## 製品が必要とする保証と、互換条件

| 項目 | 今回の判断 | 根拠 / 次に確認すること |
| --- | --- | --- |
| 外部 work を呼ぶ前の所有、開始中 Stop、両 run の cleanup | 維持必須 | #601/#604、ADR-0071。取消要求は完了ではない |
| 開始済み session と描画を一つの完了に含める | 維持必須 | #607。所有 class の抽出だけでは解決しない |
| 一件の Escape と通常操作の重複拒否 | 維持必須 | ADR-0058。Application の実行経路を増やさない |
| 実 Task 完了後、queued observation 前の次の受付 | 初期案では維持 | CommanderWindow.ForwardIntent は拒否時に描画するだけで入力を enqueue しない。単に observer 待ちへ変えると、現在通る入力を拒否する可能性がある。実際の頻度やキー喪失を測定したとは言わない |
| 即時の致命的通知 | 維持必須 | App.ReportDefect は元例外を再 throw。全 sibling の drain まで遅らせると、長い処理を待って通知が遅れる。新しい回復方針ではない |
| 完了後の全原因の取得 | 一つの契約へ集約する候補 | 即時通知と用途が異なる。取得した原因を再び fatal observer に通知して二重報告しない |
| 任意の callback context / 同期 factory throw | 初期案では互換を保つ | 現行の実行とテストが依存している。縮小・変更は caller の到達性と製品上の影響を明記した別の判断が必要 |
| CTS 生成・破棄通知の任意の再入 | 製品保証とテスト seam を分ける | public constructor は固定生成と空の破棄通知。注入点の存在をそのまま製品 API 要求にしない。現行テストを先に削らない |
| fatal 通知後にも全通知が成功する / プロセスが生存する | 約束しない | 記録だけする observer のテストは production ReportDefect の生存保証ではない |

## 二つの案を同じ条件で比較する

| 観点 | A: 現在の owner 内で整理 | B: 一件の所有と入力調整を分離 |
| --- | --- | --- |
| 所有単位 | OwnedRun の操作をまとめるが、親が通常／Escape と停止を引き続き扱う | 一件の予約・実 Task・CTS・観測・完了は同じ一件所有機構。Presentation の入力調整が通常／Escape の二枠だけを扱う |
| 受付判断 | TryStart / TryStartIntent と caller の HasOwnedWork 判定が残りやすい | 二枠の受付表を入力調整へ集約し、caller が物理的な Task 状態を推測しない |
| 起動・終了・検索 pump | Escape を使わなくても二枠の owner を使う | 一件所有の同じ機構を利用。入力規則への依存は持たない |
| 失敗の読み方 | 現 API を保つだけなら Stop + Fault + observer が残る | 即時通知と最終結果を明示し、最終結果の取得手順は一つへまとめる。通知という副作用を drain 結果で再実行しない |
| 実 Task 完了直後の受付 | 現行の同期 CompleteRun を維持しやすい | 完了判定・一度だけの観測を一件所有へ委譲し、二枠側は同じ処理を複製しない。この複雑さ自体は消えない |
| callback の外部呼出し | 外側のロックが残る経路を見落としやすい | ロック境界を一件所有と入力予約で別々に増やせばかえって複雑になる。予約・callback・確定の順序を全体で証明する必要がある |
| #607 の再発防止 | caller の結合契約は別に必要 | 同じ。一件所有へ渡す Task が全子処理を含むことを、composition の責任として残す |
| 変更面 | 小さいが、分散した結果取得までは解消しない | App の起動・pane・shutdown、検索 Draft、architecture proof と三つの ADR が影響を受ける |

B を優先する。ただし「class を二つにした」「行数が減った」を受理理由にしない。
現行の nullable 状態を二つの class に移して同じ判定を重複させるだけなら採用しない。
同じ一件所有が持つ状態を、入力調整側がもう一度持たない設計にする。
Task / CTS / Task.WhenAll を使用し、汎用 scheduler、registry、新しい依存は加えない。
framework event ごとに raw Task と CTS を置く案は、#607 の結合責任を残したまま
停止・観測を再び分散させるため選ばない。

### B の結果契約に必要な条件

即時通知と最終結果は二つの異なる仕事なので、一つの callback に無理に統合しない。
一件所有は元の work defect を一度だけ通知し、drain 後の結果は、work・取消要求・
後始末のどこで発生したかと元の例外を保つ。集約で空の aggregate や入れ子の原因を
消さず、同じ例外 object が別の発生元に現れた場合も、単なる参照重複だけで事実を捨てない。
具体的な型やメソッド名は置換 ADR の対象とし、ここで新しい公開 API は追加しない。

最終結果を読む caller は、別の Fault property を読み直して集約しない。結果を読んだことは
通知を再実行する命令ではない。正常 close の成否と fatal 通知の責任も分け、shutdown
owner が既に通知済みの worker defect を「新しい drain defect」として再通知しないようにする。
これは現行 Stop の意味を変え得るため、API 変更・呼出し側移行・検証を同時に提案する。
通知 callback 自体が投げた場合の例外は、通知対象の worker defect と同一視しない。
現在の framework context への伝播と、drain が通知の終了を待つ順序は維持する。

## 変更するなら一つの移行単位にする

| 現在の利用者 | 置換案で保持する責任 | 影響したときの既存証拠単位 |
| --- | --- | --- |
| CommanderApplication 起動 | 一件の開始・即時 defect・終端 Stop | owner starting / context、App composition |
| CommanderWindow pane | 二枠受付、session と描画の結合、拒否時の入力挙動 | interrupt / completing / render-work、実 App の結合ケース |
| WindowShutdownOwner と App close | 一回の要求、pane→settings→startup→gateway の既存 cleanup、成功後だけ final close | shutdown / stop、既存 host-boundary 証拠。実入力・OS終了・crash の証拠へ拡張しない |
| 検索 Draft の lanes / action / host | latest-request、公開権限は Application、render 結合と drain の所有 | Draft の lane / ordinary callback / render-cycle 単位。全検索テストを理由なく再実行しない |
| Architecture proof | raw Task の非所有を防ぐ構造と一つの機構 | AsyncLifecycleOwnershipTests の具体型カウントは移行と同時に合わせる。検査を削るだけにしない |

ADR-0030（所有・通知・結果）、ADR-0058（二枠受付の責任先）、ADR-0071（terminal Stop と
close の結果）を一つの置換提案で整合させる。Command model、architecture test、caller を
同時に移行し、旧所有経路を同じ変更から取り除く。旧 owner と新 owner の製品併設はしない。

次は B の公開操作・結果・ロック境界を具体化し、上表の同じ保証を A より少ない判断箇所で
表現できるかを設計差分で確認する。特に、外部 callback をロック外に出しただけで新たな
「取消済みだが未登録」の隙間を作らないこと、即時受付を消さないこと、二重 fatal 通知を
作らないことが採否を決める。独立した実装 Issue と置換 ADR が整う前に製品へ接続しない。

## 初期の表作成で確認した範囲（証拠83）

現在のコード、既存の決定、テスト本文の照合のみ。新しい再現試験・性能計測・build・CI は
行っていない。過去の成功結果を新規実行と数えない。証拠83が入力と両 head を束ね、
表で参照したテストメソッドの存在を確認する。未検証の新機構の正しさは証明していない。

主要入力は Lifecycle の AsyncWorkOwner / CommanderRenderWork / WindowShutdownOwner、
App の CommanderApplication / CommanderWindow、Draft の SelectionWorkLane / WorkLanes /
WorkFaults / SelectionActionCoordinator / CommanderSelectionHost。既存の具体的な照合先は
TryStartWhenRealTaskJustCompletedAdmitsReplacementImmediately、
TryStartWhenStaleCompletionRunsKeepsReplacementOwned、
TryStartWhenStoppedPreservesQueuedObservationAndItsContext、
StopAsyncWhenCallerContextDiffersKeepsOriginalObservationContext、
StopAsyncWhenDefectObserverThrowsStillCompletesOwnedRun、
FrameworkBoundariesOwnAsyncWorkWithoutRawTaskFields である。

検索 Draft は引き続き未完成。前の公開操作55の自動承認拒否は未解消で、再試行していない。
この文書はローカルの設計レビューであり、検索の最終採用や新たな公開許可ではない。

## 所有参照の隔離試作（証拠86–90）

その後の [隔離試作](../quality/2026-12-07-async-lifetime-prototype.md) は、子の完了から
親の通常／Escape 枠を消去する二つの経路を除き、親が最大二件の完了状態を保持する形を
比較した。子は通知終了後に実 Task / CTS の参照を外し、自分の Completion を解放する。
所有中かどうかは、その既存 Completion で判定する。

既存75ケースが成功し、PDBの20ソースと18テスト・補助ファイルの同一性を確認した。
最初の実験 project の配置エラーも保持した。repository の2,024工程入力は不変である。
この結果は、親の参照を子が書き換えなくても既存の確認範囲を満たせる比較証拠となる。
ただし入力受付・失敗の結果・ロックの責任は未分離であり、B案全体や製品の受理ではない。
この差分だけをmainへ入れず、上の一つの移行単位の設計材料として扱う。
