# Security Model

Status: normative

## Assets

The protected assets are user files, file metadata, credentials implicit in UNC access, WSL distribution data, settings, operation history, diagnostic logs, signing material, CI credentials, and the integrity of binaries and update inputs.

Navigating to a UNC location, whether typed, bookmarked, or taken from history, makes Windows authenticate to the named server with the current user's logon session (NTLM or Kerberos), as Explorer does. Explicitly opening a UNC file through the Shell (ADR-0065) uses that same implicit credential boundary; NeNe Commander adds no credential input, storage or retry. The Shell or associated application may show its own authentication or security UI. The UNC directory reader (ADR-0057) does not handle, prompt for, store, or log credentials; it passes the validated canonical path to the shared enumeration, and a logon or credential-conflict failure is a closed `AccessDenied` outcome with no retry or fallback (ADV-021). No path, server, or share text enters diagnostics (SEC-010).

## Trust boundaries

- All path text, filenames, metadata, settings files, clipboard content, drag/drop data, and persisted history are untrusted.
- Windows local, UNC, and each WSL distribution are distinct providers and distinct failure domains.
- Shell, Win32, Windows App SDK, NuGet, GitHub Actions, and design/review services are external boundaries.
- Presentation events and cancellation can arrive in hostile orders.
- Diagnostic output may leave the process and must not contain credentials, secret values, or unnecessary full paths.

Drive-letter syntax is not a local-storage trust boundary. Under ADR-0072, one Infrastructure
drive query supplies current OS facts to local mutation, transfer, verified-deletion and settings
owners. Network/unknown admission is refused, including an observed remap after preflight
(ADV-024). Directory reads and the one-shot Shell handoff keep the original drive-rooted path and
Windows logon-session authentication behavior; no credentials, mapping changes or UNC rewriting
are added. The pane's drive-kind report is descriptive, never permission to mutate.

### SEC-001 — Threats have executable mappings

- Status: **active**
- Enforcement: `eng/adversarial-cases.json`, security scan, and adversarial tests.

Every material threat has a stable ID, owner, expected defense, and test mapping. A security-relevant behavior change updates the threat model and its test in the same change.
ADV-011 includes ownership of published directory-entry snapshots.
DirectoryListingTests exercise a provider that replaces entries on a
second read and one whose reported count differs from enumeration.
DirectoryListing reads once, bounds both declared and observed entries
and orders only the exact references that passed identity checks.
DirectoryListing,
EntryOrdering and PaneState retain their existing validation, ordering and visibility
owners; one internal DirectoryEntrySnapshot owns each published sequence without
exposing mutable storage through public collection APIs. This keeps listing-based
file handoff and visible focus consistent after publication. It is an in-process
ownership guarantee, not a filesystem identity lock or a new provider admission rule.

