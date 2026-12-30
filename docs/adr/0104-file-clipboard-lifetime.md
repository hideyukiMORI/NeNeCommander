# ADR-0104: Bind file clipboard offers to the existing transfer lifetime

Status: accepted by hide on 2026-12-12

Date: 2026-12-12

[ADR-0107](0107-session-local-cut.md) narrows the initial Store scope
to session-local Cut and bidirectional Explorer Copy. External Cut and
its full interoperability proof remain follow-up work.
[ADR-0108](0108-explorer-volume-proof.md) supersedes the combined
cross-volume Explorer prerequisite for the initial release. It retains the
separate live Explorer and distinct-volume checks and boundary review.

Issue [#561](https://github.com/hideyukiMORI/NeNeCommander/issues/561), Draft [#633](https://github.com/hideyukiMORI/NeNeCommander/pull/633).
Acceptance covers the architecture and implementation. Keep shortcuts and native
activation disabled until isolated Explorer interoperability and lifetime proof pass.
This decision grants no permission to use a shared desktop or clipboard.

## Context

File-list Copy and Cut publish names to another application. Paste acquires
a potentially slow foreign object before it knows the operation kind. F5/F6
already know their sources and passive destination when admitted. A clipboard
offer can be replaced while an operation, conflict or callback is pending.

A path names an entry without proving that the same object still exists.
The gateway alone verifies transfers and controls removal. An external request,
notification or successful return from a clipboard API grants no file authority.
See the [boundary investigation](../design/2026-11-30-file-clipboard-contract.md)
and [evidence](../quality/2026-11-30-file-clipboard.md).

## Decision

Use one application clipboard port with a Windows OLE adapter. It publishes
one immutable offer or acquires one exact object with an owned lifetime. It can
report the outcome to that retained object and release it. The port exposes no
COM handles and has no provider, deletion or pane commands.

### Selection and destination

KeyboardIntentMapper admits Ctrl+C, Ctrl+X and Ctrl+V in the file list only.
CommanderSession retains input precedence. Editors, IME composition and modal
surfaces keep their existing behavior. No shortcut is consumed before admission.

Use DualPaneSession.SelectSources once for Copy or Cut. Keep the ordered visible
selection or focus fallback and its original side. Reject the entire publication
on any malformed, duplicate, root or oversized entry. A cut indication belongs
only to its publication. Cancellation or replacement retires that indication
without file effects. Foreign callbacks cannot clear a newer indication.

Paste freezes the active listed pane and exact destination before acquisition.
An empty active folder suffices. The passive pane may be absent. F5/F6 retain
their passive destination. Check the captured pane and destination again before
dispatch, including replacement by a fresh listing of the same path.

### One operation owner

| Phase | Owner and transition |
| --- | --- |
| Acquire or publish | DualPaneSession synchronously installs one operation identity and cancellation source before calling the port. Freeze competing work. Escape targets that identity. |
| Acquisition returns | Dispose a late, cancelled, stopped or superseded result without dispatch. Only the owning attempt with a matching destination may submit its validated CopyRequest or MoveRequest to FileOperationGateway. |
| Conflict | Retain the same acquired object across the exact OperationAwaitingConflict continuation. Resolve through the existing gateway. Never reacquire or reparse a replacement offer. |
| Terminal outcome | Preserve effects, skipped items and receipts. Refresh through the existing operation path. Cancellation before notification prevents that phase. |
| Advisory | Claim the attempt once before calling foreign code. Keep transfer success separate from notification refusal or uncertainty. Never retry an indeterminate call or compensate with deletion. |
| Release | Drain native work, release media and the retained object on their owning apartment, and retire only the matching operation. |

A destination match cannot prove operation ownership. A stale result remains stale
even if the user switches back to the original side. No second operation queue,
transfer implementation or shutdown coordinator is introduced.

### Offer and notification boundaries

Bound the native allocation before copying. Admit a Unicode CF_HDROP list of
at most 1 MiB, 4096 entries and 32767 UTF-16 units per path. Preserve code units.
Validate every path through the domain parser and existing provider-aware
comparer. No virtual files or text conversion. The logical Preferred DropEffect
is one little-endian DWORD. Under [ADR-0105](0105-explorer-copy-preference.md), absence,
1 and 5 mean Copy. Only 2 means Move. Reject unreadable values and all other
combinations. Provider policy remains unchanged.

Require the owning request's final success without skips. Copy can finish an
empty directory merge without root effects. CopyTargetCreated can remain after
verification. Move requires one AtomicallyMoved or SourceDeleted per original
root, with no partial removal, duplicate or foreign terminal. Retain the
[overwrite](0095-qualified-transfer-replacement.md) and
[directory merge](0096-qualified-directory-merge.md) decisions.

For isolated proof only, evaluate PerformedDropEffect=Copy for Copy. Evaluate
PerformedDropEffect=None followed by PasteSucceeded=Move only after the first
call succeeds for a fully target-owned Move. Never send PerformedDropEffect=Move.
Block activation if another consumer or a recreated source can cause loss.

### Native lifetime and close

Infrastructure owns one pumping STA for clipboard objects. Serve only captured
data. A callback cannot wait on UI work, enter file operations or consult a
newer clipboard. Each successful GetData result follows its own release owner.
For SetData, transfer ownership only on success with release requested. Keep
each medium independent, including on refusal and reentrancy.

Follow [ADR-0071](0071-drain-before-normal-window-close.md). Close admission,
cancel owned attempts and keep the window and apartment alive until admitted
work and late media drain. A foreign call can delay ordinary close.

**Unresolved acceptance condition.** Prove both post-exit availability of our
own publication and preservation of a newer foreign offer. A separate owner
check followed by flush cannot establish this invariant. Do not clear, restore
or unconditionally flush the clipboard. The shutdown sequence remains undecided
until an isolated replacement-race test demonstrates both properties.

## Rejected alternatives

- The short-lived Shell scheduler cannot retain a live publication across calls.
- UI-thread acquisition would couple foreign stalls to the input dispatcher.
- A parallel raw Win32 or WinRT path would duplicate lifecycle and notification
  policy without resolving the replacement race.
- Treating a cut or a completion callback as deletion permission would bypass
  verification and selective removal.

## Consequences

A hung foreign call can hold shutdown open. Failure to obtain a complete offer
prevents transfer. A rejected notification can leave the source application
showing stale information. Report that separately without repeating file work.

## Migration and removal

There is no existing file clipboard command to migrate. Keep keyboard activation,
composition, localization and design handoff together after the isolated checks. Reuse
the pure capture, codec and completion checks in the draft. Remove temporary
diagnostic substitutes once the adapter tests cover their observations.

## Executable proof

- Reuse FileClipboardOfferTests, FilePasteDestinationTests, WindowsFileDropTests,
  FilePasteCompletionTests and FilePasteGatewayTests for unchanged inputs.
- Before activation exercise session admission, stale return after reactivation,
  Escape, close, repeated conflict, duplicate callback and notification failure.
  Prove editor and IME pass-through and unchanged F5/F6 destinations.
- In isolated Windows exercise reentrant and failed COM calls, custom release
  ownership, replacement during shutdown, post-exit persistence, competing
  consumers and recreated paths. Run Explorer Copy and Cut both ways with
  same-volume, cross-volume, conflict, skip, cancellation and disappearance.
- Apply ADR-0061 and ADR-0099 to implementation, including security review of
  the new native boundary. This decision changes no gate or conformance rule.
  Review text, local links and diff only for this document change.
