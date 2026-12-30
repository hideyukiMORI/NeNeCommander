# ADR-0108: Separate Explorer interoperability from volume transfer proof

Status: accepted by hide on 2026-12-29 for the initial Store release

Date: 2026-12-29

## Context

[ADR-0104](0104-file-clipboard-lifetime.md) requires a live Explorer
exchange between volumes before file clipboard activation. The dedicated
desktop has one fixed NTFS volume. The two-volume system is shared and its
interactive clipboard is out of scope. [ADR-0107](0107-session-local-cut.md)
limits Cut to a single originating session.

## Decision

For the initial Store release only, replace the single combined
Explorer cross-volume prerequisite for connecting the Draft host with two
required observations plus a review of the boundary between them.

1. On an isolated desktop, exercise both directions with real Explorer,
   including ordered paths, preferred effect, replacements, persistence
   on publisher exit, conflict choices, cancellation, disappearance and
   rejection of external Move. Keep the original first receipts.
2. On distinct fixed NTFS volumes, exercise the production offer codec,
   session and file gateway with a private COM source. Check both Copy
   directions, identity and bytes, no source removal, both session-local
   Cut directions, Keep Both, cancellation before verification and no
   replay against a recreated source.
3. Verify that the outbound object exports the source list and Copy
   preference only and cannot select or change the destination volume.
   Check that inbound paths and Copy intent pass through the same decoder
   and that only the gateway selects transfer behavior. Recheck any changed
   inputs. A transport or provider difference invalidates the affected
   comparison until demonstrated again.

Do not claim a live cross-volume Explorer pass. Require dedicated
connected-window input, localized feedback, shutdown and replacement
checks, the existing security review, and release proof. Preserve the
direct Explorer test as outstanding follow-up for a suitable desktop.

## Rejected alternatives

A second directory or a drive alias on C does not exercise another
volume. A shared clipboard can expose user data. Private COM cannot
prove Explorer behavior by itself. A dedicated two-volume trial would
give stronger evidence and remains the preferred direct measurement.

## Consequences

Explorer might handle cross-volume conflicts, timing or persisted Copy
differently. Retain this risk explicitly in the release decision. A
contradictory result or unresolved safety failure blocks activation.
External Cut, source removal policy and cancellation semantics do not
change. This decision gives no permission to alter disks or accounts.

## Migration and removal

This supersedes the combined Explorer cross-volume item
in ADR-0104 for the first release only.
No second implementation or runtime switch. Subsequent releases revert
to direct proof unless a later decision specifies otherwise.

## Executable proof

Use the [clipboard record](../quality/2026-11-30-file-clipboard.md)
for Exit561-10, Paste561-11/12/19/21, ReadCut561-13, LocalCut561-14,
Move561-15, Explorer561-20, Close561-22 and the five private D/E trials.
Reuse only unchanged transport and gateway inputs per ADR-0061/0099.
The changes after c881627 through 5aa6c95 moved the input-owner check,
deferred chord consumption until admission and reordered presentation
after rendering. Review the joined source again on connection.
No checker, threshold or canonical gate changes. Review text and links.

### Boundary review at 5aa6c95

WindowsClipboardData encodes the Copy list and preferred effect without
a destination. Explorer owns the outgoing paste. WindowsFileDropReader
passes the incoming list and preference to WindowsFileDrop.Decode with
the captured pane location. The decoder treats Explorer Copy plus Link
as Copy. WindowsFileClipboardPort rejects an external Move. The session
requires the original port and Cut origin for a local move and hands
the request to the file operation gateway. In the D/E probe the private
source held the real offer and returned a separate COM wrapper. It did
not use the interactive OLE clipboard or Explorer. The transport,
decoder, gateway and provider sources are unchanged since c881627.

This review establishes the shared code path. It cannot establish how
Explorer chooses the volume, handles conflicts or retains the offer in
a cross-volume exchange. Keep this limitation visible at acceptance.
