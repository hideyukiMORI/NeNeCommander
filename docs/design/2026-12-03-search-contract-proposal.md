# Search and shared preview contract proposal — December 3, 2026

Status: reviewable proposal for Issue536 and proposed ADR0097. This document accepts no
public API, product default, design or production behavior. It reconciles the frozen
app-textstorage-source-452 experiment with the original requests, rather than starting
another optimization or widening the search scope.

[Issue536](https://github.com/hideyukiMORI/NeNeCommander/issues/536),
[text533](https://github.com/hideyukiMORI/NeNeCommander/issues/533),
[image534](https://github.com/hideyukiMORI/NeNeCommander/issues/534) and
[details538](https://github.com/hideyukiMORI/NeNeCommander/issues/538) were read on December3.
All four remain open;536 has no comments. The requested experience reuses existing actions,
shares ordinary-pane/picker preview and keeps unsupported content/provider behavior visible.
The later detail panel also needs typed loading/data/error and honest unknown values.

## Recommended first search scope

Use four existing source captures: the active pane's currently visible loaded items,
bookmarks, recent locations and commands. Retain exact source/pane/settings authority,
private bookmark projections, literal path spelling and existing command availability.
Filtering/hidden-item policy, bounded listing/omitted counts remain visible source facts.
Search does not enumerate recursively, scan a disk, read file contents for matching, query
another provider or mutate a source. A loaded UNC/WSL row can be ranked without enabling
content reads from those providers. Submission still uses the one existing qualified action.

Keep source-owned bounds:10000 listing entries,128 bookmarks,100 history locations and the
finite canonical command catalog(currently33). No new cap silently trims captured sources.
The candidate ranking policy remains10000candidates,32767UTF16 label units,128UTF16 query
units,4194304total label units,50000000algorithm ticks and2048ticks per scheduling slice.
These are proposed admission/work defaults, not a process-memory or response-time promise.
A complete query can return zero matches; exceeding any cap returns its whole-query limit
and publishes no partial/old query as a current successful result. A new accepted source or
lower budget must reconsider capture admission at that boundary.

Retain at most one prepared source in the existing slot and one active/latest-pending
request per lane. Exact source authority, not label/path equality, controls reuse. Closing
the source clears host projection roots before callbacks; actual work still drains. External
immutable snapshots may remain alive under their callers and are not secretly revoked.

The [source measurements](../quality/2026-12-02-search-source-limits.md) and
[resource ledger](../quality/2026-12-03-search-resource-ledger.md) justify keeping these as
measured candidates: representative10000-name gapped ranking completed at51.5ms median in
that isolated run, while pathological maximum history paths reached the50million work cap
near595ms and returned no result. Those old synchronous measurements are not current WinUI
latency. No enlarged pathological cap, time-based success or detached worker is proposed.

## One content acquisition boundary

Introduce one declared Application preview-read port only when ADR0097 is accepted and the
final migration is ready. The illustrative name is IContentPreviewPort; names and signatures
must be checked against the final API/conformance rules before code. Both ordinary pane and
picker use that same port through their current shared content lane. SelectionSession remains
the Application authority; the port does not rank, select, launch, update settings or render.

A request contains the already parsed FileSystemPath and a validated immutable content
policy. It does not accept raw paths, UI indexes, query strings as authority, native handles
or a callback for starting a different action. Host request/source identity stays outside
the provider and qualifies the returned value again before publication. Cancellation remains
explicit; the owner awaits actual completion and disposes an untransferred/stale result.

The initial native adapter should preserve the exact existing local-drive, NTFS, no-follow,
held-chain and same-handle read/facts/revalidation mechanism. A drive-rooted path alone does
not establish local storage. UNC/WSL, mapped-network drives, directories and links must not
fall through to a path-based alternate read. The final contract should distinguish a target
which has no file-content preview from a provider which this initial adapter does not support.
Current experiment452 conservatively groups some of these as ProviderUnavailable; the richer
product classification is a proposed API change, not existing evidence.

Return an immutable completed-read observation: bytes read and EOF/cap fact belong to the
same held handle. Known changed/refused facts prevent successful content/pixel publication;
under still-current host authority, the typed refusal itself may be published. The observation makes
no listing-time identity, current-at-paint, continuous-watcher or atomic-filesystem-snapshot
promise. A fresh user request rereads; getters and repaint do not. Before-open replacement
may be observed as the current object. Post-read replacement does not mutate already returned
text; stale host authority still prevents assigning it to a different selection. See the
[replacement observations](../quality/2026-12-03-search-observation-time.md).

## Data, refusal and renderer ownership

Use closed typed outcomes at the Application boundary, preserving useful distinctions:

| Fact | Recommended contract meaning |
| --- | --- |
| Text | Immutable text, recognized encoding, independently represented reader EOF/cap and display full/character/line end; empty text remains successful content. |
| Image | Validated dimensions and an explicitly owned, platform-neutral pixel payload; no COM, SafeFileHandle, SoftwareBitmap or ImageSource escapes into Application. |
| Unsupported | Distinguish unsupported target/provider, encoding and image variant/format when established by the actual boundary. Unsupported is not malformed or empty. |
| Input/display limit | Text may expose a validated bounded prefix with explicit ends. An image requires complete EOF and valid whole admitted source, so a reader cap cannot produce an image. |
| Missing/denied/unavailable | Normalize expected OS failures through the existing Infrastructure normalizer and retain the canonical FileOperationFailureKind inside the preview outcome, as DirectoryReadOutcome already does. Do not invent a parallel failure vocabulary or relabel generic I/O/sharing refusal as positively IdentityChanged or AccessDenied. |
| Changed observation | Use the existing FileOperationFailureKind.IdentityChanged only when the boundary actually detects a before/after/path mismatch. Current generic exceptions lose some of that provenance; final typed migration must carry it explicitly instead of adding another Changed type. |
| Invalid/binary content | No partial refused text/pixels escape. Strict text decoding and binary classification retain their existing precedence and full-prefix validation. TextOutcome.Invalid means the bounded bytes cannot decode under the supported encoding rules; it proves neither an unknown format nor corruption of an arbitrary file/image. |
| Cancellation | Retire the old request and await closure; cancellation does not certify native work has already stopped. Product display wording still belongs to the design handoff. |
| Defect/fatal failure | Preserve the original exception through the existing owner/fatal route. Do not turn every exception into a normal unsupported/unavailable result. |

The neutral image owner must keep its backing array private, provide bounded copies and
refuse access after retirement. Already copied consumer buffers remain consumer-owned.
The Presentation/App host owns that payload and renderer preparation in the same content
lane. Native decode occurs in Infrastructure; UI-affine premultiplication/bitmap attachment
stays in the App/Presentation adapter, with final authority qualification before attachment.
Detach then dispose stale renderer/pixels; perform every required cleanup even if one fails.
Application selection snapshots carry observation facts, not mutable native resource owners.
Current composed452 ImageCandidate also catches every COMException as native-refused. That diagnostic
behavior is not an approved expected/fatal classification. Before product migration, define
the recognized native failure/HRESULT policy and preserve allocation/programming/unknown
fatal failures through the owner; neither exception type nor an HRESULT string alone proves
an ordinary unsupported-image outcome. Keep original native probe results within their
existing diagnostic scope and add direct mapping/failure-retirement proof for the final rule.
The separate [native failure ownership485 experiment](../quality/2026-12-03-search-native-failures.md) removes callback exception conversion and retains body/all retirement exceptions in fixed slots through finally. In485 all actual HRESULT exceptions temporarily remain faults. The later [native call policy494/495](../quality/2026-12-03-search-native-policy.md) recognizes five exact WIC codes only on six payload decoder calls, preserves native call/code provenance and keeps all construction/unknown/allocation/programming faults. Thrown callback/cleanup exceptions never enter that classifier. Current-thread IErrorInfo is explicitly ignored when creating a fault from the actual HRESULT. This is a reviewed candidate, not final product acceptance or App composition. Original throw stack and nested exception identities are checked. Reporting may still allocate after all retirement attempts; successful reporting under actual memory exhaustion and real native FinalRelease failure are not proved.
The exact disposable type and transfer API still require final boundary tests; the existing
experimental PixelLease is evidence of behavior, not an approved public type.

## Content policy recommendation and remaining format decision

Keep the measured text ceilings for the first reviewed candidate:1MiB supplied bytes plus
one observation-only byte to distinguish actual EOF,65536UTF16 display units and4096logical
hard lines. Use strict UTF8(with/without BOM) and BOM-qualified UTF16LE/BE; reject UTF32 BOMs
explicitly and do not invent heuristic/code-page fallback. Validate the entire supplied
prefix after display truncation, preserve scalar/CRLF atomicity and omit only potentially
completable capped tails. Do not claim grapheme, soft-wrap or rendered-line limits.

Use held length only to guide byte storage. Actual positive-sized reads decide EOF, and
bytes encountered during growth below the cap stay payload. Display capacity may use the
proved strict-encoding bound from [452](../quality/2026-12-03-search-text-storage.md).
This is not a new per-file length trust or a second buffer policy. Growth can allocate more
cumulatively; actual input validation and retirement remain mandatory.

For images the current proof supports only PNG RGBA8, noninterlaced, IHDR/IDAT/IEND without
ancillary chunks; input<=1MiB, dimension<=1024, pixels<=262144 and chunks<=512. CRC, exact raw
and compressed termination precede native decode; native dimensions/format are checked again.
These caps and subset are a conservative experimental candidate, not a claim that ordinary
PNG files are supported comprehensively. Common PNG variants, profiles/gamma/HDR, scaling
behavior and a practical first-release format set still require an explicit decision and
format-specific proof under Issue534. No new decoder/dependency or embedded fetch is proposed.

The current fixture selects image reading by a filename callback. Do not migrate that test
convention as the product format policy. Recommended direction: acquire one bounded payload
through the same core, select interpretation from that observed payload, then return one
closed result; no reopen, independent text/image reader or retry as another format after a
positively malformed admitted image. The later [pure routing461 experiment](../quality/2026-12-03-search-content-routing.md) proves this decision table without native calls; actual reader/image/host composition remains pending. An empty EOF is valid empty text. A nonempty1–7byte exact PNG-signature prefix reports
an incomplete signature with format still undetermined, under either EOF or byte cap; do not
call it a positively identified damaged PNG/image. A complete8byte signature selects only
the PNG validator; its malformed data, unsupported variant and limit remain distinct, with
no text fallback. Non-PNG inputs go through the existing strict text candidate and retain its distinct outcomes.
Only Invalid means decoding refused under supported rules; Binary may contain correctly decoded
control characters. Neither outcome guesses an unrecognized format or arbitrary file corruption.
No new positive recognition of other image formats is implied by this initial decision table.

Closed image refusal types must originate at their detection conditions, not by translating
old diagnostic strings one-to-one. Current dimensions combines zero dimensions and policy
excess; unsupported-header also groups several conditions. Use this provisional classification
contract as the next experiment's input and prove each branch separately:

| Detection condition | Provisional classification / remaining qualification |
| --- | --- |
| Nonempty1–7byte exact PNG signature prefix | Incomplete signature, format undetermined; preserve EOF versus byte-cap fact. |
| Complete PNG signature with reader ByteCap | Reader input limit; no native decode or text fallback. |
| Zero width/height inside the inspected header | Invalid admitted image structure. |
| Positive dimensions/pixels above the candidate policy | Resource limit, distinct from invalid zero dimensions. |
| Header fields outside the explicitly admitted subset | Unadmitted header variant; no assertion that the unexamined broader format is valid. |
| Chunk outside IHDR/IDAT/IEND | Unadmitted structure; CRC checking does not certify unknown-chunk semantics. |
| Observed chunk count beyond policy | Resource limit; do not silently omit later chunks. |
| CRC/order/required-end/raw-extent/compressed-termination failure within admitted interpretation | Invalid admitted data; preserve the exact detector and precedence for proof. |
| Native frame/dimension/representation disagrees with validated input | Refuse pixel publication; keep native capability/inconsistency provenance separate from proven malformed source. |
| Native call exception | Only a reviewed, positively recognized expected-failure rule may return ordinary refusal; original allocation/programming/unknown failures remain observable through the owner. No current blanket COMException rule is accepted. |

The later [pure detector experiment470](../quality/2026-12-03-search-png-refusals.md) implements the structural/resource/unadmitted distinctions above without native calls. The [native call policy494/495](../quality/2026-12-03-search-native-policy.md) now defines and proves a candidate mapping; final product adoption and composition remain pending. A pure signature/prefix classifier can
be proved without invoking native decode, but native expected/fatal and detector-derived
refusals must be settled and exercised before composing a replacement closed image outcome.
Define all remaining signature/prefix/unsupported-format precedence before implementation; extension
text alone does not certify image integrity or encoding.

## Review and integration decisions still required

The [current complete-path measurements](../quality/2026-12-03-search-content-cost.md),
[reader refinement](../quality/2026-12-03-search-reader-storage.md) and
[text refinement](../quality/2026-12-03-search-text-storage.md) separate allocation and latency.
Tiny text now has239416B managed allocation median; full-cap text is about1.56MB. The accepted
image experiment still has an incompressible median near193ms and cannot interrupt a native
call. Explicit ownership limits do not bound native/GPU/whole-process peak or guarantee time.
Preserve responsive ranking/focus and honest waiting while owned content drains. Any stronger
promise needs a new concrete resource/isolation design and its proof, not a hidden timeout.

Before accepting the ADR, settle final port/outcome ownership, format classification and
practical supported formats, the proposed numeric defaults and the external Canvas handoff.
Then migrate actual source/tests/consumers atomically, update declared conformance/threat
mappings, and select the canonical gate required by that shared-contract change. Reuse
unchanged evidence; final composition and new typed mappings still need direct proof.

[Canvas brief](2026-12-03-search-picker-canvas-brief.md) and
[access record](../quality/2026-12-03-search-design-access.md) remain current. The requested
Claude/design destination is pending; no consultation or final key/focus/visual choice is
invented. Physical input/IME, clipboard, accessibility/DPI/localization and public-view states
remain acceptance work. Detail538's lazy metadata/animation/timezone contract is separate;
this proposal does not claim it is implemented or silently substitute content bytes for it.

The original proposal unit is source/evidence reconciliation only. It selects no runtime tests, benchmark, build,
product source, dependency, CI or Preview is selected. All unfinished536 work and original
failures remain retained. Pure same-buffer routing461 is now proved separately. Next derive closed image refusals and reviewed native expected/fatal behavior at their actual boundaries before composing the replacement.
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
