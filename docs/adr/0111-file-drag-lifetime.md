# ADR-0111: Bind each file drag to one transfer

Status: accepted by hide on 2027-01-01 for the scope below

Date: 2027-01-01

## Context

[#532](https://github.com/hideyukiMORI/NeNeCommander/issues/532) covers pane,
folder, other Commander window, Explorer and Desktop targets. A pointer can
leave a window, cross processes and return. Clipboard sequence ownership
under [ADR-0107](0107-session-local-cut.md) cannot establish a drag's origin.

## Decision

One drag lifetime owns a frozen ordered selection. Dragging an unselected row
first selects that row alone. Starting on a selected row preserves the visible
batch. An empty pane area accepts its displayed directory. A folder row accepts
only that folder. Show the action and destination before release. A file row,
parent shortcut, modal owner or busy session cannot accept a drop.

Use a live, single-use session reference for an internal drag. A public format
or matching path never proves that reference. Bind target pane, generation,
directory and optional child identity at hover. Recheck both ends on release,
including policy, conflicts with ongoing work, source changes, duplicate
targets, same entry and recursive containment. Never retarget a stale row.
Clear hover on leave. Retire the offer on cancellation, completion or shutdown.

| Route | No modifier | Ctrl | Shift |
|---|---|---|---|
| Same owner, verified same volume | Move | Copy | Move |
| Same owner, different volumes | Copy | Copy | Move when supported |
| Across owners or applications, including Desktop | Copy | Copy | Refuse pending external Move proof |

Reject mixed modifiers, unsupported effects and ambiguous volume facts for
implicit Move. Advertise only proven effects. Explicit Move cannot become Copy.
Delivery is staged. Bidirectional external Move stays open.

An incoming native offer can supply only a bounded complete local path batch.
Reuse the Windows file-drop parser and release all borrowed data within the
native lifetime. Refuse virtual files, links, malformed data and unsupported
providers as a batch. No filesystem effects on hover. At drop, enter the same
session admission and FileOperationGateway as F5/F6, preserving confirmation,
cancellation, partial effects and progress. Never acknowledge a successful
transfer on queue admission. Outgoing Copy delegates the destination to the
receiving application. A returned effect never authorizes source deletion.

## Rejected alternatives

Clipboard publication would disturb a pending Cut. UI file APIs bypass transfer
verification. A path-only external Move cannot bind deletion to the original
identity. It needs a distinct accepted source/destination completion contract.

## Consequences

Separate processes count as external even when both windows show Commander.
A slow receiver can outlive the gesture. Keep native ownership in Windows
infrastructure and release the drag independently of an admitted operation.

## Migration and removal

Connect one input adapter and the existing session transfer entry together.
Preserve F5/F6 and clipboard formats. No fallback transport. Remove the
adapter and its event subscriptions together if the trial is withdrawn.

## Executable proof

No checker changes. Under ADR-0061/0099, extend pointer-selection, admission,
WindowsFileDropTests and transfer threat cases for the matrix, forged origins,
target replacement, cancellation, re-entry and false acknowledgements.
Use owned files for pane, folder, second-process, Explorer and Desktop trials
in both directions. Prove rejected Move leaves both sides untouched.