Under [ADR-0104](adr/0104-file-clipboard-lifetime.md), ADV-005 also covers
late clipboard acquisition, replayed conflict decisions and cancellation
after a verified move. PaneOperationSession freezes input before acquisition,
checks the active listing identity, retains one offer across conflict and
keeps notification status separate from file effects. FilePasteSessionTests
exercises these boundaries through the existing gateway with controlled
offers. A notification cannot authorize deletion or retry.
WindowsFileClipboardPortTests covers one admission per STA, cancellable
acquisition, the exact retained COM reference, stale and duplicate disposal,
refusal during close, apartment failure and drain after an in-flight call.
FileClipboardPublicationTests and WindowsClipboardPublicationTests extend
ADV-005 and ADV-016 to the same admission slot for Copy and Cut. Freeze the
complete list before calling OLE. After submission, cancellation, replacement
or a failed ownership check never permits replay, clearing or restoration.
If the port confirms the marker after cancellation, the session returns
CutNotRetained and retains no origin. FileClipboardPublicationTests
checks that the matching offer still cannot trigger a second inspection
or source removal. A late Copy confirmation needs no private binding.
Only after a successful write, require the same stable nonzero sequence
around positive ownership confirmation as at close. An uncertain write or
observation cannot retain a local Cut origin, even if a later acquisition
returns the same exporter. WindowsClipboardPublicationTests exercises both
samples and COM failures. WindowsCutOriginTests covers the exact exporter.
FilePasteShutdownTests covers synchronous reentry during disposal of a
suspended paste. Publish the shared drain before consuming the original
conflict continuation. A nested close must wait for the same result or
failure. Neither caller starts a second release or advisory.
WindowsClipboardCloseTests covers ADV-005 at shutdown. Release the paste
wrapper before the final check on the publishing STA. Retire a previous
identity on a new submission even when the result is uncertain. Never
fall back to an older offer. Before the final ownership check require a
nonzero clipboard sequence. Only a positive answer requires a second sample.
If it differs, is unavailable or throws a COM error, report Uncertain without
retrying. A positive observation is not authority to flush. A later writer or
delayed rendering can still change what another application receives.
WindowsClipboardCopyRenderingTests covers the Copy-only request step
under ADV-005. Record the local owner and sequence on the publishing
STA. After drain, require the exact OLE object and original sequence.
After opening, verify the sequence again and verify the same local
window before each format request and after the last one. Windows
retains both handles. Do not inspect or release them. Always close a
successful open once. Report uncertainty on any failed guard, request
or close. No Cut rendering, retry, clear, restoration or flush. The
requests do not authorize a file operation or prove future availability.
WindowsClipboardSequenceTests and WindowsCutOriginTests cover ADV-005
during acquisition. On the clipboard STA require a nonzero sequence before
acquisition and the same sample immediately after acquisition and after
decoding and any local Cut check. Discard the entire request on uncertainty
or change, release the wrapper and never retry automatically. Equality
proves neither origin nor ownership and cannot authorize a flush or Move.
WindowsPasteAdvisoryTests extends ADV-005 to a private COM receiver only.
Claim the exact lease once, keep each borrowed medium alive until return
and never retry an uncertain call. Stop before the second Move notification
on cancellation, release, close or failure. Neither an advisory nor its
result grants deletion authority. WindowsClipboardSource supplies no
advisory formats. External notifications remain disabled.
WindowsPasteRaceTests covers ADV-004 and ADV-005 across competing gateways.
A resumed conflict must retain the original identity. A consumer first
inspecting a recreated path can instead bind the replacement. Under ADR-0104
deny external Move on both clipboard publication and acquisition. Only
isolated test transports opt into file-list Move. Under
[ADR-0107](adr/0107-session-local-cut.md), WindowsLocalCutTests and
WindowsClipboardDataTests cover ADV-005 and ADV-016 for local Cut.
Publish only a constant marker, never a file list, transfer preference
or origin. Consume the private source batch once. Verify the exact OLE
owner between stable samples matching the original publication. A
replacement retires the batch and can supply its own Copy. Unknown
ownership, cancellation and failed registration confer no authority.
No advisory can be sent for the private request. WindowsClipboardMoveAdmissionTests proves
the default policy, preservation of Copy and refusal without conversion.
FileCutIdentityTests additionally covers local pane Cut under ADV-004 and
ADV-005. Bind the ordered source paths, full identities and stable object
IDs from the gateway to one confirmed publication in the session. Consume
that evidence on the first admitted paste. Reject unbound clipboard Move
and compare every root with the gateway's actual transfer inspection before
preflight. A matching path, clipboard value or port cannot supply an ID.
This does not establish the provenance of another application's offer.
Under ADV-005, FileCutIdentityTests and WindowsCutOriginTests also require
a fresh process-local origin for each Cut. Never derive it from serialized
data. On the isolated Windows transport, require the acquired COM wrapper
to resolve to the very same confirmed managed exporter and recheck that
it is current. A different sequence between confirmed Cut and acquisition
vetoes that origin even when the same exporter has become current again.
Consume it before inspecting the wrapper. A later sequence match cannot
revive it. Withhold the origin for another object, an opaque proxy,
an uncertain owner or a replay. Refuse the pane Move before inspection
when the session, port or origin does not match. The origin grants no
rights to the filesystem and never replaces the ordered identity checks.
FilePasteShutdownTests covers ADV-005 at normal close. After the host drains
pane work, cancel a suspended paste through its gateway continuation and
await release of the original offer. A stale decision cannot resume it.
No transfer, refresh or advisory starts during this cancellation. Closing
clipboard admission also retires the session's Cut evidence.
CommanderClipboardTests covers ADV-014 before clipboard admission.
A competing input scope, unavailable pane or stale active listing
must prevent publication, Cut source inspection and Paste acquisition.
The same competing scope must prevent direct navigation before a directory read.
JointAdmissionTests covers ADV-014 when search and the file clipboard
compete for the active pane. An open picker, pending action or draining
cancellation blocks file clipboard operations before the first port call.
Pending Copy, Cut or Paste blocks a new picker and pane preview.
FileClipboardKeyboardTests covers ADV-014 at translation and mapping.
A fallback context without a matching focused projection and session
must pass through. Reject a stale or passive projection, repetition and
other modifiers. FileClipboardInputTests covers ADV-014 between preview
and dispatch. A lost or changed projection invalidates the preview.
A displaced listing or a busy or stopped owner must not touch the port.
CommanderKeyboardRoute discards preview ownership on composition.
The window resets it on lost focus, activation changes and stop. The
composition root creates the single native port only on admitted work.
CommanderSession.Clipboard rechecks the active snapshot and the same
scope guard as direct navigation. In the combined search host every
non-closed selection must own input. Cancellation and close never
authorize a transfer or dispose an offer still in use.
Drain an admitted publication before closing and preserve uncertainty.
The dedicated focus trial and private transfer probe are separate.
Prove native list focus and IME ownership together with the connected
host before activation.
CommanderSessionTests covers ADV-014 during pending clipboard publication
and acquisition. Settings, color and address entry cannot intercept
Escape. Command entry observes the existing pane interaction rule.
The internal pane port does not own editor or selector precedence.
ADR-0104 requires the caller to establish file-list input authority
before invoking either operation.
FilePasteSessionTests, PaneOperationDispatchTests and FilePasteRetirementTests
check ADV-005 across inspection, verification, advisory and refresh. Escape
in an earlier phase cannot pre-cancel the reads needed to reconcile transfer
effects. Caller cancellation and a new Escape during refresh still reach
the actual read. Neither event restarts the transfer or advisory.
FilePasteRetirementTests also exercises a failed first read. Attempt
the second in sequence, keep independent failures in phase order and
retain the transfer facts through the single offer release.
FilePasteConflictLifetimeTests covers ADV-005 when the original paste
destination changes during or between conflict rounds. Check the exact
captured pane and request before exposing or resuming a conflict. If
stale or cancelled, consume the continuation with Cancel, release once
and leave the replacement listing untouched. A decision for a previous
round cannot retire or advance the current one.
Live publication,
acquisition, native callbacks,
shutdown and Explorer interoperability still require isolated proof.

