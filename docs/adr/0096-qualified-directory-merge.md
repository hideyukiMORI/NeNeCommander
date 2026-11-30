# ADR-0096: Merge confirmed directory contents through the existing transfer gateway

Status: accepted

Date: 2026-11-28

Issue: [#560](https://github.com/hideyukiMORI/NeNeCommander/issues/560).

hide requested continuation after verifying Preview beta.6. This proposal covers the
remaining directory-content merge. File-content overwrite is already integrated by
PR #591 and shipped in beta.6; ADR-0095 is its current contract. This design was selected for the requested continuation after independent read-only
review and hide's explicit selective-Move decision. Production activation still awaits
the implementation and required proof; no new release or product success is claimed.

## Context

The current gateway freezes top-level sources, resolves their conflicts before effects,
then copies, verifies and conditionally deletes through one port. Its local preflight
only accepts one direct target per selected root. WindowsLocalTreeCopy requires every
new target to be absent. Its verifier and VerifiedSourceDeletion require equal source
and target child sets and derive every target child from the original source name.

Those requirements cannot express a target-only child, a skipped source child or a
KeepBoth descendant. Removing the target-exists check or weakening exact membership
would lose the evidence that currently protects source deletion. FS-005/007 and
ADR-0039/0095 therefore need an explicit, narrow provider-policy extension.

## One mechanism and initial scope

FileOperationGateway, TransferExecution, IFileOperationPort and the existing provider
router remain the sole request, scheduling, effect and result route. There is no Merge
command, recursive gateway reentry, Shell/robocopy fallback or second deletion engine.
MergeContents is a qualified conflict decision of the existing Copy and Move requests.
The WindowsLocalTreeCopy traversal and shared verifier/deletion owners are extended;
ordinary absent-target copies and all other providers retain their current admission.

Initially, both ends must be distinct Windows-local directory objects on currently
observed local NTFS. A pair may span two admitted NTFS volumes. Root/ancestor identity,
current drive admission and non-link directory shape are observed at the existing
native boundary; the Windows path label is insufficient. Case-sensitive directories,
UNC, WSL, remote mappings, unknown/incomplete observations and root aliases refuse
MergeContents. No symlink, junction or reparse entry is traversed. Source trees and
every directly enumerated destination directory must pass this admission. A
destination-only directory is retained without traversing its descendants.

Overwrite leaves retain every ADR-0095 requirement, including explicit exact-target
consent, regular single-link/default-stream NTFS shape, preparation/recovery records,
original byte comparisons and truthful uncertainty. New absent-target leaves use the
existing no-overwrite copy contract and metadata limits. No directory metadata, ACL,
timestamp or name is replaced to imitate the source.

## User-visible decisions

| Situation | Meaning |
| --- | --- |
| Existing directory opposite a directory | Offer MergeContents, KeepBoth, Skip and Cancel when capability is established. |
| MergeContents | Keep the existing destination directory and its destination-only entries; include qualified matching subdirectories in the disclosed merge tree. This does not grant file overwrite. |
| Existing file opposite a file | Use the existing exact OverwriteContents, KeepBoth, Skip and Cancel choices; unavailable overwrite stays unavailable. |
| File opposite directory, link or unsupported shape | No kind conversion or overwrite; offer only the already supported safe choices, or reject when the containing tree cannot be admitted. |
| KeepBoth at any conflict | Freeze the displayed reserved alternate name under that exact parent; do not recalculate it silently during execution. |
| Skip | Preserve that source entry/subtree and its existing target. Report its exact path as not transferred. |
| Cancel | Before effects, leave the batch untouched; after effects, stop new work and retain every earlier effect and uncertain receipt. |

The proposed Move behavior transfers and verifies the selected children, deletes only
those proved source entries and leaves skipped entries and their required ancestor
directories at the source. A retained source root is not reported as SourceDeleted.
hide explicitly selected this behavior on November 28 at 20:28 JST; the skipped
entries and their necessary source directories remain.

The existing conflict modal shows both paths, recursive scope, retained destination
items and the separate file-conflict choices. It starts on Cancel. Apply-to-all starts
off and covers only the already disclosed eligible conflicts for the same decision.
A directory-merge choice never becomes overwrite-all, never grants a later undisclosed
child permission and never applies to a newly appearing destination object. Exact
OperationAwaitingConflict ownership and native callback/repeat guards remain.

## Frozen tree plan and complete preflight

Extend the one transfer plan with immutable directory entries and explicit child
mapping. Each node binds the original source snapshot, exact target/parent, selected
disposition and, where applicable, the exact conflict target/evidence. Closed cases
distinguish new copy, qualified file overwrite, existing-directory merge and skip.
The one factory snapshots inputs once and validates unique source/target reservations,
parentage, containment and plan ownership. No caller collection or SyncRoot exposes
the backing storage. No boolean merge mode or path-only merge permission is added.

The provider discovers complete relevant trees without effects before the first
conflict is presented. Capture each source directory around one complete child
enumeration, each file's full identity, relevant destination directory objects and
direct membership. Use deterministic provider-aware ordering, explicit cancellation
between entries and an iterative traversal so hostile depth does not consume the call
stack. Incomplete enumeration, duplicate/case-colliding names, ambiguous identity,
containment overlap or unrepresentable paths reject the batch before any effect.
Frozen identity is not a promise that a directory timestamp detects every child rewrite;
each relevant child is compared independently.

The continuation retains the same source tree and observed destination bindings.
Resumption revalidates the complete batch and exact previous decisions, including
descendants. It never treats a newly read tree as the original frozen source. A changed
source fails that attempt; a changed undecided destination requires a fresh disclosed
conflict before effects. A changed approved overwrite/merge target invalidates its
decision. Unchanged source entries cannot inherit the permission of an old target.

Only a complete resolved plan may reach effects. Once any provider effect, preparation
or uncertainty exists, a late collision stops with that same accumulated outcome; it
must not manufacture the existing effects-empty AwaitingConflict continuation.
No automatic retry or rescan executes newly discovered work.

## Effect and receipt ownership

Extend the existing WindowsLocalTreeCopy traversal to consume the admitted mapping.
Existing directories are entered only through their qualified merge node. New files
and directories use the existing exclusive-create semantics; a late occupied name
never falls back to merge or overwrite. An overwrite leaf awaits WindowsOverwriteCopy
inside the same WindowsLocalIoExecutionBoundary. All tasks belong to the original
gateway execution and cancellation stops the next unit.

Keep identity and membership separate. Before the first effect, the admitted merge
source and destination directories still require their original full identities. During
copy, source entries retain their original full identities. Existing target merge
containers are instead matched by original object component, current exact path,
non-link/local/NTFS/case-insensitive shape and planned direct-child observations.
Their mutable directory timestamps are not mutation authority. This is a new
merge-container observation contract, not ADR-0069's external-ancestor allowance.

Overwrite's internal recovery/stage/backup creation and cleanup therefore do not
cause a new caller-side target-parent reanchor. Each exact leaf retains its independent
original consent and native admission. At final verification, require the original
container object and compare all mapped/retained child evidence and exact membership
around two equal full target captures. Freeze that final full target identity. From
DeleteAsync admission onward no target directory baseline may be refreshed.

Only source deletion uses ADR-0069's immediate direct-parent full-metadata reanchor
after a confirmed owned child removal. No other source baseline, file identity or
original overwrite consent refreshes. An artifact name is not an operation-owned
object. An unconfirmed effect cannot grant deletion authority.

ProviderStepReceipt remains the one transport for completed effects, target uncertainty
and preparations. Add owned source/target-qualified child receipts to this same receipt
so two overwritten descendants retain two independent target states and recovery
artifact sets. Never collapse them into the merge root's Target or lose the earlier
child on a later failure. Child records keep plan order, exact target mapping, skips,
created entries and complete/partial source removals. A merely existing merge root
does not establish that this attempt created any target.

FileOperationEffectJournal and every result presenter consume this same structure.
A parent success cannot replace child uncertainty. Flattening for display must not
duplicate effects or count a skipped/uncertain child as copied or verified. Progress
continues to identify the original requested roots; detailed results identify their
children. Process interruption retains ADR-0095's per-overwrite recovery material;
there is no automatic whole-tree rollback, recovery scan or restart facility.

## Verification and selective source deletion

Migrate the existing VerifiedCopyReceipt and VerifiedCopyEntry directory evidence as
one contract, rather than inventing a second "merge receipt". Directory coverage is
closed: ordinary complete copy retains exact one-to-one membership; admitted merge
records (a) verified mapped children, (b) explicit retained source entries, and
(c) preserved destination-only/conflicting entries. These owned disjoint sets cover
the exact observed direct source and destination memberships. Skips are never
VerifiedFile evidence and cannot be deleted. KeepBoth mappings are accepted only from
the same qualified plan; arbitrary target renaming remains invalid.

Verification checks every selected file's full content and source/target identities,
the mandatory per-file requirements, all covered memberships and original ancestor
objects. A merge-target directory is matched to the original admitted object and the
documented owned-mutation history before its final stable metadata is captured.
Retained destination entries are not read as copied content or claimed to be a
verified replica. No generic subset match, ignored-extra flag or missing-child
tolerance weakens ordinary copy or WSL verification.

Move never uses an atomic directory move for a merge. Its existing DeleteAsync with
DeletionExecutionMode.VerifiedCopy consumes the same qualified tree receipt.
VerifiedSourceDeletion validates the entire receipt first, then revalidates each
selected source and its mapped target immediately before deleting that source.
Retained children participate in remaining-membership checks but not deletion.
Directories are removed only nonrecursively, only when every originally recorded
source child was selected and removed, and only after a fresh exact-empty check.
The existing immediate direct-parent reanchor is extended to include retained members;
unrecorded/new children and replaced directories stop deletion and are never swept up.

A failed/cancelled copy or verification starts no deletion for that root. If source
deletion itself later fails/cancels, report exactly the confirmed removed descendants.
Successful selective deletion with retained children is a distinct typed source-removal
observation; TransferExecution must not append SourceDeleted merely because DeleteAsync
returned success. Ordinary complete moves retain their existing outcome.
Newly discovered source/target files cannot enlarge the deletion set.

The existing final-query-to-path-reopen race, mapped/kernel writer limits and immediate
owned-source-removal-to-parent-recapture interval remain explicit. The new target
container contract additionally cannot distinguish a replacement reusing the same
object component during copy through final verification; directory timestamps alone
are deliberately not a lifetime identity in this interval. Every mapped/retained child
identity and selected file's full content must still pass final verification before
source deletion, and deletion uses the fixed final full target snapshots. This decision
does not claim a frozen namespace, atomic tree merge, universal content snapshot or
rollback guarantee.

## Rejected alternatives

- Delete/replace the destination tree: destroys destination-only entries and exceeds
  consent.
- Allow Directory.CreateDirectory or recursive copy to merge implicitly: loses exact
  target identity, child conflict decisions and late-collision admission.
- Treat verified target membership as an arbitrary superset: authorizes forged receipt
  mappings and weakens the current source-deletion contract.
- Reinvoke FileOperationGateway once per child: bypasses complete-batch preflight,
  reentry ownership and the single cancellation/effect journal.
- Reuse only top-level SourceDeleted/CopyTargetCreated flags: hides skipped children,
  multiple overwrite preparations and partial source deletion.
- Freeze every file for the entire UI interaction or claim no race: impractical and
  stronger than the current native/filesystem observations support.

## Migration and removal

1. Implement immutable plan/coverage/receipt shapes and their negative construction
   and foreign-plan proofs; migrate all consumers together. The capability stays
   unavailable until the full path has been verified.
2. Extend the existing preflight and continuation to qualified descendant decisions;
   extend the existing traversal, verifier and VerifiedSourceDeletion. Preserve the
   ordinary-copy, overwrite and unsupported-provider contracts.
3. Extend the existing conflict/result projection and three shipped resource catalogs;
   reuse semantic resources and keyboard/focus ownership. No new visual system.
4. Reconcile FS-005/007, COMMAND_MODEL, SECURITY_MODEL, GLOSSARY and ADR-0039/0095's
   old merge prohibition only for this accepted scope. Remove obsolete top-level-only
   validation and whole-root-success assumptions in the same migration.
5. Activate the sole capability after required evidence and independent review.
   Main integration uses a draft PR and squash. A further Preview is a separate task.

No new package, project, workflow, gate, threshold, exclusion or suppression is proposed.

## Executable proof

The [implementation and proof plan](../quality/2026-11-28-directory-merge.md) maps each
boundary to its existing owners. Required new cases include nested merge, untouched
destination extras, KeepBoth child mapping, Skip/partial Move, every cancellation
phase, child failure retaining earlier receipts, stale exact-modal owner, forged or
mutable plan/receipt, late collisions, aliases/links, ancestor replacement, changed
retained membership, per-leaf overwrite downgrade and nonrecursive source removal.

Use the existing adversarial registry (ADV-003/004/005/006/007/011/014/016/018/024)
when executable cases land; an ADR alone does not mark those cases implemented.
Include direct ordinary local/WSL/cross-provider consumers because the receipt is
shared. Keep unchanged settings, bookmarks and unrelated UI outside this scope.
Select and preserve behavior, native, coverage, mutation and CodeQL units under
ADR-0061; request full/deep validation only for a specifically unresolved shared
impact. Never synthesize a whole gate or whole-layer mutation score from selections.
