# NeNe Commander 引き継ぎ　2026年12月13日

[日報](../reports/2026-12-13-development-daily-report.md) ／
[#561 検証記録](../quality/2026-11-30-file-clipboard.md) ／
[ADR-0104](../adr/0104-file-clipboard-lifetime.md) ／ [ADR-0105](../adr/0105-explorer-copy-preference.md)

hide の終了指示で停止。次回は現行指示、AGENTS.md、PROJECT_STATE、
DEVELOPMENT_WORKFLOW と作業ツリー、PR の実際の状態を照合する。

## 最初に確認すること

1. HERO から次の読み取りで既存結果を探す。電源断や認証失敗を「結果なし」と扱わない。
   必要な認証は hide が Windows の画面で行う。資格情報はチャットに書かない。

~~~powershell
Get-ChildItem -LiteralPath '\\FAMICOM\NeNeResults' -Filter 'ExitTiming561-*.json' -ErrorAction Stop |
    Sort-Object LastWriteTime -Descending | Select-Object Name,Length,LastWriteTime
~~~

2. 結果があれば原本を上書きせず HERO の証拠先へ回収し、Get-FileHash で照合する。
   12月13日22:43:50 JST の確認時は0件。実行済みで結果がなければ画面・エラーを先に確認。
3. 未実施なら再開後、FAMICOM の専用ローカルアカウント、通常権限、他の利用者なし、
   履歴・同期・リダイレクトなし、現在の内容を失ってよいことを再確認する。
   HERO の共有デスクトップで代用しない。SMB は受け渡し専用で遠隔起動は未設定。
4. FAMICOM で C:\NeNeTest\Inbox\ExitTiming561.zip を
   C:\NeNeTest\Work\ExitTiming561 に展開。既存の展開先は上書きしない。
   ExitTiming561.exe を通常起動し、条件を満たせば Y と Enter。終了までコピー操作は不要。
   クリップボードは1回置き換わる。ファイル転送・削除はない。
   前回の NeNe-Out-561.txt を Inbox に残す。結果は C:\NeNeTest\Results に出る。

## 結果の読み方

- 親が子の終了を観測してから0、250、1500ミリ秒を目標に測定。
  PlannedMs と実測 StartMs / EndMs、Readback、Before / After、WindowBefore / WindowAfter、
  Drop / Preferred を全件保存。Mismatch で途中終了した場合は残りを未測定とする。
- 初回の Acquire:800401D0 はクリップボードを開けなかったことを示す。
  後続の ExactCopy はその時点での読取成功。先行失敗を消さない。
  ウィンドウ情報なしでも競合を否定できず、読み取り自体が後続観測に影響する。
  結果だけで自動再試行や固定待ちを製品に追加しない。
- Lifetime561 の Replacement は差し替え後に旧所有者が終了した順序で合格済み。
  変更のない条件を再実行しない。無条件の flush、クリア、以前の内容の復元は禁止。
  所有権の事前確認だけで安全と判断しない。終了方式の採用は保留。
- 残件は終了後の可用性、差し替え競合、通知・解放、複数利用者と移動元再作成、
  Explorer 双方向の切り取りと競合・取消、編集欄・IME など。既存の転送経路を維持し、
  安全性の受入まで製品のキー割り当てを有効化しない。

## 作業位置と保持物

- HERO の main は 28bd793。#561 は D:\NeNeCommander\worktrees\issue-561-clipboard、
  feat/561-file-clipboard、[Draft #633](https://github.com/hideyukiMORI/NeNeCommander/pull/633)。
  本日報追加前の先端 803de97。12月12日分の日報と引き継ぎ書は既存の未追跡ファイルとして保護。
- 証拠先は D:\NeNeCommander\outputs\famicom-20261213。Lifetime561 に前回の2件、
  ExitTiming561 に次のキット。ZIP の SHA-256 は
  B0370396A4BE00654D1EDAA828864311598D6D49042E80DE9F4BA76BE89B3CC1。
  全203ファイルと転送後の照合済み。12月12日のセットアップ資材も保持。
- 検索 #536 の作業ツリーは issue-536-search-design、39b6966。本日は変更なし。
  既存の未完了作業と他案件には触れない。今回の後片付け実行待ちはない。
