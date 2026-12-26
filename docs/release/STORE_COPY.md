# NeNe Commander — Store copy for review

Working material for [#640](../quality/2026-12-26-store-trial.md).
Do not submit this document. The listing below describes the integrated
baseline. Add the two required feature claims only after both pass
acceptance. Verify the final build and actual support contact before use.

## 日本語

**NeNe Commander** は、左右のフォルダーを並べて作業できる Windows 11 用ファイルマネージャーです。
Tab で操作する側を切り替え、矢印キーや h・j・k・l で移動できます。
一覧で / を押すと、表示中の名前を絞り込めます。

- コピー先をもう一方のペインに表示して、F5 でコピー、F6 で移動。
- よく使う場所はブックマークに登録。Ctrl+P で操作を検索。
- F1 でキーの一覧を確認。表示言語は日本語、英語、簡体字中国語に対応。

Windows 11 x64 用です。WSL の利用には登録済みのディストリビューションが必要です。
UNC 共有上のフォルダーは閲覧に対応し、書き込みには対応していません。

## English

**NeNe Commander** is a dual-pane file manager for Windows 11. Keep the
source and destination in view as you work. Press Tab to switch panes,
move with the arrow keys or h, j, k and l, and press / to narrow the
current list by name.

- Copy with F5 or move with F6 to the folder in the other pane.
- Bookmark frequent locations and find commands with Ctrl+P.
- Press F1 for keyboard help. Switch between Japanese, English and Simplified Chinese.

Requires Windows 11 x64. WSL features require a registered distribution.
You can browse UNC shares. Writing to network shares is unsupported.

## 简体中文

**NeNe Commander** 是一款适用于 Windows 11 的双窗格文件管理器。源文件夹和目标文件夹可以同时显示。
按 Tab 切换窗格，用方向键或 h、j、k、l 移动，按 / 按名称筛选当前列表。

- 按 F5 复制或按 F6 移动到另一窗格中的文件夹。
- 将常用位置添加到书签，按 Ctrl+P 查找命令。
- 按 F1 查看快捷键。界面支持日语、英语和简体中文。

需要 Windows 11 x64。使用 WSL 功能需要已注册的发行版。可以浏览 UNC 共享，不支持向网络共享写入文件。

## Conditional listing additions

Verify the final shortcut map and scope before adding these lines to each listing.

- 表示中の項目を F3 で検索し、通常の一覧では F4 で内容をプレビューできます。対応するローカル NTFS フォルダーでは配下の名前も検索できます。ファイル一覧で Ctrl+C、Ctrl+X、Ctrl+V を使ってコピー、切り取り、貼り付けができます。
- Find visible items with F3 and preview supported files from the ordinary pane with F4. Search by name in supported local NTFS subfolders. Use Ctrl+C, Ctrl+X and Ctrl+V in the file list to copy, cut and paste files.
- 按 F3 搜索可见项目，在普通窗格中按 F4 预览支持的文件。可在支持的本地 NTFS 文件夹中按名称搜索下级项目。在文件列表中按 Ctrl+C、Ctrl+X 和 Ctrl+V 复制、剪切和粘贴文件。

## Privacy notice draft for the integrated release

**公開前の確認用。** 発行者が問い合わせ先、保管期間、削除手順、対象バージョン、発効日を確認するまで公開しないでください。

NeNe Commander は、選択した場所の一覧表示、検索、プレビュー、ファイル操作のために、
ファイル名、パス、属性、必要なファイル内容を処理します。ファイルを開くと、
Windows が関連付けられたアプリにファイルを渡します。ネットワーク共有にアクセスすると、
Windows が現在のサインイン情報を使って接続先に認証を試みます。
WSL の場所を使うときは、対象のディストリビューションにアクセスします。

表示設定、ウィンドウの位置、ブックマークの名前やパスなどは、Windows ユーザーごとの
設定ファイルに保存します。ブックマークはアプリ内で削除できます。
上書き処理が中断されると、保存先にパスを含む復旧情報や作業中のファイル、
元の内容の控えが残ることがあります。処理結果を確認し、復旧に必要なものを保護してください。

ファイルをコピーまたは切り取ると、対象のパスと操作の種類が Windows のクリップボードに渡ります。
ほかのアプリがその情報を読み取れる場合があります。貼り付け時にはクリップボードから対象の一覧と操作の種類を読み取ります。
共有端末では、機密性の高いファイルの取り扱いに注意してください。

サポートを依頼するときは、個人情報、ファイルの内容、ネットワーク名、認証情報などを
公開の不具合報告に書き込まないでください。

Before publication, reconcile this draft with the actual shipped clipboard behavior,
third-party services, diagnostics, data sent to the publisher, sharing, retention,
rights and deletion contact. Supply reviewed translations and a public policy URL.
The desktop app requires a policy even if it collects no personal information.
See [Microsoft's checklist](https://learn.microsoft.com/en-us/windows/apps/publish/store-readiness-checklist).
The initial inventory covers WindowsLocalSettingsLocation, SettingsDocumentSerializer,
WindowsTransferArtifactNames, SEC-001 and the two Draft contracts. A source search
alone cannot establish a no-collection claim.

## Certification notes draft

NeNe Commander is a desktop file manager. It uses runFullTrust for
normal user-level Win32 file operations, Windows Shell integration and
access to user-selected folders across two panes. It does not request
an elevated token. The first trial declares no virtualization exemption.

1. On Windows 11 x64, prepare two empty local folders and one disposable
   text file in the first folder. Use Ctrl+L and Tab to show both folders.
2. Select the file, press F5 and verify the second folder in Explorer.
   Check that the source remains. Press F1 to see the available commands.
3. On the accepted build, test F3 and F4 in the ordinary pane, close with
   Escape and check file-list Copy and Paste with a second disposable file
   in an isolated test account. Avoid live personal data.
4. WSL and network shares are optional. No account is required for local
   file operations. Record any prerequisites and known limitations of the
   actual submitted build.
