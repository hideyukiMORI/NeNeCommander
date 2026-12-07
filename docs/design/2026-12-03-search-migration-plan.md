# Search and shared preview migration plan — December 3, 2026

Status: engineering preparation for Issue536/533/534 and proposed ADR0097. This plan is not
permission to activate product behavior before the ADR/design/input prerequisites. Current
experimental source is App692 with port690; product main8f1c0f5 remains unchanged. The
[ADR ledger](../adr/0097-bounded-search-selection-and-preview.md),
[contract](2026-12-03-search-contract-proposal.md) and
[API](2026-12-03-preview-api-proposal.md) own the proposed behavior.

## December 7 composition checkpoint

The opening inventory describes its December3baseline. Current normal Draft sources are
e55e5da over accepted main620/f63f2fc. The selection drain migration is complete locally;
actual window composition remains isolated candidate197, not normal activation. App/native
builds and seven203cases/156conditions pass; [the quality record](../quality/2026-12-07-selection-window-composition.md)
binds all current sources and preserves original failures and static-analysis limitations.
The candidate groups immutable command/content dependencies and composes the existing pane,
selection and render owners in App; it adds no input/view/design acceptance. Complete the
pending design/ADR0097 and final feature/security prerequisites before normal adoption.

## Original source inventory


Read-only685 verifies all950pre-build App679 inputs and1,787product inputs, with zero product
diff. It compares actual files, rather than treating a successful experimental build as
repository conformance. No new build, behavior test, coverage or mutation is executed.

| Copied layer | Exact files | Changed existing files | Experimental-only files | Missing product files |
| --- | ---: | ---: | ---: | ---: |
| Application |420|8|65|2(project/lock files)|
| Presentation |152|3|1|2(project/lock files)|
| App |181|6|48|0|

These are file correspondence counts, not product-edit counts or test scores. The source also
contains56Checks files mixing experimental behavior, native adapters and test infrastructure.
The inventory records155lexical review locations; that is neither an exhaustive semantic
scan nor155conformance failures. All paths and hashes are in migration-inventory-685.json.

The experimental projects use fixed retained DLL paths, different project references and
App-to-Checks/test friendship. They are necessary provenance of that experiment, not an
approved product graph. Keep the existing five product projects and allowed references;
product must not reference a test assembly or an evidence path. Preserve central pinned
packages, locked restore, ordinary startup and repository analyzer settings. No new package,
project, arbitrary generated output or rule suppression is proposed.

## Atomic ownership and source placement

| Existing experimental responsibility | Intended owning location and required treatment |
| --- | --- |
| Application SelectionSession, source/candidate/query/result/pending states | Existing Application/Sessions. Rename the old CommandPaletteSession/State/Closed files to their actual Selection types in the same migration. Keep the original CommandPaletteOpen surface and one validator; update every Commander/transient/input/view/test consumer together. Split multi-type candidate/source/picker files into one primary type per file, add exact XML contracts and keep external concrete-case closure. |
| Selection command labels and availability | Existing Presentation/Commands. Retain SelectionCommandProjection's exact original candidate authority and localized catalog data; final view/hints use resource keys. Relevance across title/shortcut fields stays explicitly specified, not accidental layout concatenation. |
| Matching, ranking, preparation, work limits | Application's proposed Search concept. Move pure algorithm/request/result/preparation ownership out of the experimental Program. Replace record structs, enums, nullable mode switches and public constructor shortcuts with repository-compatible closed reference types. Preserve lossless UTF16, canonical ties, whole-query limits and exact source identity; do not create another selection owner. |
| IContentPreviewPort and58Preview source files | Existing Application/Preview. Keep exact-policy factories, typed counts/refusals/limits and one neutral PreviewImageLease. Recheck public XML/closure/aliases under real build settings; resource leases remain outside public session/view snapshots. No native diagnostic provenance crosses this port. |
| WindowsContentPreviewPort, held reader/read I/O, target/refusal mapping | Infrastructure.Windows/Preview. Reuse existing WindowsLocalIoExecutionBoundary, drive admission, WindowsTransferPathLease and native facts without a second open/revalidation route. Keep unexpected callback failures outside filesystem normalization. Exact-cap extra byte is an observation, not interpreted payload. |
| Strict text interpreter, PNG parser/metadata/guarded stream/native decoder | Infrastructure.Windows/Preview, split by named responsibility. Preserve supported policy, exact snapshot/termination, cancellation origin and native call/code classification. SEC-014 prohibits the current handwritten unsafe/fixed/pointer forms: replace them with source-generated byte-buffer marshalling signatures/calls in Infrastructure and retain unique COM retirement. Prove actual RGB/RGBA buffer length/contents, call-qualified errors and cleanup across that changed ABI adapter; moving the old unsafe code alone is invalid. Do not migrate counters, injection callbacks or historical baseline decoder implementations. |
| UnifiedHost/PumpLane/Payload and publication reconciliation | Presentation orchestration around existing AsyncWorkOwner and the Application SelectionSession. Split source projection, lane lifetime, exact publication and ordinary/action/Stop coordination by responsibility without a second state machine or dispatcher. Framework-free logic stays testable in Presentation. Both lane Stop operations start before awaiting either; every error and actual drain remains owned. |
| CommanderRenderWork asynchronous initial paint join | Existing Presentation/Lifecycle.679 differs from main by Action-to-Func<Task> rendering join, retaining deferred reentrant painting. This is a real behavior/signature migration, not an unchanged607copy. Preserve accepted607failure ownership and add the directly affected delayed/reentrant join proof to the product test owner. |
| PreparedRender, shared current painter and native bitmap attachment | App framework boundary. Keep one private RGBA copy converted in place, await preparation, qualify current request, detach Image.Source before disposal. Strip SHA256/clocks/timing fields, proof histories/holds and test-entry bridges. Do not move business decisions into code-behind. |
| Probe/fixture programs, fault plans, measurements and observations | Tests or retained D evidence only. Migrate behavioral assertions to the matching MSTest tier using controlled barriers and existing declared ports; retain non-gate native/UI/performance evidence separately. Never ship SelectionAppEntry, IWindowSelectionRuntime proof methods, synthetic fixtures or process/path diagnostics. |