Under [ADR-0111](adr/0111-file-drag-lifetime.md), PaneDropTests covers
ADV-004/005 for stale source or destination, changed identity, mixed
providers, cycles and replay. The Windows drag adapter measures a complete
local storage-item batch using the existing file-drop bounds. Windows may
materialize the native list before the application checks it. The public
Copy offer does not grant a Move. Only an active private gesture with
unchanged source evidence can reach the gateway as Move. Never infer
deletion authority from the reported result of a native drag.

ADV-016 covers the bounded in-memory DROPFILES import in #561.
WindowsFileDropTests checks malformed headers, truncation, whole-list refusal,
provider-aware duplicates and the exact size/count/path boundaries. The input
is untrusted. WindowsFileDropMedium bounds HGLOBALs before copying and
returns each successful medium to its owner. WindowsFileDropReaderTests
checks cancellation, lock refusal, provider-owned releases, inconsistent
format enumeration and a failed second GetData. The reader accepts only
S_OK but releases media and enumerators returned on other successful
statuses. FailedFileDropOwnershipTests keeps borrowed failure outputs
with the provider under ADV-016. Only a corroborated missing
preference defaults to Copy. A failed clipboard open at acquisition,
GetData, preference query or enumeration remains a refusal. Preserve
CLIPBRD_E_CANT_OPEN only for the localized status. Never reacquire
or infer a transfer from that status. WindowsFileClipboardPortTests
checks that only the next explicit Paste can acquire a replacement.
A decoded request is never proof of effects,
permission to overwrite, or authorization for an external delete callback.

For outbound offers, WindowsClipboardDataTests covers ADV-016 and ADV-005.
Render only frozen CF_HDROP and Preferred DropEffect bytes. Give every
successful read an independent medium. Refused SetData never takes ownership
or changes the captured intent, even with a release request. A Cut preference
does not authorize deletion. No advisory connections or live activation.

ADV-016 also covers the accepted FileOperationRequest source sequence. Its existing
owner copies each accepted sequence once and does not expose mutable backing
storage through public collection APIs. Provider callbacks cannot change its
count or ordering and detach completed effects from progress/outcome publication.
This is an in-process ownership guarantee, not a filesystem identity lock,
concurrent caller-input mutation guarantee, or new provider admission rule.

### Connected search and content preview (ADR-0097)

The bounded Draft trial treats source labels, query text and file bytes as untrusted.
SelectionSession owns the exact source/query/result/candidate authority; matching
text or a row index never authorizes an action. ADV-014 now also maps the connected
picker's A-B-A query, foreign candidate, cancellation and drain-before-dispatch cases.
SelectionResultContractTests cover immutable ranked rows under fresh result
authority, including duplicate, null and foreign references, invalid ordinals,
an accepted retry after rejection and reverse ranking at the full boundary.
Only the exact source reference can claim its ordinal in the session scratch
space. Application SelectionPublicationBoundaryTests also prove that
caller-owned result rows stop at the first excess entry. A refused
query permits none. Disposing the enumerator precedes the fresh context
check even when disposal changes the query.
ADV-013 maps the picker editor/preview/composition input guards; direct mapper tests
are not proof of physical keyboard, focus or IME behavior.

| Threat | Canonical defense and executable mapping |
| --- | --- |
| ADV-025: ranking exhaustion or incomplete results admitted as current | DescendantRootTests, WslDescendantWalkTests and WindowsDescendantPageTests cover blank root admission, provider identity, links, cancellation and partial results for skipped entries (ADR-0117). SelectionRankingPipeline and source preparation retain explicit source/label/query/work limits, exact owner and cancellation. SelectionRankingPipelineTests and SelectionSourcePreparationTests map the boundary cases. ADR-0115 allows early results from the current descendant query only. DescendantStreamingTests exercises early Enter and drain, stale actions, incomplete scans, replay, selection identity and a late exact match beyond 10,000 entries. One held no-follow chain and one directory page per active level replace fixed depth and global observation refusal. A denied child open is skipped with an incomplete notice after checking its parent. The existing identity checks still apply to every reveal. ADR-0103 governs foreign descendant listings: WindowsDescendantSearchTests exercises denied and linked directories, depth, root/entry replacement and parent substitution with a junction to the same file. WindowsDescendantSearchPort requires a fixed drive at the initial probe and on every lease check. A removable classification during admission or final parent/root revalidation rejects the result. WindowsDescendantParentReadTests verifies the intervening direct read rejects a junction, replacement and drive changes without falling back to a path lookup. WindowsDirectoryPageTests covers malformed records, cancellation and metadata limits for the shared page decoder. WindowsDescendantPageTests checks page boundaries, cancellation, root lease expiry and child mutation. WindowsDescendantWalkTests covers excluded observations across pages, malformed records and cancellation during descent with handle release. DescendantListingTests and DescendantPickerTests exercise budgets, Windows identity collisions, candidate origin, cancellation, missing reveal targets, same-name replacement during the parent read and stale completion. PaneDescendantRevealTests verifies rejection of foreign listings, identity changes and late results after cancellation, Escape or newer navigation, including synchronous reentry. PaneReadReentryTests covers ownership rollback, publication before token callbacks and single fault delivery on either side of release (also ADV-016). |
| ADV-026: automatic preview crosses provider/path admission or trusts a stale length hint | WindowsContentPreviewPort uses the existing WindowsTransferPathLease/drive boundary; WindowsPreviewReadTests and WindowsPreviewAdmissionTests cover provider/path refusal, real byte counts, drive refusal/remap and handle closure. Held-read cancellation, real OS read/open refusals, failure-normalization and actual metadata-change cases retain exact refusal and stop-publication proof. WindowsDescendantPreviewTests verify zero payload reads for a replaced root containing the original file, a same-name replacement, junction, denied open and changed drive class (ADR-0116). |
| ADV-027: hostile text/PNG reaches an unbounded or permissive decoder | The single preview interpreter validates text beyond display caps and the bounded PNG profile before native acquisition. PreviewTextDecoderTests, PreviewPngProfile/Metadata/CompressionTests, WindowsPreviewDecoderAdmissionTests and native image/failure, acquisition and decoder-consistency tests retain explicit refusal, cancellation and complete retirement. PreviewContentContractTests and PreviewTextContractTests also reject impossible producer facts against the exact request policy without retiring a caller-owned provisional image. |
| ADV-028: stale asynchronous results or reentrant attachment retain resources or dispatch early | SelectionWorkLaneTests and CommanderSelectionHostTests prove exact request authority, replacement, resource ownership, real drain and original fault retention. DescendantPreviewTests cover retained entries across reranking, changed selections, query edits and late pixel disposal. ADV-014 separately maps action qualification. |

