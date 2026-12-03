# Shared preview API and ownership proposal — December 3, 2026

Status: proposed engineering contract for Issue536/533/534 and ADR0097. This is a reviewable
migration specification, not accepted product code. Later sections bind isolated compiled
APIs/native mappings through port690 and current App692; final production adoption remains
pending. Historical evidence sections retain their original scope. The current
[contract proposal](2026-12-03-search-contract-proposal.md) and ADR ledger supersede obsolete
experimental next-step statements without accepting the ADR or a final product default. GitHub issues533/534/536 remain
open with no comments when read on December3. No change to their requested scope is inferred.

## Boundary and exact direction

Use one Application/Preview port, named IContentPreviewPort, with this single operation:

~~~csharp
Task<ContentPreviewReadOutcome> ReadAsync(
    ContentPreviewReadRequest request,
    CancellationToken cancellationToken);
~~~

ContentPreviewReadRequest contains only an already validated FileSystemPath and one
immutable ContentPreviewPolicy. Its sole Create factory accepts those two validated values;
null remains programmer misuse. It carries no selection/query identity, file-list index,
Windows handle, launch callback, clock, mutable options or alternate image/text operation.
The shared host owns exact request/source identity and qualifies every completion again.

Keep the numerical policy separate from settings and UI choices. Its one construction path
groups a shared positive input-byte limit, TextPreviewLimits(character and logical-line
limits) and ImagePreviewLimits(dimension, pixel and chunk limits). These are immutable
validated records, with typed numeric rejection following existing DirectoryReadRequest
practice, no mode flags or raw dictionaries and no method exceeding four parameters.
The selected experimental policy is8MiB input,65,536UTF16 display units,4,096logical lines,
4,096pixels per dimension,4,194,304image pixels and512PNG chunks. These are composition
choices, not API maxima or accepted product settings. The held-reader core uses the same
shared input cap for both interpretations. Supported encoding/format policy is one closed admitted set, not
an arbitrary string allowlist supplied by each caller.

Do not pass DirectoryEntry or a historical native identity as a request guarantee. Completed
read observations mean the bytes actually admitted from one held object. Fresh-open identity,
EOF/cap, strict-prefix interpretation and before/after revalidation keep their existing
meaning. Neither path metadata nor a captured entry proves listing-time bytes or current-at-
paint content. Getter/paint paths must not reread. Existing replacement proof remains scoped.

## Product outcome shape

The proposed ContentPreviewReadOutcome is a closed record hierarchy with exactly these
roles; factories live on the root and return the declared cases, following DirectoryReadOutcome:

| Case | Fields and meaning |
| --- | --- |
| ContentPreviewReadObserved | A ContentPreviewObservation and one ContentPreviewContent. A completed, revalidated held read, including a typed interpretation refusal. |
| ContentPreviewReadNotApplicable | Root syntax or an actually observed Directory/ExcludedPath admission refusal, without byte counts, content or resources. |
| ContentPreviewReadCancelled | No content/resource; cancellation was observed before ownership transfer. |
| ContentPreviewReadFailed | Existing FileOperationFailureKind only; normalized filesystem/provider refusal, including positively established IdentityChanged. |

Observed construction must bind to the same validated request policy. Its observation
factory accepts request/payload count/observed count/end(four parameters) and enforces
EOF:0<=payload<=cap with observed=payload; ByteCap:payload=cap with observed=cap+1. The
cap must leave room for the checked probe count. Its outcome factory checks cross-field
compatibility: image success requires EOF; recognized image input-limit requires ByteCap;
image parser/native outcomes require the complete admitted input that actually reached
those producers. Image extent is derived from the lease, never a separately supplied size.
Text display length cannot exceed the same policy; Full display alone does not imply EOF.
Zero-byte EOF maps to empty successful text, not an incomplete signature or image result.
These structural checks do not certify the truth of native I/O; the adapter's bounded read
and provenance tests do. Get-only fields and closed factories prevent record copying from
manufacturing a different invalid combination. Failed result construction leaves a provisional
lease with its caller; transfer occurs only after successful construction/return, so the
adapter's finally remains responsible for that refusal path.

