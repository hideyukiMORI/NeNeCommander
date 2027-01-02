# Keyboard Model

Status: normative

Keyboard input is translated only by `KeyboardIntentMapper`. Arrow and function-key aliases are entries in that mapper, not separate command implementations.

## Application shortcuts

In Settings → App launcher, focus the Commander or app shortcut field and
press the desired combination together. The field displays the complete shortcut.
Use Ctrl+Shift, Ctrl+Alt or Ctrl+Alt+Shift with A–Z, 0–9 or F1–F11. For example,
Ctrl+Shift+F9 and Ctrl+Alt+F9 are distinct. Standalone keys, Windows-key
combinations, right Alt and F12 are excluded from capture. Unsupported input
leaves the field unchanged. A held key cannot repeatedly change the field.
While recording in the foreground, the current Commander hotkey is routed
to the focused recorder. Press Tab to move on, then Save to apply.
Backspace or Delete clears the field. The Commander hotkey also has a Clear
button. Each registered app still needs a shortcut.
The global shortcut starts disabled. While Commander runs it activates the
window, then returns to the remembered foreground window on the next press.
Manual deactivation retires that return target. When Commander is activated by
mouse afterward, the next toggle reports the missing return window in the
footer. It cannot select an unrelated window. Clear the field and save to
unregister it. A registration conflict leaves the previous binding in place.

In the file list, the same chord family can select a registered executable.
The single keyboard route consults KeyboardIntentMapper after composition
and focus checks. It skips native text editing and right Alt (AltGr).
The shortcut belongs to the file-list context even if no row has been realized.
The catalog rejects collisions with the global binding and duplicate apps.
Commander shows a brief footer notice on invocation or failure. A WindowsApps
desktop executable must match exactly one current package application before
activation. An unsuccessful activation never falls back to a second launch.
Launcher notices and rejected operations expire after five seconds. Redrawing
the same rejected request does not restart its timer. Partial results and
pending confirmations stay visible.
The editor stages changes in memory until Save. Placement uses monitor-relative
DIPs. To capture it, enter the path and key, start the three-second countdown,
then activate the matching normal window. Inspect the rectangle before saving.
The three switches independently control reuse, placement on launch and
placement on reuse. A single-instance app can decline a new window request.

## Window input

The App registers its single preview-key and character handlers on the window's root
content. Clicking blank pane space can leave focus on the framework root scroll host,
outside the inner pane surface; that focus still uses the same input route and current
session-owned active pane. Reactivation alone does not change that pane. An admitted
intentional row/header/list-background gesture activates its addressed pane through
ADR-0090; stale, busy and unrelated scroll-control gestures do not.
Before translating a file-list preview key, focus on a scroll host is returned through
the existing active-file-list helper so the following character reaches the same owner.
Text/IME, modal, repeat and shutdown guards continue to apply before dispatch.

## Normal-mode movement

| Input | Intent |
|---|---|
| `j` or `Down` | focus next visible item; from the last, cycle to the first |
| `k` or `Up` | focus previous visible item; from the first, cycle to the last |
| `h`, `Backspace`, or `Alt+Up` | navigate to parent |
| `l` or `Enter` | open the focus item: navigate into a directory or hand an admitted local/UNC/WSL file to its Shell association |
| `Alt+Left` | navigate to the previous successful location in the active pane |
| `Alt+Right` | navigate to the next successful location in the active pane |
| `g` then `g` | focus first visible item |
| `G` | focus last visible item |
| `Ctrl+D` or `PageDown` | move focus down by half the visible page |
| `Ctrl+U` or `PageUp` | move focus up by half the visible page |
| `Tab` | activate the other pane without changing either pane's focus item |
| `Ctrl+E` | open the current listed folder in the opposite pane, preserving active side and source focus/selection |
| `Space` | toggle selection of the focus item without moving focus |
| `Ctrl+A` | select all currently visible entries without moving focus |
| produced `*` | invert selection over currently visible entries without moving focus |
| `Shift+Up` / `Shift+Down` | replace selection with the inclusive anchored range one row up/down, clamped |
| `Shift+PageUp` / `Shift+PageDown` | replace the anchored range half a visible page up/down, clamped |
| `Shift+Home` / `Shift+End` | replace the anchored range to the first/last visible entry |
| produced `/` | edit the active pane name filter over its loaded visible entries |
| `F3` | open search and preview over the active pane's currently visible items (ADR-0097 bounded trial) |
| `Shift+F4` | toggle live preview of the active file list without moving keyboard focus |
| `F4` | explicitly preview the exact focused ordinary-pane entry through the shared content lane |
| `Ctrl+H` | toggle hidden and system entries in the active pane |
| `Ctrl+F3` | sort the active pane by name; again reverses the direction, from another key starts ascending |
| `Ctrl+F4` | sort the active pane by extension; again reverses the direction, from another key starts ascending |
| `Ctrl+F5` | sort the active pane by size, unknown sizes last; again reverses the direction, from another key starts ascending |
| `Ctrl+F6` | sort the active pane by modification time, unknown times last; again reverses the direction, from another key starts ascending |
| `Escape` | cancel a running file operation, then abandon the active pane's loading read (or the exact passive read owned by Ctrl+E), then cancel pending chord, then close transient UI, then clear selection/anchor, then clear an applied name filter |

