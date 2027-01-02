# Filesystem Boundaries

Status: normative

Filesystem behavior is selected from a parsed provider boundary and an explicit capability snapshot. A raw path string never decides business policy.

## Bounded descendant names

[ADR-0103](adr/0103-descendant-name-source.md) authorizes only an explicit
non-root fixed Windows NTFS folder. WindowsDescendantSearchPort uses the existing
local I/O boundary and no-follow handle chain. WindowsDescendantWalk enumerates
direct names and ids on held directories, skips reparse entries and excluded
hidden/system entries, and checks directory identity before descent. A rejected
walk returns no prefix. Search and reveal do not launch or read file contents.
Reveal checks the captured root and target both before navigation and after
a successful containing-folder read. The second check uses the same provider
and rejects a foreign listing location or changed identity before committing.
These are point-in-time observations. Changes after the final probe and transient
changes between probes are possible. The listing is not a transactional snapshot.

## Canonical path model

`FileSystemPath.Parse` is the only entry from text. It returns one of these closed variants:

- `WindowsLocalPath`: drive-rooted path.
- `WindowsUncPath`: server and share plus validated segments.
- `WslPath`: distribution identity plus an absolute Linux path.

`\\wsl.localhost\<Distro>\...` and legacy `\\wsl$\<Distro>\...` inputs both parse as `WslPath`. Display and persistence render the canonical `\\wsl.localhost\<Distro>\...` form. Internally, provider kind and segments are stored separately; string prefix checks outside the parser are prohibited.

`FileSystemPath.Parent` is the only way to derive the containing location. Each variant derives it from its own root and segments without re-parsing, preserves provider identity rules, and returns absence at the drive, share, or distribution root.

A drive-rooted `WindowsLocalPath` is syntax, not proof of local storage. ADR-0072 requires the
Infrastructure `WindowsDriveBoundary` to query current OS drive facts inside the existing I/O
worker. Network, unknown, missing-root and unrecognized types are refused for local identity and
mutation. Known local types still need every existing operation capability, identity and containment
check. No cached Locations row, drive-letter equality or implicit UNC conversion grants admission.
The same boundary is used by local operations, cross-provider transfers, verified tree access and
settings. It repeats the observation at existing effect and cleanup revalidations; a remap after the
last query but before a path reopen remains a declared residual race, not a stable mapping guarantee.

### FS-001 — Normalize without changing identity

- Status: **active**
- Enforcement: path property tests.

Parsing removes redundant separators and `.` segments and resolves `..` without crossing a root. It does not trim legal filename characters, invent a drive, case-fold Linux names, resolve links, touch the filesystem, or silently reinterpret a relative path. Infrastructure addresses a WSL path only through its extended-length Win32 text (`\\?\UNC\wsl.localhost\...`), so Win32 normalization never trims a trailing `.` or space from a segment; that text never leaves Infrastructure, and `CanonicalText` remains the user-facing form (ADR-0060).

