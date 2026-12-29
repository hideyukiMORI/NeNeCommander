# NeNe Commander — Microsoft Store listing draft

Review material for [#640](../quality/2026-12-26-store-trial.md).
The three listings describe the intended **first release**. Hold all fields
until #536 and #561 are accepted and verified in the installable build.
The [connected rehearsal](../quality/2026-12-26-store-trial.md#december-29--connected-packaging-rehearsal) included the shortcuts. Installed behavior is still unverified.

## Partner Center preparation

| Field | Working value and required check |
| --- | --- |
| Product | NeNe Commander · Store ID 9NVCD1269MQR · Hideyuki Mori. Verify spacing against the reserved display name. Product identity alone does not confirm it. |
| Languages | Japanese, English and Simplified Chinese. Match each listing to the language offered by Partner Center. Verify the Chinese package language zh-CN against the app resources zh-Hans on the installed build. |
| Price and distribution | Prepare free, all available markets and discoverable, following the family approach. Confirm availability and publication timing with hide before submission. |
| Category | Suggest Utilities & tools for a file manager. Check the offered categories. Complete the age questionnaire for this app. |
| Version | Propose 1.0.0 for the first stable release, subject to version history and approval. The trial manifest value 1.0.0.0 does not set the product version. |
| Support | [Public issue tracker](https://github.com/hideyukiMORI/NeNeCommander/issues) for nonsensitive reports. Confirm a private channel for personal requests and the actual retention practice. |
| Privacy | Plan a public PRIVACY.md on the default branch, with all three languages, once the notices below are reviewed. Verify access signed out. No draft URL is a live policy. |
| First submission | Leave What's new empty. Use one plain-text field per block, one feature per line. Recheck every shortcut and platform claim. |

See [Microsoft's listing fields](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/msix/add-and-edit-store-listing-info)
and [MSIX readiness checks](https://learn.microsoft.com/en-us/windows/apps/publish/store-readiness-checklist).

## ja-JP

### Description

~~~text
NeNe Commander は、2つのフォルダーを左右に並べて使う Windows 11 用のファイルマネージャーです。たとえば、左にダウンロード、右に仕事用のフォルダーを開いて、必要なファイルを選び、行き先を見ながら整理できます。

■ 左右のフォルダーを行き来する
Tab で操作する側を切り替え、矢印キーや Vim 風の h・j・k・l で移動します。選んだ項目は F5 でもう一方のフォルダーへコピー、F6 で移動できます。同名の項目があるときは、内容を確認して対応を選べます。

■ ファイルを探して中身を確認する
/ で現在の一覧を名前で絞り込み、F3 で表示中の項目を検索できます。対応するテキストや PNG 画像は一覧から F4 でプレビューできます。固定ローカル NTFS ドライブの対応フォルダーでは、検索メニューの「配下の名前を検索」でサブフォルダー内の名前も探せます。

■ よく使う操作をすぐに呼び出す
よく開く場所はブックマークに登録できます。Ctrl+P でコマンドを探し、F1 でキーの一覧を確認できます。エクスプローラーとは Ctrl+C と Ctrl+V で双方向にファイルをコピーできます。Ctrl+X での切り取りは、同じ NeNe Commander セッションで1回だけ貼り付けを試せます。ほかのアプリで切り取ったファイルの移動には対応していません。

Windows 11 x64 用です。日本語、英語、簡体字中国語に対応しています。WSL の利用には登録済みのディストリビューションが必要です。UNC 共有は閲覧でき、ネットワーク共有への書き込みには対応していません。
~~~

### Features

~~~text
コピー元とコピー先を左右に並べて表示
Tab と矢印キー、Vim 風のキーで移動
F5 でコピー、F6 で移動。対応するローカル NTFS フォルダーでは内容を統合
現在の一覧を絞り込み、対応フォルダーでは配下の名前も検索
対応するテキストと PNG 画像をプレビュー
エクスプローラーと双方向にファイルをコピー
ブックマーク、コマンド検索、キーボードヘルプ
日本語、英語、簡体字中国語の表示を切り替え
~~~

### Short description

~~~text
2つのフォルダーを並べて、ファイルを探し、中身を確かめ、コピーや移動をキーボードで。Windows 11 用の2画面ファイルマネージャーです。
~~~

## en-US

### Description

~~~text
NeNe Commander is a dual-pane file manager for Windows 11. Open Downloads on the left and a project folder on the right, then pick the files you need while keeping their destination in view.

Move between folders
Press Tab to switch panes. Navigate with the arrow keys or Vim-style h, j, k and l. Press F5 to copy or F6 to move the selected items to the other pane. If names match, review the conflict and choose how to proceed.

Find a file and check its contents
Press / to filter the list by name or F3 to search the visible items. Use F4 in the file list to preview supported text files and PNG images. In eligible folders on fixed local NTFS drives, choose Search names in subfolders from the Search menu to look beyond the current list.

Keep frequent tasks close
Bookmark folders, find commands with Ctrl+P and view keyboard help with F1. Use Ctrl+C and Ctrl+V to copy files to and from File Explorer. Cutting with Ctrl+X allows one paste attempt in the same NeNe Commander session. Files cut in other apps cannot be moved here.

Requires Windows 11 x64. Choose English, Japanese or Simplified Chinese. WSL features require a registered distribution. You can browse UNC shares. Writing to network shares is unsupported.
~~~

### Features

~~~text
See the source and destination side by side
Navigate with Tab, arrow keys and Vim-style shortcuts
Copy with F5, move with F6 and merge eligible local NTFS folders
Filter the current list and search names in supported subfolders
Preview supported text files and PNG images
Copy files to and from File Explorer
Bookmark locations, search commands and open keyboard help
Switch between English, Japanese and Simplified Chinese
~~~

### Short description

~~~text
Keep two folders in view as you find, preview, copy and move files. A keyboard-friendly dual-pane file manager for Windows 11.
~~~

## zh-CN

### Description

~~~text
NeNe Commander 是一款适用于 Windows 11 的双窗格文件管理器。你可以在左侧打开下载文件夹，在右侧打开项目文件夹，一边查看目标位置，一边选择和整理文件。

在两个文件夹之间操作
按 Tab 切换窗格，用方向键或 Vim 风格的 h、j、k、l 键移动。按 F5 将所选项目复制到另一窗格，按 F6 移动。遇到同名项目时，可以查看冲突信息，再选择处理方式。

查找文件并查看内容
按 / 可按名称筛选当前列表，按 F3 搜索列表中可见的项目。在文件列表中按 F4 可预览支持的文本文件和 PNG 图像。在本地固定 NTFS 驱动器上符合条件的文件夹中，还可以从搜索菜单选择“搜索子文件夹中的名称”。

快速使用常用功能
将常用文件夹添加到书签，按 Ctrl+P 查找命令，按 F1 查看快捷键。使用 Ctrl+C 和 Ctrl+V 可在本应用与文件资源管理器之间双向复制文件。按 Ctrl+X 剪切后，只能在同一 NeNe Commander 会话中尝试粘贴一次。本应用不支持移动在其他应用中剪切的文件。

需要 Windows 11 x64。界面支持简体中文、英语和日语。使用 WSL 功能需要已注册的发行版。可以浏览 UNC 共享，不支持向网络共享写入文件。
~~~

### Features

~~~text
并排查看源文件夹和目标文件夹
用 Tab、方向键和 Vim 风格的快捷键移动
按 F5 复制、F6 移动，合并符合条件的本地 NTFS 文件夹内容
筛选当前列表，在支持的子文件夹中按名称搜索
预览支持的文本文件和 PNG 图像
与文件资源管理器双向复制文件
添加书签、查找命令和查看快捷键
切换简体中文、英语和日语界面
~~~

### Short description

~~~text
并排打开两个文件夹，用键盘查找、预览、复制和移动文件。适用于 Windows 11 的双窗格文件管理器。
~~~

## Screenshots for the accepted build

Use one disposable local sample set in each language. Capture the actual
installed window with no personal paths or account names. Export desktop
PNGs at least 1366 × 768 and inspect the first image at thumbnail size.
Show the following five views in order. Use the same synthetic files across
languages. Exclude diagnostic overlays, open confirmations and real content.

1. Downloads and Project side by side, with two marked files and a visible destination.
2. A filtered list showing a short query and matching names.
3. F3 over the visible list with a selected text sample and its preview.
4. F4 on a small original PNG from the ordinary list.
5. The Search menu's subfolder results showing relative paths, with no preview.

## Privacy notice draft for the integrated release

- [日本語](PRIVACY-ja-DRAFT.md)
- [English](PRIVACY-en-DRAFT.md)
- [简体中文](PRIVACY-zh-Hans-DRAFT.md)

Before publication, reconcile all three drafts with the actual shipped clipboard behavior,
third-party services, diagnostics, data sent to the publisher, sharing, retention,
rights and deletion contact. Review the translations and supply a public policy URL.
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
3. In the first folder, use F3 to select the text sample and check its preview.
   Close with Escape. Use F4 on the file and check the same text. Close
   with Escape. Use an isolated test account and disposable files
   with distinct names for the remaining steps.
4. Copy a file from Explorer into the other folder in NeNe Commander.
   Reverse the direction with another file. Verify each source remains
   and each destination matches the original contents.
5. In NeNe Commander, cut a new file with Ctrl+X and paste it into the
   other pane with Ctrl+V. Verify the source moved once. Paste again
   and check both folders are unchanged. Use a fresh file to check
   that a Cut in Explorer is refused here and leaves the source intact.
6. Create a child folder and a uniquely named file in it. From the parent
   choose Search names in subfolders. Find the file by name and press Enter.
   Verify the containing folder opens with the row focused, without launching it.
7. WSL and network shares are optional. No account is required for local
   file operations. Record any prerequisites and known limitations of the
   actual submitted build.