These cases carry exact ThreatId and Adversarial metadata for the existing security
runner. The [connection record](quality/2026-12-07-search-connection.md) identifies
selected execution, reused unchanged proof and native limits; registration alone is
not a new successful security run or feature acceptance.

Preview reads admit no UNC/WSL payload and no mapped-network/unknown drive fallback;
explicit ordinary UNC navigation/activation retains its separate credential boundary.
Observed content is a completed held read, not a promise that listing bytes were
unchanged before opening or remain current when painted. Byte/pixel/ranking caps are
not whole-process, native/GPU memory, native-call cancellation or latency guarantees.
Native codec defects remain an external boundary; no sandbox or arbitrary-format
support is claimed. Final design, isolated physical input and impact-required final
integration/security evidence remain outside these bounded trials.

### SEC-002 — Untrusted input is bounded before use

- Status: **active**
- Enforcement: parser, size-limit, containment, and malformed-input tests.

Inputs are length-bounded, parsed once, normalized without identity loss, and rejected when ambiguous. `FileSystemPath.Parse` bounds both raw input and the provider-normalized canonical result, so root separators and WSL alias expansion cannot produce an accepted path beyond the fixed boundary. Paths, distribution names, resource keys, settings values, and operation batches never enter shell or filesystem APIs as unchecked text. The Windows file launcher receives a typed `FileSystemPath` and admits non-root Windows-local, UNC and WSL paths (ADR-0065). UNC and WSL canonical paths must be shorter than 260 UTF-16 code units, and WSL names must additionally satisfy the canonical Windows segment rules (ADR-0064). It passes the original canonical text as one `ProcessStartInfo.FileName`, derives the working directory from its canonical parent, enables Shell association, and supplies no verb, arguments, or command interpreter. It rejects unsupported variants, roots, excessive UNC/WSL lengths and incompatible WSL names before scheduling, without translation or fallback. Launch-time network/session failures normalize to `ProviderUnavailable` and access/logon/credential conflicts to `AccessDenied`, with one attempt and no new authentication mechanism (ADV-019). WSL discovery uses fixed process argument tokens, bounds both redirected streams before publishing output, and validates every reported distribution through the canonical path parser; one malformed line rejects the whole snapshot. WSL directory reads and mutations route only from validated `WslPath` values, and UNC directory reads only from validated `WindowsUncPath` values. Each untrusted enumerated name passes through `FileSystemPath.Child` before publication, and mutation targets are canonical children produced by the existing request model.

