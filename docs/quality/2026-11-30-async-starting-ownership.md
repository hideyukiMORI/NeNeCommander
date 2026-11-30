# AsyncWorkOwner の開始中所有 — 2026-11-30

Status: selected technical evidence accepted; local save, publication/main integration and cleanup are separate pending operations.

[Issue #601](https://github.com/hideyukiMORI/NeNeCommander/issues/601) は検索536の
実owner接続調査で見つかった共通ライフサイクルの欠陥を扱う。base は main
`d6ab04a4a7a7b5147b633e61af6e6a0c71b85f54`。検索UI、preview、provider処理、
新しい公開Previewは含めない。

## 不変条件と変更

`AsyncWorkOwner` が唯一のframework Task所有機構であり、通常1件と既存の
Escape割込み1件を所有する。CTS factory・work factoryの呼出し前に同じ
private `OwnedRun` を登録する。Task/CTSのnullは未生成resourceの不在だけを表す。
開始中も既存CompletionがStopを待たせ、実Taskの終了、観測とdispose、参照解放の
後で完了する。CTS生成中にStopが閉じた場合はworkを呼ばずfalseで返す。
work呼出し中にStopした場合は既に受理した実Taskを保持し、取消して最後まで待つ。
同期factory例外/null拒否は同期callerに返す。未生成CTSのdispose通知は作らない。

実TaskのIsCompletedを直接使う。proxy Taskの完了伝播を待つ設計は、実Task完了直後の
置換可否とfault観測を遅らせるため採用しなかった。Task.Run、caller別のTCS回避策、
別ownerは導入しない。既存の完了claimをpendingから除外することで、cleanup中の
再取消・Escape新規受付を防ぐ。旧runのcleanupで再入したStopも置換直前に再検査する。

ADR-0030/0058/0071の既存所有・terminal Stopを実装上満たす修正であり、新しい
操作経路やpublic signature変更はない。ADR-0030とCommand Modelに開始境界を明記する。

## 原本と実行履歴

全script/log/manifest/読取結果は
`D:/NeNeCommander/evidence/async-starting-20261130`、テスト出力は
`D:/NeNeCommander/outputs/async-starting-20261130`。以下の番号は原本のsuffix。
失敗を上書き・除外せず、変更した入力を次の番号へ進めた。

| 記録 | 操作と結果 |
| --- | --- |
| 01 | 現行owner/caller調査。元owner SHA-256 `CB3C2718D5EFC6F04CEEB238A2619B980878C3ED17424E262204326B5D52D916` を保存 |
| 02/03/05 | 製品未修正に4ケース。locked restoreとRelease buildは成功・警告/エラー0。3件が意図通り失敗、実Task即時置換の互換ケース1件成功。05は原TRXのassert/stack読取。03のJSON Outputが空配列だったためTRX/logを正本とする |
| 06 | 開始前登録の初回修正。既存owner・直接close/navigation境界を含む36件成功、0skip、build警告/エラー0 |
| 07/08 | 開始時例外/CTS生成/cleanup再入/closeの追加。buildで10件の既存style規約違反、テストは未実行 |
| 09 | 対象3ファイルにIDE0046/IDE0039/IDE0005のformat修正。次buildは生成された式形式local function2件のIDE0061で停止 |
| 10/11 | local functionをblock本体へ修正、build成功。テストが完了せず専用runnerをCtrl+C終了。通常closeテストの余分なNextPosted待機を発見。実Task observerは同じContext上でinlineできるため追加postは保証されない。原source/partial TRX stream/logを保持し、これは製品hangの確定ではない |
| 12/13 | 独立読取レビューの2指摘に5負例追加。3件は破棄済みCTSの再取消でObjectDisposedException、2件はcleanup中Escape誤受理で失敗。closeテストは不要な2行だけ削除して1件成功。build警告/エラー0 |
| 14/15 | IsPendingから既存IsCompletingを除外。58件成功・0skip、build警告/エラー0。独立追跡レビューで2指摘閉鎖、新しい具体的欠陥なし |
| 16/17 | whitespace成功後、conformanceが4テストファイルのbool mode引数を拒否。旧sourceを保存して既存UserIntentとthrow/null別ケースへ変更。conformance112成功 |
| 18/19/20 | 最終テスト構成で58件成功・0skip、build警告/エラー0。1774入力一致。owner88/88、直接WindowShutdownOwner2/2 branches。format/conformance112/security24成功。complexity exit1は既存Help nesting4/limit3のみ |
| 21/24 | 初回Complete mutationは94/95 = 98.94736842105263%、171.258秒、exit0。通常consumer復元・1774入力一致。残存1606を具体的な停止後観測Context境界の不足と判断 |
| 23 | 更新6文書の550ローカルリンク・diff確認成功。独立レビューの指摘と閉鎖範囲を保存 |
| 24/25 | 既存1774入力を変更せず、別ファイルの観測Context試験1件を追加。その1件だけ通常実行して成功、build警告/エラー0 |
| 26/29 | 現行1775入力のComplete mutationは95/95 = 100%、166.883秒、exit0。通常consumer復元。原本sourceと現行textはCRLF正規化後一致、元survivor1606は新試験でKilled |
| 27 | 新1ファイルを含むformat/conformance112/security24成功、complexityは既存Help nesting4/3のみ |
| 28 | 通常Appのlocked restoreとRelease build成功、警告/エラー0。4層の通常DLLがApp consumerと一致、Presentationは受理mutationの通常DLLともSHA-256一致 |

03の失敗assertは`ownedInsideFactory`、`nestedAccepted`、`pendingAfterOrdinary`。
以前の検索診断74/75は3再現/14assertionsであり、製品受理の代用ではない。
旧helper側のTCS gateもこの製品実装には持ち込んでいない。

正確なコマンド/引数/時刻/exitは各`*-stages-NN.json`とrunnerに保持する。
主要な入口は次の通り（指定番号のrunnerが対象filter/outputを固定する）。

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/async-starting-20261130/run-negative-03.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/async-starting-20261130/run-focused-06.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/async-starting-20261130/run-focused-08.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/async-starting-20261130/run-focused-09.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/async-starting-20261130/run-focused-10.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/async-starting-20261130/run-focused-13.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/async-starting-20261130/run-coverage-15.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/async-starting-20261130/run-static-16.ps1
pwsh -NoProfile -File ./eng/conformance.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/async-starting-20261130/run-coverage-18.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/async-starting-20261130/run-static-19.ps1
C:/Users/info/AppData/Local/Programs/Python/Python312/python.exe D:/NeNeCommander/evidence/async-starting-20261130/reconcile-coverage-static-20.py
pwsh -NoProfile -File D:/NeNeCommander/evidence/async-starting-20261130/run-mutation-21.ps1
```

18のtestは`dotnet test --project tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-build --no-restore`
にfilter `FullyQualifiedName~AsyncWorkOwner|FullyQualifiedName~WindowShutdown|FullyQualifiedName~OtherPaneNavigationHostTests`
とTRX、既定`eng/coverage.settings`のcobertura引数を指定する。
集計はsource filenameに属する全class/compiler生成classを含み、owner88/88、
直接close2/2。Presentation全体のcoverageではない。最終test構成変更前の15と
18を合算しない。正常consumerのSHA-256をmutation前後で比較する。

読取準備ではsandbox Git所有者/ignore警告、存在しない推測source/ADR/script/AssemblyInfo
パス、`.git`ディレクトリのGet-Content失敗を経験した。`rg --files`と正しいcwd、
コマンド単位のsafe.directory指定で訂正し、global Git設定は変更していない。

## Caller、検証選択と限界

現行callerはCommanderApplicationのstartup、CommanderWindowのLoaded/intent、
WindowShutdownOwnerのdrainの3所有箇所。開始処理はsettings読取からwindow生成へ進み、
window Stopはpaneを止めた後finallyでsettingsをdrain、applicationはstartup Stopと
gateway disposeをfinallyで続ける。直接recursive owner呼出しはこれらのsourceから
見つからなかった。native/render/observer callbackによる実到達性・発生頻度は未証明。
公開factory契約の制御された再入を、実UI障害の再現と呼ばない。

`WindowShutdownStartingTests`は実WindowShutdownOwnerとpane ownerを組み合わせ、
factoryからのclose要求がpane cleanupを待ち、元の制御Contextでcloseすることを確認する。
WinUI Dispatcher、AppWindow.Closing、OS終了、物理キー/IME、共有desktopへの入力は
実行していない。既存host close資料の環境限界を引き継ぎ、新しい実環境受理とはしない。

ADR-0061に基づき、変更ownerと直接consumerのpositive/negative/failure/reentry試験、
分岐coverageとowner単位Complete mutation、正常App組み込みbuild、規約検査を選ぶ。
provider algorithm・filesystem trust boundary・依存関係・gateは変更しない。
無関係な全製品test、全層mutation、CodeQL/full/deep CIは起動しない。
成功済みで関連入力不変の証拠はpush/mergeのためだけには再実行しない。

## 最終選択証拠 — 13:04 JST

26はKilled85、Timeout10で95/95。16件のCompileErrorと34件の標準block-covered
filter分類は母数に含まれない。timeoutは固定runnerの検出定義であり、直接assert失敗
85件と区別する。project全体の生成時rollback/非対象filterも原本に残っており、
全層受理とはしない。baseline・独自除外・閾値変更はない。

初回1606は`_stopped || _fault is not null`を`&&`へ変えるmutationだった。Stop済みで
実Taskは完了・観測callbackは待機中という順序で、拒否されたTryStartがcleanupを
同期実行してしまう。新試験は拒否時の0 disposal、Stop pending、owner保持と、
callback実行時の元Contextをassertし、26のkilledByが同じ試験へ解決することを29で確認。
製品を変えず、この不足だけを補った。

通常MTPは18の58件と25の追加1件を別々に成功した。59件を一括再実行したという記述は
しない。VSTestは53 descriptorsで、6個のDynamicData methodは各2行を通常MTPで確認済み。
旧1774の全入力は不変で新test1ファイルだけを加えた1775を26とApp28が照合する。
元の88/88 branch証拠はそのまま再利用する。正常consumer復元とApp組み込み一致は
実UI実行の代用ではない。

追加コマンド:

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/async-starting-20261130/run-focused-25.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/async-starting-20261130/run-mutation-26.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/async-starting-20261130/run-static-27.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/async-starting-20261130/run-app-28.ps1
C:/Users/info/AppData/Local/Programs/Python/Python312/python.exe D:/NeNeCommander/evidence/async-starting-20261130/read-mutation-29.py
```

App28は標準の`dotnet restore <App.csproj> --locked-mode -p:Configuration=Release`と
`dotnet build <App.csproj> -c Release --no-restore`に共有compiler無効/ノード再利用無効を
指定した。準備時に明示x64 platform版を書いたが実行せず、既存通常buildと同じ設定へ
揃えた。旧prepared scriptも残す。最終レビュー、通常hook付き保存、公開/統合と
恒久原本保存・整理は、それぞれ結果が得られてから別の事実として記録する。

## 独立最終確認 — 13:07 JST

読取のみのreview32は、95/95の原mutation分類と1606のkilledBy、旧1774/現1775入力、
元58＋追加1とVSTest53の区別、source88/88とdirect close2/2、通常consumer復元と
App4層/受理Presentation hash、文書の環境限界を確認し、重要な誤受理・証拠誤対応や
追加必須修正を認めなかった。レビューによる追加実行・編集はない。
選択した技術受理を完了し、通常hook付きsaveとPR/main/cleanupへ進む。
元の失敗・中断・未証明の実ホスト到達性はこの受理で消えない。