The words Search/Preview name product concerns, not broad utility folders. Final glossary
and ownership descriptions change atomically with approved source. The exact class list is
derived from responsibilities and CS-013 ceilings; a large Program split into partial files
would still be one oversized type. No artificial interface is added solely to make each
private loop injectable. Tests must use actual owning contracts, existing friend access or
an explicitly justified adapter boundary.

## Proof that moves with each boundary

| Boundary | Required final proof; existing evidence to reuse only when relevant inputs remain exact |
| --- | --- |
| Source/action migration | Original palette/context behavior plus four source types, private bookmarks/history, stale/result A-B-A, public collection aliases, both-lane drain and final dispatch revalidation. Current Application230/host249/localized277/App294 provide causal cases, not a substitute for real project conformance. |
| Ranking | Lossless scalar/unpaired-unit matching, stable rank/highlight oracle, source/query/work caps, cold/warm equality, cancellation and retired preparation. Keep original defects/controls and unchanged oracle datasets; public representation changes need affected tests again. |
| Port factories/lease | Numeric and cross-field rejection, EOF/BOM/display precedence, external concrete-case closure, exact producer mapping, immutable storage/alias retirement and controlled CopyTo-versus-Dispose ordering.543/574/575/599 retain their scope. |
| Native content | Real held-path/no-follow/current-drive admission, capped/growing/shrinking input, same-handle facts and exact identity refusal; strict text tails and all admitted PNG/refusal classes; provisional ownership, recognized native refusal versus original callback/cleanup faults, cancellation/drain.593/599/624/635/649/659/666 provide reusable case definitions and original failures. |
| Shared host/view | Exact current result painting, invalidation, terminal notification, initial/deferred rendering failure, old/faulted owner retirement, source changes and Stop/settings.613/669/679 provide finite hidden-window evidence and exact relevant-source correspondence. New production source layout/graph cannot be accepted by old DLL hashes. |
| Input/design | Approved source/query/list/preview/limit/wait/failure layout, three locales, narrow/DPI/high-contrast/accessibility, text scroll/copy and image sizing. Physical keyboard/focus/IME requires an identified isolated desktop/session/VM. Existing programmatic composition/key seams prove neither physical keys nor subjective responsiveness. |

