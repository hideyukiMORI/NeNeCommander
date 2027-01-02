# ADR-0115: Stream ranked descendant names

Status: accepted by hide on 2027-01-02 for the search direction below

Date: 2027-01-02

[ADR-0117](0117-drive-and-wsl-search.md) extends root and provider admission and child failure handling.

## Context

[Issue #536](https://github.com/hideyukiMORI/NeNeCommander/issues/536).
The WORKS trial hit the all-or-nothing traversal budget in
[ADR-0103](0103-descendant-name-source.md). A query could not show a single
match until the entire folder had been read.

## Decision

Replace the whole-tree count, depth and retained-text cutoffs and the
whole-list publication requirement for the explicit descendant source.
Keep fixed local NTFS, a non-drive root, hidden-item policy, path validity,
held no-follow ancestry, object identity and independent reveal checks.
One iterative walk owns its active ancestors and pages, without a visited
set proportional to the tree. Bound each batch, ranking and display, not
the total number of observations. Flush first at 64 names, then at 512,
or sooner on reaching 131,072 relative UTF-16 units. Retain at most 128
ranked rows, one pending cumulative window and a replay prefix of at
most 4,096 names and 524,288 absolute path units. An active directory
holds one 64 KiB page and one handle. Reuse up to eight released pages.
Memory for traversal still scales with active path depth. Skip a child
that denies opening only if its parent still validates. Mark that
traversal incomplete. Run off the UI thread and coalesce
superseded updates. Use the existing scalar matcher, rank and ordinal
relative-path tie break. Show a bounded best window and label searching,
limited display and incomplete enumeration separately from no matches.

A query edit supersedes old rankings. Continue walking and replay cached
names for the new query. If the retained prefix is insufficient, make a
fresh pass for the latest query without claiming completeness prematurely.
Do not persist names or create an index. Enter binds the exact displayed
generation, stops and drains the walk, then uses the existing checked reveal.
Escape, source replacement and shutdown invalidate all later publications.

## Rejected alternatives

Raising 10,000 only moves the failure. Collecting every path in memory
makes resource use depend on the entire tree. External process output
cannot supply held root and file identities.

## Consequences

Repeated edits on large trees can require more I/O. A partial result is
an observation, never authority to open a path. No implicit drive search,
content read, external executable or new dependency.

## Migration and removal

Replace the existing provider walk and session handoff in place. Keep the
other selection sources and preview policy unchanged. Update search hints
and the associated keyboard, command and threat contracts together.

## Executable proof

Exercise early results and reveal, superseded queries, late callbacks,
cancellation, more than 10,000 observations, over 32 levels, bounded
retention and actual NTFS traversal. Verify terminal status and unchanged
identity checks under ADV-025. Reuse the existing ranking and lifecycle
tests alongside targeted new cases under ADR-0061 and ADR-0099.
No executable policy checker changes.