The existing Windows device-name defense (ADV-015) includes the six `COM`/`LPT` superscript
forms documented by Windows, with the same case and extension handling as ASCII device names
(Issue #245). WSL parsing preserves those Linux names; the shared Windows-name predicate blocks
their Shell handoff (ADV-019), and Windows-destination child derivation rejects their transfer
before effects (ADV-022). This is a lexical admission rule, not filesystem identity or an OS probe.

### SEC-003 — Filesystem operations resist races

- Status: **active**
- Enforcement: failure-injection and race tests.

Preflight does not grant permanent trust. Adapters revalidate identity and containment at the side-effect boundary, treat links explicitly, use handles or provider identity where available, and report time-of-check/time-of-use changes without widening the target. Windows local identity combines the Win32 volume/file identifier obtained without following a reparse point with rewrite-sensitive metadata. Windows-side WSL identity (ADR-0049) combines the distribution name, the Linux inode read from a no-follow handle whose file system reports `9P`, kind, reparse tag, link count, length, last-write time, and kernel-assigned change time; the 9P namespace exposes no volume serial or 128-bit identifier, so the identity form is selected by the validated provider and never by a failed query. Entry identity defends against concurrent unprivileged replacement or rewrite. An actor who can mount inside a distribution (distribution root or the same user through FUSE) can place a different entry with an equal inode at the same path and is outside this defense, as is a clock rollback inside the distribution; hide accepted that scope on 2026-09-10. Query ambiguity or failure is closed. WSL mutations additionally revalidate the distribution and parent or destination boundary, refuse reparse points before tree copy and source deletion, preserve a failed copy's partial-target effect, and never fall back to a shell command. WSL-to-WSL transfers may cross distributions through that same adapter (ADR-0066), retain one source distribution per batch, reserve exact destination names before effects, and leave permanent source deletion solely to the gateway after successful verification (ADV-022). A user-requested Windows association handoff follows the separate path-activation contract in ADR-0046; it does not relax the filesystem snapshot, query, or mutation identity and containment requirements above. The launcher performs no existence, attribute, reparse, or identity preflight because such a probe cannot bind the later Shell resolution. It hands off the exact validated path once, reports only acceptance or a normalized rejection at that moment, and never widens, retries, or claims stable target identity.

Windows recycle (ADR-0063, ADV-023) also revalidates source identity, non-link ancestors and the source tree in the Shell pre-delete callback. Mandatory recycle-only flags and a callback requiring the recycle flag prohibit permanent fallback. Completed receipts survive later cancellation or failure in the canonical outcome. Shell still reopens the path after the last check; this is an explicit residual race, not handle-relative deletion. The live proof records source/root identities before effects and restores only its own returned receipt. Unknown or unlocated residue is retained; the user's recycle bin is never enumerated or purged by the proof.

ADR-0083 distinguishes unrequested ordinary-deletion capability from both inspected outcomes.
Under ADV-008/ADV-018, the gateway rejects a deletion batch containing any `NotRequested` result
before the first effect or progress notification; explicit confirmation cannot supply missing
capability evidence. Concrete provider ordinary-delete entry points also reject this state before
scheduling. Transfers retain the exact frozen capability through conflict/preflight/resume and
cannot replace it with a newly observed value. Their distinct verified-copy deletion still uses
the original receipt/identity/content/ancestor checks below. Identity-only inspection changes no
identity, drive, link, containment, overwrite or effect-boundary admission rule.

ADR-0072 adds fresh drive admission at existing source/destination and recursive-child boundaries,
including settings capture/publication/cleanup and verified source deletion. It closes observed
network or unknown mapping changes without inventing SMB identity. A final query-to-path-reopen
race remains; this is not a handle-relative mapping lock. Prior effects retain their existing partial
outcomes, and unsafe cleanup retains residue instead of widening deletion.

Composite-move source deletion additionally consumes the exact descendant evidence returned by copy verification (ADR-0069). The shared verifier compares bytes and records provider identities, directory membership and SHA-256 content evidence. Source-provider deletion first validates the full evidence, then revalidates each known entry, its ancestors and its matching target at the effect boundary, and removes directories nonrecursively. External source and target ancestors, from the parent of the operation root up to the provider root, are matched during verification and deletion by their object component (Windows volume and file identifier; WSL distribution, inode, kind and reparse tag) and must remain non-link directories; their timestamps, link count and size are not compared, so unrelated sibling activity in an ancestor does not stop a transfer, while a replaced or linked ancestor does (ADR-0069 revision of Issue #388). An ancestor removed and recreated with a reused object component is not detected at the ancestor; the recorded entries below it are still refused by their full identity and content evidence. A detected source or target change stops further deletion; already removed source descendants are explicitly reported. Every surviving directory still requires its expected full identity, including WSL change time. Immediately after a successful direct-child deletion, only that parent may be recaptured between two equal full observations after validating the original object component and exact remaining membership. No unrelated or pre-effect baseline refresh is permitted. A reused inode after this recapture therefore fails the full identity check. ADR-0069 explicitly accepts the narrow owned-mutation-to-immediate-recapture interval as well as retaining the old final-query-to-path-mutation interval and existing 9P mount/clock scope; inside the operation tree an object component alone is not a lifetime identity. This is not a frozen tree or transactional guarantee.

Transfer consent and verification boundaries retain owned ImmutableList snapshots:
allowed decisions, pending conflicts, resolutions, complete plans, frozen sources,
provider-facing resumed preflight batches, verified children and both ancestor lists.
Validation reads that stored snapshot once; caller Count/second enumeration and
ICollection.SyncRoot cannot remove or replace the validated facts (ADV-006/007/016).
Snapshot ownership alone grants no ADR-0095 overwrite capability.
Conflict choices and resumed plans also retain the exact original target binding;
a value-equal foreign binding is rejected before effects (ADV-006). Qualified file
evidence refuses roots, remote paths, last-known paths, non-files, source/target
aliases and mismatches with the frozen source or original target. These immutable
facts alone grant no native overwrite capability. Exact modal ownership remains
separately required.

### SEC-004 — CI and runtime use least privilege

- Status: **active**
- Enforcement: workflow scan and adapter design.

Workflows default to `contents: read`, checkout does not persist credentials, and only CodeQL analysis receives `security-events: write`. Runtime code does not request elevation or broaden ACLs. Privilege escalation requires a new threat model and ADR.

### SEC-005 — Secrets are prohibited in repository content

- Status: **active**
- Enforcement: local secret-pattern scan, negative proof, and GitHub push protection when hosted.

Credentials, private keys, connection strings containing secrets, signing keys, and access tokens are never committed, even as test data. Tests construct unmistakably synthetic values at runtime.

### SEC-006 — Workflow dependencies are immutable

- Status: **active**
- Enforcement: workflow conformance scan and Dependabot.

Every external GitHub Action is allowlisted and pinned to a full 40-character commit SHA with its release tag in a comment. Mutable tags and branches are prohibited. Dependabot proposes updates; the security gate verifies them.

### SEC-007 — Every package advisory blocks

- Status: **active**
- Enforcement: repository-wide NuGet Audit and dependency review.

NuGet audit is enabled for direct and transitive dependencies at `low` severity. `NU1901` through `NU1904` are errors. Advisory suppressions are prohibited. Pull requests adding any known vulnerable dependency fail dependency review. ADR-0110 removes the separate audit report prerequisite. The restore and dependency checks remain in force.

### SEC-008 — Static security analysis is explicitly requested

- Status: **active**
- Enforcement: CodeQL manual workflow at implementation stage.

CodeQL is optional for integration and release under ADR-0110. When selected, it uses the extended security-and-quality query suite in explicitly requested deep review. It has no periodic or PR trigger. C# is analyzed without a build, and the canonical CodeQL configuration excludes only generated `obj` trees; it does not define a positive `paths` allowlist that could omit modified, untracked, or newly added owned source. Repository conformance protects the query suite, build mode, configuration reference, and exact generated-path exclusion with negative proofs. Results are uploaded as code-scanning findings. CodeQL findings are not converted into a baseline. Workflow success does not establish semantic acceptance; read back the complete applicable analysis/ref and its alerts from the code-scanning API. Under [ADR-0102](adr/0102-evidence-based-codeql-disposition.md), acceptance of a selected CodeQL result requires successful applicable analysis and zero unresolved/actionable owned findings. Every retained raw finding, including outside edited files, needs an evidence-backed nondefect disposition through the existing PR review. Raw open, fixed-but-not-yet-reanalyzed, reviewed-nondefect and unresolved counts stay separate; pending fixes and incomplete analysis/readback prevent acceptance of that result. SEC-013 governs actual findings. Queries, severities, owned-source scope and raw alerts remain visible, with no dismissal or permanent exemption.

### SEC-009 — Deep review follows security and release impact

- Status: **active**
- Enforcement: explicitly dispatched deep-review workflow and report.

[ADR-0110](adr/0110-optional-review-evidence.md) removes mandatory Deep Review, CodeQL and separate audit reports for integration and release. Missing reports and elapsed time alone cannot block a decision. The existing manual workflow remains available. Reuse its successful canonical result for unchanged inputs. Preserve failures, actual findings and affected safety tests.

### SEC-010 — Logs minimize sensitive data

- Status: **active**
- Enforcement: diagnostic contract tests.

Logs use typed event IDs and provider kinds. Credentials, environment values, file contents, command lines, UNC credentials, tokens, and full paths are prohibited. Path evidence is reduced to a stable salted diagnostic fingerprint and non-sensitive basename only when required.

### SEC-011 — Security failures fail closed

- Status: **active**
- Enforcement: command and provider tests.

Unknown capability, ambiguous identity, verification failure, stale state, malformed settings, unavailable security scanner, or incomplete destructive confirmation stops the affected operation. It never selects a permissive fallback. Settings writes preserve malformed input; reject reparse points observed in the Windows local ancestor chain and at the document itself; freeze the temporary file's Win32 identity while its owned handle is open; and revalidate the approved ancestor anchor, destination identity and exact content, plus temporary identity and exact bytes immediately before atomic publish. A later observation cannot replace the approved ancestor anchor. Each write selects one sibling temporary candidate through the injected identifier source (ADR-0070). Every observed entry kind at that candidate is a collision, without retry; its generated name does not establish ownership. Legacy fixed-name and other-attempt residue is neither read nor removed. Closed failures report directory-creation state and temporary residue separately. Distinct candidates no longer serialize different stores: a detected destination change rejects the stale writer, but two writers can pass their final comparisons before either publishes. ADR-0040 and ADR-0070 retain the residual reopen race of the path-based BCL directory, document, publish, and cleanup operations, without cross-process compare-and-swap or merge guarantees.

Schemas5-6 require an exact shipped interface-language identifier. Schemas1-4 acquire
System in memory only; unknown or wrongly typed language values reject the whole document
without repair. Only the closed InterfaceLanguage reaches the window-owned MRT context;
System restores its originally captured qualifier without a process-global override
(ADR-0086, ADR-0088, ADV-012). Schema6 requires nullable windowPlacement: exact Int32
coordinates and positive dimensions, plus restored or maximized state. Duplicate, unknown,
missing, wrongly typed or unsupported members reject the whole document. Schemas1-5
gain absence in memory only. Automatic placement saving cannot repair rejected startup
content; valid changed final values use the same complete-value queue and strict atomic
store (ADR-0089). These extensions introduce no alternate persistence path.

### SEC-012 — External AI review requires explicit approval

- Status: **active**
- Enforcement: workflow secret and network review.

Repository content is not sent automatically to Claude, ChatGPT, or another external model. An AI red-team integration requires an ADR naming the provider, exact data sent, retention policy, credential boundary, cost ceiling, prompt-injection defense, and human owner. The explicitly requested adversarial review remains deterministic and model-independent; ADR-0061 disables periodic execution. A task-specific authorized design consultation does not create standing authorization for an external code-review integration.

### SEC-013 — Security debt has no silent grace period

- Status: **active**
- Enforcement: issue and release policy.

Critical and high findings stop development of unrelated release work until contained. Any leaked credential is revoked before code cleanup. Actual defects and unknown or insufficiently understood findings remain blocking at every severity. For CodeQL, only an evidence-backed nondefect disposition under ADR-0102 can establish that a retained warning is not a defect; note severity alone is insufficient. A fix remains pending until applicable successful analysis and readback. This is not acceptance of known security debt. Waivers cannot suppress advisories or destructive-operation risks, and compiler/analyzer rules and protected mutation thresholds remain unchanged.

### SEC-014 — Native interop keeps a closed safe surface

- Status: **active**
- Enforcement: repository conformance and negative proof.

Registered application settings are untrusted. The catalog admits only
absolute, drive-qualified .exe paths and rejects malformed or duplicate
bindings as a group. Shortcuts never execute on load. Launch uses a single
explicit process request without a shell, arguments or elevation. Paths do
not pin binaries. A changed executable may be launched by a subsequent key
press. Verify the window's process and path before applying a saved rectangle.
Skip positioning on ambiguity, inaccessible processes or a missing monitor.
Foreground changes are requests subject to Windows policy. Native message
delivery and handle reuse can race identity checks. ShortcutDocumentTests,
ShortcutSettingsTests and ApplicationKeyTests cover input, persistence and
routing. Real foreground behavior requires a separate desktop trial.

Native Windows imports live only in Infrastructure.Windows and use source-generated marshalling. `AllowUnsafeBlocks` is enabled only for that project because the interop generator requires it; handwritten `unsafe` code and enabling unsafe blocks in any other project are prohibited. Interop failures are normalized at the provider boundary and never weaken identity, containment, or collision revalidation. Each identity form keeps exactly one owner: the ADR-0049 `9P` file-system literal and both WSL handle-facts entry points exist only in `WindowsFileIdentifier`, only `WindowsWslFileSystem` reaches the 9P-guarded reader, and no other production file reaches the unguarded reader.

The ADR-0063 recycle boundary uses source-generated COM interfaces and unique wrappers. One awaited Shell operation owns initialization, callbacks, receipt lifetime, final release and COM uninitialization on one STA. Application sees only the existing typed port outcomes. No Shell object escapes that lifetime, and no elevation, global Shell worker or second delete command is added.

## Hosting controls required before first push

Under ADR-0061, retain required PRs, squash-only merging, resolved review threads, no bypass actors, and force-push/deletion protection. Remove unconditional required CI statuses so document-only PRs can merge without starting CI; the reviewer must inspect the evidence selected for the actual change. Retain dependency graph, Dependabot alerts/updates, CodeQL findings, secret scanning and push protection. Scheduled-security health is not a merge requirement because periodic execution is disabled.

## Context and Explorer handoff extension (ADR-0091)

Context events are untrusted presentation requests. Only an exact rendered snapshot
and owned visible row can synchronously acquire targets; background context exposes
folder commands only. A frozen selection scope retains both pane endpoints and only
its captured candidates may submit. Stale/foreign/disabled/replaced/consumed callbacks
cannot widen the batch, mutate a new target, cancel a replacement or steal its focus.
This extends ADV-014/ADV-016 and existing text-input ADV-013; it creates no bypass of
name entry, deletion confirmation, provider inspection or FileOperationGateway.

ADV-019 also covers Explorer reveal as a separate explicit purpose through the same
Shell boundary. RevealLocation may admit roots while activation still refuses them.
The existing UNC/WSL length/name admission and current-logon authentication boundary
remain. The exact path is parsed into one owned absolute PIDL on the existing STA,
selected with cidl0/no child list/no flags, and freed on every native return path.
Cancellation before parse/final handoff prevents the next phase, but cannot interrupt
an in-flight synchronous native call or undo an accepted handoff. No shell command,
verb, argument construction, fallback, credential retry, existence/identity preflight
or stable-target promise is added. Tests use a bounded native seam and actual owned
PIDL parse/free; real Explorer display is a separate environmental tier.

The conflict modal extends ADV-014: every delayed decision carries
the exact rendered OperationAwaitingConflict and is rejected against any later or
value-equal foreign owner. Native controls belong to one owner and cannot rebind old
gestures after revalidation. Cancel buttons are qualified; the existing current-key
Escape route is unchanged. Modal ownership alone enables no filesystem effect or capability.

ADR-0095's implemented OverwriteContents contract extends the existing
ADV-003/004/005/006/007/014/016/017/018/024 boundaries. Exact target consent, ordinary
NTFS/default-only admission, original backup/content revalidation and source-delete
stream/attribute checks precede destructive acceptance. The canonical receipt must
record possible modification before a write/truncate call, retain artifact identities
and qualified paths, and preserve a flushed append-only mapping before target mutation.
Late aliases and final-check-to-mapped-write races are explicit distinct residuals.
No copied security descriptor, privilege enabling, automatic recovery/scan, path-based
cleanup or metadata-fidelity guarantee is permitted. Its implementation and selected
proof are recorded in the [transfer record](quality/2026-11-25-transfer-conflicts.md).

The implemented artifact receipt transport keeps a known stable object identified even
when complete metadata is not yet observed. Closed full-identity knowledge, qualified
path, content proof and link-cleanup observation remain independent. Target/duplicate
artifact refusal uses stable identity regardless of full-metadata knowledge (ADV-005/006).
The native artifact owner now registers a candidate before CREATE, retains a returned
handle before queries and stores stable identity before full metadata. Later query
failure or contradictory ID preserves all learned identity evidence and drops current-
path qualification. One-shot creation and handle-only disposal never clean by path
(ADV-004). The integrated provider retains that owner through preparation and cleanup.

The pure ADR-0095 recovery codec bounds payload and total input before parsing, rejects
invalid complete records and impossible partial headers, and binds completion to the
exact initial-frame SHA-256 even when tokens repeat. Strict text/canonical schema and
four distinct local paths/objects prevent hidden aliases or normalized mapping changes
(ADV-005). Its decoded observations authorize no live recovery or deletion; normal
preparation, mutation and cleanup remain owned by the admitted native attempt.


The internal ADR-0095 file-requirement stage now makes each verified file retain an
explicit DefaultStream or OverwriteContents requirement. ADV-007's strict case uses
the same held-path/native admission owner for local NTFS, regular/single-link shape,
Normal/Archive attributes and only an unnamed stream. It compares complete source
and target snapshots, refuses object aliases and repeats source after target. The
existing deletion admission repeats these checks after its final leaf identities;
failed queries and late stream/attribute/link changes retain source. Ordinary copies
retain their existing contract. ADR-0069's final-query-to-path-mutation interval and
the stated metadata/mapped-writer limits remain.


### Qualified overwrite provider integration — ADR-0095

ADV-005/006 now exercise the existing CopyAsync entry point awaiting every inner
preparation/write/append/cleanup task inside WindowsLocalIoExecutionBoundary.
WindowsOverwriteCopy retains the same attempt before effects, returns its receipt
after disposal on normalized I/O failure or cancellation, and reports success only
after all cleanup completes. No failure is retried or converted into a new conflict.
Original consent is compared again in resumed preflight and immediately before effects.

ADV-007 exercises strict receipt production in the existing tree verifier and gateway
refusal of DefaultStream, directory evidence or foreign source/target objects.
OverwriteContents never requests atomic move and the provider rejects it independently.
Explicit identifier composition uses the same injected boundary and tests supply
deterministic tokens. The initial preflight qualifies eligible targets through the
existing native admission; rejected capability remains explicit. No new command or
alternate transfer path exists.

### Initial qualification and receipt retention

Reservation-only/duplicate/later targets have no qualified original overwrite evidence.
Native invalid recovery path text refuses before effects; expected InvalidDataException
returns the existing retained provider receipt. ADV-005/006 boundary tests and the
independent review cover those corrections. The choice factory owns evidence admission;
removing its duplicate immutable null guard in plan validation changes no admitted
state, and explicit unavailable/Cancel/foreign-target refusal tests remain.

Enabled case-sensitive refusal and bounded owned process-crash proof retain the exact
limits and commands in the quality record. No copied security, privilege-enabled runtime,
automatic recovery or ordinary-user-file experiment follows from this contract.
Directory merge has its separate admitted scope below; release follows its own proof.

### Qualified directory merge — ADR-0096, November 29

File overwrite is integrated by PR #591. Directory merge, integrated by PR #598,
extends the same ADV-003/004/005/006/007/011/014/016/018/024 boundaries; technical
acceptance is separately recorded in the directory-merge quality record.

Complete source trees, full/stable source observations, disclosed merge containers
and original choices are immutable across conflict answers. Native preflight checks
all selected roots, aliases, descendants, cancellation and target reservations before
effects. Complete-batch artifact reservations include future targets and retained
members. Provider receipts enter the existing journal before validation can refuse
foreign artifacts or contradictory child observations; earlier effects never vanish.

New entries retain exclusive creation. Merge does not grant overwrite consent, allow
links, admit remote/WSL/case-sensitive containers or refresh an approved target.
Verification binds every selected child and exact mapping to the original plan,
checks complete source/target coverage and preserves retained members independently
from copied evidence. Known source object identity cannot disappear or substitute in
verification or source-deletion admission. Ordinary and WSL complete-copy coverage
keeps its exact membership contract.

Only verified selected children can be deleted. Removal is nonrecursive; retained or
new children cannot be swept up. Confirmed child removals survive later failure, and
a retained source root never becomes SourceDeleted. The fixed final target snapshots,
original source observations and immediate owned-source-parent reanchor follow
ADR-0096. Final reopen, mapped/kernel writer, source-parent recapture and copy-time
merge-container object-reuse limits remain explicit; there is no atomic tree snapshot,
whole-tree rollback, automatic recovery or guarantee against privileged mutation.

Native consent proof uses an isolated non-input desktop, private settings and the
unchanged adapter/XAML/resources. It establishes owner/focus/control/render behavior
only; capture-only callback probes do not prove a physical keyboard route or execute
an actual merge. Filesystem execution is proved separately in owned native fixtures.