`Ctrl+E` is declared in FileList and NavigationSurface only (ADR-0084). Its produced `e`
with Control, or control character U+0005 with Control, uses the existing translated E key;
raw virtual E remains a pass-through precursor. Plain e, native text/IME and Bookmark edit
e retain their own contexts. The existing repeat guard consumes a held accepted Ctrl+E
across later contexts until a fresh initial E; an untracked repeated Ctrl+E cannot start it.
F1, shown footer and palette read the same canonical shortcut and command label. The new
palette row identifies the opposite destination; all other command rows retain their targets.
The hidden-footer setting still shows only F1. While the read runs, the host admits only
Escape, which abandons that exact passive read when no active read takes precedence.
No Tab or ordinary command is admitted during host work. See ADR-0084 for admission,
idempotent same-location behavior and cancelled/failed-read content retention.
Single-step movement cycles within the active pane's current visible projected order (hide, 2026-11-22;
Issue #524). An empty visible set stays unfocused and one visible item keeps its focus. Cycling preserves
explicit selection and the passive pane. Half-page movement still stops at either end, even when its
step is one row; first/last targeting is unchanged. The Locations, Settings and Bookmark contexts keep
their own declared movement behavior.

`Ctrl+F3` and `Ctrl+F4` are declared for the file list and the navigation surface (ADR-0053). Plain
`F3` opens the bounded visible-item picker from the file list; `F4` opens the ordinary focused-item preview. `Ctrl+F5` and `Ctrl+F6` are declared for the same two contexts
(ADR-0056); plain `F5` and `F6` keep copy and move in the file list and `F5` keeps refresh on the
navigation surface, and the destructive-command repeat guard on `F5` and `F6` also ignores a held
`Ctrl+F5` or `Ctrl+F6`. Directories always precede files; the order keeps the
focus item and selection, and it is carried through refresh, reads, and history of the same pane.
Each accepted sort change also saves that pane's key and direction through the existing settings
queue for the next launch (ADR-0067); a refused intent or navigation does not write settings.
Save failure keeps the current order and uses the existing settings warning. `Ctrl+H` remains
session-only.

Back and Forward retain at most 100 successful locations per pane, including current. They restore
location only and commit their cursor after the target read succeeds. Refresh, same-location,
failed, cancelled, superseded, and stale reads do not change history.

A successful refresh preserves the current focus identity when it remains. If it was removed,
focus moves to the next identity from the previous visible order that is still visible, then
backward to the previous survivor. If none survives, the first new visible item is used; an empty
visible set has no focus. This applies equally to explicit refresh and the existing post-operation
refresh, including move/deletion and partial or cancelled outcomes. The new listing owns the
chosen path. Explicit creation/rename targets retain their own preferred-focus policy, and a
normal navigation still starts at its declared target or first item.

A pending focused-file handoff freezes every pane intent and direct navigation or refresh entry
point until its typed outcome arrives. The handoff never changes content, focus, selection, or
history. The sole launcher admits local, UNC and compatible WSL files under ADR-0064/0065;
roots, incompatible WSL names and excessive UNC/WSL lengths are refused before the Shell.

The `gg` chord expires after 750 ms, measured through the injected monotonic clock. Whether a second key cancels the pending chord is decided by whether the current context declares that key with that modifier state: a declared second key cancels the pending chord and is then processed normally. A key the current context does not declare passes through without touching the chord; that includes the raw virtual-key event that precedes a produced character and keys that only another context declares, such as the window adjustment mode's `m`, `+`, and `-` in the file list. Auto-repeat is accepted for single-key movement and ignored for chord prefixes and destructive commands. When an initial Enter executes a palette candidate, the mapper consumes every repeated Enter from that physical press across later file-list, address-entry, and modal contexts. Other keys and context changes do not release that guard. The next initial Enter releases it and is mapped normally; an ordinary file-list Enter repeat remains unchanged when no palette guard is active.

## File clipboard admission

ADR-0104 and ADR-0107 reserve Ctrl+C, Ctrl+X and Ctrl+V for the focused
file list. The Draft connects these through the existing window route.
KeyboardIntentMapper alone resolves the FileClipboardBinding table.
Require one initial produced
character (lowercase, uppercase or the corresponding control character)
with Control alone. The raw virtual key never dispatches. Repeats and
unqualified events pass through. Mapping and a refused start preserve
a pending gg. Clear it only after the pane work owner reserves the slot,
before calling the clipboard port.

The host must exclude composition, native editing, other input owners
and shutdown before supplying the session and the focused projection.
Never infer focus from the fallback FileList context. Require the loaded,
enabled list or its exact focused row container, the rendered items and
selection, and the current active listing. Recheck the captured snapshot
at publication or acquisition. A translated action alone neither consumes
a key nor authorizes a transfer. F5/F6 keep their passive destination.

The window captures the focused projection at key preview before
focus restoration. FileClipboardInput consumes it once at character delivery
and only for that same projection. Clear it on focus loss, composition
or deactivation. Recheck the active listing before reserving pane work
and again in CommanderSession.Clipboard. Only a successful start handles the
character. Report publication separately from a transfer result.
The publication callback supplies the localized status key. A confirmed
Cut permits one Paste attempt in this window. A marker confirmed after
Escape cannot restore the Cut. Tell the user to cut again. Preserve a
confirmed Copy and distinguish refusal, replacement and uncertainty.

## File commands

| Input | Intent |
|---|---|
| `F2` | begin rename of the focus item |
| `F5` | copy selection, or the focus item when selection is empty, to the passive pane |
| `F6` | move selection, or the focus item when selection is empty, to the passive pane |
| `F7` | create a directory in the active pane |
| `Ctrl+F7` | begin empty text-file creation in the captured active location, from FileList or NavigationSurface |
| `F8` | request deletion under the provider's declared delete policy |
| `Ctrl+L` | open the active pane path-input modal and select its current location |
| `Ctrl+R` or `F5` with no file-command context | refresh through an explicit context decision; plain `F5` always means copy in the file list |
| `Ctrl+,` | open the session-owned settings editor from the file list or navigation surface |
| `Ctrl+P` | open the session-owned command palette from the file list or navigation surface |
| `Ctrl+B` | open the session-owned bookmark manager from the file list or navigation surface |
| `Ctrl+Left` / `Ctrl+Right` | shift the pane divider by five percentage points in the file list |
| `Ctrl+Home` | restore equal pane widths in the file list |
| `Ctrl+W` | open the session-owned window adjustment mode from the file list or navigation surface |
| `Ctrl+G` | open the session-owned Locations picker of drives and WSL distribution roots from the file list or navigation surface |
| `Ctrl+1` through `Ctrl+9` | navigate the active pane to the bookmark assigned to that fixed slot; an unassigned slot performs no read |
| `F1` | open the session-owned keyboard help from the file list or navigation surface; a held `F1` opens it once |

