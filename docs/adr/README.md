# Architecture Decision Records

Status: normative

- [ADR-0079: Publish the first Preview before the screen confirmation](0079-first-preview-before-screen-confirmation.md)

- [ADR-0066: Reuse the WSL transfer for different distributions](0066-wsl-cross-distribution-transfer.md)

- [ADR-0063: Recycle Windows entries through the existing deletion gateway](0063-windows-recycle-boundary.md)

ADRs record a durable choice where more than one plausible mechanism exists. Accepted ADRs are constitutional input; they do not override a later contradictory ADR unless that ADR explicitly supersedes them.

States are `proposed`, `accepted`, `superseded`, or `rejected`. An accepted ADR contains context, the single chosen mechanism, alternatives rejected, consequences, migration/removal work, and executable proof. Copy `0000-template.md` and allocate the next number.

An ADR is required for project-graph changes, a new dependency, a canonical-mechanism change, a provider-policy change, a protected API exception, a coverage exclusion, or a gate change. An ADR cannot authorize suppressions, silent destructive behavior, or bypassing the verification required for the selected change impact (ADR-0061).

## Reserved identifiers

- **ADR-0096** is allocated to the locally saved Issue #560 directory-merge decision (83eaaab), pending publication/integration. Do not reuse this number.

- **ADR-0080** is reserved for the bookmark manager decision in [PR402](https://github.com/hideyukiMORI/NeNeCommander/pull/402), corrected by Issue #445 / PR446. Its [accepted feature decision](https://github.com/hideyukiMORI/NeNeCommander/blob/8c1c551c8c3083fbc0267216c19390a27ba8f5bb/docs/adr/0080-bookmark-manager-keyboard.md) retains the 2026-11-16 acceptance date; the feature still awaits hide's screen confirmation before main integration. Do not allocate this number to another decision. Move this entry into the ordinary accepted list when PR402 is integrated.

Number allocation includes these reservations as well as the records already in this directory.

## Proposed decisions

- [ADR-0098: Return one terminal drain state and keep run completion local](0098-terminal-drain-state-and-run-ownership.md) — proposed; lifecycle comparison only, no product adoption.

- [ADR-0097: Bound picker generations and share selection and preview ownership](0097-bounded-search-selection-and-preview.md) — proposed; no production activation or design acceptance.

- [ADR-0091: Share command selection between the palette and context menu](0091-context-menu-through-command-selection.md)

- [ADR-0090: Qualify pointer pane interaction through the existing owners](0090-pointer-pane-interaction.md)

- [ADR-0087: Extend the existing closed color-scheme catalog](0087-closed-theme-catalog.md).

## Accepted decisions

- [ADR-0096: Merge confirmed directory contents through the existing transfer gateway](0096-qualified-directory-merge.md)

- [ADR-0090: Qualify pointer pane interaction through the existing owners](0090-pointer-pane-interaction.md)

- [ADR-0088: Apply interface language through one live window resource context](0088-live-interface-language.md)
- [ADR-0085: Create one empty text file through the existing mutation gateway](0085-create-empty-text-file.md)
- [ADR-0084: Open the active location in the opposite pane through existing navigation](0084-open-current-location-in-other-pane.md)

- [ADR-0083: Request deletion capability only for ordinary deletion](0083-operation-specific-inspection.md)

- [ADR-0082: Wrap the footer and persist its normal key-hint visibility](0082-footer-key-hint-visibility.md)

- [ADR-0081: Check literal localization keys against shipped catalogs](0081-check-literal-localization-keys.md)

- [ADR-0080: Show the bookmark manager on the scrim and drive it with the pane movement keys](0080-bookmark-manager-keyboard.md)

- [ADR-0078: Remove the system title bar and draw one caption bar](0078-frameless-window-caption-bar.md)

- [ADR-0077: Move through the settings editor with the pane movement keys](0077-settings-editor-keyboard.md)

- [ADR-0076: Show the canonical key map in a session-owned help surface](0076-keyboard-help-surface.md)

- [ADR-0075: Define CS-013 metrics through one standalone SDK-based checker](0075-standalone-cs013-measurement.md)

- [ADR-0074: Compare visible entry names in natural numeric order](0074-natural-name-ordering.md)

- [ADR-0073: Close concrete record cases with inaccessible abstract members](0073-close-record-cases-with-inaccessible-abstract-members.md)

- [ADR-0072: Keep mapped network drives outside local mutation admission](0072-mapped-network-drive-boundary.md)

- [ADR-0071: Drain owned work before normal window close](0071-drain-before-normal-window-close.md)

- [ADR-0070: Allocate one settings temporary candidate per write attempt](0070-attempt-scoped-settings-temporary-files.md)

- [ADR-0069: Carry verified descendant evidence to composite-move source deletion](0069-verified-move-source-deletion.md)

- [ADR-0068: Open existing interaction scopes from the command palette](0068-palette-scope-entry-commands.md)

- [ADR-0067: Persist each pane's accepted sort order through settings](0067-persist-pane-sort-order.md)

- [ADR-0065: Open UNC files through the existing Windows Shell handoff](0065-unc-file-shell-handoff.md)

- [ADR-0064: Open WSL files through the existing Windows Shell handoff](0064-wsl-file-shell-handoff.md)

- [ADR-0062: Copy and move WSL trees into Windows without changing names](0062-wsl-to-windows-transfer.md)
- [ADR-0061: Run only the verification justified by the change](0061-impact-scoped-verification.md)
- [ADR-0060: Address WSL entries through extended-length Win32 paths](0060-wsl-extended-length-win32-paths.md)
- [ADR-0059: Copy and move from Windows local to a WSL distribution through the routed transfer path](0059-windows-to-wsl-copy.md)
- [ADR-0058: Abandon a loading pane read from the keyboard](0058-abandon-loading-pane-read.md)
- [ADR-0057: Read UNC share directories through the shared enumeration operation](0057-unc-directory-read-provider.md)
- [ADR-0056: Carry provider entry metadata and sort by size and modification time](0056-entry-metadata-sort-keys.md)
- [ADR-0055: Discover drives and WSL roots through one session-owned Locations picker](0055-locations-picker.md)
- [ADR-0054: Right-size the Windows UI release confirmation](0054-right-size-ui-release-confirmation.md)
- [ADR-0053: Sort each pane through one ordering projection](0053-pane-sort-order.md)
- [ADR-0052: Record Windows UI release evidence through one admitted-input harness](0052-ui-release-evidence-harness.md)
- [ADR-0050: Adjust the window through one session-owned adjustment mode](0050-window-adjustment-mode.md)
- [ADR-0051: Split transient scopes out of `CommanderSession` into scope owners](0051-commander-session-scope-owners.md)
- [ADR-0049: Identify Windows-side WSL entries through one provider-scoped 9P identity](0049-wsl-9p-entry-identity.md)
- [ADR-0048: Execute the mutation tier through an isolating VSTest host](0048-mutation-tier-test-execution.md)
- [ADR-0047: Search and dispatch existing commands through one session-owned palette](0047-search-and-dispatch-existing-commands.md)
- [ADR-0046: Launch Windows local files through the Shell association](0046-launch-windows-local-files-through-shell-association.md)
- [ADR-0045: Retain bounded location history in each pane state](0045-bounded-pane-location-history.md)
- [ADR-0044: Route address input through the existing pane navigation path](0044-address-input-through-pane-navigation.md)
- [ADR-0043: Own live WSL proof through one dedicated test root](0043-own-live-wsl-test-root.md)
- [ADR-0042: Bound both raw and canonical filesystem path text](0042-bound-raw-and-canonical-path-length.md)
- [ADR-0041: Manage categorized bookmarks through settings and the canonical navigation route](0041-category-bookmarks-through-settings-and-navigation.md)
- [ADR-0037: Copy and composite-move within one WSL distribution](0037-wsl-same-distribution-transfer.md)
- [ADR-0039: Resolve transfer conflicts through the existing operation gateway](0039-single-transfer-conflict-resolver.md)
- [ADR-0036: Route WSL same-distribution mutations through the canonical gateway](0036-wsl-same-distribution-mutations.md)
- [ADR-0038: Close known ambient clock import escape routes in CS-010](0038-cs010-ambient-clock-imports.md)
- [ADR-0035: Route WSL directory reads through the canonical query port](0035-wsl-directory-read-provider.md)
- [ADR-0034: Discover WSL distributions through one bounded process boundary](0034-wsl-distribution-catalog.md)
- [ADR-0033: Strengthen Windows local identity with Win32 file identifiers](0033-win32-file-identifier-identity.md)
- [ADR-0032: Use mounted-volume identity for Windows local atomic move](0032-windows-local-atomic-move.md)
- [ADR-0031: Exclude only generated obj trees from CodeQL](0031-exclude-generated-obj-from-codeql.md)
- [ADR-0030: Own framework asynchronous work through one lifecycle mechanism](0030-own-framework-async-work.md)
- [ADR-0029: Report a copy target created before provider failure](0029-report-partial-copy-target.md)
- [ADR-0028: Reuse pane rows through incremental projection](0028-incremental-pane-projection.md)
- [ADR-0027: Schedule synchronous Windows local I/O through one execution boundary](0027-schedule-windows-local-io.md)
- [ADR-0026: Prune generated directories before proof-tree traversal](0026-prune-generated-proof-inputs.md)
- [ADR-0025: Run the full gate at merge readiness](0025-merge-time-full-gate.md) (0024 is reserved by the in-progress hidden-visibility branch.)

- [ADR-0001: Strictness is mechanically enforced](0001-strictness-is-mechanically-enforced.md)
- [ADR-0002: Use .NET 10, C# 14, and WinUI 3](0002-dotnet-10-csharp-14-winui-3.md)
- [ADR-0003: Use CommunityToolkit.Mvvm generators](0003-communitytoolkit-mvvm-generators.md)
- [ADR-0004: Model WSL as a provider boundary](0004-wsl-provider-boundary.md)
- [ADR-0005: Use the five-project layered graph](0005-layered-project-graph.md)
- [ADR-0006: Use MSTest on Microsoft.Testing.Platform](0006-microsoft-testing-platform.md)
- [ADR-0007: Use the NENE2 Issue-driven public repository lifecycle](0007-issue-driven-public-repository.md)
- [ADR-0008: Isolate the framework UI coverage boundary](0008-framework-ui-coverage-boundary.md)
- [ADR-0009: Restore dependencies under the build configuration](0009-release-configuration-restore.md)
- [ADR-0010: Read directories through one provider-neutral query port](0010-directory-read-port.md)
- [ADR-0011: Windows integration tests own an isolated temporary root](0011-windows-integration-test-root.md)
- [ADR-0012: Coordinate pane navigation through one session](0012-pane-session-navigation.md)
- [ADR-0013: Coordinate both panes and the active side through one dual-pane session](0013-dual-pane-activation.md)
- [ADR-0014: Implement the Windows local file-operation adapter with metadata identity](0014-windows-local-file-operation-adapter.md)
- [ADR-0015: Start file operations from the dual-pane session](0015-move-through-dual-pane-session.md)
- [ADR-0016: Resolve permanent-deletion confirmation as a modal operation state](0016-confirmed-permanent-deletion.md)
- [ADR-0017: Copy through the shared transfer path](0017-copy-through-shared-transfer-path.md)
- [ADR-0018: Cancel a running file operation from the dual-pane session](0018-cancel-running-operation.md)
- [ADR-0019: Report operation progress through the session to the host](0019-operation-progress-through-session.md)
- [ADR-0020: Create a directory through a session-owned name entry](0020-create-directory-through-name-entry.md)
- [ADR-0021: Rename the focus item through the shared name entry](0021-rename-through-name-entry.md)
- [ADR-0022: Select the color scheme through the settings document](0022-color-scheme-through-settings.md)
- [ADR-0023: Render the shell as the approved Direction C layout](0023-direction-c-shell-layout.md)
- [ADR-0024: Decide the visible set of a pane from the persisted hidden-item visibility](0024-hidden-item-visibility.md)
- [ADR-0040: Persist complete settings through one session-owned editor](0040-atomic-settings-write-and-session-editor.md)
- [ADR-0086: Select the next-launch interface language through existing settings](0086-next-launch-interface-language.md)

- [ADR-0089: Persist normal window placement and correct off-screen restoration](0089-persist-window-placement.md)

- [ADR-0092: Transfer the normal window through the existing adjustment route](0092-display-transfer-through-window-adjustment.md)
- [ADR-0093: Extend visible selection through the existing pane reducer](0093-visible-selection-controls.md)

- [ADR-0094: Filter loaded pane names through the existing visible-state owner](0094-pane-name-filter.md)

- [ADR-0095: Overwrite confirmed file contents through the existing transfer gateway](0095-qualified-transfer-replacement.md) — file-overwrite implementation integrated by PR #591 and shipped in Preview beta.6; directory merge is specified separately in ADR-0096.
- [ADR-0098: Return one terminal drain state and keep run completion local](0098-terminal-drain-state-and-run-ownership.md)
