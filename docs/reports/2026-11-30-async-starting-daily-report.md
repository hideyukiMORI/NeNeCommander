# 非同期開始中の所有修正 — 2026年11月30日 日報

Status: in progress. hideの継続開発指定は有効であり、停止・完了宣言ではない。

フォルダー統合560と完了記録599はPR598/600でmain d6ab04aへ反映・整理済み。
検索536の実owner調査が、factory呼出し前に所有がない3順序を再現したため、
[Issue601](https://github.com/hideyukiMORI/NeNeCommander/issues/601)を分離した。
検索・clipboardは未完了のまま保持し、この変更で新Previewは作成しない。

唯一のAsyncWorkOwnerを、CTS/work factory開始前から実行とStop待機を所有する形へ
修正した。実Taskの終了状態・UI Context・単一Escape・同期factory例外の契約を保つ。
独立レビューで、同期失敗のcleanup中の再取消とEscape誤受付の2点が見つかり、
5負例を実行して失敗を保存した後、既存IsCompletingをpending判定から除いて訂正した。

原製品の3失敗/1互換成功、初回修正36成功、解析エラー10件→2件、close試験の
余分なpost待機による中断、review負例5失敗/close1成功、規約のbool引数4ファイル拒否を
すべて保持した。明示テスト構成への訂正後は58成功・0skip、build警告/エラー0。
owner88/88、直接close2/2 branches。format/conformance112/security24成功。
複雑度は既存Help nesting4/3の1件だけ。1774入力の一致を記録した。

製品呼出しはstartup・pane・normal-close drainの3箇所。制御Contextのclose接続を
確認したが、実ホストでの欠陥到達性や頻度、OS close/physical inputは未証明。
初回Complete mutation21は94/95で通過したが、停止後の観測Context境界を1試験追加。
旧1774入力を変えず新1試験だけ25で成功、26は95/95（Killed85/Timeout10）で100%。
CompileError16/標準filter34は母数外、初回残存1606を新試験がKilledした。
元58と追加1の通常実行は別記録で、VSTestは53 descriptors。1775入力一致と
正常consumer復元を確認した。通常App28も警告/エラー0、4層と受理Presentationの
SHA-256一致を確認した。最終読取review32も原本対応を確認し、追加必須修正なし。選択技術受理は完了、保存と統合は別途実施する。

[品質記録](../quality/2026-11-30-async-starting-ownership.md)に全試行、正確なコマンド、
入力対応、原失敗と限界を記載。[引き継ぎ](../handoffs/2026-11-30-async-starting-handoff.md)
が作業場所と残作業を持つ。証拠はD:/NeNeCommander/evidence/async-starting-20261130、
出力はD:/NeNeCommander/outputs/async-starting-20261130。未完了のため削除しない。