Cancelled is produced only by the operation's explicit owned cancellation boundaries.
The native-read boundary may translate its own framework cancellation after verifying the
requested token; pure ranking/decoder stages report their own explicit cancellation state.
The shared lane consumes that typed completion. It does not infer cancellation from any
OperationCanceledException escaping arbitrary worker/callback/render/cleanup code, even
when an exception happens to carry the current token. Token equality alone cannot establish
where an exception originated. Foreign/default/unrequested or callback/cleanup cancellation
exceptions remain original faults. Resource retirement must finish before a typed Cancelled return.
If cancellation and an independent fault coexist, the fault wins and remains observable.

Historical App523 did not prove that stricter contract: PumpLane consumes any OCE after its
active token is requested. This is a concrete migration gap, not permission to treat its
broad catch as accepted cancellation proof. The later537typed-boundary correction and613adoption address that isolated defect; current
679preserves them. Final migration must keep this provenance distinction, not substitute
a token-only guard. The original failing cases retain their scope.

ContentPreviewObservation is platform-neutral: admitted payload-byte count, actual positive-
read EOF/byte-cap fact and the corresponding observed-byte count, whose cap probe is explicitly
not interpreted payload. It exposes no WindowsTransferPathLease, VerifiedEntrySnapshot,
WindowsLocalHandleFacts, file identifiers, native timestamps or SafeFileHandle. Those stay
inside Infrastructure and its focused diagnostics/tests. Returning an observation is not
returning a capability to reopen, mutate or trust the file later.

ContentPreviewContent is another closed hierarchy of interpreted facts. Proposed case
meanings are listed below; the final one-type-per-file names must preserve these distinctions.
There is no public arbitrary diagnostic string that the UI parses into a state.

| Interpreted fact | Contract and projection |
| --- | --- |
| Text content | Immutable string, closed recognized UTF8/UTF16LE/UTF16BE encoding, and closed display-end(Full/Characters/Lines). Reader EOF/cap remains independent in the observation. Empty EOF text succeeds. |
| Image content | Validated image extent and one PreviewImageLease containing tightly packed straight RGBA8 bytes; no platform-native object crosses the port. |
| Incomplete signature | The observed prefix is not sufficient to identify the supported interpretation; it is not proven corrupt image data. Reader EOF/cap remains visible. |
| Text invalid / binary / unsupported encoding | Three separate facts; no refused partial text leaks. Invalid means failure of the supported strict text rules, not universal file corruption. |
| Image input limit | A recognized image cannot be decoded as complete while the actual read ends at the cap. No partial image or text fallback. |
| Image invalid / unadmitted / resource limit | Detector-derived distinctions remain separate. Resource-limit kind distinguishes dimensions/pixels/chunks; unadmitted does not certify the unexamined variant. |
| Image decoder refusal / mismatch | Reviewed native payload-call refusal or disagreement with validated image facts; distinct from parser-proven invalid data and ordinary filesystem refusal. |

PNG detector details, byte offsets, unknown chunk bytes, WIC call names/HRESULTs and native
pixel-format GUIDs remain Infrastructure-private diagnostic facts. Application receives the
closed semantic category and any explicitly specified neutral limit/extent facts, not the
prototype's NativeRejection or NativeImageMismatch records. Tests must bind every private
producer category to the public projection, preserving exact producer provenance in the
retained test evidence. No automatic diagnostics/logging or external transmission is added.
Unknown/allocation/programming/callback/cleanup faults still escape as original exceptions
through the existing work owner; this projection must never broaden the reviewed expected-
native-failure table. In particular, a thrown callback IOException is not a filesystem failure.

The prototype's ContentValue.InputLimit for a decoder supplied more bytes than its declared
cap is not an extra normal reader outcome: the real core cannot return that oversized
payload. At final adapter composition, treat a violated core/decoder size invariant as a
defect and test the construction boundary separately. Actual ByteCap remains an expected
observation; text may show its validated bounded prefix and recognized PNG reports its input
limit. Never remove actual file-limit reporting under the guise of this internal distinction.

