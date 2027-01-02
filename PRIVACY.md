# NeNe Commander

[日本語](#日本語) · [English](#english) · [简体中文](#简体中文)

## 日本語

### プライバシーポリシー

最終更新日 2027年1月2日　発行者 Hideyuki Mori

この方針は Windows 版 NeNe Commander に適用されます。検索、プレビュー、
ファイルのコピー・切り取りについては、各機能を備えた版での取り扱いを説明します。

通常のファイル操作は、操作対象のファイルや設定を発行者に送信しません。
表示や整理に使うファイル名、内容、ブックマークには個人情報が含まれる場合があります。
操作の対象や保存先、ほかのアプリへの受け渡しは利用者が選びます。

アプリが発行者に診断レポートを自動送信することはありません。Windows のエラー報告には OS の設定が適用されます。

### ファイルの操作と表示

NeNe Commander は、フォルダーの一覧表示、検索、プレビュー、コピー、移動などのため、
操作対象のファイル名、パス、属性、識別情報、必要なファイル内容を処理します。
名前による配下検索では、指定したフォルダーの下にある項目の名前やパスも読み取ります。
一覧で F4 を押したときや、F3 の検索画面で候補を選んだときは、対応するファイルの内容を表示用に読み取ります。
候補を移動すると、ファイルを開く操作をしなくてもプレビューが切り替わります。配下の名前を検索するときは内容をプレビューしません。
ローカルのファイル操作にアプリ専用のアカウントは必要ありません。

追従プレビューを有効にすると、一覧で選択行を移すたびに対応ファイルの内容を読み取ることがあります。
パス入力中は、候補を表示するために固定ディスクや稼働中の WSL の対象フォルダーを読み取ります。
停止中または稼働状況が不明な WSL へのアクセスは、起動を許可してから行います。
許可はその入力中の同じディストリビューションに限ります。

### 設定と復旧情報

ランチャーを使うと、実行ファイルのパス、登録キー、再利用の指定、任意の画面と配置を
ローカルに保存します。前面切替キーを設定すると、そのキーも保存し、起動中は Windows に登録します。
設定から登録を変更・削除できます。

Windows のユーザーごとに、表示言語、テーマ、並び順、ウィンドウ位置、
ブックマークの名前・パス・分類などをローカルの設定ファイルに保存します。
ブックマークはアプリ内で確認・変更・削除できます。
設定は次の起動時にも使用します。保存先へのアクセスは Windows のアクセス権に従います。
パスに個人名や共有名が含まれる場合があります。設定ファイルを共有する前に内容を確認してください。

設定を初期化すると、ブックマークも消えます。ZIP 版ではアプリを閉じてから、
必要なら `%LOCALAPPDATA%\NeNeCommander\settings.json` の控えを取り、
その設定ファイルだけを削除してください。パッケージ版では Windows が保存先を
管理する場合があります。ZIP 版と同じ場所にあるとは限りません。
アプリを削除しても、作業先のファイルや復旧用の控えは別途確認してください。

上書き操作では、保存先に作業用のファイルや、パスを含む復旧記録、元の内容の控えを作る場合があります。
中断やエラーで残った情報には、同じフォルダーを読める人がアクセスできる場合があります。
処理結果に表示された場所と現在のファイルを確認し、復旧に必要なデータを保護してください。
不要と確認できたものは保存先の権限の範囲で削除できます。

### ほかのアプリや端末とのやり取り

- ドラッグすると、Windows を通じて対象のファイルやフォルダーを受け渡します。
  ほかのアプリとの間ではコピーのみを扱います。
- ランチャーは対応アプリの一覧を取得し、呼び出しや配置のために実行先やウィンドウの情報を確認します。

- ファイル一覧でコピーすると、対象のパスとコピーの指定を Windows のクリップボードに渡します。
  ほかのアプリもこの情報を取得でき、NeNe Commander の終了後も残る場合があります。
  エクスプローラーから貼り付けるときは、ファイル一覧と操作指定を読み取ります。
  ほかのアプリで切り取ったファイルの移動は受け付けません。
- ファイル一覧で切り取ると、クリップボードの内容を専用の目印に置き換えます。
  この目印にファイル名やパスは含まれません。対象のパスと識別情報はアプリ内で一時的に保持し、
  切り取ったセッションで一度だけ貼り付けを試みるために使います。ほかのアプリや再起動後には引き継ぎません。
- クリップボードを使わずに左右のペイン間でコピーするには F5、移動するには F6 を使います。
  クリップボードの履歴や同期の設定は Windows で確認してください。
- ネットワーク共有を開くと、Windows が接続先のサーバーに認証を試みます。
  Windows の現在のログオン情報が使われます。アプリ独自の認証情報の入力や保存は行いません。
  WSL の場所を使うときは対象のディストリビューションにアクセスします。
- ファイルを開くと、Windows が関連付けられたアプリに対象を渡します。
  選んだ保存先や別のアプリの同期、保管、情報の取り扱いは、それぞれの設定や方針に従います。
  意図しない共有を避けるため、操作前に接続先、保存先や関連付けを確認してください。

### サポートとお問い合わせ

一般的な質問や不具合は [GitHub Issues](https://github.com/hideyukiMORI/NeNeCommander/issues) で受け付けます。
投稿は公開されます。GitHub での投稿の扱いは [GitHub のプライバシー声明](https://docs.github.com/ja/site-policy/privacy-policies/github-general-privacy-statement) をご覧ください。
Microsoft Store からの入手や更新には [Microsoft のプライバシーに関する声明](https://privacy.microsoft.com/ja-jp/privacystatement) が適用されます。

公開の不具合報告には個人情報、実際のパス、ファイル内容、認証情報を含めないでください。
画面の画像にはファイル名やブックマークが写ることがあります。送信前に内容を確認してください。

質問への回答や不具合の調査には、投稿された内容を使います。
投稿は対応後も GitHub 上で公開され続ける場合があります。
自分の投稿は GitHub で確認し、必要に応じて編集してください。
削除や訂正の相談には個人情報を再掲せず、該当する投稿のリンクを添えてください。
この方針の変更履歴はこのリポジトリで公開します。

---

## English

### Privacy policy

Last updated 2 January 2027 · Publisher Hideyuki Mori

This policy applies to NeNe Commander for Windows. The sections about
search, preview and file clipboard operations apply to versions that
include those features.

Ordinary file operations do not send your files or settings to the publisher.
File names, contents and bookmarks can contain personal information.
You choose the files, destinations and handoffs to other applications.

The app does not automatically send diagnostic reports to the publisher. Windows error reporting follows your system settings.

### Working with files

NeNe Commander processes names, paths, attributes, identifiers and the file
contents needed to list folders, search, preview, copy or move files.
Searching subfolders by name also reads the names and paths of items beneath
the folder you choose. Pressing F4 in the file list or selecting a result in the F3 search window
can read a supported file for preview. Moving between results can change
the preview without opening a file. Subfolder name search does not preview
file contents.
You do not need an app account to work with local files.

When following preview is on, moving through the list can read the contents
of supported files. Path suggestions can read the current folder on a fixed
drive or in a running WSL distribution. If WSL is stopped or its status is
unknown, the app asks before starting it. Permission applies to that
distribution for the current edit only.

### Settings and recovery

The launcher saves executable paths, shortcuts, reuse preferences and
optional display and window positions locally. If you choose a system-wide
hotkey, the app saves it and registers it with Windows while running.
You can change or clear these registrations in Settings.

For each Windows user, a local settings file stores preferences such as language,
theme, sort order and window position, along with bookmark names, paths and
categories. You can view, edit and delete bookmarks in the app. The app uses
these settings on subsequent launches. Windows permissions govern access to
the file. Paths can contain personal names or share names. Check the contents
before sharing your settings file.

Resetting settings also removes your bookmarks. For the ZIP version,
close the app, back up `%LOCALAPPDATA%\NeNeCommander\settings.json`
if needed and delete only that settings file. Windows may manage storage
for a packaged version in a different location. Check your working folders
and recovery copies separately even after removing the app.

When overwriting a file, the app may create working files, recovery records
containing paths and a backup of the original contents at the destination.
Others with read access to that folder may be able to see items left after
an interruption or error. Check the location shown in the result and the
current files. Protect anything needed for recovery. Once you have confirmed
an item is no longer needed, you can delete it if your permissions allow.

### Other apps and devices

- Dragging shares file or folder items through Windows. Transfers between
  Commander and other apps support copying only.
- The launcher can list supported installed apps and inspect executable
  paths and windows to activate or position an app.

- Copying from the file list places paths and a Copy instruction on the
  Windows clipboard. Other apps can read them and they may remain after
  NeNe Commander exits. When you paste from File Explorer, the app reads the
  file list and operation requested. It refuses to move files cut in other apps.
- Cutting from the file list replaces the clipboard contents with a marker
  containing no file names or paths. The app temporarily holds the paths and
  identifiers internally for one paste attempt in the session where you cut
  the files. Other apps and subsequent sessions cannot use this Cut.
- To work between panes without using the clipboard, press F5 to copy or F6
  to move. Check clipboard history and sync settings in Windows.
- When you open a network share, Windows attempts to authenticate to the
  server using your current Windows sign-in. The app does not prompt for or
  save separate credentials. Opening a WSL location accesses its distribution.
- When you open a file, Windows passes it to the associated app. The policies
  and settings of the destination and other apps govern sync, storage and
  data handling. Check the server, destination and file association before
  you proceed to avoid unintended sharing.

### Support and inquiries

Use [GitHub Issues](https://github.com/hideyukiMORI/NeNeCommander/issues)
for general questions and bug reports. Posts are public. See the
[GitHub Privacy Statement](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement)
for how GitHub handles posts. The [Microsoft Privacy Statement](https://privacy.microsoft.com/privacystatement)
applies to downloads and updates through Microsoft Store.

Keep personal information, real paths, file contents and credentials out of
public bug reports. Check screenshots for file names and bookmarks before
sending them.

We use what you post to answer questions and investigate problems.
Posts may remain public on GitHub after an issue is closed. You can
review and edit your own posts on GitHub. For correction or removal
requests, refer to the post by link without repeating personal information.
Changes to this policy are recorded in this public repository.

---

## 简体中文

### 隐私政策

最后更新日期 2027年1月2日　发布者 Hideyuki Mori

本政策适用于 Windows 版 NeNe Commander。有关搜索、预览和文件剪贴板的说明适用于包含相应功能的版本。

正常的文件操作不会将文件或设置发送给发布者。文件名、内容和书签可能包含个人信息。
由你选择要操作的文件、目标位置以及要将文件交给哪些应用。

应用不会自动向发布者发送诊断报告。Windows 错误报告遵循系统设置。

### 文件操作与显示

NeNe Commander 在列出文件夹内容、搜索、预览、复制和移动文件时，
会处理相关文件的名称、路径、属性、标识信息及所需的文件内容。
按名称搜索子文件夹时，还会读取所选文件夹下各项的名称和路径。
在文件列表中按 F4 或在 F3 搜索窗口中选择结果时，应用可能读取支持的文件内容以供预览。
切换搜索结果时，无需打开文件即可更换预览。搜索子文件夹中的名称时不会预览文件内容。
操作本地文件无需注册应用账号。

启用跟随预览后，在列表中移动焦点时，应用可能会读取支持的文件内容。
为提供路径建议，应用可能读取固定磁盘或正在运行的 WSL 发行版中的相应文件夹。
如果发行版已停止或状态未知，应用会先询问是否允许启动。授权仅对本次编辑中的该发行版有效。

### 设置与恢复信息

启动器在本地保存可执行文件路径、快捷键、窗口复用选项以及可选的显示器和窗口位置。
设置全局热键后，应用会保存该热键，并在运行期间向 Windows 注册。可在设置中更改或删除这些注册项。

应用为每位 Windows 用户在本地设置文件中保存显示语言、主题、排序方式、窗口位置，
以及书签的名称、路径和分类等信息。你可以在应用中查看、编辑和删除书签。
下次启动时，应用会继续使用这些设置。Windows 权限决定谁可以访问该文件。
路径可能包含个人姓名或共享名称。分享设置文件前，请先检查其内容。

重置设置也会清除书签。使用 ZIP 版时，请先关闭应用，按需备份
`%LOCALAPPDATA%\NeNeCommander\settings.json`，然后仅删除该设置文件。
对于打包版本，Windows 管理的存储位置可能与 ZIP 版不同。
卸载应用后，仍需单独检查工作文件夹和用于恢复的副本。

覆盖文件时，应用可能在目标位置创建工作文件、含有路径的恢复记录及原始内容的备份。
有权读取该文件夹的其他人可能看到因操作中断或出错而留下的信息。
请检查操作结果中显示的位置和现有文件，妥善保管恢复所需的数据。
确认不再需要后，可在目标位置的权限范围内删除相应文件。

### 与其他应用和设备的交互

- 拖放时，应用通过 Windows 传递文件或文件夹。与其他应用之间仅支持复制。
- 启动器可列出支持的已安装应用，并在调用或定位窗口时检查可执行文件路径及窗口信息。

- 在文件列表中复制文件时，应用会将路径和复制指令放入 Windows 剪贴板。
  其他应用可以读取这些信息。退出 NeNe Commander 后，这些信息仍可能保留。
  从文件资源管理器粘贴时，应用会读取文件列表和操作指令。应用拒绝移动在其他应用中剪切的文件。
- 在文件列表中剪切文件时，应用会用专用标记替换剪贴板内容。标记不含文件名或路径。
  应用在内部暂时保存路径和标识信息，仅供执行剪切的同一会话尝试粘贴一次。
  其他应用无法使用这次剪切，重启应用后也无法继续使用。
- 如需在两个窗格间操作而不使用剪贴板，可按 F5 复制或按 F6 移动。
  可在 Windows 中查看剪贴板历史记录和同步设置。
- 打开网络共享时，Windows 会使用当前登录信息尝试向目标服务器进行身份验证。
  本应用不会要求输入或保存单独的凭据。使用 WSL 位置时，应用会访问对应的发行版。
- 打开文件时，Windows 会将文件交给关联的应用。同步、存储和信息处理取决于目标位置及其他应用的设置和政策。
  为避免意外共享，请在操作前检查连接的服务器、目标位置和文件关联。

### 支持与联系

如有一般问题或需要报告故障，请使用 [GitHub Issues](https://github.com/hideyukiMORI/NeNeCommander/issues)。
帖子会公开显示。有关 GitHub 如何处理帖子，请参阅 [GitHub 隐私声明](https://docs.github.com/zh/site-policy/privacy-policies/github-general-privacy-statement)。
通过 Microsoft Store 下载和更新应用时，适用 [Microsoft 隐私声明](https://privacy.microsoft.com/zh-cn/privacystatement)。

请勿在公开的问题报告中提供个人信息、实际路径、文件内容或凭据。
截图中可能包含文件名或书签，发送前请先检查。

我们使用帖子中的信息来答复问题和调查故障。问题关闭后，帖子仍可能在 GitHub 上公开显示。
你可以在 GitHub 上查看和编辑自己的帖子。如需申请更正或删除，请提供帖子链接，避免再次发布个人信息。
本政策的修订历史在此存储库中公开。
