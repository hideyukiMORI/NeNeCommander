# ADR-0116: Bind descendant previews to the observed root and file

Status: accepted for the selected-file preview in Issue #536

Date: 2027-01-02

## Context

[Issue #536](https://github.com/hideyukiMORI/NeNeCommander/issues/536)
requests a preview for the selected result of a subfolder name search.
[ADR-0103](0103-descendant-name-source.md) withholds this until the shared
preview owner can verify the captured root and file. A path-only request
would allow a replacement at that path to supply different content.

## Decision

Supersede only the descendant preview exclusion in ADR-0103. Keep the walk,
ranking and Enter action unchanged. Explain in the search hint and accessible
help that matching uses names and a selected file can be previewed. Preserve
the explicit source choice and captured visibility rules. No content reads
for enumeration, scoring, inactive rows or stale rows. A ranked window from
[ADR-0115](0115-stream-descendant-names.md) is usable during traversal.
An unchanged selection may keep its read across reranking only while the
same entry object remains in the same query. Any new read requires current
row authority. Enter retains its stricter exact snapshot check.

SelectionSession must own the exact open state, source, query, completed
results and candidate under the current pane and input ownership. Retain
file versus directory kind from the existing walk. A directory remains
revealable but schedules no content read. Bind the selected file to the
original DescendantEntry in ContentPreviewReadRequest. Derive the location
from that entry. Never accept a separately supplied path or degrade this
request to ordinary pane preview.

Use IContentPreviewPort and the existing Windows local I/O lane. Constrain
each drive check to fixed local NTFS. Before the first byte, compare the
observed root path and object identity to the corresponding directory **in
the same held no-follow chain** as the file. Compare the terminal file
identity with the walk observation and require the existing regular-file
admission. Refuse mismatches, links, inaccessible or unsupported objects
without reading data. Keep the lease through decoding and revalidate its
chain and file facts before publication. Do not re-open by path after a
separate check. An identity names an object, not immutable content or a
guarantee against identifier reuse.

Reuse ContentPreviewDefaults without a second set of runtime limits.
Today these bound payload input to 8 MiB plus one observation byte,
text to 65,536 UTF-16 units and 4,096 lines, and PNG to 4,096 per axis,
4,194,304 pixels and 512 chunks. Use the shared preview lane, decoder,
renderer and publication owner from [ADR-0097](0097-bounded-search-selection-and-preview.md).
Row or query change, source switch, lost ownership, Escape and shutdown
invalidate old work. Cancel pending reads, drain active operations, dispose
unpublished pixels and presentations exactly once and ignore late results.
A refusal leaves the search usable. Enter independently revalidates reveal.

## Rejected alternatives

Fabricating a pane entry loses the captured identity. Checking the path in
the reveal service and reopening it later introduces a replacement window.
Reading every match would turn a name query into a content scan.

## Consequences

Moving the selection can read the selected file within the existing caps.
Changing a file in place before preview can change what is displayed.
No full-text search, new index, provider, setting or command is introduced.

## Migration and removal

In one change replace the picker-only exclusion, carry evidence through
the existing preview request and update all three languages, help, keyboard
and command contracts and threat cases. Keep pane preview unchanged.

## Executable proof

Extend descendant picker and preview tests for foreign rows,
directory refusal, current and stale selections, Enter and source changes.
Verify zero byte reads on a wrong root with the same file, a same-name
replacement, a junction, changed drive classification and denied access.
Use owned NTFS fixtures with WindowsPreviewAdmissionTests and
WindowsDescendantSearchTests. Verify held revalidation, cancellation,
late PNG disposal and handle release. Exercise a selected nested text file
and PNG through the picker and confirm Enter still reveals. Review ADV-025
and the shared preview threats. Reuse unchanged codec limit evidence under
ADR-0061 and ADR-0099. No executable policy checker changes.
