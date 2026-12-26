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

- 表示中の項目を F3 で検索し、通常の一覧では F4 で内容をプレビューできます。対応するローカル NTFS フォルダーでは配下の名前も検索できます。エクスプローラーとの間では Ctrl+C と Ctrl+V で双方向にコピーできます。Ctrl+X で切り取ったファイルは、切り取ったときと同じ NeNe Commander のセッションで一度だけ貼り付けられます。
- Find visible items with F3 and preview supported files from the ordinary pane with F4. Search by name in supported local NTFS subfolders. Use Ctrl+C and Ctrl+V to copy files to and from File Explorer. Files cut with Ctrl+X can be pasted once, only in the NeNe Commander session where you cut them.
- 按 F3 搜索可见项目，在普通窗格中按 F4 预览支持的文件。可在支持的本地 NTFS 文件夹中按名称搜索下级项目。使用 Ctrl+C 和 Ctrl+V 可在本应用与文件资源管理器之间双向复制文件。按 Ctrl+X 剪切的文件只能在执行剪切的同一 NeNe Commander 会话中粘贴一次。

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
3. On the accepted build, check F3 and F4 from the file list. Close
   each with Escape. Use an isolated test account and disposable files
   with distinct names for the remaining steps.
4. Copy a file from Explorer into the other folder in NeNe Commander.
   Reverse the direction with another file. Verify each source remains
   and each destination matches the original contents.
5. In NeNe Commander, cut a new file with Ctrl+X and paste it into the
   other pane with Ctrl+V. Verify the source moved once. Paste again
   and check both folders are unchanged. Use a fresh file to check
   that a Cut in Explorer is refused here and leaves the source intact.
6. WSL and network shares are optional. No account is required for local
   file operations. Record any prerequisites and known limitations of the
   actual submitted build.