Non-file source candidates(command/bookmark/history) have an Application-owned no-content
observation and need no file port. Current613/679passes captured directory candidates to
the port for fresh admission: listing kind alone is not a durable current-target guarantee.
Do not silently migrate a source-kind directory shortcut as equivalent behavior. At the port, Root follows
validated provider-root syntax only and proves no existence or availability. A captured file
replaced by a directory/excluded path before reading is classified from actual fresh held-
chain admission as ContentPreviewReadNotApplicable, never from stale entry metadata.
ExcludedPath describes an excluded entry or ancestor shape; it does not identify a symbolic
link or a reparse tag. Non-root unsupported providers keep canonical ProviderUnavailable.
Other native failures stay canonical. The view can distinguish NotApplicable from
Failed(ProviderUnavailable) without inventing a parallel provider failure type.

## One image resource owner, separate from immutable session state

PreviewImageLease is a sealed reference-type resource owner in Application/Preview. It is
not a record, session snapshot or second controller. Its one Create path takes validated
extent plus caller-supplied pixels, validates exact byte count and takes a private copy once.
It never retains caller-mutable memory. The decoder's temporary RGBA array stays adapter-owned
and is released after transfer; existing copy costs remain explicit until measured again.

Its public surface is read-only Extent/ByteLength, CopyTo(Span<byte> destination) and
IDisposable.Dispose. CopyTo requires exactly the declared destination size and checks live
ownership while copying under the same lock as Dispose. Dispose retires the private reference
idempotently; all later copies throw ObjectDisposedException. Concurrent copy versus retirement
must either finish a complete copy before retirement or refuse without writing; no partial
interleaving, raw array/Memory/Span return, mutable collection or synchronization object is
exposed. Already completed consumer copies remain their caller's data. No immediate GC,
zeroization, heap/native bound or revocation of those consumer copies is promised.

The immutable Image-content record can reference this lease as an explicit ownership result,
not as deeply immutable pixel state. A record copy aliases the same lease; it creates neither
a second pixel buffer nor a second independent lifetime. The shared lane is the sole disposing
owner after transfer. Other code may describe/copy it only while that owner is live. No lease,
IDisposable, native renderer or content payload enters CommanderSnapshot, SelectionState,
SelectionResults, candidate records, settings, public selection observations or cached query
preparation. Those contain only immutable descriptive facts. This keeps the existing ARC-004/
CS-007 state rule; resource ownership is explicit, as with existing disposable service owners.

The adapter owns every file/native wrapper and provisional pixel result until all revalidation
and cleanup succeeds and the returned task transfers the completed result. Failure/cancellation
before transfer retires it exactly once. The existing content lane owns the accepted result,
preparation and any WinUI renderer; it retires stale/untransferred results, detaches Image.Source
before renderer disposal and drains before action/Stop/settings. Do not add a finalizer, global
cache, finalizer-dependent COM release or a compatibility reader to implement this contract.

The public port returns no native resources. WinUI SoftwareBitmap/SoftwareBitmapSource and
RGBA-to-premultiplied-BGRA projection belong at the executable framework boundary; native image
decode stays in Infrastructure. Session/state/availability decisions remain in Application.
The current terminal-fault notification stays within the same existing lane and painter.

## Placement and atomic migration

| Location | Change and ownership |
| --- | --- |
| Application/Preview | The sole read port/request/policy, closed semantic outcomes/observation, neutral image lease and supported numeric/encoding facts. No filesystem/native/UI imports. |
| Infrastructure.Windows/Preview | One Windows adapter, held-reader reuse, strict text/format interpretation, native expected-failure projection and internal diagnostic provenance. |
| Presentation.WinUI/Preview and existing Lifecycle | Deterministic localized projection and existing AsyncWorkOwner coordination; no file access, COM or new state owner. |
| App framework boundary | Existing shared window owner, current painter, native bitmap preparation/attachment, semantic resources and approved input/layout. |
| Existing Application/Sessions | One SelectionSession replaces original selection owner/consumers atomically; ordinary palette/context/bookmark/navigation routes remain. |

No new project, package, mirror controller, V2/Legacy wrapper or production test seam is
proposed. Existing architecture directions and one primary type per file remain. Every public
abstract record must use the ADR0073 external concrete-case closure member; metadata and
ownership types need XML contracts, exact factories, no primary constructors/enum flags,
nullable suppression or arbitrary generated artifacts. Split by these named responsibilities
before CS-013 ceilings; do not move a giant experimental Program class into production.

