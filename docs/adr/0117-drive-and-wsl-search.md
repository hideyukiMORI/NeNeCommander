# ADR-0117: Search from fixed drive roots and running WSL folders

Status: accepted for Issue #536 under hide's 2027-01-02 request

Date: 2027-01-02

## Context

[Issue #536](https://github.com/hideyukiMORI/NeNeCommander/issues/536)
already streams ranked names. The original non-drive root and local-only
restrictions prevent explicit searches over a whole drive or a WSL project.
An overlong child could also end a walk with a misleading traversal limit.

## Decision

Extend only the explicit descendant name source of
[ADR-0103](0103-descendant-name-source.md) and
[ADR-0115](0115-stream-descendant-names.md). Drive and distribution roots
require a nonblank query. Clearing it retires the producer, rows and preview.
Changing source keeps the query. Keep the existing matcher, immutable top 128
windows, bounded replay, cancellation, and pre/post reveal checks. No index,
external search executable, dependency or additional command.

For fixed NTFS, open a root listing using the existing native root boundary
with list access. Match the lease identity, check the filesystem and use
held no-follow relative opens below it. Direct children use the single
separator already present in the root. The held parent listing and
[ADR-0116](0116-descendant-preview.md) support this same root.
Skip overlong children and inaccessible subtrees with an incomplete notice.
Validate the parent before continuing. Malformed records and lost root
authority still fail. Keep batch admission bounds. They apply to an individual
handoff and never count the total tree.

For WSL, check the fixed running snapshot from
[ADR-0114](0114-address-completion.md) before search and reveal validation.
Unknown or stopped distributions require opening them explicitly via Ctrl+G.
Reuse WslWin32PathText, direct enumeration and the 9P no-follow identity
adapter. Use ordinal path segments and case-insensitive distribution identity.
Skip symbolic links, respect hidden dot names and refuse virtual trees under
/proc, /sys, /dev and /run. Skip /mnt when walking from the distribution
root to avoid implicit drive searches. An explicitly chosen mounted folder
still requires supported 9P observations. Use an iterative stack of active
enumerators with ancestor identities. Publish first at 16 names and then
at 64, or earlier at the shared text threshold. Recheck the root before
publication. Treat missed entries or subtrees as incomplete. WSL files
support reveal only. Verify the chain and object identities on reveal and
use the existing WSL reader under PaneRead. No payload reads or launch.

## Rejected alternatives

A shell command inside the distribution would add process, quoting, startup
and cancellation behavior outside the existing provider. Applying the NTFS
preview policy to WSL would assert unsupported file guarantees.

## Consequences

A running snapshot can race with a distribution stopping. WSL namespace
checks are observations. Ancestor replacement between check and read and
inode reuse remain possible. No Windows-style exclusive chain is assumed.
Cancellation waits for an outstanding provider call. WSL metadata can be
slower than NTFS. Explicit root searches can involve substantial I/O.

## Migration and removal

Widen the single port, entry and batch root from WindowsLocalPath to
FileSystemPath, admit only the two providers above and keep ordinary UNC,
mapped network drives and removable media outside the source. No persistent
state change. Removing this scope would restore the old root admission.

## Executable proof

DescendantRootTests cover blank root, cancellation, partial WSL results,
preview refusal and Enter. WindowsDescendantPageTests exercise parser and
native path-length failures. WslDescendantWalkTests cover hidden entries,
case distinctions, links, unavailable subtrees, changed origin, cancellation
and enumerator disposal. Verify real fixed NTFS and running WSL observations
and parent reads with no mutations. No executable policy checker changes.
