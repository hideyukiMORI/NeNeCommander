# ADR-0103: Bound an explicit descendant name source for the selection picker

Status: accepted by hide on 2026-12-12 for the bounded source below

Date: 2026-12-12

Issue: #536. Extends the source decision in [ADR-0097](0097-bounded-search-selection-and-preview.md).
Only this explicit selection source may initiate the bounded walk.

[ADR-0115](0115-stream-descendant-names.md) supersedes the whole-tree budgets and publication policy.

[ADR-0116](0116-descendant-preview.md) admits identity-bound file previews for the selected result.

[ADR-0117](0117-drive-and-wsl-search.md) extends root and provider admission and child failure handling.

## Context

F3 captures visible rows. A pane filter, a partial listing or a collapsed
subdirectory cannot establish whether a descendant exists. IDirectoryReadPort
returns direct children by location. Repeatedly reopening those names can
change the directory being searched between classification and descent.
A descendant also lacks the pane entry required by PaneSelectionCandidate.

## Decision

Offer a separate source in the existing Search menu. Show the captured active
folder and provider before starting. F3, pane filtering, command execution
and the other sources keep their current behavior. The first scope is a
non-root folder on a qualified fixed local Windows NTFS volume. Reject other
roots, mapped drives, UNC, WSL, removable media and unsupported paths before
enumeration. No implicit fallback. Search names only, including immediate
children. Show relative paths to distinguish identical names. Use captured
hidden-item visibility for both emission and descent. Explicitly indicate
that the current pane name filter does not apply.

One Application query port returns a closed whole-source outcome. Its Windows
adapter owns one bounded, cancellable walk on the existing local I/O boundary.
Admit the root through its held, no-follow ancestor chain. Resolve children
relative to the held parent and verify the observed directory identity, type
and volume before descent. Skip reparse entries without following or previewing
them. Reject cycles, ambiguous identity or changes to the held chain. Do not
open file contents to rank names. Keep direct listings on IDirectoryReadPort.

Accepted bounds, subject to provider proof:

- Depth-first walk, one enumerator per level, at most 32 levels below the
  captured root. A directory at the depth boundary requiring descent makes
  the source incomplete. Never truncate and report success.
- Count each observed child before filtering, including skipped entries.
  Admit at most 10,000 observations. Charge the retained relative paths
  (including separators) against 4,194,304 UTF-16 units and each complete
  path against the provider limit and 32,767 units. Reject before retaining
  an over-limit item. Reuse existing ranking limits independently.
- Check cancellation before opening, advancing, descending and publishing.
  Native calls may delay cancellation. Drain and release all handles before
  retiring the generation. No partial results on cancellation, access denial,
  I/O failure, identity change or exceeded budget. Identify the reason in
  the picker. Only a completed walk and completed ranking can report no match.

One walk belongs to one selection source generation. Editing the query during
capture updates only the latest pending query. After capture, rank immutable
leaf labels with the existing pipeline and use deterministic relative-path
ordinal order for ties. Reuse that snapshot across edits. Never construct a
pane entry to qualify a descendant. Extend the closed selection cases with a
source-bound descendant carrying its relative components and identity evidence.
On Enter, validate the current generation and recheck containment and identity,
then use existing pane navigation to reveal the containing folder and focus the
matching entry. A changed or absent target cannot open a replacement. No
implicit shell launch. Keep descendant content preview unavailable until the
shared preview owner accepts that same identity and containment evidence.

## Rejected alternatives

Expanding F3 silently adds filesystem I/O to an in-memory operation. Calling the
direct reader recursively cannot bind a child to a held parent. A second picker
would duplicate query admission, cancellation, focus and publication.

## Consequences

This first scope cannot search a drive root or present best-effort matches
from a denied subtree. Memory and work are bounded by input and depth, without
a promised wall-clock limit. A completed enumeration is an observation over
time, never a transaction or permission to mutate a later object.

## Migration and removal

Add source selection, the query port and adapter, lifecycle,
localized states, reveal action and proof together. No legacy search path is
removed. No temporary flag or independent command dispatcher is introduced.

## Executable proof

Extend SelectionSessionTests, CommanderSelectionHostTests and picker input
tests for single-walk query edits, cancellation during descent, source change,
stale callbacks, duplicate labels, focus and closed-state refusal. Prove exact
limits and one-over cases, hidden directories, denied descendants, no partial
publication and no I/O on unsupported providers with controlled fakes. On an
owned local NTFS fixture verify no-follow containment, parent replacement,
identity changes before reveal, cancellation and handle release. Verify actual
menu input, IME and focus on an isolated desktop. Apply ADV-025 to ranking and
extend the threat mapping for traversal before activation. Select verification
under ADR-0061/0099 and assess the new provider trust boundary before integration.
No executable checker changes in this decision.