## Required proof before adoption

528 freezes26direct source/rule references and binds the existing525 audit. This unit performs
source/diff/link review only: no product changes, build, runtime suite, coverage or CI. Existing
native/text/lane experiments are evidence for their original inputs, not a compiled public API.
The next isolated contract proof should establish the following before final migration:

1. Factories reject impossible numeric, extent, byte-count and result combinations. The neutral
   public API compiles with correct layer references and ordinary external code cannot add
   concrete record cases or reach mutable backing storage through copy/collection aliases.
2. Source-buffer mutation and destination mutation cannot change lease pixels; alias disposal
   invalidates all aliases, repeated retirement is safe, and synchronized copy/retirement has
   the two permitted outcomes. Test controlled ordering rather than timing-based races.
3. Every current reader/decoder/refusal producer maps to the proposed public cases with its
   exact precedence, while native implementation details cannot enter Application signatures.
   Filesystem normalizer scope, unexpected exceptions and actual before/after mismatch remain.
4. Expected cancellation originates only in the owned read/ranking/decoder boundaries. Foreign,
   default and same-token callback OCEs during retirement remain faults, while genuine requested
   cancellation still drains and allows the newest pending request.
5. Final composed host keeps the one result owner and immutable observation boundary through
   success, stale result, preparation/paint failure, both-lane Stop and settings. Tests and
   conformance/threat mappings migrate with their owning production code.

Practical initial image formats, final numeric/provider policy and the requested Claude
/design Canvas handoff remain decisions to settle. Physical keyboard/IME, text scroll/focus,
clipboard, accessibility/DPI/localization and actual image scaling/metadata behavior remain
separate requirements of533/534/536. No final styling or input binding is invented here.
All unfinished536 artifacts and original failures remain; ADR0097 stays proposed.

## Later cancellation-origin proof

[App537](../quality/2026-12-03-search-cancellation-origin.md) now addresses the historical
App523 broad-OCE gap. The existing lane consumes closed producer completions; arbitrary
callback/cleanup exceptions remain faults even with its requested token. Filesystem read
normalization also moves inside the exact fixed native call. Selected84logical cases/
302conditions include original-failure controls, actual-token replacement proof and a real
native-read/access-refusal leaf. All failures and selector/sequencing corrections remain.
This is isolated composition proof, not acceptance of the proposed public API or ADR.
Factory/record closure/image ownership, formats/defaults/Canvas/input and migration remain open.

## Partial neutral image contract proof

[Contract543](../quality/2026-12-03-preview-image-contract.md) compiles nine public neutral
limit/extent/lease types inside the existing537 experimental Application. Its lease surface
uses Extent and ByteLength; dimensions are immutable facts on Extent, avoiding duplicate
stored dimensions. Positive numeric validation and Int32 RGBA representability are structural
constraints only, not final product defaults. Extent does not retain policy identity, so
Observed construction must still recheck it against the same request policy above.

The partial owner/factory proof passes163runtime conditions and19combined external compiler
checks, with three omission controls and the original diagnostic-expectation failure retained.
All435existing experimental Application files match537; production equivalence or complete
IContentPreviewPort/outcome/adapter adoption is not claimed. These remaining types and their
cross-field/provenance proof are next. Canvas/input/format/default/migration prerequisites
remain, and this proposal/ADR is not accepted by the partial proof.

## Neutral port/outcome contract proof

[Contract574](../quality/2026-12-03-preview-outcome-contract.md) now compiles the complete
neutral factory shapes in isolation: one IContentPreviewPort and53public types/3internal
validators, with observation retaining the exact immutable policy. Numeric factories keep
typed rejection; impossible trusted-producer combinations in Observed throw ArgumentException
and leave a provisional image with its caller. Internal RequireLive rejects an already retired
lease at that instant, without promising safety against arbitrary concurrent external disposal.

The text contract now checks EOF exactness/BOM, required omitted content, character-before-line
precedence and actual capped CR/incomplete-prefix count bounds. Two independent-review findings
are reproduced and corrected, with original12false accepts and6UTF16false refusals retained.
Final575accepts2,565actual decoder outputs and16explicit tail witnesses while refusing all12
negative combinations. Public closure/immutability adds94new external checks. Scoped CS-013
has0findings/14unresolved invocations; it is not whole-repository acceptance.