`F5` is never inferred from timing. The focused control context is an explicit mapper input.

The two pane paths are always display-only `TextBlock` controls. `Ctrl+L` opens one path-input
modal for the active pane through the existing address owner (ADR-0044, Issue #495). A click on
a displayed path does not open editing. The open modal owns `AddressEntry`; [ADR-0114](adr/0114-address-completion.md)
adds folder suggestions. Clear the field to list drives followed by WSL distributions
in Ctrl+G order. The first root starts selected. Up/Down stops at either end of this list.
Type a distribution name prefix to narrow the list. Focus stays in the editor.
Tab or clicking a row fills the path for another level. Shift+Tab stays inside the editor.
A faint suffix previews only a prefix match at the end of the input. Fuzzy matches
appear as rows. Repeating `Ctrl+L` selects the native text. Enter on a selected WSL root fills its path
and keeps the editor open. Enter on an empty field with a selected drive opens it.
Otherwise Enter submits the draft or the folder selected with an arrow.
Invalid input remains editable.
The active row scrolls fully into view. For WSL, Tab or a click on a root,
or typing a WSL parent followed by a backslash, requests direct child suggestions.
The distribution name ignores case. Linux folder names preserve case.
Ctrl+L asks once per distribution before accessing a stopped distribution or one
whose status is unknown. Approval returns to path editing with the caret at the end.
A later Enter confirms navigation. Approval lasts until the editor closes, including
when the distribution stops again between reads. Ctrl+G checks independently and
navigates directly on approval. Escape dismisses the question and keeps the caller open.
Escape or an outside scrim tap cancels the captured state and returns focus to its file list.
Native focus changes and temporary window deactivation preserve the draft. IME composition keeps
its Enter/Escape until composition ends. Startup and leaving the bookmark manager still restore
the active file list; other text editors and modal owners retain their existing precedence.

The command palette also opens Bookmarks and window adjustment (ADR-0068), using the same owners
as `Ctrl+B` and `Ctrl+W`. Its existing twenty entries keep their order; Bookmarks and Window
adjustment follow them, and Help follows Window adjustment (ADR-0076). A qualified selection closes
the palette before opening the chosen scope.
Direct shortcuts remain frozen while the palette owns input, and bookmark slots are not candidates.

## Pane divider

Dragging the divider and the file-list shortcuts adjust the same window-local
width preference. Double-clicking it restores equal widths. Each pane keeps
at least 240 DIP where possible. Below that combined width, both get half.
A temporary squeeze preserves the requested ratio. Width changes do not select
a side, move file focus or write settings. A new window starts with equal panes.
The preview spans both panes. Window adjustment retains its display-transfer keys.

## Window adjustment mode

`Ctrl+W` opens one persistent window adjustment mode (ADR-0050). It opens only when settings, bookmarks, the Locations picker, address editing, and the command palette are closed, no file operation is running or awaiting confirmation, name, or conflict, and no pane read or launch is in flight. While it is open the host's keyboard context is `WindowAdjustment`, which the mode owns through its own dedicated table rather than through `KeyboardIntentMapper.BindingsFor`:

| Input | Action |
|---|---|
| `1` through `9` | preview a layout, starting in its first zone |
| `Tab` | preview the next layout, cycling within the helper |
| `Enter` | apply the highlighted zone and close on success, or finish manual adjustment when no zone is highlighted |
| `h` or `Left` | move the window left by one adjustment step |
| `j` or `Down` | move the window down by one adjustment step |
| `k` or `Up` | move the window up by one adjustment step |
| `l` or `Right` | move the window right by one adjustment step |
| `p` or `Ctrl+Left` | move the visible normal window to the previous geometric display (ADR-0092) |
| `n` or `Ctrl+Right` | move the visible normal window to the next geometric display (ADR-0092) |
| `PageUp` / `PageDown` | scroll the mode explanation by half its visible height, clamped at both ends; does not move the window or leave the mode |
| `Shift+H` / `Shift+L` or `Shift+Left` / `Shift+Right` | decrease / increase width only, keeping the top-left corner fixed |
| `Shift+K` / `Shift+J` or `Shift+Up` / `Shift+Down` | decrease / increase height only, keeping the top-left corner fixed |
| `+` | enlarge the window by one adjustment step in width and height, anchored at its top-left corner |
| `-` | shrink the window by one adjustment step in width and height, anchored at its top-left corner |
| `m` | maximize the window |
| `r` | restore the window to its normal placement |
| `c` | center the restored window in the current display work area without resizing. Leave any extra pixel at the right or bottom. Refuse if it cannot fit. |
| `Escape` or `Ctrl+W` | leave the mode and return focus to the file list of the pane active at entry |

While a layout is highlighted, movement keys select a neighboring zone. On a
single row or column, the other axis steps through the strip. Previewing does
not change the window. Click a zone to apply it directly. Either input uses
the same adjustment route on the current monitor's work area. Shared edges
round to the same pixel. A maximized window restores before placement. A click or
Enter closes the helper once the restored bounds match the requested zone.
A refused or unconfirmed placement keeps the helper available for retry.
Single-axis resizing cancels the preview, repeats in the same steps as +/-
and stops at the axis minimum or work-area length, allowing a final partial step.
Manual steps remain in effect when the helper closes. Escape leaves without
applying a pending choice. Windows still owns its native Snap flyout and
Snap Assist through maximize hover or Win+Z.

Letters, digits and `+` and `-` are produced characters with Control and Alt absent (KBD-003); `=` is not an alias. Auto-repeat is accepted for move, enlarge, and shrink; a repeated display-transfer key, layout number, `Tab`, `Enter`, `c`, `m`, `r`, `Escape`, or `Ctrl+W` is consumed without an action. Accepted Enter and display-transfer presses remain guarded across input-owner changes until the next initial event for that key. In the `WindowAdjustment` context a declared key yields its action; an event the translator does not identify, which includes the raw virtual-key event that precedes a produced character, passes through to the mode's focus sink, which handles nothing; and every identified key the mode does not declare, and every declared key under an undeclared modifier, is consumed, so no pane, editor, or native control receives it. `Tab` advances the layout preview without leaving the mode. The helper's hints are generated from the same table, one hint per group. Previous/next-display groups each show the letter and control-arrow cap; ordinary movement arrow aliases and `Ctrl+W` show no additional cap.

`Escape` keeps its order. The mode cannot open while a file operation is running or awaiting a decision, so cancelling a running operation still comes first; inside the mode `Escape` and `Ctrl+W` have one meaning, leaving the mode, and leaving has no revert because every applied step already happened on the desktop.

## Locations picker

`Ctrl+G` opens one session-owned Locations picker (ADR-0055) under the same admission as the bookmark manager: settings, bookmarks, address editing, the command palette, and the window adjustment mode are closed, no file operation is running or awaiting confirmation, name, or conflict, and no pane read or launch is in flight. While it is loading or open the host's keyboard context is `Locations`, declared in the canonical table of `KeyboardIntentMapper`:

| Input | Intent |
|---|---|
| `j` or `Down` | focus the next entry; the focus stops at the last entry |
| `k` or `Up` | focus the previous entry; the focus stops at the first entry |
| `Enter` | navigate the pane active at open to the focused root through the single pane navigation route, closing the picker first |
| `Escape` | close the picker without navigating |

Letters are produced characters with Control and Alt absent (KBD-003). The raw virtual-key event that precedes a produced character passes through; every other identified key, every declared key under an undeclared modifier, and a repeated `Enter` are consumed, so no pane, editor, or native control receives them and a held `Enter` selects at most once. While both sections are loading every intent is frozen and nothing is routed. Plain `g` and `G` keep their file-list meaning, and `Ctrl+G` cancels a pending `gg` chord like any other declared key.

## Settings editor

`Ctrl+,` opens the session-owned settings editor (ADR-0040). While it is open the host's keyboard
context is `Settings` (ADR-0077), declared in the canonical table of `KeyboardIntentMapper`:

| Input | Intent |
|---|---|
| `j`, `Down`, `l` or `Right` | focus the next item and stop at the last item |
| `k`, `Up`, `h` or `Left` | focus the previous item and stop at the first item |
| `Space` or `Enter` | toggle the focused check box, select the focused language, open the theme picker or launcher, or close |
| `Escape` | close the editor |

The items are, in order, the hidden-at-launch check box, the footer-key-hint check box, the four
language options (System, Japanese, English, Simplified Chinese), the current-theme button,
the launcher button and the close button. The guide shows movement and the current Enter
action alongside the next Tab destination. Its tooltip also names the reverse destination.
Native Tab order groups the language options into a single stop. Returning from the
launcher restores keyboard focus to its button. Theme search and candidates belong to the separate settings-owned
picker described under KBD-005. The footer preference (ADR-0082) changes immediately and saves through
the same settings queue. Turning it off retains F1 and confirmation/name-entry Enter/Escape hints;
all commands, warnings, results, progress and other surfaces keep their existing behavior.
Movement only moves focus: passing over any radio option neither applies nor saves it. `Space` or
`Enter` selects a language through the existing Checked forwarder. The initial focus
remains Close. Language choices save through the same queue and immediately update
application-owned text through the window-owned resource context (ADR-0088, superseding
ADR-0086's next-launch timing). A repeated `Space` or `Enter` is consumed so a
held key changes a setting at most once. Undeclared keys, including `Tab` and `Shift+Tab`, reach
the native controls.

## Bookmark manager

`Ctrl+B` opens the session-owned bookmark manager (ADR-0041). While its browse state is shown the
host's keyboard context is `Bookmarks`, or `BookmarkSearch` while the search field holds focus
(ADR-0080). Drafts use `BookmarkDraft`. All three are declared in the bookmark table of the canonical key map
(`BookmarkManagerKeyMap`, published through `KeyboardIntentMapper.BookmarkManagerBindings`). The
browse state has two focus regions, the category column and the bookmark list; the list holds
focus when the manager opens or returns to browsing.

| Input | Action in the bookmark list | Action in the category column |
|---|---|---|
| `j` or `Down` | select the next bookmark; stops at the last | select the next category, which filters the list; stops at the last |
| `k` or `Up` | select the previous bookmark; stops at the first | select the previous category, which filters the list; stops at the first |
| `Enter` | navigate to the selected bookmark (the existing manager navigation) | move focus to the bookmark list |
| `Tab` or `Shift+Tab` | move focus to the category column | move focus to the bookmark list |
| `a` | register the current folder (the existing add draft) | add a category (the existing category draft) |
| `e` | edit the selected bookmark | rename the selected user category |
| `d` | ask to delete the selected bookmark through its confirmation | ask to delete the selected user category through its confirmation |
| `/` | move focus to the search field | move focus to the search field |
| `Escape` | close the manager through the existing `Escape` route | close the manager through the existing `Escape` route |

In `BookmarkSearch`, `Escape`, `Down` and `Enter` return focus to the bookmark list without closing
the manager; every other key, including printable letters and `j`/`k`, reaches the search field
(KBD-001), and no key is mapped while an input method is composing. Letters and `/` are produced
characters with Control and Alt absent (KBD-003); a declared key under a modifier, and every
undeclared key, pass through as in the settings context. Movement repeats; a held `Enter`, `Tab`,
`a`, `e`, `d`, `/` or `Escape` acts once and its repeats are consumed, so a held `Escape` that left
the search field does not also close the manager. The mapper's existing palette execution repeat
guard also retains each accepted non-repeating bookmark press across input-owner changes: the
opening `/`, `a` or `e` cannot become text in the search or draft, and navigation's `Enter` cannot
open a file after the manager closes. Only a new initial event for the same identified key releases
its guard; other keys and raw `Other` events do not. IME composition stays outside action mapping, and
native composition or an open category/slot selector retains an `Enter` or `Escape` press in the
same guard until its next initial event. Finishing composition or closing a selector therefore
cannot turn a held key into save, cancel or navigation. All four bookmark text fields use this
ownership boundary; an unfocused field cannot block the current owner.
ordinary text presses and repeating movement acquire no such guard. An `e` or `d` with nothing selected, and an `e`
or `d` on All bookmarks or Uncategorized, are consumed and do nothing, exactly where the removed
buttons were disabled. Moving in the category column only changes the displayed filter and saves
nothing. Neither `d` deletes at once: the bookmark-delete confirmation starts on Cancel, so an
`Enter` right after `d` deletes nothing, and `Escape` or a scrim tap returns to browsing.
`BookmarkDraft` owns `Ctrl+Enter` to submit the existing `BookmarkEditorAction.Save`, and
unmodified `Escape` to cancel through the existing route. Ordinary `Enter`, arrows, text and
Tab remain native control input. An open ComboBox keeps its keys, including `Escape` to close
the popup; a fresh `Escape` after it closes cancels the draft. A held save cannot reach the list
that replaces the draft. Both delete confirmations and failed navigation retain `Modal`;
confirmation starts on Cancel and receives no draft-save binding.

The panel cycles native Tab/Shift+Tab inside its visible controls. Browsing still uses the two
region switch above. Entering a list preserves its visible selected row, or selects the first
row through the existing Select action. A zero-row list receives focus itself; if the framework
cannot focus it, search receives focus. Selecting a row saves nothing. Search Enter/Down/Escape
keeps the query and enters the list; a second, fresh Enter opens the selected result. Search
has its own three-key hint, and browse Tab hints name the destination.

Successful bookmark save clears the query, preserves All or selects the saved entry's category,
and selects the saved entry for continued editing/navigation. The status explains this query
reset; the separate persistence status still reports disk saving/failure. Cancel preserves the
return context. Registration at a drive root offers its canonical path as the initial name;
initial name text is selected so typing replaces it. Slot choices show their current assignment
without changing collision validation. Tapping the scrim takes the Escape route once.

The browse view owns one current deferred focus request. Incidental layout focus cancels passive
row restoration but retains an explicit state-transition request. Explicit search, pointer input,
initial native Tab, another requested region, or leaving browsing supersedes an earlier request.
Actual input passed to a focused bookmark text field and IME composition start cancel both browse
and detail requests, so queued focus or SelectAll cannot overwrite that editor's newer ownership.
Raw repeated character keys await the produced character's existing repeat-guard decision;
mapped commands and pending-confirmation Enter do not surrender their focus request. A callback
may focus its control only while that request remains current.

## Keyboard help

`F1` opens one session-owned keyboard help (ADR-0076) under the same admission as the window
adjustment mode. It lists the bindings of the file list, window adjustment mode, Locations picker,
settings editor, bookmark manager, command palette and the help itself, generated from the canonical key map; aliases of one action
share a row, `gg` is shown before `G`, and the nine bookmark slots share one row. The panes stay
visible behind a transparent scrim and are frozen. While it is open the host's keyboard context is
`KeyboardHelp`, declared in the canonical table of `KeyboardIntentMapper`:

| Input | Intent |
|---|---|
| `j` or `Down` | scroll the help down by one row |
| `k` or `Up` | scroll the help up by one row |
| `PageDown` or `Ctrl+D` | scroll the help down by half its visible height |
| `PageUp` or `Ctrl+U` | scroll the help up by half its visible height |
| `Escape` or `F1` | close the help and return focus to the file list of the pane active at entry |

Letters are produced characters with Control and Alt absent (KBD-003). The raw virtual-key event that
precedes a produced character passes through; every other identified key, every declared key under an
undeclared modifier, and a repeated `Escape` or `F1` are consumed, so the frozen panes receive nothing
and a held key cannot close and reopen the help. Tapping the scrim closes it like `Escape`.

## Context precedence

### KBD-001 — Text entry owns printable keys

- Status: **active**
- Enforcement: mapper tests.

When focus is inside an address, rename, search, settings, or dialog text editor, printable keys and editing chords pass to that editor. Vim movement does not run. `Escape` exits or cancels the editor according to its explicit editing state.

### KBD-002 — Modal UI owns its declared keys

- Status: **active**
- Enforcement: mapper tests.

A modal confirmation, conflict resolver, or settings editor receives only its documented keys. Destructive confirmation cannot be bypassed by the underlying file-list key map. The permanent-deletion confirmation owns a new initial `Enter` press (confirm) and `Escape` (cancel); a repeated `Enter` from the physical press that opened the modal is consumed before native control invocation and emits no intent. Every other key passes through and the file list stays frozen. The directory-name entry opened by `F7` owns the same two keys; every other key reaches the name editor, the file list stays frozen, and the host attaches the editor text to the confirmation as one typed name submission that the session validates. The text-file name entry opened by `Ctrl+F7` is that same modal, with a localized editable `.txt` suggestion selected in full (ADR-0085); the submitted name is used unchanged and a held opening key does not reopen it. The rename name entry opened by `F2` is the same modal and owns the same two keys; it differs only in the frozen subject and in starting the editor with the focus item's current name. The settings editor owns the keys of its own `Settings` context (ADR-0077): `Escape` closes it, it saves each selection immediately, and it never rolls a saved or pending selection back when it closes.

### KBD-003 — Key mapping is layout-safe

- Status: **active**
- Enforcement: mapper tests.

Letter commands use the produced character with explicit modifier state; function and navigation keys use virtual keys. IME composition and dead-key input are never interpreted as commands.

### KBD-004 — Focus and selection are distinct

- Status: **active**
- Enforcement: reducer tests.

Ordinary movement changes the focus item and preserves explicit selection. The explicit Shift range intents move focus and replace selection with an inclusive interval through the same reducer and anchor (ADR-0093). File commands operate on selection when non-empty, otherwise on the focus item. Navigation clears selection only after a successful location change.

### KBD-005 — Every binding has one intent

- Status: **active**
- Enforcement: key-map uniqueness test.

No context may map one keystroke to multiple intents, and no view may add a private binding. All displayed shortcut hints are generated from the canonical key-map data: `KeyboardIntentMapper` declares every binding in one table, maps from that table, and publishes it per context through `KeyboardIntentMapper.BindingsFor`, from which `KeyHintPresenter` projects the ordered key hints a surface shows. The command palette, the window adjustment mode and the bookmark manager own dedicated tables of Presentation actions inside the same key map; the bookmark table lives in the internal `BookmarkManagerKeyMap`, which only the mapper consults and which is published only through `KeyboardIntentMapper.BookmarkManagerBindings` (ADR-0080). Hint wording, both the key cap and the intent, comes from localization resources.

The theme picker reuses the existing `CommandPalette` context and its sole action
table (ADR-0087, November23 revision). Settings' current-theme button and the
palette's searchable `:colorscheme` entry open the same settings-owned scope.
Up/Down move the candidate and preview only; Enter or a candidate click accepts
through the settings writer and closes. Escape/scrim cancel and restore the latest
accepted palette. Enter/Escape repeats are retained by the shared repeat guard
across owner changes, so a held key cannot accept again or close the parent.
Native Tab/Shift+Tab cycle inside the picker, including its Cancel button. On that
button Enter cancels. Text, editing shortcuts and IME remain native; composing
Enter/Escape do not reach the picker. The sole virtualized candidate list scrolls,
while search, accepted-name text and controls stay fixed. Candidate selection is
preview, with accepted state named separately. Zero results restore accepted
colors without saving. Progress renders retain query, rows, candidate and scroll.
Theme hints derive their actual keys from `CommandPaletteBindings`.

## Accessibility

Every Vim movement has a standard Windows keyboard alternative. Tab order, focus visuals, automation names, high-contrast resource use, and keyboard-only dialog completion are implementation requirements proven by mapper and presentation tests; their on-screen confirmation follows ADR-0054.

## Pointer selection and command-entry focus (ADR-0090)

Qualified plain row clicks replace explicit selection and set focus/anchor; Ctrl
click toggles one entry and sets focus/anchor. Shift replaces the inclusive visible
range and Ctrl+Shift adds it without duplicates. A missing anchor is established
from pre-gesture focus (or target) on the first range gesture and persists for later
ranges. Space sets that same anchor; movement preserves it; Escape/blank clearing
removes it. Sort retains it, visibility/refresh recover its owned visible identity,
and successful navigation clears it. Header activation preserves marks. ScrollBar/
Thumb and interactive descendants are not blank-list targets. Terminal read/launch
indications survive a pointer selection; Loading/Launching refuse it.

A first Tapped must actually change the Application snapshot captured immediately
inside admitted work before HandleAsync. A stale request returning a newer state
with the same focused row is not acceptance. DoubleTapped requires the accepted
first side/listing/entry, the current snapshot and visible entry, and consumes the
candidate once. Other intents/owners/work/listings invalidate it. No click timer,
framework selection owner or direct Shell route is added.

Unmodified initial F10 from ordinary pane input enters the Bookmarks/Settings/Help/Search
button group. CommandEntry context exists only while those native controls own
focus and loses precedence to every existing modal/editor/window scope. Native
Tab/Shift+Tab cycles the three buttons; when transfer-result evidence is visible,
the same native focus group includes its read-only viewport after Help and before
Bookmarks. Arrow/PageUp/PageDown/Home/End remain native scrolling there, and no file
command maps. Hidden details leave the original three-button cycle unchanged.
Enter/Space on a command button invokes its existing command.
File-list commands do not map there. F10/Escape returns to the active pane. The
canonical mapper supplies focus actions and hint declarations. Its existing repeat
guard holds F10/Escape and native Enter/Space across context changes, so a held key
cannot reenter, clear pane marks or immediately invoke a newly opened surface.
Queued/reactivation focus restoration rechecks context and leaves the group alone.
An admitted synchronous row/header/background click returns to its explicit pane
through the existing focus helper after rendering. The receipt requires the exact
before/request owner, a new target snapshot, the matching active side and available
input ownership; rejected or asynchronous Open results cannot request this return.
The host checks stopping before consulting native context and rechecks current
ownership before applying focus. Header and absent-content receipts preserve their
content/activity/model identities while replacing the snapshot wrapper.

Raw F10 retains explicit Shift distinction in every context: Shift+F10 opens context
under ADR-0091. Shift+F4 is distinguished in FileList for following preview.
ADR-0093 adds Shift distinction for Up/Down/PageUp/PageDown/Home/End
only in FileList, and for produced a/A/U+0001 only in FileList. Shift with Control/Alt
remains undeclared, so Ctrl+Shift+A cannot select all. Other contexts, virtual keys
and produced characters retain their Control/Alt mapping, including uppercase G,
layout-produced symbols, IME and dead-key exclusions.
This contract is under implementation; technical design acceptance does not claim
native event-order, physical-key or visible-layout acceptance.

## Context-menu input (ADR-0091)

Initial Shift+F10 or Apps from FileList preserves the active pane and marks, opening
item context when focus exists or folder context for an empty listed folder. Bare
F10 and file-list Tab retain command-entry/pane-switch semantics. Positionless native
ContextRequested events never reopen the context after this mapped key. Pointer
requests use exact rendered row/background/header ownership and invalidate double tap.

ContextMenu is a native-control input context over the existing command selection
owner. Up/Down and submenu Left/Right remain native. Enter/Space and Escape pass only
the initial event; the shared repeat guard consumes held repeats across submenu,
root, replacement owner and returned pane. The first submenu Escape collapses only
that submenu, and a fresh Escape dismisses root. No ordinary pane intent is mapped
while ContextMenu owns input, and no extra popup/root key registration exists.
Text/IME ownership and stopping keep precedence. Shift+F10/Apps captions are generated
from canonical declarations; Reveal has no invented shortcut and renders an empty cap.

Native Closed defers exact-owner cancellation until the current invocation turn ends.
Click/Invoke may consume that same owner first; genuinely late invocation is rejected.
Replacing, submitting, stopping or showing another surface detaches old callbacks;
a departing surface cannot take focus from the new owner. Actual event ordering,
physical modifiers/IME, layout/accessibility and visible acceptance retain distinct
proof requirements in ADR-0091 and the feature quality record.

The per-pane parent arrow uses the same qualified pane interaction and existing
NavigateParent route; Alt+Up, Backspace and h keep their existing keyboard meaning.
Parent clicks never seed a double-tap candidate or return the synchronous pointer
focus receipt after asynchronous navigation. The ordinary render/focus route applies.
The three command entries use vector icons with localized hover text, accessible
names and unchanged canonical shortcuts; F10/native Tab behavior is preserved.

## Visible selection controls (ADR-0093)

The new range and bulk bindings belong only to FileList. Text fields retain native
Ctrl+A and Shift editing. Ctrl+A uses produced a, Control-qualified A or U+0001;
raw virtual A and Multiply remain precursor events. Invert uses produced `*`, with
Control/Alt absent, and is consumed on repeat even without an earlier accepted
press. All and invert retain their accepted press across owner changes until a new
initial event for that key. Range keys repeat and always clamp; ordinary j/k/arrows
still cycle. Plain Home/End, Shift+j/k and Control+Shift navigation are unassigned.
A declared selection key cancels a pending gg prefix and is then processed normally.

Pointer and keyboard use the same owned SelectionAnchor. A missing anchor falls
back to focus before the range and is committed. Repeated ranges can grow, shrink
and cross it. Space and plain/Ctrl click establish it; movement and sort preserve it;
hiding removes invisible marks/anchors; refresh clears marks and rebinds only a
surviving anchor; successful navigation clears both. All, invert and palette clear
reset the anchor, preserve focus and affect only current visible entries in the
active pane. The passive pane and provider identity rules are unchanged.

SelectAll, InvertSelection and ClearSelection are palette-only commands. Clear
shares the idle Escape clearing transition; it never cancels work or a modal. Existing
read, launch, transient-scope, operation and shutdown admission applies to all nine
new intents. F1 reads the canonical bindings; no additional normal-footer hint is
introduced. No operation is queued behind another owner.

## Loaded name-filter input (ADR-0094)

Produced `/` opens the active pane's inline editor only in FileList. The header action
and palette OpenPaneFilter use the same scope; ClearPaneFilter uses the same reducer.
Ctrl+F remains unassigned. PaneFilter's only mapped exits are Enter and Escape. Enter
keeps the latest committed native text and returns to the list; editor Escape clears
the query and returns. Ordinary focus loss keeps committed text without taking focus
back. The repeat guard retains opener/exit presses across owner changes, so held Enter
cannot open a file and held Escape cannot clear a later list selection.

Native text owns Space, Ctrl+A, slash/star and navigation. Composition intermediates
never change the applied query, and IME Enter/Escape stay native. File-list Escape
first clears marks/anchor; a subsequent idle Escape clears the filter. Explicit
ClearSelection only clears marks. A pending chord, work, modal or another scope retains
its prior precedence. Both panes keep independent queries. No per-key enumeration,
recursive search, settings persistence or additional footer shortcut is introduced.
Localized inline key captions, palette labels and F1 read the canonical mapper/catalog.

## Bounded visible-item picker (ADR-0097 trial)

F3 uses the sole KeyboardIntentMapper to request the shared selection host. The
query and result list use its existing Up/Down, Enter and Escape actions. Tab,
modified editing keys and composition remain native; the read-only preview keeps
native scrolling/text selection/copy and owns Escape. Accepted one-shot presses
remain consumed across the return to the pane. Native IME/physical-key acceptance
is still separate from mapper/direct-control proof.

The source is the visible loaded list at open, including its existing filter,
hidden-item and incomplete-list restrictions. Cancel preserves pane state. Submit
drains preview work and revalidates the exact current candidate before the existing
open route. It adds no recursive traversal or content search.

The command-entry Search button opens a native source menu for visible items,
descendant names, bookmarks, recent locations and commands. F10 reaches that existing button group;
Tab and native activation reach Search. While its flyout is open, the existing
ContextMenu input context retains native arrows/activation/Escape instead of pane
commands. Inside the picker, Shift+Tab from the query reaches the source
button. Open its menu with Enter or Space, choose with arrows and Enter, or click
a source. Escape dismisses the menu first. A choice keeps the query text and
returns focus to it. A different source clears the old rows and preview.
Changing to descendant names is explicit and starts one bounded capture.
Bookmarks show categories,
history preserves repeated visits, and unavailable commands explain their refusal.
Non-file sources perform no content-preview read. All accepted actions use the
existing post-drain source validation and navigation/command dispatch.

## Explicit descendant source (ADR-0103, ADR-0115, ADR-0116 and ADR-0117)

Search menu → Search names in subfolders captures the active folder once.
The source caption identifies the root. Search supports fixed local NTFS
and running WSL distributions. At a drive or distribution root type a name
to begin. Clearing the query there stops the walk. Use Ctrl+G to open a
stopped distribution first. A distribution-wide search skips /mnt and the
virtual trees /proc, /sys, /dev and /run. WSL offers reveal without preview.
A separate wrapping instruction explains name-only search, the ignored
pane filter, selected-file preview and Enter's focus action. The query's
automation help uses that same instruction while that source is active.
Matches appear while the walk runs. Type to rerank without waiting for
completion. When the full prefix is no longer cached, the latest query
gets a follow-up pass. The picker shows up to 128 best matches at once.
A manually chosen item remains selected while it survives reranking in
that query. Skipped long paths or inaccessible subtrees are indicated as incomplete.
Enter is available on current results even during traversal and first
cancels and drains the active walk.
The detail is the relative path. Selecting a supported file previews text
or PNG while results arrive. Selecting a folder clears the preview. A
refused preview leaves navigation available. Enter rechecks root and target,
then reveals the matching row in its containing folder through pane navigation, clearing the
name filter on successful reveal. A second identity check after reading the folder
prevents a detected same-name replacement from taking focus. A refusal retains
the prior pane, filter and history. Enter never launches the file. Escape
retires the source. While Enter is pending, the picker reports preparation
to reveal the item. Escape publishes cancellation through the existing
interrupt before the delayed validation returns. A late positive answer
cannot revive the action. F3 continues to select the visible list.

## Registered apps and Commander hotkey (ADR-0112 and ADR-0113)

Open Settings with `Ctrl+,` and select **App launcher**. The list shows saved
keys and executables. Select a row to edit it or confirm its removal. Choose
**Add app** to open a separate registration form.

- Drop one local executable or a shortcut without arguments onto the drop area.
  If Windows cannot supply the item, paste its full path in the path field.
- For a packaged desktop app such as NeNe Nib, choose **Choose a Store app**.
  A pasted installation folder also works when it identifies one supported
  desktop executable. Registration stores its current executable path. If an
  update moves it, edit the saved path or remove the old entry and select it again.
- Check the suggested shortcut or select the app shortcut field and press a
  combination such as `Ctrl+Alt+N`. The Commander hotkey must be different.
  Review the path and press **Save**.
  A failed write keeps the previous list and leaves the current input available.
  Neither dropping an item nor saving the settings starts an application.

Close the dialog and return to a file list to invoke an app. Reuse is enabled
by default. To capture placement, start the countdown, switch to the matching
window within three seconds and review the measurements. Choose when to apply
them and save. The Commander hotkey can also be used from another application
to switch to Commander and back.

## Explicit ordinary-pane preview (ADR-0097 trial)

Shift+F4 from FileList toggles following in the same dock. The list keeps focus.
Moving the cursor or switching sides replaces the target after the pane settles.
The dock clears while there is no eligible target. It never follows into another
input owner. Closing it, opening F3 or switching to plain F4 turns following off.
Holding the shortcut cannot toggle it again. This choice lasts only in this window.

F4 from FileList opens a read-only dock for the exact focused visible entry. It does
not use all marked files and never follows a later focus automatically. The existing
content lane, text/PNG policy, native preview controls and image renderer are shared
with F3. A fresh request captures a fresh receipt; held F4 is consumed across contexts.
Ctrl+F4 keeps extension sorting; F4 in native text editors remains undeclared.

The dock starts with its close button focused while content may still be loading.
Native Tab cycles the dock controls and reaches read-only text selection/copy/scroll.
Native close/cancel Enter and Space presses retain the existing one-shot guard across
return to a pane, so holding activation cannot open a file or change its selection.
Escape within preview focus or its close button retires only that exact receipt,
returns to its owning pane and leaves marks unchanged. File-list Escape retains the
normal command precedence. Pane snapshots, active-side changes or another input owner
invalidate the dock. F3 replaces it through the shared content owner. Retired callbacks
cannot dismiss a newer receipt or detach its image. Closing never claims held native
work has completed; the existing work owner still drains it at effect/stop boundaries.

## Launcher inside Settings (ADR-0112 and ADR-0113)

The launcher owns input above Settings. KeyboardIntentMapper reuses
Settings movement and activation. Pane shortcuts and clipboard commands
cannot run through the dialog. With no registrations, focus starts on Add app.

- j/k or Down/Up move between controls. Inside the list they select rows
  and stop at the first or last row. Enter, Space or a click edits the row.
- h/l or Left/Right move between controls, treating the whole list as one
  stop. Re-entering the list restores the selected row. Only Tab and
  Shift+Tab cycle. The footer names the next Tab destination using the same
  order as movement. Its tooltip and accessible help include the reverse target.
- Enter or Space activates a control. On a path, monitor or coordinate,
  enter text with Enter, Space or a click. While editing, text and arrows
  belong to the field. Enter or Escape ends input in place. Tab ends input
  and moves. Active IME composition and open pickers keep native input.
- Focus a shortcut field and press the modified chord to record it.
  Unmodified movement stays available. Enter advances to the next control.

Add and Edit own one registration. Enter a target or choose a Store app. Dropping one supported item on
the list opens a draft. Expand placement to capture or enter bounds. The
Commander hotkey has its own editor and can be cleared independently.
Only explicit registration, save or confirmed removal changes the catalog.

Escape dismisses a picker or confirmation first. Leaving a changed draft
asks before discarding it. Cancellation keeps the draft. Closing the list
returns to the launcher button in Settings. A held Escape must never dismiss
a second level. A successful edit focuses that row. Removal focuses its
successor, the preceding row at the end, or Add app when the list is empty.
