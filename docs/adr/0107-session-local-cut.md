# ADR-0107: Limit file Cut to one NeNe Commander session

Status: accepted for initial release scope by hide on 2026-12-27

Date: 2026-12-27

## Context

[Issue #561](https://github.com/hideyukiMORI/NeNeCommander/issues/561)
remains in the initial Store scope alongside search and preview. Explorer
Copy must work in both directions. After the ReadCut561-13 trial, hide
selected Cut within NeNe Commander only. External Cut remains follow-up
work. A second consumer can still read a path after a completed Move
and the path can already name a different object. See the
[trial record](../quality/2026-11-30-file-clipboard.md).

## Decision

Narrow [ADR-0104](0104-file-clipboard-lifetime.md) for initial release.
Keep one clipboard port, one STA and one gateway. Retain
[ADR-0105](0105-explorer-copy-preference.md) for Copy. Refuse external
Move without conversion. The product must never opt into the isolated
Move transport.

Use one ordinary OLE publication for a local Cut. Advertise only the
registered NeNeCommander.LocalCut format with four constant zero bytes.
No filename, file list, drop preference, file identity, token or session
identifier leaves the process. Validate the complete ordered batch under
the existing count, path and size bounds. Require a session origin.
Keep paths, origin, exact marker and sequence together on the publisher
STA only after an uncancelled, confirmed publication. No clipboard byte
is read as permission to move.

Consume that private batch before checking ownership on Paste. Confirm
the exact marker on the same STA, bracketed by the same nonzero sequence
seen at submission. Reject uncertainty or a changed sequence while the
marker still appears current. A confirmed replacement may be acquired
as a fresh ordinary Copy. A later marker with identical bytes conveys
nothing. A new admission to publish retires the earlier Cut. Never render
a Cut for persistence, clear another owner or resurrect private state
after shutdown.

Keep the existing destination capture, single lease through conflicts,
session/port/origin checks and gateway snapshot verification. The local
lease has no external advisory. A running transfer retains the admitted
request. The application still owns cancellation and conflict decisions.
F5/F6 and editor shortcuts are unchanged.

## Rejected alternatives

- CF_HDROP with Move exposes names that a second consumer could resolve
  after source recreation. A completion callback cannot revoke a path.
- Leaving the previous clipboard untouched could paste an unrelated old
  Copy in Explorer. A public marker displaces that offer without granting
  file access.
- Reading a private format as an identifier would allow a replay from
  another publication. The marker is never decoded to authorize Paste.

## Consequences

Cut is single-use within the originating session. Another instance, a
restarted app or Explorer cannot paste those files. The UI must distinguish
local Cut and unsupported external Move, preserve native text editing and
explain when another Cut is needed. Review product copy before release.

## Migration and removal

This supersedes only the bidirectional Cut requirement in ADR-0104's
activation proof for the initial release. Retain external Move refusal
and no-path export tests. The old isolated transfer simulations remain
test-only. Expanding interoperability requires a separate decision and
proof for competing consumers and recreated sources. Do not enable keys
or native composition on the strength of an isolated trial alone.

## Executable proof

Run WindowsLocalCutTests, WindowsClipboardDataTests and the affected
publication, ownership, reader, admission, lease, close and race tests.
Exercise the actual session and gateway on owned NTFS files, including
replacement, conflict, cancellation, replay and partial completion.
Verify real marker visibility, replacement by Explorer Copy, local
paste and exit on a dedicated desktop before activation. Preserve
keyboard, IME and focus checks. Reuse unchanged provider proof under
ADR-0061 and ADR-0099. No conformance checker or threshold changes.
