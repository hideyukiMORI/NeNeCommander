# AsyncWorkOwner 開始中所有 — 2026-11-30 引き継ぎ

Status: in progress; continuous milestone development remains active until hide stops.

Issue601。worktree `D:/NeNeCommander/worktrees/issue-601-async-starting-ownership`、
branch `fix/601-async-starting-ownership`、base main d6ab04a。まだ未保存の実装/テスト/文書。
証拠と出力は `D:/NeNeCommander/{evidence,outputs}/async-starting-20261130`。

[品質記録](../quality/2026-11-30-async-starting-ownership.md)と
[日報](../reports/2026-11-30-async-starting-daily-report.md)を先に読む。
OwnedRunを両factory前に登録し、実Task判定と既存Completionを維持する。
IsCompletingはpendingでなく、cleanup中は取消・Escape受付をしない。
同期factory例外/nullは同期callerへ戻す。CTS未生成ならdispose通知を作らない。

元製品03は3失敗/1成功。review13は5失敗/close1成功。
最終18は58成功/0skip、build警告/エラー0、owner88/88とdirect close2/2 branches。
19はformat/conformance112/security24成功、complexityは既存Helpだけ。
20は1774入力一致。mutation21は94/95で通過、残存1606の観測Context境界を新1試験で補い、
25でその1件だけ成功。26/29はComplete/original90で95/95、Killed85/Timeout10、
CompileError16/標準blockfilter34は母数外。source対応と1775入力一致、normal復元を確認。
27は静的検査成功/既存Helpのみ。28は通常Appbuild警告エラー0・全4層と受理Presentation
consumer SHA-256一致。旧58試験/88branch証拠は不変入力として再利用。
独立最終review32も誤受理/証拠誤対応/追加必須修正なし。選択技術受理は完了。
次は文書照合、
通常hook保存、現在のremote状態・権限に従うDraft PR/統合、原本保存後の整理。
成功した入力不変の試験を工程だけの理由で再実行しない。

03/08/09/10/13/16の失敗・中断、source snapshots、partial TRX、script/logを残す。
10の余分なpost待機は試験側であり、製品hangを断定しない。
実UI到達性・物理入力/IME・OS close・WinUI Dispatcherは今回の証明外。
新Preview、検索/clipboard製品実装、provider全体試験はこのscope外。

560/599はmain統合・恒久保存・整理済みでcleanup holdなし。
536は別worktreeの834faa5、ADR0097はproposal。561はa678ce4。
その他の未完了worktreeや試遊資料をこのtaskで削除しない。
完了時は統合tree、未保存/未追跡/ignored、唯一原本、稼働参照、リンクと絶対パスを
確認し、全証拠を保持して601の追加worktreeと不要出力だけ整理する。branch/commitは保持。
