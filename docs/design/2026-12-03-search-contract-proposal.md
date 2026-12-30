# Search and shared preview contract proposal — December 3, 2026

Status: current reviewable proposal at19:43JST for Issue536 and proposed ADR0097. Current
experimental composition is App692 with port690, differing from659in two native files. This accepts no production behavior,
product default or final design. Earlier composition sections below are historical; the
current ADR ledger, this contract and the API proposal state the intended next migration.

[Issue536](https://github.com/hideyukiMORI/NeNeCommander/issues/536),
[text533](https://github.com/hideyukiMORI/NeNeCommander/issues/533) and
[image534](https://github.com/hideyukiMORI/NeNeCommander/issues/534) remain open in readback620,
with no comments.534requires declared formats, sizing/information and invalid/large/failure/
cancellation/resource behavior; it mandates no particular JPEG/PNG format list. Detail538's
lazy metadata/animation/timezone contract is separate. No unsolicited external fetch follows.

## Search scope and one authority

Use four existing captures: active pane currently visible loaded items, commands, bookmarks
and recent locations. Preserve filtering/hidden-item policy, partial/retained listing facts,
canonical source order, localized command availability and exact pane/settings/history owners.
Opening/querying does not enumerate recursively or read file content for matching. A loaded
UNC/WSL row can be ranked without enabling its content preview. Submission drains both lanes,
rechecks exact current authority and invokes the existing canonical action once.

The ranking proposal remains10,000candidates,32,767UTF16 units per label,128per query,
4,194,304total label units,50,000,000logical work ticks and2,048ticks per slice. Source owners
retain their existing10,000listing/128bookmark/100history bounds and finite command catalog.
No source is silently trimmed. Limit outcomes publish no partial or old query as complete.
One exact-source preparation and one active/latest-pending request per lane retain ownership;
close/replacement clears host roots before callbacks while actual work still drains.

The [source measurements](../quality/2026-12-02-search-source-limits.md) and
[resource ledger](../quality/2026-12-03-search-resource-ledger.md) support those proposed bounds,
not current product latency. Caller-owned immutable snapshots may outlive the host. There is
no combined heap bound, detached worker, time-based success or new source admission mechanism.

## Content boundary and observation promise

Use the single IContentPreviewPort defined by the [API proposal](2026-12-03-preview-api-proposal.md).
A request contains one validated FileSystemPath and immutable ContentPreviewPolicy. The same
shared content lane serves pane/picker and requalifies exact request/source identity before
publication. The port neither ranks/selects nor launches/navigates/updates settings/renders.

The initial adapter preserves existing current local-drive admission, NTFS no-follow full
held-chain checks, one read handle, before/after facts and final path revalidation. It has
no path-based fallback. Validated provider-root syntax returns NotApplicable.Root without
claiming OS existence. Actual held admission distinguishes Directory/ExcludedPath; the latter
identifies neither a particular link tag nor its terminal/ancestor. Captured directories
currently receive fresh port admission. Unsupported non-root remote providers and remaining
filesystem refusals use canonical FileOperationFailureKind. No credential/retry route is added.

Returned content is an immutable completed-read observation, not listing-time identity or
current-at-paint/continuous/atomic filesystem truth. The same held object supplies bytes,
actual EOF/cap and facts. Detected changed/ambiguous state prevents success. A current typed
refusal may still be displayed. Getters/repainting do not reread; a new admitted request does.
See [replacement proof429](../quality/2026-12-03-search-observation-time.md).

Closed outcomes distinguish Observed, NotApplicable, Cancelled and Failed. Observed contains
immutable payload/observed byte counts, exact request policy, EOF/cap and one interpreted fact:
text plus encoding/display end; image extent/owned lease; incomplete signature; text invalid/
binary/unsupported encoding; image input/resource/unadmitted/invalid/native refusal/mismatch.
Failure means the existing canonical filesystem/provider category; IdentityChanged requires
actual detected mismatch. Invalid text is not a universal corruption or file-format verdict.
The [API proposal](2026-12-03-preview-api-proposal.md) owns exact factories and cross-field law.

Cancellation must originate in an owned producer boundary and complete retirement before
return. A callback/cleanup OCE remains a fault even with the requested token. Independent
faults take priority and preserve original identities; a lane observes stale faults as well.
Native refusals use only the reviewed five-code/six-payload-call policy. Construction,
unknown/allocation/programming and thrown callback/cleanup faults stay failures. Do not
reinstate App452's blanket COMException or App523's broad OCE conversion.

## Selected experimental text and image policy

Select8MiB(8,388,608)payload bytes plus one observation-only byte for EOF/cap,65,536UTF16 display
units and4,096logical hard lines. Text is strict UTF8 with/without BOM or BOM-qualified
UTF16LE/BE; UTF32 BOMs are explicitly unsupported. No heuristic/code-page fallback. Validate
the entire admitted prefix after display truncation; preserve scalar/CRLF atomicity and omit
only potentially completable capped tails. These are not grapheme/soft-wrap/rendered-line caps.
Held length guides initial storage only; actual reads decide EOF and growth stays payload.

The first proposed image profile is PNG,8-bit RGB/RGBA, noninterlaced. Select4,096pixels per
dimension,4,194,304pixels and512chunks, under the shared8MiB input cap. The tightly packed
RGBA element payload at the pixel ceiling is16MiB. No other image format is positively
recognized; no general PNG compatibility, arbitrary profile conversion or HDR is promised.

The required structure is one first IHDR, one or more consecutive IDAT chunks and one final
IEND. Each metadata chunk listed below is optional, admitted at most once and before the
first IDAT; color/significance chunks also precede PLTE. Exact validation/order/refusal tests
are in [metadata635](../quality/2026-12-03-preview-png-metadata.md).

| Chunk | Explicit admitted subset |
| --- | --- |
| PLTE |1–256RGB entries as an optional suggested truecolor palette. |
| sRGB |One-byte rendering intent0–3. |
| gAMA |PNG integer45455 only; other in-range values, including0, are Unadmitted. |
| cHRM |Exact standard sRGB coordinates only. |
| sBIT |Three/four significance bytes1–8; display uses stored full-range samples. |
| pHYs |Positive equal axes, unit0/1; rendering sizes by pixels, not physical DPI. |

All other chunks remain unadmitted, including tRNS, compressed profiles, EXIF/text, animation
and unknown ancillary/critical chunks. Supported tags do not establish monitor calibration.
Sizes/order/duplicates/explicit field violations are Invalid; unsupported color/geometry is
Unadmitted without certifying the broader format. Exact detector precedence remains tested.

One bounded payload selects interpretation by bytes, never filename. Empty EOF is successful
empty text. A nonempty1–7byte exact PNG prefix means incomplete signature/undetermined format.
The complete8byte signature selects PNG only: ByteCap refuses decoding; malformed recognized
PNG has no text fallback. Non-PNG bytes follow strict text and its distinct outcomes.

CRC, complete structure, raw extent/filter and exact compressed termination precede the fixed
WIC PNG decoder; native frame/dimensions/channel width are checked again. RGB expands backward
in the same array to opaqueRGBA. The guarded final four compressed bytes and exhaustion
throw preserve the runtime-sensitive completion inference; runtime changes need reassessment.
CRC observes owned cancellation each4,096positions. Native call duration/allocations and actual
in-call cancellation remain outside that bounded managed-check claim.

## Resource transfer and current cost evidence

PreviewImageLease privately copies validated RGBA once, serializes CopyTo with Dispose and
refuses copies after retirement. Extent/ByteLength are immutable facts. No raw mutable storage
or native object escapes. Record copies alias the same resource; they create no new lifetime.
The provisional adapter owns the lease until successful return; the existing content lane
then owns it and renderer preparation, including stale/fault/Stop cleanup. No lease appears in
Commander/selection/settings/public view snapshots. Consumer copies remain their callers'.

App679 converts one private copy to premultiplied BGRA in place and passes it to native copy
preparation. Original RGBA remains unchanged. Image.Source detaches before source disposal.
The same lane owns asynchronous preparation and final current-request attachment. No pool,
cache, second reader, independent render worker or compatibility owner is introduced.

[Shared text666](../quality/2026-12-03-preview-shared-defaults.md),
[port659](../quality/2026-12-03-preview-png-crc.md),
[window669](../quality/2026-12-03-preview-default-window.md) and
[renderer679/680](../quality/2026-12-03-preview-render-storage.md) bind the selected policy and
finite measurements. Old1MiB/262,144pixel figures describe old experiments only. Current
managed-paint timing includes proof hashing;680identifies that cost separately. Production
migration removes hashes/clocks/bridges and requires direct product responsiveness evidence.
Do not subtract diagnostic time and present the remainder as a measured product endpoint.
No observed median/allocation delta proves whole-process/native/GPU peak, leak freedom or SLA.
The earlier659/679native experiment contains handwritten unsafe/pointer calls.690/692now
replace those two calls with generated buffer marshalling and affected ABI/content/lifetime
proof. Final SEC-014product placement/conformance remains; no unsafe-rule exception is proposed.

## Adoption conditions

The [migration plan](2026-12-03-search-migration-plan.md) maps exact experimental responsibilities
to existing projects and tests. Keep one owner/route, approved dependencies, closed types and
all original failures; replace proof callbacks/counters with ordinary test-owned proof at the
actual boundaries. Repository conformance/coverage/mutation and security proof must cover the
final source, not merely an experiment whose build relaxes those rules.

Canvas consultation is still pending the already-asked destination; see the
[brief](2026-12-03-search-picker-canvas-brief.md) and
[access record](../quality/2026-12-03-search-design-access.md). Actual isolated key/focus/IME,
text scrolling/clipboard, image sizing, accessibility/DPI/localization and final public states
remain. No shared-desktop input injection or final design choice is authorized by this text.

ADR0097remains proposed. Final migration and the impact-required canonical/security proof
precede production integration. This reconciliation edits documents only, runs no product
suite/build/CI and reuses unchanged evidence. All unfinished work and original failures remain.

## Historical composition increments

The following sections retain the scope recorded at each earlier attempt. Their references
to old current Apps and pending steps are historical, superseded by the current contract above.

## Later isolated composition evidence

[Content reader505](../quality/2026-12-03-search-content-composition.md) now joins the pure
routing, detector-derived PNG outcomes and reviewed native owner/policy under the existing
actual held-reader core. It preserves typed refusals without text fallback and returns one
neutral owned image or immutable non-image outcome. It remains separate from App452 and
the proposed public port. Diagnostic static counters are sequential, original generic
reader change exceptions still need exact canonical failure provenance, and earlier
allocation/latency numbers do not measure this changed composition. Final migration and
all product/API/design decisions above remain open.

## Later actual-window composition evidence

[Typed App516](../quality/2026-12-03-search-typed-window-content.md) now replaces App452's
filename dispatch with the single typed reader and explicit content projection/retirement.
Expected filesystem normalization is limited to actual filesystem operations, keeping
native/callback faults observable. Direct held-facts inequality preserves canonical
IdentityChanged; other lease ambiguity still uses conservative normalization. Six processes
prove37cases/112conditions, without accepting a final public type/port or updated timing.

Automatic fault notification remains unresolved: the actual view stays waiting until an
explicit next Paint despite WorkerFailed observation. Original515 failure and both516
before-paint diagnostics are retained. This is the next owned rendering task, not a completed
product feature or a request to accept design/API/defaults prematurely.

## Later owned terminal notification

[App523](../quality/2026-12-03-search-terminal-notification.md) now addresses the historical
missing automatic notification above. Terminal failure is established before awaiting the
same current painter inside the existing lane task.13actual-window processes/19cases/
133conditions cover automatic rank/content/native failure display, original plus paint
fault preservation, reentrant Stop and held content notification. No detached task or
second execution route is introduced; final public API/provider/default/design acceptance
remains separate. Independent526 finds no mandatory correction in this bounded scope.
Original515/516 and522 failures remain under their original evidence limits. This narrows
the notification prerequisite; it does not accept the proposed ADR or production feature.

## Later cancellation-origin proof

[App537](../quality/2026-12-03-search-cancellation-origin.md) now addresses the historical
App523 broad-OCE gap. The existing lane consumes closed producer completions; arbitrary
callback/cleanup exceptions remain faults even with its requested token. Filesystem read
normalization also moves inside the exact fixed native call. Selected84logical cases/
302conditions include original-failure controls, actual-token replacement proof and a real
native-read/access-refusal leaf. All failures and selector/sequencing corrections remain.
This is isolated composition proof, not acceptance of the proposed public API or ADR.
Factory/record closure/image ownership, formats/defaults/Canvas/input and migration remain open.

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

## Source-generated native buffer preparation

[Native marshalling692](../quality/2026-12-03-preview-native-marshalling.md) replaces the two
authored unsafe/fixed buffer calls with source-generated array marshalling, preserving the
same native ABI and explicit owner.690/691/692pass52selected case completions/243conditions;
693binds1,985source observations/20DLLpairs/0workers and unchanged product inputs. Generated
stubs forward existing sizes without adding arbitrary-length validation. Independent694finds
no mandatory correction. CurrentApp692/port690 supersedes679/659only at those two native files;
final product placement/conformance, Canvas/input and ADR acceptance remain pending.
