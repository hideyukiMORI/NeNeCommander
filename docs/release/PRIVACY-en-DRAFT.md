# NeNe Commander privacy notice — draft

For review before publication. This draft covers the initial release with search,
preview and file clipboard support. The publisher is Hideyuki Mori. The effective
date, applicable version and private contact channel are pending confirmation.

## Working with files

NeNe Commander processes names, paths, attributes, identifiers and the file
contents needed to list folders, search, preview, copy or move files.
Searching subfolders by name also reads the names and paths of items beneath
the folder you choose. Pressing F4 in the file list or selecting a result in the F3 search window
can read a supported file for preview. Moving between results can change
the preview without opening a file. Subfolder name search does not preview
file contents.
You do not need an app account to work with local files.

## Settings and recovery

For each Windows user, a local settings file stores preferences such as language,
theme, sort order and window position, along with bookmark names, paths and
categories. You can view, edit and delete bookmarks in the app. The app uses
these settings on subsequent launches. Windows permissions govern access to
the file. Paths can contain personal names or share names. Check the contents
before sharing your settings file.

When overwriting a file, the app may create working files, recovery records
containing paths and a backup of the original contents at the destination.
Others with read access to that folder may be able to see items left after
an interruption or error. Check the location shown in the result and the
current files. Protect anything needed for recovery. Once you have confirmed
an item is no longer needed, you can delete it if your permissions allow.

## Other apps and devices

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

## Support and inquiries

Use [GitHub Issues](https://github.com/hideyukiMORI/NeNeCommander/issues)
for general questions and bug reports. Posts are public. See the
[GitHub Privacy Statement](https://docs.github.com/en/site-policy/privacy-policies/github-general-privacy-statement)
for how GitHub handles posts. The [Microsoft Privacy Statement](https://privacy.microsoft.com/privacystatement)
applies to downloads and updates through Microsoft Store.

Keep personal information, real paths, file contents and credentials out of
public bug reports. Check screenshots for file names and bookmarks before
sending them.

---

Editorial notes for review only. Confirm what the publisher receives and why,
transmission and third-party sharing, how diagnostic and support records are
kept and for how long, and the contact for access, correction and deletion.
Verify the settings location and what remains after uninstall in the release
build. Document how to delete settings. Reconcile all translations, remove
these notes after approval, publish and verify the public URL.
See [Microsoft Store Policies, section 10.5](https://learn.microsoft.com/en-us/windows/apps/publish/store-policies).