Windows local and UNC child segments reject the canonical Windows device-name stems without regard
to case, including `COM1` through `COM9`, `LPT1` through `LPT9`, and the six superscript forms
`COM¹`, `COM²`, `COM³`, `LPT¹`, `LPT²`, and `LPT³`. Adding an extension does not make a reserved
stem valid. `Parse` and `Child` share this predicate; UNC server/share and WSL distribution roots
retain their separate rules. WSL path segments preserve these names, while their Windows-name
compatibility and Windows-destination child derivation apply the same Windows predicate before
Shell handoff or transfer. No Unicode normalization or general numeric-character expansion is used.
Issue #245 completes the existing device-name rule using the
[Windows naming specification](https://learn.microsoft.com/en-us/windows/win32/fileio/naming-a-file);
it does not change the existing treatment of `COM0`, `LPT0`, or `CONIN$`.

Both untrusted input and every successful `CanonicalText` are limited to 32767 UTF-16 code units. The parser checks the canonical result after provider normalization, including the trailing separator of a UNC root and expansion of the legacy `\\wsl$` alias to `\\wsl.localhost`; a result above the limit is `TooLong`. An accepted canonical value can be parsed again with the same canonical representation and provider identity.

All sets, duplicate checks, selection checks, and confirmation comparisons use `FileSystemPathIdentityComparer`. Windows local and UNC identity is case-insensitive. A WSL distribution name is case-insensitive, while its Linux path is case-sensitive. Direct record equality is not a filesystem identity decision.

`FileSystemPath` variants retain generated record equality and hashing over their stored values.
Their representation preserves filename and provider-component casing, so record equality can
distinguish two paths that the identity comparer equates. Path-keyed sets and dictionaries supply
`FileSystemPathIdentityComparer.Instance` explicitly; default equality does not select that comparer.
For example, `C:\Work\File.txt` and `C:\work\file.TXT` have different stored representations but
the same Windows path identity. WSL distribution-case variants share identity only when their
case-sensitive Linux paths also match.

The identity requirement concerns paths, not equality of an entire immutable UI snapshot.
Locations validates the expected state and membership in its listed snapshot; bookmark presentation
compares complete display/selection records. These comparisons do not authorize filesystem effects.
Likewise, rename checks exact ordinal `CanonicalText` to reject an unchanged name while preserving
case-only rename (ADR-0021). Neither generated equality nor the path comparer queries the filesystem,
resolves host aliases or links, or establishes the OS object identity used at effect boundaries.
Issue #244 clarifies these existing meanings without changing equality, callers, or enforcement.

For operation snapshots, a Windows local entry uses the operating system's volume serial and 128-bit file identifier plus kind, byte length, creation time, and last-write time (ADR-0033). A Windows-side WSL entry uses the `wsl-v2` tuple of ADR-0049: distribution name, Linux inode, kind, reparse tag, link count, byte length, last-write time, and change time, all read from one handle whose file system reports `9P`; creation time is excluded because 9P derives it from access time. Both identifier queries open the entry itself without following a reparse point, and the form is selected by the validated provider, never by a failed query. The snapshot detects both replacement and rewrite; it does not replace the mandatory effect-boundary revalidation.

### FS-002 — Capabilities are queried

- Status: **active**
- Enforcement: provider contract tests.

Recycle support, atomic move, replace behavior, case sensitivity, link support, timestamp precision, free-space reporting, and permission behavior are capabilities returned by the provider adapter. They are not fixed assumptions derived from a broad provider label.

Mapped network drives retain bounded directory reads and the existing Shell file handoff, but
local file inspection and mutation return `ProviderUnavailable` under ADR-0072. Network permanent
deletion is not enabled merely because recycle is unavailable; it needs a separate accepted network
identity and capability contract. Existing Fixed-only recycle and Fixed/Removable WSL destination
requirements remain stricter than the general local drive observation.

Windows recycle capability (ADR-0063) requires an existing non-root entry on a fixed drive, non-link ancestors and source tree, Shell filesystem/delete attributes, and an available volume recycle namespace. This admits a recycle-only attempt; it does not promise unchanged quota or permissions. Removable and network drives are not admitted by this capability.

ADR-0083 makes the requested observation explicit on the existing inspection port. Copy, move,
rename, directory creation and empty text-file creation request identity only; Windows/WSL return `NotRequested` for ordinary
deletion capability while preserving the same admitted identity capture. Ordinary deletion requests
the existing capability observation for every source and rejects any uninspected result before the
first effect, regardless of confirmation. Provider ordinary-delete entry points also refuse it.
Verified-copy source deletion still requires its own complete receipt and effect revalidation;
it does not require or infer permission to perform ordinary deletion from that capability field.

### FS-003 — WSL discovery has one adapter

- Status: **active**
- Enforcement: dependency boundary and adapter tests.

`IWslDistributionCatalog` is implemented in Windows infrastructure and discovers registered distributions through a controlled `wsl.exe --list --quiet` invocation. The running snapshot for Ctrl+L, Ctrl+G and [explicit WSL name searches](adr/0117-drive-and-wsl-search.md) adds only the fixed `--running` filter ([ADR-0114](adr/0114-address-completion.md)). Both use the same process boundary. Its argument tokens are fixed, shell execution is disabled, stdout and stderr are drained within a 64 KiB boundary each, cancellation terminates and awaits the owned process, and every non-empty line is parsed as a WSL root before the complete immutable snapshot is published. At most 256 reported lines are accepted and distribution duplicates use case-insensitive identity. Feature code never starts `wsl.exe`. Directory access and file mutations use the canonical `\\wsl.localhost` namespace through the WSL provider adapter; shell commands are not a second mutation path.

### FS-004 — Links are entries by default

- Status: **active**
- Enforcement: recursive-operation tests.

Recursive enumerate, copy, move fallback, and delete do not follow symbolic links, junctions, or reparse points by default. They operate on the link entry. A future follow-links feature requires an ADR, cycle detection, root containment proof, and new destructive tests.

Empty text-file creation (ADR-0085) revalidates the original parent snapshot, its
non-link directory/ancestor shape and the target's exact direct-parent identity.
Windows local admission uses the existing general local-drive boundary; WSL uses
the existing9P identity and extended-length resolver. UNC remains unavailable.
The one native primitive uses `CREATE_NEW | FILE_FLAG_OPEN_REPARSE_POINT`, closes
its handle without writing and creates zero bytes without BOM. An existing final
entry, including a dangling link, is a conflict. Error5 is a conflict only when the
target is observed to exist; otherwise it remains AccessDenied. No provider retries,
replaces, follows a final link, opens an editor or deletes after cancellation.
The final flag does not protect ancestors: the declared last-query-to-path-open
race remains. Selected real WSL proof is required before accepting this operation.

### FS-005 — Cross-provider move is explicit

- Status: **active**
- Enforcement: gateway and provider-router tests.

A same-provider move may use an atomic provider operation only when the capability says it is supported. Windows local capability uses the operating system's mounted-volume identity, never a drive-letter or path-prefix guess, and is revalidated at the side-effect boundary. An unsupported same-provider move and a cross-provider move use the single composite algorithm: preflight, copy, verify descendant identities, membership and content, then conditionally delete the source using that evidence (ADR-0069). Partial completion is reported item by item and never described as rollback-safe. The provider router selects each transfer step by the closed transfer route of its source and destination pair (ADR-0059). Copy and move from Windows local to a WSL distribution are supported; that move is this composite algorithm, deletes each source permanently through the Windows local adapter only after its verification succeeds, and requests no confirmation, exactly as a same-provider composite move. Copy and move from WSL into Windows local are supported under ADR-0062 through that same composite algorithm, with source deletion routed to the WSL adapter. The complete batch and every descendant must fit Windows naming and case-insensitive identity rules before any effect; copy and verification repeat that admission. ADR-0095 admits narrowly observed Windows-local NTFS OverwriteContents through this same gateway. It authorizes the exact confirmed object, preserves source on failed/indeterminate work, and carries stream/attribute evidence through verified source deletion. ADR-0096 extends only qualified Windows-local NTFS directory pairs with MergeContents and the complete frozen descendant plan described below. Other overwrite and merge routes remain unavailable. WSL-to-WSL copy and move also admit distinct distributions under ADR-0066 through the existing WSL adapter, with sources from one distribution per batch. Every pair involving UNC remains `ProviderUnavailable` before any effect.

Verification returns immutable evidence for the exact source and target trees. Before composite-move deletion, the source provider validates that evidence and then revalidates each recorded child and its target immediately before deletion. Directories are removed nonrecursively. A changed or unrecorded child is not swept up. Every surviving directory keeps an expected full identity. Only immediately after a successful owned direct-child deletion may the operation validate the original object component and exact remaining membership between two equal full captures and update that direct parent's expected identity; unrelated baselines never refresh. Files retain their original full identity and content checks. External source and target ancestors, from the parent of the operation root up to the provider root, are matched by their object component and must remain non-link directories; their mutable metadata is not compared, so an unrelated entry created, removed or renamed in an ancestor does not stop verification or deletion (ADR-0069 revision of Issue #388). A failure after removing descendants reports `SourcePartiallyDeleted`, while `SourceDeleted` means the entire requested source was removed. SHA-256 content evidence and path-boundary checks do not freeze concurrent writers or eliminate the final reopen race described in ADR-0033/0062. ADR-0069 also explicitly records the narrow owned-mutation-to-parent-recapture interval; a later replacement must still fail the full identity check.

### FS-006 — Delete policy is capability-bound

- Status: **active**
- Enforcement: policy tests and confirmation tests.

When a provider explicitly supports recycle semantics, ordinary delete requests use recycle. Otherwise deletion is permanent and requires a confirmation that names the provider, permanence, and item count. UNC and WSL paths are never assumed to support a recycle bin. Bypassing confirmation is prohibited.

Windows recycle runs only through `IFileOperation` on an owned STA (ADR-0063). Mandatory recycle-only flags and the pre-delete callback veto any permanent or unexpected effect; source identity and ancestor/tree admission are repeated there. Success requires the exact source's completed post-delete receipt and successful perform/abort status. A later failure or cancellation retains any confirmed recycle effect. A lost capability, quota failure, permission denial, skipped item or missing receipt never triggers permanent fallback. Explicit permanent deletion, including the source deletion after a verified composite move, retains its existing provider path.

### FS-007 — Conflicts use one resolver

- Status: **active**
- Enforcement: conflict matrix tests.

Collision decisions are `Skip`, `KeepBoth`, `Cancel` and the separately qualified `OverwriteContents` or `MergeContents`. ADR-0095 defines exact-object file content update with explicit late-alias semantics; the generic former `Replace` label cannot authorize it. ADR-0096 binds directory merge to the exact disclosed directory objects, recursive scope and retained entries. Merge grants no file overwrite. All applies only to already disclosed eligible conflicts for that decision and starts unchecked. The conflict resolver produces a typed decision; adapters do not show UI or choose a default. Project State and the quality record distinguish implementation from completed technical acceptance.

### FS-008 — Paths cannot escape an operation root

- Status: **active**
- Enforcement: containment tests.

Temporary, test, and staged-operation roots are resolved before mutation. Every target is checked against the same provider-aware root. String-prefix containment is prohibited. A failed or ambiguous containment check stops the operation.

The settings store also requires current local-drive admission while capturing and matching its
approved location (ADR-0072). A network or unknown drive is an unsafe settings location; a later
observed remap blocks publication and cleanup through the same existing revalidation path, leaving
unconfirmed residue explicit rather than deleting through a changed mapping.

The settings document is accepted only as a `WindowsLocalPath`. Its store runs reads and writes through the existing Windows local I/O scheduler, walks from the document parent to the drive root with the existing Win32 volume/file identifier, rejects every reparse-point or non-directory ancestor it observes, and rejects the document itself when it is a reparse entry. It revalidates the captured chain before directory or sibling-temporary creation, before publishing, after publishing, and before cleanup. Only startup capture and a verified chain after owned directory creation may establish the ancestor baseline; later checks must match it. A rejected result reports directory creation as not attempted, observed, or unconfirmed separately from temporary residue. A detected identity or exact temporary-byte change stops the write. `Directory.CreateDirectory`, temporary `CreateNew`, `Move`, `File.Replace`, and cleanup `File.Delete` remain path-based BCL operations with a final reopen race after the preceding check; ADR-0040 does not claim handle-relative traversal or reject ordinary hard links as reparse traversal.

### FS-009 — Metadata preservation is truthful

- Status: **active**
- Enforcement: provider matrix tests.

Operations preserve only metadata promised by the source/destination capability intersection. Unsupported ownership, mode, ACL, alternate stream, link, or timestamp fidelity is reported; it is not silently claimed or emulated with a second path.

### FS-010 — Availability failure is a normal outcome

- Status: **active**
- Enforcement: adapter and command tests.

Disconnected shares, stopped WSL distributions, removed drives, permission changes, and vanished files produce typed outcomes and a refreshable pane state. They do not crash the UI or cause automatic fallback to another location.

### FS-011 — Directory reads are bounded and fail closed

- Status: **active**
- Enforcement: `IDirectoryReadPort` adapter contract tests and listing tests.

A read returns the direct entries of one validated location through `IDirectoryReadPort` and never recurses or follows links. One Infrastructure.Windows provider router delegates validated `WindowsLocalPath`, `WindowsUncPath`, and `WslPath` requests to their adapters; all three use one shared direct-enumeration operation and the existing I/O execution boundary (ADR-0057). UNC reads and bounded file activation (ADR-0065) are supported; UNC mutation, entry identity, recycle, and share enumeration in the Locations picker remain `ProviderUnavailable`. A UNC read authenticates with the current Windows logon session, never retries or falls back to another provider, and reports logon or credential-conflict failures as `AccessDenied` and unreachable, timed-out, or dropped network sessions as `ProviderUnavailable`. The first enumeration call on an unreachable host blocks until the operating system's SMB timeout; cancellation is observed only before enumeration and between entries. The adapter stops at the request's entry boundary and reports a bounded listing, observes cancellation before enumeration and before each entry, and reports denied, missing, or non-directory locations as typed failures instead of an empty listing. Windows hidden/system attributes and WSL dot-prefixed names are reported as provider facts; all entries remain in the listing and visibility is a later pane transition. Every name is derived with `FileSystemPath.Child`; a rejected name is counted as unrepresentable, not shown and not silently dropped. Ordering is decided by `DirectoryListing`, never by provider enumeration order.

For ADR-0103 the direct parent read carries the exact selected descendant.
WindowsLocalDirectoryReader admits only its fixed-local NTFS root, parent and
entry through the same no-follow checks used for selection. It obtains a
directory-list handle relative to the held chain, matches the parent identity
and feeds records from that handle to WindowsDirectoryReadOperation. Never
reopen the path with DirectoryInfo for this request. The parent and root
remain held through final validation. A failed observation discards the
listing. Ordinary direct reads retain their existing provider contracts.
A completed observation grants no lifetime guarantee or mutation permission.

UNC file activation uses the existing Windows Shell handoff under ADR-0065. It requires a non-root typed path shorter than 260 canonical UTF-16 code units, preserves the server/share/path and parent exactly, and adds no credential collection, drive mapping, retry or fallback. Windows authenticates with the current logon session; Shell/application UI and network blocking remain OS behavior. Cancellation cannot undo a started handoff. No SMB entry identity or mutation capability is implied.

A drive-rooted read carries its current OS-reported `DriveKind` with the successful read result
(ADR-0072). The pane retains that optional fact with its listing and replaces it on the next
successful read. The network indication coexists with completeness, omission and activity status;
it is display evidence and never a mutation capability. UNC and WSL reads report no drive kind.

WSL file activation uses the separate ADR-0064 association contract: the existing `IFileLauncher` hands the original canonical WSL path to the Windows Shell only when every segment satisfies the canonical Windows-name rules and the namespace text is shorter than 260 characters. Roots, unsupported names and excessive lengths are refused without scheduling, translation or fallback. This ordinary Shell representation does not alter ADR-0060 extended-length filesystem reads/mutations. Linux application dispatch is not implemented.

### FS-012 — WSL mutations and transfers fail closed

- Status: **active**
- Enforcement: provider-router, adapter, gateway, identity-race, link, and collision tests.

One `ProviderFileOperationPort` routes validated paths to provider-owned adapters behind `FileOperationGateway`. The WSL adapter permits directory creation only as a direct child of the revalidated location, rename only within the same parent and distribution, and deletion only in confirmed permanent mode or the distinct evidence-bearing composite-move mode of ADR-0069. For WSL sources from one distribution and a destination in the same or another distribution, it also implements complete-batch transfer preflight, copy, and verification (ADR-0066); atomic move remains unsupported, so the gateway alone composes move as copy, verify, then permanent source deletion. It revalidates the `wsl-v2` entry identity of ADR-0049 immediately before every side effect, refuses every source tree or destination containing a reparse point, and treats an existing or duplicate batch target as `Conflict`. Every path retains its own distribution; WSL target reservations use case-sensitive Linux identity, and equal Linux paths in different distributions remain distinct. Identity always comes from the entry's own opened handle; identifiers reported by directory enumeration are never identity because they disagree with the handle at mount points. An entry that cannot be opened through the share, such as a drvfs mount that answers `ERROR_ACCESS_DENIED`, reports the closed failure the shared normalizer assigns to that error (`AccessDenied`) without any fallback to enumeration data, `wsl.exe`, or the Windows local provider. Copy and move from Windows local into a WSL distribution are supported through the router's one cross transfer, which revalidates the Windows source with the Windows local adapter's functions, derives and checks targets with this adapter's functions, rejects an existing or duplicate target as `Conflict`, and copies and verifies with the shared tree copy; a destination under the drvfs alias `/mnt/<drive>` fails closed through the same `AccessDenied` handle answer (ADR-0059). That transfer reports no atomic move, so the gateway alone composes the move and the router sends its permanent source deletion to the Windows local adapter; the cross transfer never deletes. The reverse transfer (ADR-0062) accepts WSL sources from one distribution and an existing Windows destination on a fixed or removable drive with no linked ancestor. It checks every source descendant through the no-follow WSL handle boundary, derives every Windows child through the typed path rules and the 255-code-unit component limit, and rejects nested case collisions or existing targets before the batch starts. Copy and verification repeat the same admission; late refusal reports a created target as a partial effect and keeps the source. The exact API-visible name, including a 9P private-use substitute, is preserved without decoding or translation. Only the gateway can delete the verified WSL source through the WSL adapter. Any UNC pair, overwrite, atomic WSL move, and recycle remain unavailable until their respective capability and product policies are accepted; the adapter does not invent a fallback or remove a partial target. Every listing, existence and collision check, identity query, copy, and verification reaches the distribution through the one extended-length resolver of ADR-0060, so a name such as `foo.` is never silently renamed between the listing and the verified target.

ADR-0069 strengthens all supported transfer pairs with one verified-descendant receipt and source-provider conditional deletion. WSL full identity and the stable object component come from the same guarded no-follow 9P facts; consumers never parse identity tokens. Inside the operation tree the object component alone is not a lifetime identity: after a successful direct-child deletion it participates only in immediate, guarded parent recapture, and subsequent checks still require the complete expected identity including change time. External ancestors of the operation root are matched by the object component alone, with the non-link directory check; an ancestor recreated with a reused component is accepted there and left to the full checks of the recorded entries below it. No new distribution, shell, recycle, atomicity or writer-exclusion capability is implied.

## Test safety

Live filesystem integration is split from deterministic provider contract tests. Live WSL mutation tests are opt-in and require `NENE_COMMANDER_WSL_TEST_ROOT` to identify an existing, dedicated, empty direct child of `/tmp` named with the `NeNeCommander-Live-` prefix in a registered distribution. The harness rejects every other shape, including a distribution root, `/home`, a user home, `/mnt`, the repository, or any ancestor of them. Setup and cleanup revalidate the non-link ancestor chain, configured-root identity, create-new ownership marker, run-child identity, containment, and the identity of every owned entry. Cleanup unlinks a verified test-created link without following it, revalidates the child, and deletes only that run child. It retains the configured root. Ambiguity, replacement, foreign residue, or cleanup failure leaves the remaining tree in place and reports a closed reason.

The harness takes every identity from the production `WindowsWslFileSystem` on the entry's own path under ADR-0049, never from `WindowsFileIdentifier` directly, from enumeration, or from a runner-owned query; the 2026-09-07 attempt that stopped at the unsupported `FileIdInfo` query is superseded by that decision. Because a directory's `wsl-v2` identity changes whenever its direct children change, the harness re-captures an owned directory immediately after each mutation it performs and compares against that capture, while file and link identities stay stable across reads. A legacy file index with a zero volume serial is not accepted as a fallback. The live tier also proves read-only that an owned fixture's inode, link count, and change time equal a read-only `stat` inside the configured distribution, that a link and its target differ, and that an unchanged entry repeats one identity. For an empty-file receipt the owner validates the matching effect, regular kind,
zero bytes and unchanged captured identity before registering the exact entry.
Declared link targets are either an owned existing entry or an absent path; unlink
verifies that expectation before and after removing only the link. An unexpected
new target remains foreign residue and blocks recursive cleanup. The launcher runs all declared live cells by default. An explicit `-Case` list may select distinct declared cells for the affected boundary; unknown or duplicate selections are rejected. The record states both declared and selected counts and requires exactly the selected cells to pass, with no skip or absence. A selected run is evidence for those cells only, not a full live-tier result.

## Explorer reveal (ADR-0091)

RevealFocused and RevealLocation derive their path from the captured admitted pane
and use the existing IFileLauncher/WindowsShellFileLauncher and STA Shell scheduler.
Activation keeps its non-root/parent rule. Reveal may select an admitted provider root
in its Shell parent namespace. Both preserve the original canonical Windows local,
UNC or WSL text; reveal retains UNC/WSL length below260 and Windows-compatible WSL
segments. There is no Exists/ACL/reparse/identity preflight, command line, custom verb,
fallback activation, credential input or retry.

WindowsShellItemSelection parses the exact path through SHParseDisplayName with null
bind context/attributes0, selects that absolute PIDL using SHOpenFolderAndSelectItems
with cidl0/null children/flags0, and frees the owned allocation exactly once even on
failure/cancellation. Selecting a folder means showing that item in its Shell parent,
not opening its contents. Native parse/select can block and are not interruptible;
cancellation is observed before scheduling, parse and final handoff, with accepted
handoff retained after late cancellation. PaneLaunching freezes input throughout.
Acceptance is only a path-handoff receipt: Explorer can later resolve a replacement
or refuse a missing item, and no stable identity, window/process lifetime or mutation
capability is asserted. Native parse/free tests need no real Explorer display.

## Qualified directory transfer contract — ADR-0096

MergeContents uses the existing preflight, WindowsLocalTreeCopy, verifier and
VerifiedSourceDeletion. Both directory objects and every traversed directory must
be observed as local NTFS, non-link and case-insensitive. UNC, WSL, mapped remote,
ambiguous identity, aliases and overlapping roots cannot acquire this capability.
Destination-only directories remain without traversal or metadata replacement.

The first complete-batch preflight captures all selected source trees, including
unconflicted roots. Continuations retain those exact trees and full/stable source
identities. All ordinary names reserve before alternate names; overwrite preparation
candidates must also avoid every admitted source, future target and retained object
in the complete batch. Undecided target changes require fresh disclosure; approved
merge containers and overwrite/Skip observations do not refresh. Effects cannot
produce a new effects-empty conflict or automatic retry.

Existing merge containers use their original object component, current path/shape
and mapped/retained membership during copy. Final verification brackets complete
membership/content checks with equal full target captures. Those full target
snapshots remain fixed throughout source deletion. Ordinary complete coverage stays
exact; planned coverage owns disjoint transferred and retained children and exact
KeepBoth mappings. Skipped children are never verified-copy deletion authority.

Move removes only verified selected source children through the existing nonrecursive
deletion route. Skipped children and their necessary source directories remain.
SourceEntryRemoved and selective completion are distinct from whole SourceDeleted.
Unconfirmed creation, every earlier child receipt and partial removal remain in the
same outcome on failure/cancellation. Only a confirmed owned direct-child removal
permits the existing immediate source-parent reanchor. ADR-0096 retains the final
reopen, source-parent recapture and copy-time target object-reuse residual intervals;
this is not atomic tree merge, rollback or a frozen namespace.
