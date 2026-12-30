# NeNe Commander 引き継ぎ　2026年12月20日

12月21日 01:16 JST 時点。日付をまたいだ変更を含む。
[日報](../reports/2026-12-20-development-daily-report.md) ／
[#561 検証記録とコマンド](../quality/2026-11-30-file-clipboard.md) ／
[ADR-0104](../adr/0104-file-clipboard-lifetime.md) ／
[ADR-0105](../adr/0105-explorer-copy-preference.md)

## 次に着手する人へ

**Surface は Ubuntu に移行済み。** Windows に戻す必要はない。
hide の希望は実装を先に進めること。専用機なしで進められる作業を先に行い、
Windows 実機が必要な確認は FAMICOM を使えるときにまとめる。
HERO の共有クリップボードやデスクトップを代用しない。
12月13日の引き継ぎにある ExitTiming561 の実行手順は、今回の開始手順にしない。

1. 現行の hide の指示、AGENTS.md、PROJECT_STATE、DEVELOPMENT_WORKFLOW と
   [Draft PR #633](https://github.com/hideyukiMORI/NeNeCommander/pull/633) の実状態を照合する。
   作業場所は `D:\NeNeCommander\worktrees\issue-561-clipboard`、
   ブランチは `feat/561-file-clipboard`。この文書の追加前の先端は `2770a06`。
2. 実機なしの次候補は、アプリ終了後も自分のコピーを残し、別のアプリが直前に
   公開した内容も壊さないための終了手順の検討。まず Surface 02・03 の失敗と
   `WindowsClipboardPublisher.ObserveAtClose` の限界を読む。所有確認後に
   差し替わる順序を非公開の試験で検討し、隔離実機でしか判定できない点を分ける。
   方式を決めた扱いにはしない。
3. 本体のキー割り当てと Windows への接続は無効のまま維持。Explorer 双方向、
   同一・別ボリュームでの移動、競合・スキップ・取消、通知、複数の貼り付け先、
   編集欄と IME の入力優先、実ウィンドウ終了の確認が残る。今回の作業でストアへの提出は行っていない。

## 実装上の注意

- `PaneOperationSession.PasteAttempt` は、最初の `FilePasteDestination` を保持する。
  同じパスでも一覧の再作成で無効になる。競合の表示前と有効な選択の再開前に照合し、
  無効なら `FileOperationGateway.ResumeAsync` の Cancel で継続を消費する。
  過去の選択は現在の競合に作用させない。通常の F5/F6 の経路を維持する。
- 終了時はペイン作業を待ち、`CommanderSession.StopAsync` から保留中の貼り付けを取り消す。
  データを保持したまま先にポートの終了だけを待つと解放できない。
  `ExitPublication` の Published は観測時点の一致だけを示す。
  所有確認だけを根拠に `OleFlushClipboard` を呼ばない。クリア、復元、無条件の再試行もしない。
- ファイル一覧と操作指定は同一のオブジェクトから読む。操作指定なしと読み取り失敗を区別する。
  変更番号の一致は所有の証明にならない。遅延生成による初回拒否の可能性は未検証。
  Windows 標準経路では Cut の公開と Move の受け入れを拒否し、Copy に読み替えない。
  公開元を照合して移動する処理と、完了通知の検証は隔離した経路に限る。

## FAMICOM を使えるときの試験

HERO にある **Read561-05.zip** を使う。キットは `ba74fef` の読み取り処理を対象とし、
後続の競合処理や製品のキー入力は対象外。旧キット04は移動制限の導入前に作られた。
今回、05の転送・実機実行はしていない。

~~~text
D:\NeNeCommander\outputs\issue-561-explorer-read-20261221\Read561-05.zip
SHA-256 B190FA74669090422E6F9B67FAC06435DF6BCD2158C50E8CEE356AEBA72B327B
~~~

1. 専用の Windows 11 x64、本体ログイン、通常権限、他の利用者・個人データなし、
   履歴・同期・転送ツール停止、現在のコピー内容が消えてよいことを確認。
   転送後はハッシュを照合し、ローカル NTFS の新しいフォルダーに全展開する。
2. `Start-Read561.cmd` を起動して条件を満たす場合だけ `TEST` と入力。
   案内後に Explorer で `Sample\NeNe561.txt` だけを選んで Ctrl+C を1回押し、
   端末に戻って Enter。貼り付けや削除は不要。
3. 初回に変更が検出され、再確認の案内が出た場合だけ、コピーし直さず `2` と Enter。
   終了コード0は初回成功、5は初回失敗・追加確認成功。2は中止・条件未達など、
   3は実行上の問題、4は読取不一致。途中までの記録を合格に含めない。
4. 展開先の `Read561-05-*.jsonl` と終了コードを回収する。ログがなければ画面の表示を確認。
   変更番号、取得結果、所有確認、完全一致を試行別に記録。成功しても終了後の保持は別途検証する。

## 保持物

証拠の基点は `D:\NeNeCommander\outputs`。Surface 01～03 は
`issue-561-surface-20261220`、`issue-561-surface-close-20261220`、
`issue-561-surface-race-20261220`。直近の再現ログ・実ファイルは
`issue-561-paste-cancel-20261221`。#561 未完了のため保持する。

ローカル main は `28bd793`。[検索の Draft PR #613](https://github.com/hideyukiMORI/NeNeCommander/pull/613)
は `39b6966` のまま。検索の作業ツリーと、#561 内の未追跡の12月12日付日報・引き継ぎ書は
変更していない。新たな後片付け実行待ちはない。