At final adoption update existing adversarial mappings for link/drive admission(ADV-003/024),
canonical refusal(ADV-017), diagnostic privacy(ADV-010), input ownership(ADV-013), exact/reentrant
action authority(ADV-014) and source snapshot ownership(ADV-016) where the actual change applies.
Untrusted content validation/resource exhaustion and stale content publication need explicit
stable threat mappings and owning tests; allocate/reconcile those IDs in the actual adoption
change, not as fictional active gates here. Do not reclassify read-only observation as the
existing mutation-consent guarantee. New custom conformance checks need positive/negative
proofs through the existing eng/prove-gates.ps1 and GATE_PROOFS record.

This is a substantial shared-contract change with a new untrusted-content decoder boundary.
After the final approved migration, request the canonical gate and security-sensitive deep
review once for the required impact; a successful deep review includes the full gate. Keep
existing coverage/mutation thresholds, locked dependencies, CodeQL alert readback and exact
source/binary bindings. Focused preparation tests do not replace that final proof. Reuse a
successful unchanged input set; do not rerun because of commit, push or review alone.

## Work that can proceed while the design destination is pending

1. Native generated-buffer preparation is completed within690/692's isolated scope. Prepare
   Application selection/ranking source shapes under actual repository language/analyzer
   rules, keeping692/690and original659/679as controls. This is engineering preparation,
   not production activation or final visual/input implementation.
2. Port the corresponding owning tests and remove proof-only dependencies from that isolated
   unit. Run only its changed model/source/consumer boundaries, then verify exact source and
   result correspondence. Do not repeat the unchanged full native/image/performance matrices.
3. Reconcile the final proposed architecture and source plan with the Canvas handoff and
   isolated physical-input results when the pending destination/environment is available.
   Then accept/migrate atomically through the ordinary Issue/PR path and required gates.

The original inventory685 remains scoped to679. Native marshalling690/692now completes the
isolated two-call replacement only; source/model/graph migration is still pending. No new test/CI or cleanup runs. All unfinished source/output/original failures remain.
Standing normal repository publication authorization remains, but product/design acceptance
cannot be inferred from it. No additional permission question or repeated Canvas request is
introduced by this plan.

## Reconciliation evidence

Permanent D:/NeNeCommander/evidence/search-preview-20261203 contains
reconcile-proposal-684.py/proposal-reconciliation-684.json and
inventory-migration-685.py/migration-inventory-685.json.684 updates obsolete current-proposal
numbers and classifications;685 verifies exact950experimental/1,787product inputs and the
file/graph inventory. Historical quality records retain every earlier failed attempt and its
accepted scope. The following document readback binds links, diff and current records; normal
commit hooks remain. This is source/document review, not an independent review or runtime gate.

Independent read-only review688 requires and verifies two corrections: prohibit migration of
handwritten unsafe/pointer buffers under SEC-014, and separate PNG required structure from
metadata once/before-IDAT rules. Final review finds no further mandatory correction. It
rechecks950App679/1,787product/511port-import hashes with no builds or behavior reruns.
Final document/link readback687b preserves original687and the correction record.

## Completed native preparation, remaining source shapes

[Native marshalling692](../quality/2026-12-03-preview-native-marshalling.md) replaces the two
authored unsafe/fixed buffer calls with source-generated array marshalling, preserving the
same native ABI and explicit owner.690/691/692pass52selected case completions/243conditions;
693binds1,985source observations/20DLLpairs/0workers and unchanged product inputs. Generated
stubs forward existing sizes without adding arbitrary-length validation. Independent694finds
no mandatory correction. CurrentApp692/port690 supersedes679/659only at those two native files;
final product placement/conformance, Canvas/input and ADR acceptance remain pending.

The first interop preparation in the continuation list is now complete within that isolated
scope. Next prepare Application selection/ranking source shapes under actual compiler rules;
retain692as current source and previous baselines. No full product conformance is inferred.

## Application compiler/model preparation

[Candidate704](../quality/2026-12-03-selection-model-preparation.md) now uses actual Application/
Domain project and root compiler settings. Selected237MSTest,21compatibility cases/98conditions,
30external compiler probes and preview model boundaries pass, with exact audit715 bindings.
FullApp692 remains unchanged. This is a partial source-shape preparation, not final adoption.

The next concrete work is an immutable selection context containing current panes, settings
and input ownership to resolve five5/6-parameter methods without moving capture before external
enumeration. Then separate CommanderSession selection orchestration while preserving its one
canonical immediate dispatch path; it currently measures365logical lines and cognitive13.
All seven findings and91unresolved invocation observations remain in714. Further CS-014/source/
conformance and owning-test migration remains necessary even after these measured fixes.