This completes the isolated public shape/count/ownership experiment, not the native adapter
mapping or actual host migration. Concrete producer provenance, exact requested policy versus
prototype numeric/format constants, provisional-resource cleanup and owned cancellation must
still be composed. App537has not adopted the types. All practical format/default/provider,
Canvas/input/IME and atomic migration requirements remain; ADR0097is not accepted here.

## Native producer mapping proof

[Port593](../quality/2026-12-03-preview-native-port.md) now connects the unchanged491-file
API574Application to the existing native reader and strict text/PNG producers. One request
policy reaches every stage, without the old private text or pixel-owner limits. The same
neutral image lease remains provisional through native facts/path revalidation and public
result construction; owned cancellation and independent faults retain their distinct paths.

A root-request defect and shared diagnostic-counter false faults under two overlapping
native reads are reproduced and corrected. Sixty selected logical cases, three omission
controls and independent source/native-result review support this isolated mapping scope.
Final image/ownership units run against the corrected native owner; unchanged text and
read-boundary units are reused explicitly. All original failures remain.

All884composed App537inputs and1787productinputs remain unchanged. That App has not adopted
this port. Roots still use the candidate's ProviderUnavailable grouping; final target/provider
distinctions, practical formats/defaults, Canvas/input and atomic owner/host migration remain
unaccepted. Large structural policies do not guarantee allocation, native memory or latency.
This proof does not accept ADR0097or authorize production activation.

## Target classification refinement

[Target599](../quality/2026-12-03-preview-target-classification.md) now makes the proposed
target distinction concrete in the isolated API/native port. ContentPreviewReadNotApplicable
contains one closed Root/Directory/ExcludedPath reason. Root is validated syntax across
providers, not an OS observation. The other two come only from actual existing held-chain
admission; same-type callback exceptions remain original faults. ExcludedPath makes no
symbolic-link/tag/ancestor-identity claim. Non-root remote paths and other native refusals
retain canonical failures. No path-based fallback or additional native open is added.

25native/factory cases,16external compiler probes and three omission controls support this
scope. The original grouping and diagnostic-expectation failure remain; refusal rows with
empty read-handle lists are not measured retirement evidence. Independent source/result
review requires no correction. App537/product remain unchanged. This supersedes the earlier
root ProviderUnavailable grouping only in the proposed isolated contract; practical formats/
defaults, Canvas/input and atomic migration/ADR acceptance remain open.

## Neutral port adoption in the experimental window

[App613](../quality/2026-12-03-preview-port-window.md) now atomically uses target599's
public port/lease through the existing shared content owner and renderer. View facts contain
only immutable text/counts/extent/refusal categories; native diagnostics and image ownership
stay behind their boundaries. Fourteen actual-window processes prove48cases/211conditions,
with two compiling ownership omissions and original reference failures retained.

This supersedes the earlier statement that App537has not adopted the public API only for
the current613experimental composition; product sources remain unchanged. Directory candidates
currently receive fresh port admission, not a source-only no-I/O shortcut. Neutral receipts do
not expose the old private native identity, and prior timing/live-memory claims are not
transferred. Practical formats/defaults, Canvas/input and final production/ADR acceptance
remain open. No successful evidence is repeated solely because the proof hooks/build changed.

## RGB PNG extension in isolation

[Port624](../quality/2026-12-03-preview-rgb-png.md) adds noninterlaced8-bitRGB alongsideRGBA
without changing the public API/lease. IHDR/IDAT/IEND remain the only admitted chunks.
Native dimensions/channel width must match the parsed header; RGB expands to opaqueRGBA
inside onebuffer, while RGBA retains alpha.40cases/167conditions and explicit corruption
controls establish this narrow increment. App613has not adopted it. Practical ancillary
formats/defaults and final migration remain decisions, not implied general PNG acceptance.

## Bounded PNG metadata profile

