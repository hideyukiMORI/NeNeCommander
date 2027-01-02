# NeNe Commander

A keyboard-first, dual-pane file manager for **Windows 11 x64**. Keep the source folder
and destination side by side, find a file by name, and preview it before you copy or move it.

**[Get NeNe Commander free from Microsoft Store](https://apps.microsoft.com/detail/9NVCD1269MQR)** · [Version 1.1.0 source](https://github.com/hideyukiMORI/NeNeCommander/tree/c2b4ab53991fb288eae4128061415613f18d78ec) · [Privacy](PRIVACY.md) · [Report an issue](https://github.com/hideyukiMORI/NeNeCommander/issues)

The interface is available in English, Japanese and Simplified Chinese. Use the Store
to update a Store installation. The [older GitHub Preview](https://github.com/hideyukiMORI/NeNeCommander/releases/tag/v0.1.0-beta.6)
is a standalone ZIP with a different feature set. The GitHub source archives contain source code.

## First five minutes

Press `Ctrl+L` and start typing a folder path. Use `Tab` to complete a suggestion and
`Enter` to open the folder. Back in the list, press `Tab` to switch panes and open
the destination.
Return to the source, select a file and press `F5` to copy it to the other pane.
If a name already exists, review the conflict before proceeding.

| In the file list | Action |
| --- | --- |
| Arrow keys or `h` `j` `k` `l` | Navigate the active pane |
| `Ctrl+G` / `Ctrl+B` | Choose a drive or WSL root / open bookmarks |
| `/` | Filter the loaded names in this folder |
| `F3` | Search the visible list and preview the highlighted result |
| `F4` | Preview the focused text file or PNG. Press `Esc` to return |
| `Shift+F4` | Toggle a preview that follows the focused row as you move |
| `Ctrl+Left` / `Ctrl+Right` | Resize the panes. Press `Ctrl+Home` to restore equal widths |
| `Ctrl+A` / `*` | Select all visible entries / invert selection |
| `F5` / `F6` | Copy / move to the other pane |
| `F2` / `F7` / `F8` | Rename / create a folder / delete with confirmation |
| `Ctrl+P` / `F1` | Open the command palette / see all shortcuts |
| `Ctrl+W` / `Ctrl+,` | Adjust the window / change settings, language or theme |

For a folder on a supported fixed local NTFS drive, choose **Search names in subfolders**
from the Search menu. Enter opens the parent folder and selects the result. This search
does not read file contents or open the file.

## Working with File Explorer

- Use `Ctrl+C` and `Ctrl+V` to copy in either direction. Keep the source application open
  until the copy finishes. If the clipboard is unavailable, check its contents before retrying.
- `Ctrl+X` gives you one paste attempt in the same Commander session. After cancellation
  or a partial move, check both folders before cutting again. External Cut is unsupported.
- Drag local files to or from Explorer to copy them. Within one Commander window,
  a drop can copy or move files. Check the action and destination before releasing the mouse.
- Eligible local NTFS destinations support file overwrite and folder merge. Read the
  [file operation and recovery guide](docs/release/README.txt) before overwriting files.

## Storage support

Windows local paths support navigation, file operations and opening files with their
associated applications. UNC shares and mapped network drives are read-only in Commander.
WSL features require a registered distribution and support transfers between Windows
and WSL and between distributions. See the [filesystem boundaries](docs/FILESYSTEM_BOUNDARIES.md)
for provider-specific limits and the [project state](docs/PROJECT_STATE.md) for release notes and remaining work.

## For contributors

NeNe Commander uses C#, .NET 10 and WinUI 3. Start with [AGENTS.md](AGENTS.md) and the
[publishing procedure](docs/release/PUBLISHING.md) for build and distribution requirements.

## Repository layout

- `src/` holds the five projects in dependency order: `Domain`, `Application`, `Infrastructure.Windows`, `Presentation.WinUI`, and the `App` host. Direction and ownership are law in the [architecture constitution](docs/ARCHITECTURE_CONSTITUTION.md) and the [project layout](docs/PROJECT_LAYOUT.md).
- `tests/` mirrors each project and adds `Architecture.Tests`; behavioral, adversarial, coverage, and mutation proof are required by the [test strategy](docs/TEST_STRATEGY.md).
- `eng/` is the executable gate: `check.ps1`, conformance and security proof, coverage measurement, optional deep review, the live WSL tier, and the UI evidence harness.
- `docs/` holds the normative documents, [architecture decision records](docs/adr/README.md), [waivers](docs/waivers/README.md), design handoffs, daily reports, and session handoffs.

## Start here

- Contributors and coding agents: [AGENTS.md](AGENTS.md), the mandatory entry point and reading order
- Tool compatibility entries: [AGENT.md](AGENT.md), [CLAUDE.md](CLAUDE.md), and [.github/copilot-instructions.md](.github/copilot-instructions.md)
- Product and engineering charter: [docs/PROJECT_CHARTER.md](docs/PROJECT_CHARTER.md)
- Current truth: [docs/PROJECT_STATE.md](docs/PROJECT_STATE.md)
- Execution paths and keys: [docs/COMMAND_MODEL.md](docs/COMMAND_MODEL.md) and [docs/KEYBOARD_MODEL.md](docs/KEYBOARD_MODEL.md)
- Filesystem safety across Windows, UNC, and WSL: [docs/FILESYSTEM_BOUNDARIES.md](docs/FILESYSTEM_BOUNDARIES.md)
- Test and security law: [docs/TEST_STRATEGY.md](docs/TEST_STRATEGY.md) and [docs/SECURITY_MODEL.md](docs/SECURITY_MODEL.md)
- Git and pull-request conventions: [docs/COMMIT_CONVENTIONS.md](docs/COMMIT_CONVENTIONS.md)

## Verification

- One-time clone setup: `pwsh -NoProfile -File ./eng/bootstrap.ps1` verifies the pinned SDK and enables the repository-owned Git hooks.
- Documentation/comment-only changes: review text/links/diff; no automatic CI or product tests. Local commit checks remain.
- Ordinary implementation: affected build/behavior and boundary tests, plus local `pwsh -NoProfile -File ./eng/check.ps1 -Mode Commit`.
- Substantial/shared changes: request `gh workflow run quality.yml --ref <candidate-branch>` when focused proof cannot establish the wider impact. It executes the full `pwsh -NoProfile -File ./eng/check.ps1`.
- Deep Review, CodeQL and separate audit reports are optional under [ADR-0110](docs/adr/0110-optional-review-evidence.md). Deep Review already runs the full gate. Reuse applicable evidence for unchanged inputs.
- Live WSL tier: `pwsh -NoProfile -File ./eng/run-live-wsl-tests.ps1` with `NENE_COMMANDER_WSL_TEST_ROOT` pointing at an empty, dedicated directory inside a distribution; it is opt-in and owns all fixtures in that root and a separate Windows temporary root. Use an explicit `-Case` array of declared method names for affected cells only; the log and result must pass every selected cell. Omit `-Case` for the complete tier.
- Windows UI release evidence: `eng/ui-evidence/Invoke-UiEvidence.ps1`, used for the hand-run confirmation of ADR-0054.
- Live Windows recycle tier: `pwsh -NoProfile -File ./eng/run-live-recycle-tests.ps1 -Root D:/NeNeCommander/outputs/<task>/tmp`, using an existing dedicated non-link directory. It recycles and restores only owned fixtures through their exact callback receipts, checks the permanent-delete veto, and never enumerates or purges the user's recycle bin. An optional `-Case` array selects affected declared cells; omitted means all three.

Technical documentation, identifiers, and comments are written in English. Commits use English Conventional Commit keywords with Japanese descriptions. User-facing text is stored in resources so localization remains possible.