[Port635](../quality/2026-12-03-preview-png-metadata.md) extends624with small known uncompressed
PLTE/sRGB/gAMA/cHRM/sBIT/pHYs chunks, standard color values and positive square-pixel density.
It validates order/size/duplicates and uses the same private snapshot/decoder/API. Other
metadata remains explicitly unadmitted.111cases/394conditions and three corruption controls
support this narrow profile; there is no general PNG/display color-management promise.
App613has not adopted it. Practical limit measurements and final defaults are next.

## Strict input batching and provisional larger limits

[Port649](../quality/2026-12-03-preview-png-input-batching.md) preserves the runtime-sensitive
complete-zlib check with four guarded final bytes while batching the earlier input. Old/new
280cases match; corruption controls expose actual false accepts when either guard is removed.
Same-harness noisyfullHD median improves1438.64→275.83ms.8MiB/4096/4194304/512limits remain a
candidate pending CRC response/cost work and App adoption. No public API/format expansion,
hard native-memory guarantee or product/ADR acceptance follows from these isolated results.

## CRC responsiveness and shared default boundary

[Port659](../quality/2026-12-03-preview-png-crc.md) preserves649's strict input while checking
owned cancellation every4096CRC positions and using two nibble updates.21CRCcases plus
unchanged280fullcases pass; controls catch missing cancellation and a corrupt constant.
Same-harness noisyfullHD median falls275.83→94.78ms; this is not a latency or memory bound.

The proposed8MiBMaximumInputBytes applies to both images and text. Large text, invalid tails,
binary/control input and character/line limits must be measured before this becomes a
selected default. App613retains599native code/old limits until atomic adoption. Final
formats/design/migration/ADR acceptance remain open; no new public API or content route.

## Selected experimental limits after shared text proof

[Proof666](../quality/2026-12-03-preview-shared-defaults.md) establishes100actual-port reads
and1100conditions for16large text files, with exact bytes/display and late-invalid detection.
Input and private snapshot remain separate costs: candidate medians16.29–16.42MiBallocated
and34.46–97.20ms on these files, with no whole-process or latency guarantee.

Select8MiBinput,65536UTF16displayunits,4096lines,4096perdimension,4194304imagepixels and512chunks
for the next experimental App. This supersedes the candidate-only numeric decision above;
it does not change the neutral API maxima or accept a product default. App613retains old
values until atomic import of659and focused window evidence. Format profile and pending
Canvas/input/IME/final source/threat/conformance/ADR boundaries remain unchanged.

## Selected limits composed in App669

[Actual-window proof669](../quality/2026-12-03-preview-default-window.md) now adopts659's exact
port and the selected experimental numeric policy.23cases/186conditions confirm image/text/
refusal projection, current input counts and large-image stale/Stop retirement through the
same owners. Independent source/binding/oracle review finds no mandatory correction.
This supersedes the statement that the current App retains599/old limits. Product defaults,
Canvas and ADR0097 remain unaccepted. Single managed-paint timing suggests next measuring
renderer phases; it does not establish universal performance or a whole-process memory cap.

## Renderer copy refinement and diagnostic separation

[App679](../quality/2026-12-03-preview-render-storage.md) retains the same neutral lease/port
while converting its one private renderer copy in place. All component/alpha pairs and the
original RGBA owner remain exact; current-image and Stop ownership are unchanged. One
pixel-sized managed array is removed, without a whole-process/native-memory guarantee.

Its measured managed-paint times still include proof-only BGRA SHA256. Attribution680 shows
that hashing dominates much of the recorded CPU region. Final migration must omit proof
hashes/clocks/bridges and assess actual product responsiveness separately; these diagnostic
measurements do not accept a product SLA, final design or ADR0097.

## Source-generated native buffer preparation

[Native marshalling692](../quality/2026-12-03-preview-native-marshalling.md) replaces the two
authored unsafe/fixed buffer calls with source-generated array marshalling, preserving the
same native ABI and explicit owner.690/691/692pass52selected case completions/243conditions;
693binds1,985source observations/20DLLpairs/0workers and unchanged product inputs. Generated
stubs forward existing sizes without adding arbitrary-length validation. Independent694finds
no mandatory correction. CurrentApp692/port690 supersedes679/659only at those two native files;
final product placement/conformance, Canvas/input and ADR acceptance remain pending.
