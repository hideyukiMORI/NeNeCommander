# Search design daily report — December 3, 2026

Status: active. The07:19pause was superseded by hide's later resume instruction.
Issue536 remains open and ADR0097 proposed. See the [December2 report](2026-12-02-search-design-daily-report.md) for
accepted604 integration and prior search host, settings, shared preview and numeric evidence.

## Text boundary increment

The new standalone candidate distinguishes actual EOF from a reader cap, recognizes explicit
UTF8/UTF16 BOM policy, refuses UTF32, limits bytes/UTF16 output/logical lines, and continues
strict validation after display truncation. It preserves scalar/CRLF boundaries and returns
no preview text for invalid or binary-candidate input. These are proposed policies and
synthetic inputs only, not defaults or product activation.

Independent review found that the installed decoder can buffer an impossible UTF16BE odd
prefix at a cap. Original12 reproduces two false Content results. Source13 adds the narrow
continuation guard, and16groups/18,439conditions pass with clean builds. Five exact causal
controls fail as intended. Original01 runner,02/03 fixture and12 candidate failures remain,
with input/source/DLL/readback bindings. Final review finds no further required correction.
See [quality](../quality/2026-12-03-search-text-boundary.md) for commands, outcomes and limits.

No product/full CI/Preview/native-file test is started. The search branch remains documents
only versus accepted main9ba16ec. Search536 and other unfinished worktrees/output remain.
No publication or cleanup approval is pending. Next is the actual bounded reader/identity/
payload ownership boundary, followed by host integration and remaining image/input/design work.

##00:42JST held-handle reader

The [reader experiment](../quality/2026-12-03-search-content-reader.md) reuses actual accepted
WindowsLocalIoExecutionBoundary, WindowsTransferPathLease, WindowsFileIdentifier and
WindowsTransferContentIo binaries.16groups/97conditions across byte-identical19/22/23 cover
real EOF/probe/64KiB/short-read boundaries, actual links/metadata change/sharing, held
cancellation/fault disposal and scripted drive changes. Five controls fail exact assertions.
Original18/20/21 failures stay; mapping22 proves only this fixture's refusal/release behavior.

readback30 binds all source sets, accepted/reference/consumer DLLs and retained fixture inventory
including two links. Independent review31 requires no further correction. A1byte EOF probe is
outside the decoder payload and is not certified as valid text. Fresh held-file identity is
not prior-listing identity, a content freeze or a general writer-exclusion guarantee.

No product/native renderer/UI/CI/Preview activation. Next connect the unchanged text reader
and immutable result into the current shared preview request/lane drain. Keep all unfinished
sources/output/worktrees; no cleanup or publication hold.

##00:57JST real text payload through shared host

[Connection35](../quality/2026-12-03-search-content-connection.md) passes14cases/81assertions
on unchanged host109/reader19/text13 plus payload content ownership and expected-I/O state
adapter. It connects exact typed current targets to real native reads and proves stale
completed-byte A/B/A disposal, selected/ordinary/Stop/settings drain, movement, missing-file
recovery and unexpected/release failures. Six controls36–41 fail their intended assertions.

Readback43 binds seven source/reference sets, accepted consumer DLLs and exact original host/
reader/decoder. Review44 finds no required correction. Held I/O gates precede the native call:
actual lease await/close is proved, in-flight kernel cancellation is not. Test instrumentation
retains observations and no whole-process memory/GC guarantee is made. Metadata refusal is
conservatively unavailable; final product failure-state policy remains open.

No product/UI/native-image/CI/Preview activation. Next investigate image integrity and native
resource/allocation bounds while preserving earlier PNG recovery evidence and all raw results.

##01:16JST PNG checkpoint and periodic compression

hide requests a good-boundary daily report/handoff and then says to compress context
periodically at good work boundaries. This is a checkpoint request, not a Stop. Continue
under the existing instruction after recording this completed unit and compacting.

[PNG source50/run51](../quality/2026-12-03-search-png-boundary.md) passes9groups/632conditions,
with66native starts and193/193 completed unique-wrapper acquisitions/releases. It bounds a
narrow RGBA8/noninterlaced/IHDR-IDAT-IEND subset, validates CRC/order/full zlib completion and
raw size/filter, then explicitly decodes with PNG2. Six controls52–57 fail exact assertions.
Original49fixture nullable build failure remains; no product behavior changed. Default
ZLibStream returned all raw data with1–4 Adler bytes absent; the candidate refuses those inputs.

Readback59 matches8input sets/64files,7clean builds, original Native.cs and final binary/runtime
bindings. Independent review60 finds no required correction. The positive-size-read/one-byte-
source/EOF-throw inference is tied to inspected runtime10.0.15; cancellation is between native
calls. Caller bounds and wrapper counts are not native peak/leak or broad PNG/product proof.
Source50 is current; raw logs/controls and all preceding experiments remain retained.

This daily report, handoff, quality record, proposed ADR and project state are updated together.
No image provider/shared-host connection, UI, CI, Preview or536 acceptance is claimed. Next is
native image allocation/lifetime and host-owned payload proof, preserving all listed limits.
No cleanup/publication hold; unfinished task outputs and worktree stay in place.

##01:33JST actual image/pixel ownership connection

[Image connection64](../quality/2026-12-03-search-image-connection.md) uses one actual bounded
read core for text and images, the unchanged strict PNG candidate and a private retirable
pixel capability. The14 affected text cases pass81assertions;15 image cases pass153assertions,
plus1 final native-balance guard.80native starts complete240acquisitions/240releases.

Exact target/EOF/cap, image/text reuse, held native-stage movement/action/Stop/settings drain,
stale actual-pixel A/B/A, post-decode identity/fault and delivery/cleanup failure release pass.
Repeated64selections retain only the current pixel array field; exact1MiB output passes.
Five causal controls65–69 fail intended assertions; readback71 matches six48-input sets,
six clean builds, all accepted DLL consumers and unchanged original PNG/host mechanisms.
The inherited intermediate text-log reader19 wording is explicitly corrected in the record.

Native holds are between calls; no native internal peak/leak, in-call interruption, GC or UI
proof is claimed. Previously copied consumer buffers remain consumer-owned. The sole reader
is generalized, so prior reader19 byte equality is not claimed for64. No product activation.
Next measure image-path allocation/latency, then continue remaining renderer/input/design/
source migration work.536open/0097proposed; all unfinished artifacts stay and no cleanup hold.

Independent read-only review72 confirms the bindings, controls and bounded claims with no additional required correction.

##01:50JST image allocation/latency observations

[Measurement evidence](../quality/2026-12-03-search-image-measurements.md) keeps the actual
reader/PNG/pixel implementation unchanged and runs nine fresh processes.108 reader samples
plus three diagnostic decodes match exact pixels;111native starts/333acquisitions/releases.
216additional component samples isolate strict validation and accepted lease/facts costs.
Readback79 binds42inputs,3clean builds, accepted consumers, all fixtures/runtime/raw results.
Preparation77's newline-match failure remains;78 uses a new corrected fixture snapshot.

Warm reader medians are3.3975/6.5842/181.14235ms for tiny/compressible/incompressible PNGs.
The strict incompressible validator alone has166.42295ms median. Existing path safety checks
allocate about4.4MB at fixture depth;32extra ancestors raise this to21.5MB for the same24-byte
pixels. The original361.0882ms boundary outlier remains unexplained and retained. These are
instrumented finite observations, not native-only memory/peak/leak or latency guarantees.

No safety checks, product defaults or production behavior changed. Byte/pixel caps cannot
stand for a whole-operation memory bound; path ancestry, native resources, temporary copies
and consumer buffers remain explicit design work. Next inspect actual renderer/color/alpha/
copy ownership before UI integration.0097proposed/536open; no cleanup/CI/Preview/publication.

##02:06JST synthetic WinUI pixel presentation

[Renderer evidence](../quality/2026-12-03-search-image-renderer.md) uses authored color tiles
and the unchanged64pixel owner in an isolated offscreen WinUI process. Current85 passes
eight captures/8,180conditions (8,000 are final black-frame pixels). Premultiplied BGRA matches
explicit color/alpha values; straight bytes miscompose over black. The WriteableBitmap frame after upstream RGBA retirement equals the completed SoftwareBitmapSource frame after its SoftwareBitmap mutation/closure. Changing the exact BGRA array passed to WriteableBitmap was not directly observed. Explicit Image.Source=null precedes source disposal; replacement is
all black. Actual capture extent is200x40 at125% DPI, not requested160x32.

Three omission controls86–88 detect premultiplication, channel order and Source-clear guard
omissions. Readback91 binds seven12-input sets, six clean builds,18accepted DLL consumers,
nine unchanged64files per source and29raw-frame readbacks. Original82compile,83DPI/empty
fixture and90XML lookup failures remain. No original reader/host behavior suite is repeated.

This is finite native XAML readback, not full product/UI/input/design acceptance. Native/GPU
release time, peak/leak, profiles/gamma/HDR and asynchronous shared-lane renderer ownership
remain unproved. Next extend the existing single lane to own renderer preparation, qualify
completion by current request and dispose/drain stale results before actions/Stop/settings.
0097proposed/536open; all unfinished artifacts remain, no cleanup/publication hold.

Read-only review93 corrects the WriteableBitmap claim to upstream RGBA independence; all source/raw-frame bindings match and no other important false acceptance is reported. No behavioral rerun is needed.

##02:27JST actual renderer through the shared content lane

[Renderer connection106](../quality/2026-12-03-search-renderer-connection.md) connects the real
reader/PNG/pixel owner to awaited SoftwareBitmapSource preparation and final current-host
qualification before Image.Source attachment.14cases/138conditions pass;18native decoder
starts/54acquisitions/releases. Three current raw frames verify exact authored color, fresh
A/B/A output and all-black detachment. Selected/ordinary action, Stop/settings drain, failure
aggregation and reentrant publication retire the owned renderer/pixels.

Original96's29content cases/235conditions pass and are reused on unchanged affected inputs;
its later UI timeout remains, with exact cause unresolved.97's diagnostic writer introduces
a review-found retirement leak;105 reproduces it and106 removes all four diagnostic calls.
Final review108 finds no further required correction. Five omission controls remain mapped
to unchanged boundaries. Readbacks104/107/108 bind432inputs/9clean builds/27DLL consumers/
16frames; all42original64files per source are unchanged. Inherited summary scope text is not
authoritative. No full/native-in-call cancellation/GPU-resource/UI-input/design acceptance.

Next connect actual post-publication snapshot invalidation: a getter becoming null alone
cannot detach Image.Source after a host-external update. Preserve one canonical observer/
content lane and prove detach ordering/reentry/faults. Other numeric/source/preparation/
private bookmark/product migration prerequisites stay open.0097proposed/536open; no product
change/CI/Preview. All unfinished artifacts remain; no cleanup/publication hold.
##02:50JST snapshot render-boundary retirement

[Snapshot retirement118](../quality/2026-12-03-search-snapshot-retirement.md) models existing
session/pane/queued-settings render entries and reconciles exact current owners before
rendering. Stale images/pixels detach through the same content lane; stale ranking uses its
existing cached terminal stop. Retiring callbacks cannot reopen obsolete captures or revive
Stop. Unchanged notifications preserve current preparation.

Final118 passes16new snapshot plus14renderer cases,30/291,36native starts/108wrapper releases.
Changed opening/ranking/replacement guards justify126's29content cases/235conditions on the
same final implementation;59selected cases/526conditions total. Four omission controls fail.
Readbacks125/127 bind588inputs/12clean builds/36DLL consumers/6frames, all mapped to unchanged
reader/renderer/lane code. Original112/113 stale-source,116same-state reentry and117post-callback
stale-admission failures remain. Read-only review128 finds no further required correction.

Bridge.HandleAsync lacks real _paneWork admission; operation/settings notifications are
manually supplied. No arbitrary async-command/Stop integration or universal observation is
claimed. Next connect reconciliation through the existing host command owner and actual
progress/settings callbacks. Original source/numeric/preparation/private bookmark/atomic
SelectionSession migration and input/IME/design requirements remain.0097proposed/536open;
no product change/CI/Preview/publication. Continuous work remains active; save/compact at
this completed unit and continue. All unfinished artifacts remain; no cleanup hold.
##03:13JST owned command and actual callback connection

[Owned rendering145](../quality/2026-12-03-search-owned-rendering.md) connects the existing
selected/ordinary/movement/Escape owner to real Application command start/completion,
gateway progress and queued SettingsSession notifications. Current authority is reconciled
before rendering; post-Stop notifications cannot rebuild content.132 preserves the initial
missing connection. Independent review finds a start-render failure that abandons an
already-started command;144 reproduces it and145 retains the full command drain and both
original exceptions. Final read-only review reports no further required correction.

145's12cases/95conditions plus152's30prior renderer cases/291 and153's29content cases/235
give71selected cases/621conditions. Six omission controls detect their intended boundaries.
Readback157 binds825input observations/14clean builds/42DLL consumers/3raw frames and no
remaining owned process.123native starts acquire/release369wrappers;43prepared sources retire
once after detachment. Original134/151compile failures and136watchdog remain;137–141were
prepared but unrun and are excluded. Inherited content stdout scope is explicitly stale.

Actual callbacks still use scripted provider ports in an isolated offscreen WinUI host.
One stale-settings case deliberately changes the actual owner outside that host. Diagnostic
collections/queued-error capture are not accepted product memory or fatal-error policy.
CommanderWindow/product sources remain unchanged. No CI, product/API/design acceptance,
Preview distribution or cleanup.536open/0097proposed. All original/unfinished D work remains.

Next compose the separate117numerical policy and explicit bounded ranking outcomes into
this same owner, then continue source/preparation/private-bookmark/SelectionSession/input
work. Save this completed unit and compact; continuous work remains active without Stop.
##03:30JST bounded query outcomes checkpoint

[Bounded outcomes168](../quality/2026-12-03-search-bounded-outcomes.md) connects the separately
measured candidate policy to the existing ranking lane: complete/empty results, five limit
reasons, expected cancellation and real failures remain distinct. No partial ranking or old
query view can grant current action/preview authority. Numerical values and2048tick slices
remain provisional; programmatic states are not accepted UI messages/design.

162retains the old adapter's terminal failure for oversized queries. Review finds cross-query
limit relabeling;166reproduces it and167guards exact pipeline request identity for every
terminal result.168adds all-six-state/payload rejection and real pending-preparation cancel
proof. Final read-only review175 finds no further correction. The large-label fixture uses
actual typed Application entries with synthetic short paths, not huge real filenames.

35selected cases/261conditions include163's14new cases,167's1reproduction,168's2additional,
164's8individual successes before its later failure, and169's10remaining/corrected existing
cases using the168binary.164overall remains failed.165reproduces its outdated preview-offer
fixture order on unchanged145;168fixes only that order and asserts real admission. Three
controls170–172fail as intended. All original source/log/failure records remain.

Readback174binds563input observations,10clean builds,30accepted DLL consumers and450unchanged
145source comparisons. Algorithm execution is unchanged; only the request projection and
helper maximum differ. The real image case retires2prepared sources/6tracked wrappers with
2native starts. Current product code is unchanged and no owned process remains.

Next inspect preparation allocation and exact-source ownership before introducing any reuse.
Final implementation is D:/NeNeCommander/evidence/search-preview-20261203/render-host-source-168;
runner run-render-host.ps1; separate measured117source lives in search-design-20261202.
Current rank adapter still prepares candidate text per query; do not mistake numerical
composition for a retained-preparation policy. Preserve complete-source admission, request
generation, latest-pending limits and genuine work/drain ownership. Other source adapters,
private bookmark/atomic SelectionSession migration, path-depth/native resources and actual
input/IME/design remain open.0097proposed/536open; no product/CI/Preview/publication/cleanup.
Save this completed unit and compact periodically; continuous work remains active until Stop.
All unfinished D sources/output and original failures stay. No approval or cleanup hold.

##03:52JST exact-source preparation checkpoint

[Source preparation191](../quality/2026-12-03-search-source-preparation.md) retains one fully
prepared exact source through the existing ranking lane. Query edits reuse it; replacement,
invalidation and Stop clear its slot while real active work drains. Cold/warm queries retain
the same logical work and terminal outcomes. Candidate numeric policy remains provisional.

Independent review finds180's arbitrary construction and mutable arrays.187/188 reproduce
wrong results;189 closes creation inside an exact-source Builder and removes writable aliases.
190 rejects both original attack paths at compile time. Final review194 finds no further
required correction.179's test await failure is retained separately.191 implementation is
byte-identical to189 and adds only the warm cancellation/source-change case.

27selected cases/15748conditions:189 nine/15582,191 one/11,192 existing bounded17/155 using
191binary; three suite guards included. Four controls on180 detect their omissions, explicitly
not final-source mutation coverage.193 binds616input observations,8clean builds,24accepted
DLL consumers,520unchanged168comparisons and no live owned process/product delta.192's two
actual image sources retire once after detachment with2native starts/6tracked releases.

At4194304total UTF16 units, current-thread allocation is16794088bytes cold vs6896warm, with
identical4196272logical ticks. This excludes source creation and is not peak/heap/native/GC
free-time or UI latency proof. Slot retirement is reference removal, not deterministic GC.
No production API/default/design/CI/Preview/publication/cleanup acceptance occurs.

Final source: D:/NeNeCommander/evidence/search-preview-20261203/render-host-source-191.
Next inspect command/bookmark/recent-location projections and exact original admission,
then private bookmark/atomic SelectionSession migration. Native path-depth resources and
actual input/IME/design remain open.536open/0097proposed. Save/compact at this boundary and
continue until hide says Stop. All unfinished D sources/output and original failures stay.

##04:07JST existing command projection checkpoint

[Command projection200](../quality/2026-12-03-search-command-projection.md) ranks exact original
palette candidates using the accepted display APIs and actual3language resources. Canonical
order, availability, title/shortcut and original command identity remain. Eight cases400
conditions pass, including actual original SelectAll, unavailable/noncatalog refusal,
close/reopen and active/passive staleness, localizer reentry and existing-lane preparation.
Three final-source controls fail as intended.205binds408inputs/4clean builds/16DLL consumers,
366unchanged191comparisons and18resource copies. Original198type conflict and199internal API
compile failures remain;200uses a reference alias for display APIs and unchanged owner source.

This is a read projection, not an additional SelectionHost source or completed action bridge.
The test explicitly drains its lane before actual palette submission. Title TAB shortcut
ranking text is provisional; original separate-field substring palette behavior is unchanged.
No product/native UI/input/design acceptance. No independent agent was needed for this small
pure projection. Main9ba16ec product remains unchanged; no owned process/cleanup hold.

Current projection source: D:/NeNeCommander/evidence/search-preview-20261203/render-host-source-200.
Existing final shared-host/source-preparation191 remains reusable unchanged. Next recent/history
and bookmark projections within Application: history and direct bookmark navigation latch are
internal, so extend declared owners during atomic SelectionSession migration; never fake the
manager state or add reflection/parallel dispatch. Preserve duplicate visits, reverse order,
current exact settings and ordinary navigation semantics. Native path-depth and actual input/
IME/design remain.536open/0097proposed. Keep unfinished sources/outputs and original failures.
Continue until hide says Stop; record/save/compact at completed units.

## 04:21 JST history and bookmark projection checkpoint

[Application projections210](../quality/2026-12-03-search-application-projections.md) use the
existing Application friend boundary and accepted Domain/Application DLLs. Exact history
visits preserve duplicates/reverse order and actual100-visit bound; bookmarks preserve
configured order, category metadata, exact entries and stable UserSettings identity.
Fresh SettingsSnapshot wrappers do not falsely invalidate. Existing ordinary navigation
and direct bookmark latch are exercised, including no-slot entries/typed failure recovery.

Ten cases/155conditions pass; four final-source controls detect omissions.216b binds90input
observations,6clean builds,12accepted DLL consumers and66unchanged helper copies.
209's failed retry assumption after a throwing provider task remains;210 changes only
the fixture and asserts the pane stays unavailable.216's process-check self-match remains.
No product/API/native I/O/full recovery claim; no owned process or cleanup hold.

Current source: D:/NeNeCommander/evidence/search-preview-20261203/application-projection-source-210.
Runner: run-application-projection.ps1; readback: application-readback-216b.json.
These read projections are not shared-host source/admission integration. Next atomically
extend existing CommandPaletteSession ownership to proposed SelectionSession sources/surfaces
in an isolated Application composition. Preserve palette/context validation and existing
CommanderSession dispatch, ordinary navigation and direct bookmark latch. Retain shared
ranking/content lanes, final post-drain qualification and actual pane-work admission.
No separate selection owner/dispatcher. Native resources/input/IME/design remain.
#536open/0097proposed. Continue until Stop; keep unfinished D artifacts and original failures.

## 04:46 JST unified Application selection experiment

[Selection ownership230](../quality/2026-12-03-search-selection-ownership.md) composes the four
candidate sources into the original palette/context owner in an isolated full Application
copy. Pending action, cancellation, Stop, query/result identity and final dispatch reuse the
existing coordinator, pane reducer/navigation and direct bookmark latch.421of428original
sources remain byte-identical. This is a new Application DLL with accepted Domain, not a
change to the product or its public APIs.

Independent review twice identifies publication alias defects. Five original reproductions
remain;230 copies once before fresh state observations and privately owns candidate arrays
without public SyncRoot access.19current cases86conditions plus two reused original palette/
context cases12conditions give21distinct cases98conditions, one suite guard. Five targeted
omission controls fail as intended. Readback238 binds5843inputs/13clean builds/26Domain
consumers/13newApplication consumer pairs and confirms no owned process or product delta.

The final independent review request fails to execute; no independent final verdict exists.
Root directly reviews the final changes and evidence. Original preparation220, test221and
diagnostic-printing222failures remain; these are distinct from the five publication defects.
No full gate/native/UI/production acceptance or Preview is claimed.

Next replace the earlier host's experiment-only admission owner with this Application owner,
connect real pane-work/both-lane drain and actual complete-query outcomes, and update affected
Presentation/App consumers. Numerical/input/design/native resource limits stay open.
All unfinished work and original outputs remain.536open/0097proposed; no cleanup hold.

## 05:08 JST unified asynchronous selection host

[Selection host249](../quality/2026-12-03-search-selection-host.md) connects the isolated single
Application owner to existing actual AsyncWorkOwner/pump/ranking/preparation. Four source actions
use canonical coordinator paths after actual both-lane drain. Whole-query limits remain distinct
from zero matches and faults. Cancellation keeps scope ownership until drain; Stop and queued
actual settings notifications preserve current authority. No second selection state is retained.

Direct review reproduces stale-query lifetime loss, projection-reentry stranding and missing
pending-cancel focus in244/245;246 corrects them.247/248 isolate rejected-input no-op work
blocking reopen;249 uses one shared Application predicate for preflight and actual Begin.
Final24groups/151conditions include12original owner cases within one group. Five omission
controls fail exactly.256 binds5562inputs/12sets/11clean builds/22Domain consumers/11newApplication
pairs;430of434Application files unchanged from230, current product unchanged, no owned process.
No independent review verdict is claimed for this unit. All original failures remain.

Current source: D:/NeNeCommander/evidence/search-preview-20261203/selection-host-source-249.
Runner: run-selection-host.ps1. Readback: selection-host-readback-256.json. Native reader/PNG/
pixel/WinUI payloads are not connected to this host; content workers are controlled fixtures.
Command labels are ordinal fixtures, and progress-observer snapshot entry is manually invoked;
actual queued settings are exercised. Original native191/command200 proofs remain separate.

Next compose actual native content and renderer with this same Application query/result authority,
without restoring the earlier experiment-only owner. Presentation/App type migration, ordinary
pane preview, localized labels, input/IME/design and native resource limits remain.0097proposed/
536open; no product/CI/Preview or cleanup eligibility. Continue until Stop; record/save/compact
at completed units. All unfinished work and original failures remain; no cleanup hold.

## 05:24 JST native content through unified selection

[Native selection262](../quality/2026-12-03-search-native-selection.md) connects actual held-handle
text/PNG/pixel reads and awaited WinUI rendering to the same Application selection owner.
One payload retains both the fresh Application publication guard and renderer; retirement
clears Image.Source before source/pixel release. No former experimental admission owner returns.

Fourteen native groups plus24affected host groups give38groups/273conditions.261's first8native
groups/80conditions are reused; its later wrong-entry fixture failure remains.262changes only
two fixture updates, asserts changed actual pane facts and passes the remaining6/42.263passes
24/151on262unchanged. Original260preparation/type/nullable errors remain. Four final-source
omission controls detect exact failures. No independent agent verdict is claimed.

269binds8input sets/3800observations/7clean builds/21accepted dependency consumers/7experimental
Application consumer pairs and3raw frames.433of434Application files equal249; only isolated
friend access changes.7native files equal191. Exact/A-B-Aframes match and detached frame is
black; original failure writer omits exact dimensions, which are not claimed. No owned process
or product delta remains. No product/API/full CI/Preview or cleanup eligibility is established.

Current source D:/NeNeCommander/evidence/search-preview-20261203/native-selection-source-262;
runner run-native-selection.ps1; readback native-selection-readback-269.json. Keep original
failures and all unfinished D artifacts. Native subset/identity/resource/in-call cancellation
limits remain; ordinary pane preview/localized command labels/Presentation-App/input/IME/design
are still prerequisites. Next compose localized command projection and inspect atomic actual
consumer migration.0097proposed/536open. Continue until Stop; record/save/compact at boundaries.

## 05:39 JST localized unified selection and Presentation boundary

[Localized selection277](../quality/2026-12-03-search-localized-selection.md) connects actual
3language command display/ranking to the same Application owner and canonical dispatch.
All434Application files equal262.153of154existing Presentation files stay exact; the sole
ordinary-input predicate now requires SelectionClosed. One immutable display projection is added.

Original274/275/276 reproduce preparation/query reentry and exception stranding;277 qualifies
Query by prepared source/lanes and cancels the current same-source owner on projection failure.
Final10localized/24affected-host/2native groups give36groups/581conditions.278/279reuse277binary;
3omission controls detect exact failures.286binds6985inputs/6clean builds/24accepted dependency
consumers/12Application pairs/6Presentation pairs. Original272/273compile and284/285reader
failures remain. No independent agent verdict is claimed; direct review is explicit.

Current D:/NeNeCommander/evidence/search-preview-20261203/localized-selection-source-277.
Runners run-localized-selection.ps1 and run-localized-built.ps1; readback localized-selection-readback-286.json.
Actual App inventory286 has7old references in3files. Next atomically migrate actual composition/
palette/context consumers in an isolated App build; real input/IME/view focus/close, ordinary
pane preview, native/numeric limits and design remain. Title-TAB-shortcut relevance is provisional.
Product main9ba16ec unchanged, no owned process or cleanup hold.0097proposed/536open.
Continue until Stop; keep all unfinished D evidence/output and original failures.

## 05:54 JST actual App consumer migration and native compatibility

[App consumers290/294](../quality/2026-12-03-search-app-consumers.md) migrate4actual C# consumers
and build original App/XAML cleanly. Earlier286's7-reference scan missed one keyboard property
pattern;289reproduces it and290closes all8references.182of187App files unchanged; the remaining
project change is standalone composition.434Application/155Presentation files exact277.

Probe294 uses actual migrated CommanderWindow/PRI/palette/menu/Window.StopAsync with9unchanged
fixture helpers, a test-only partial bridge and one explicit OnLaunched startup seam.6groups/
18conditions pass: native controls, localized SelectAll, stale receipt/cancel, MenuFlyout context,
direct supplied new-state display and one scripted placement save. No physical input/IME,
production startup/settings or integrated new picker lanes is proved.292's native pre-case exit
has no managed diagnosis;291/293compile and295reader failures remain.

296binds4730inputs/6source sets/3clean builds/12accepted consumers/6Application pairs/
3Presentation pairs and exact probe-only changes. No owned process/product delta or independent
review verdict. Normal source app-selection-source-290; native probe source app-selection-source-294,
both under D:/NeNeCommander/evidence/search-preview-20261203. Runners build-app-selection.ps1,
run-app-selection-probe.ps1; readback app-selection-readback-296.json.

Next compose ordinary pane/picker preview through one content lane under the unified Application
owner, reusing109's responsive movement/quiescent-return contract without restoring its old
SelectionHost authority. Actual new picker input/view/IME/host-close and numeric/native/design
requirements remain.0097proposed/536open; no product activation/CI/Preview/publication/cleanup.
Continue until Stop; keep all unfinished D evidence/output and original failures.

## 06:13 JST ordinary pane and picker preview

[Shared pane preview299](../quality/2026-12-03-search-pane-preview.md) restores ordinary focused
content through the same content lane and sole Application SelectionSession. An immutable
receipt binds Commander/both panes/focus; the pump independently qualifies request generation.
Pure focus/Tab retires without waiting, while ordinary Open drains and rechecks exact captured
state before canonical dispatch. Escape cancels staged ordinary work without releasing ownership.

12new native groups plus24host/10localized/14native groups pass60/808, including4suite guards.
Five exact omission controls fail as intended.309binds5733input observations/9sets/6clean builds/
24accepted dependency consumers/12Application pairs/6Presentation pairs/5raw frames.433of434
existing Application files unchanged, one receipt added;155Presentation unchanged.28native
starts/84tracked acquisitions/releases; no owned process/product delta or independent verdict.

Current D:/NeNeCommander/evidence/search-preview-20261203/pane-selection-source-299.
Runners run-localized-selection.ps1 and run-localized-built.ps1; readback pane-selection-readback-309.json.
The two ordinary/current picker color frames and A/B/A frame match; detached frames are black.
These are explicit preview/observer calls and scripted provider actions, not actual new App
input/view/IME/close composition. Receipt validity may return with unchanged panes; host request
retirement/generation prevents obsolete delivery. Original native/numeric/design limits remain.

Next remove Fixture coupling from UnifiedHost and connect the actual CommanderWindow's existing
_paneWork and render/close routes. Do not create another pane owner or selection authority.
App290/294 sources/consumer proof remain separate.0097proposed/536open; no cleanup eligibility
or approval hold. Continue until hide says Stop, recording/saving at completed units. Keep all
unfinished D sources/output and all original failure evidence; prior controls are not mutation scores.

## 06:36 JST actual CommanderWindow ownership

[Actual window318](../quality/2026-12-03-search-window-host.md) injects the real _paneWork into
the unified host and connects existing ordinary input/render/Stop routes. Application remains
the sole selection authority. Real native preview holds drain before canonical action and
the actual placement/settings callback; repeated window Stop returns the same terminal task.

Standalone314 passes28groups/173conditions and actualApp318 passes11groups/41conditions.
They are separate compositions, not a full standalone rerun inside App. Four controls detect
single omissions:319 at earlier legacy completion,320 ordinary drain,321 observer retirement,
322 synchronous terminal phase. Initial expectation mismatch323 remains;324 reuses319.
Original313 fixture assumption,315 preparation and316/317 build failures are retained.

326 binds7157inputs/9sets/7clean builds/2failed builds,38accepted consumers,19Application/
12Presentation/5runtime pairs, exact source deltas and no owned process/product change.
Source: D:/NeNeCommander/evidence/search-preview-20261203/app-host-source-318.
Build/run: build-app-selection.ps1 and run-app-selection-probe.ps1; readback app-host-readback-326.json.

The native Image is an unattached test object, not a product layout/frame capture. Existing
test startup, explicit preview/selection bridge, scripted ordinary providers/settings and
manual stale progress-entry test remain limits. No physical input/IME/automatic preview,
production/default/API/native-memory/design acceptance or independent review verdict.

Next reproduce the copied actual RenderAfterAsync/RenderIntentAsync start-render failure
boundary against the original host: they currently render before awaiting started work.
Earlier145's isolated wrapper does not prove these methods. Investigate fresh view painting
after reconciliation separately. Retain318 as successful bounded composition; do not mutate
its evidence or claim full fault ownership. If original product correction is required, use
a separate Issue/worktree, keeping search product activation prohibited until0097 acceptance.
Other native/numeric/input/view/design prerequisites remain. Continue until Stop; save/compact
at this completed unit. All unfinished D artifacts stay; no publication or cleanup hold.

## 07:19 JST requested stop and original render correction

hide now requests: 「いったん止めて日報と引き継ぎ書を書いて」.
Development is paused; every earlier continuous-work/next-step instruction in this report is
historical and waits for explicit resume. No Ready transition, merge, further experiment,
release or cleanup follows the stop. Current search code remains unactivated;536open and
ADR0097proposed.

The next boundary from06:36is now reproduced against unchanged original main9ba16ec App:
sources330/331 and four331runs remain in today's permanent evidence.330fails on fixture
path preparation;331corrects only those paths. Original RenderAfterAsync/RenderIntentAsync
release owned work and admit settings persistence after initial rendering fails; two dual
failures also omit the later work error. The initial immediate Stop.IsCompleted field is
not independent early-close evidence; owner/settings/error observations establish the defect.

Separate [Issue607](https://github.com/hideyukiMORI/NeNeCommander/issues/607) implements the
bounded correction at d773d5c in Draft [PR608](https://github.com/hideyukiMORI/NeNeCommander/pull/608).
Main remains9ba16ec and this search branch has not imported607. Eighteen deterministic cases,
4/4branches, final one-file Complete mutation9/9at90, normal App and actual4cases/44conditions
pass. Original8/12mutation failure is retained. Final binding is1,782exact inputs plus one
trailing-CRLF-only change,607native input observations and24layer comparisons. No whole CI,
release, production fatal-handler recovery or new search acceptance is claimed.

The separate current [607quality record](https://github.com/hideyukiMORI/NeNeCommander/blob/d773d5c2f8535d1f48d84cf2d8b9990b79be7cd7/docs/quality/2026-12-03-render-work-ownership.md)
contains exact commands and original/final proof. Its local stop handoff is
D:/NeNeCommander/worktrees/issue-607-render-work/docs/handoffs/2026-12-03-render-work-handoff.md.
Code d773d5c is published; later stop records in both worktrees are saved locally, not claimed
as an updated public PR revision. Standing same-destination approval remains, but the stop
request prevents continuing integration now. The first Issue automatic rejection was resolved
by confirming current explicit authorization and destination; connector API403 used the
existing CLI fallback. No unresolved publication or cleanup approval remains.

On explicit resume:
1. Read both closing handoffs and inspect actual PR608/main and worktree heads. Keep608Draft
   until the normal review/Ready step resumes. Reuse proof only while its relevant inputs match.
2. Complete607normal integration, retain its raw output/ignored artifacts, then verify exact
   paths, unique files, links and live references before completed-task cleanup.
3. Import accepted main into536. Reconcile exact CommanderRenderWork and the two consumer calls
   into the latest isolated app-host-source318.318's earlier11groups/41conditions and314's
   standalone28/173remain bounded historical compositions; they do not prove this new connection.
4. Continue fresh view painting after reconciliation, actual new picker input/view/focus/IME,
   design handoff and the original numerical/native-resource prerequisites. Do not activate
   search or accept0097from the current experiments.

All task runners are finished. Preserve issue-536-search-design, its November30/December2
search-design outputs and December3search-preview outputs, plus unfinished607worktree/output
and all permanent evidence. Neither task is eligible for cleanup at this stop; no hide cleanup
command is pending. Other unfinished worktrees remain unchanged.
## 07:50 JST resumed;607 integrated and cleaned

hide explicitly resumes milestone work until stopped, with all trials/changes recorded.
The07:19 pause is superseded. Same-repository publication/integration authorization remains.
Design consultation must invoke Claude's /design Canvas skill when design is needed.

PR608 and closing PR609 integrate607 as maind628c61. Accepted product6256811/main7b2e0fa
and final documents982275f/maind628c61 have exact tree equality. Independent review accepts
18cases/4branches/9killed mutation and4native cases44conditions within their declared limits.
Retention35 preserves8,112files/2,532,474,357bytes; completion-cleanup38 confirms the original
607worktree/output absent, branches/commits retained and no cleanup rejection.
The permanent root is D:/NeNeCommander/evidence/render-work-20261203, with raw-relocation35
mapping original paths. Do not reference the removed607worktree as a surviving artifact.

Import333 preserves both PROJECT_STATE histories at its sole text conflict. Product sources,
tests and tooling exactly match acceptedmain after import; no successful product test repeats.
Current experimental app-host-source318 remains immutable and unmodified. Next copy it to a
new explicit experiment, import exact CommanderRenderWork and the two accepted App consumer
deltas, then prove the changed native composition and fault/drain boundary. Earlier318/314
results remain historical scoped evidence; they do not prove this new connection.

All search source/output and prior failures remain. View freshness, actual new picker input/
focus/IME, native/resource/numerical and design prerequisites remain;0097proposed/536open.
No production search activation, new Preview, external input injection or cleanup of536.

## 07:59 JST exact607 rendering reconciled with unified host

[Render reconciliation](../quality/2026-12-03-search-render-reconciliation.md) connects exact
accepted607 helper/two actual App methods into immutable318's selection/preview composition.
Original334 changes only three test files and reproduces four premature-release failures.
Final335 changes only the helper/two calls; all four exact tests pass15conditions each,
alongside existing11groups/41conditions:15groups/101conditions total, two clean builds.

A real preview lease and coordinator work both drain before one held final settings write.
The owner observer and unified Stop retain each exact render/work fault; the latter reports
its aggregate only after settings. Earlier607 plain-owner Stop semantics are not conflated.
Readback337 binds2,523inputs/three sets,12accepted and12experimental consumer pairs, exact
main methods/helper and all9executables.336's null console projection and six self-comparisons
remain recorded;337 corrects counting only. No product test/CI or source mutation was repeated.

Current source D:/NeNeCommander/evidence/search-preview-20261203/app-render-source-335.
Runners build-app-selection.ps1/run-app-selection-probe.ps1; readbacks336/337. Product inputs
match maind628c61; root direct review finds no required correction, no independent335verdict.
Next investigate current view painting under stale supplied notifications and synchronous
callbacks. Actual picker input/view/IME, numeric/native limits and Claude /design Canvas
handoff remain.0097proposed/536open, no search activation/Preview/cleanup. Preserve all
unfinished artifacts and original failures; continue until hide says Stop.

## 08:19 JST current painting and deferred render ownership

[Current-painting prototype343](../quality/2026-12-03-search-current-painting.md) reads fresh
authority after reconciliation and coalesces synchronous view reentry in the one painter.
The existing render join accepts a rendering Task in this isolated copy, so nested pane work
retains deferred completion and exact faults. No new dispatcher, action path or work owner.

Four original340 failures establish stale focus/palette/settings painting and a native
collection-reentry error.342 separately exposes omitted nested render faults. Final343
passes21groups/140conditions, including prior actual host/native-preview and render-fault
cases. Two single-omission controls detect missing completion wait and missing serialization.
Original339 compile failure and341 missing final-settings fixture remain; no result is hidden.

Readback346 binds6,750inputs/eight sets, six clean builds/one failed build,36accepted and36
experimental consumer pairs,27binary-bound runs and zero owned processes. Product inputs
remain exact to maind628c61; no product tests/CI rerun. Current immutable source is
D:/NeNeCommander/evidence/search-preview-20261203/app-fresh-source-343. Root reviews this
bounded unit directly; no independent verdict or607 mutation reuse is claimed for the new
Func<Task> signature. Raw sources, generated output and every original failure stay.

Delayed snapshots and the native callback subscription are deliberate test injection; normal
product reachability remains unproved. No main bug/production change is inferred. Full-session
progress-paint cost and endlessly reentrant callbacks remain limits. Next prove immediately
completed nested work with pending rendering and Stop during that callback, then actual new
picker view/input/focus/IME, numeric/native limits and Claude /design Canvas handoff.0097 stays
proposed,536open; no search activation, new Preview or cleanup eligibility. Continue until Stop.

## 08:33 JST immediate completion and reentrant Stop

Current app-fresh-source348 adds only two test files to343. Two cases/16conditions prove
already-completed nested work, pending render, Stop reentry, exact success/fault observation
and held final settings. Existing unchanged343 proof is reused:23groups/156conditions total.
Readback350 binds2,537inputs/three sets, two clean builds,24consumer pairs and four runs;
product inputs remain exactmain and no owned process remains.

Control349-success passes and is explicitly nondiscriminating: the native UI stack keeps the
owner's posted CompleteRun callback pending. The initial control-expectation failure remains.
The same349 binary's fault case detects the missing render error at condition6. Review353
clarifies350's "completing phase" wording as pending callback, not OwnedRun.IsCompleting.
No source/result replacement or repeated343 test. See the current-painting quality record.

The immediate-completion/Stop prerequisite is now covered within these finite injected
callbacks. Actual picker view/input/IME, full progress-paint cost, native/numerical bounds and
Claude /design Canvas handoff remain. Keep all unfinished artifacts;0097proposed/536open.

## 08:38 JST Canvas consultation route

[Access record](../quality/2026-12-03-search-design-access.md) and
[prepared brief](../design/2026-12-03-search-picker-canvas-brief.md) retain the requested
Claude /design Canvas work. Browser host is unavailable; desktop Claude is at sign-in,
untouched. Automatic approval rejects reading the unrelated Chrome YouTube Studio window;
no indirect retry or permission change follows. hide is asynchronously asked for the
intended Claude project/thread URL; development continues independently.

CLI351/352/354/356 inspect actual capabilities only. Restricted-list/narrative mistakes are
recorded and corrected. Actual Skill(design) provides access management; actual DesignSync
definition is design-system synchronization, not Canvas advice, and it is not executed.
Official guidance confirms the conversation/Artifacts design route, but this account's
Canvas endpoint is not verified. The brief is unsent and no visual handoff is accepted.
Next continue neutral input/preview integration and measurements while awaiting the URL.

## 08:57 JST publication notification and native input

[Publication/input362](../quality/2026-12-03-search-publication-input.md) connects rank/content
publication and retirement to the existing current painter. Publication completion and errors
remain within the existing lane owner; no additional dispatcher, timer or work owner. A neutral
test-only native panel uses exact Application query/result/candidate receipts and discards
queued TextChanged echoes of the already committed text.

Original358 has no automatic rank painting;361 reproduces duplicate composition completion
and reentrant-query echoes. Current362 passes19groups/66conditions, with unchanged361 fault
cases2/7 reused:21/73 total. Three exact omission controls detect missing publication wait,
content notification and retirement notification.359 native-event timing error and360 UTF-8
preparation/redundant-build failure remain. No partial failure becomes a success.

Readback366 binds7,639input observations/9sets,8clean builds,96consumer pairs,13binary-bound
runs and all exact deltas. No owned process remains; product/test/tooling still matchmain.
Current source D:/NeNeCommander/evidence/search-preview-20261203/app-notice-source-362.
Root review367 accepts this finite mechanical unit; no independent verdict or mutation score.

The real TextBox/ListView events come from property/selection assignments; composition uses
explicit handler seams. This is not physical keyboard/IME, clipboard, focus-cycle, visual/DPI/
accessibility or production-fatal proof. Image is attached only to the neutral test panel.
Next inspect input-context routing and full-session painting cost; native/numerical/design
prerequisites remain. Canvas endpoint answer is pending;0097proposed/536open, no activation,
new Preview or cleanup. Continue until Stop and retain every unfinished source/output/failure.

## 09:11 JST keyboard ownership fence

[Keyboard373](../quality/2026-12-03-search-keyboard-ownership.md) verifies11groups/64conditions
in the isolated actual-window routing seam. Original370 reproduces FileList fallback and
composition Escape closure. The same existing mapper/context/repeat mechanism now protects
open, pending and cancelling picker states, composition keys, held exits, replacement owners
and terminal input. Actual held-read cases preserve drain/no-launch; existing Ctrl+P/palette
and slash/filter routes remain.372 native-event timing fixture failure remains;373 corrects
only its wait for the exact native selected row.374 omission detects held Escape clearing marks.

Readback375 binds5,116inputs/6sets,5clean builds,60consumer pairs,9binary-bound runs and all
file deltas. No owned process remains; product source/tests/tooling still matchmain. Root
review376 accepts this finite unit, not an independent verdict or mutation score. Current
immutable source D:/NeNeCommander/evidence/search-preview-20261203/app-key-source-373.

Normalized-input seams call the actual handlers' shared routing, not OS translation/physical
keyboard/IME. The neutral panel has no final submit binding, focus cycle, styling or visual
acceptance. Native controls' final behavior after pass-through remains separate. Previous
publication/painting evidence is reused at unchanged inputs, not added to this64-condition
count. Full-session paint cost, native/numerical bounds and Canvas handoff remain. Continue
until hide Stop;0097proposed/536open, no new Preview or unfinished-work cleanup.

## 09:32 JST managed paint cost and queued native text

[Paint383](../quality/2026-12-03-search-paint-cost.md) removes one redundant frame only after
exact current query identity was already painted. Separate same-owner text synchronization
preserves native edits until TextChanged delivery. Original380fails reentrant text;381repeats
it with the optimization removed and traces beta being overwritten by alpha before delivery.
382isolates the text fix;383combines both and passes11groups/26affected conditions.

Six native measurement processes retain162observations for100/1000/10000entries in both panes.
All45observed final queries use2frames versus3; synchronous paint allocation medians fall
54400–55688B.10000entry request-to-managed-paint median is51.6593→35.8198ms, but maximum rises
to134.3129ms and some per-query medians worsen. This is a structural reduction/local observation,
not a latency SLA, peak/native memory bound or accepted numerical default. Initial pane load,
physical input and later native layout/compositor/pixels are outside this timing endpoint.

384binds5141inputs/6sets,5clean builds,60consumer pairs,14runs and exact deltas.385checks all
metric hashes/nested stages/phase counts/paired work/results. Current source is
D:/NeNeCommander/evidence/search-preview-20261203/app-paint-source-383. Rootreview386 accepts
this finite unit; no independent verdict/mutation score. No owned process remains and product
inputs still equalmain. Keep original failures and all unfinished536work/output.

Next examine remaining native/resource and complete-pipeline bounds using these measured
costs; no speculative row cache/pool is added. Canvas endpoint is still pending.0097proposed,
536open; no production search/new Preview/cleanup. Continue until hide Stop.

## Held-path buffer prerequisite study — December 3, 09:47 JST

Isolated389/390/391 studies the large two-buffer allocation in the unchanged native path
observer. Original389 fails in the long-path fixture opener and remains. Corrected390
proves actual native behavior but fixed512 sizing raises long-path latency. Expected-length
391 preserves the exact DOS/GUID boundary while reducing per-Require median allocation
from132736 to2784bytes at240characters and143296 to20384at2000. Five successful native
processes pass58conditions each and retain1620timing/allocation observations. No uniform
speedup or complete-lease improvement is claimed.

Readback393 verifies30source observations,1782exact accepted product/tool inputs plus one
proved Git line-ending conversion,15DLL consumer pairs and0owned executables. Original392
hash failure and all earlier failures remain. Product diff to main stays empty. See
[allocation study](../quality/2026-12-03-path-observation-allocation.md).

Next is a separate focused product Issue for this canonical adapter, with deterministic
native-return boundaries, actual chain/artifact consumers, selected coverage/mutation and
direct review before integration. Search536/ADR0097 and design/physical-input acceptance
remain unfinished. All D sources/results/fixtures are retained; no cleanup hold remains.

## 10:43 JST accepted path observer import

Product610 and completion documentation are integrated through PR611/612 as main8f1c0f5.
Accepted product cfdee5b and product squash8e2a9c8 have exactly equal trees; closing db66aef
and8f1c0f5 also match. Completion-cleanup30 confirms the610worktree/output absent, both
source branches retained, and all6959files/2434893286bytes permanently preserved under
D:/NeNeCommander/evidence/path-observation-20261203/completed-raw-26. The one temporary
publication rejection is resolved by checking the existing public destination authorization
and already-public payload scope; no unresolved publication/cleanup hold remains.

Import396 retains both histories in the sole PROJECT_STATE merge conflict. Product sources,
tests and tooling now matchmain. The accepted169cases/25of26branches/42of42Complete mutation/
63adversarial cases x3 and App parity are reused because these inputs are unchanged.
Read the [accepted buffer quality](../quality/2026-12-03-path-observation-buffers.md).

Current immutable383App/prototype evidence still uses the previous Infrastructure producer.
Next prepare a separate source snapshot with exact accepted archived DLL references, verify
the complete dependency/source delta, and select actual-reader/image/render integration
checks affected by the native producer change. Do not relabel old paths or measurements.
Canvas advice, physical input/IME and numerical/native-resource bounds remain separate;
0097stays proposed,536open. Retain all unfinished sources/results/output and continue until Stop.

## 10:48 JST current native dependency reconciliation

[Native397](../quality/2026-12-03-search-native-reconciliation.md) binds accepted610 Domain
and Infrastructure producers throughout the unchanged383prototype. Four project reference
roots and one test-selector line are the only changes;853other files remain byte-identical.
Original preparation stops on distinct Domain hashes; source equality does not excuse
binary equality. The current accepted producer pair is used and checked explicitly.

Four offscreen native processes pass16groups/55conditions for actual reader/image/render
publication, responsive stale retirement, submit/cancel, pending keys and both-lane Stop/
settings. Clean build and readback398b bind1716source observations,1787exact accepted product
inputs,12nonself consumer pairs and all four run binaries/results. Original398aggregate2
is corrected to1716; original evidence remains. Root review399 finds no further correction.

Current immutable source D:/NeNeCommander/evidence/search-preview-20261203/app-native-source-397.
No owned process remains; product equalsmain. Do not repeat accepted native169/pure ranking/
paint benchmarks merely for this save. Next address complete-pipeline numerical/resource
policy and outstanding Canvas/input requirements. No physical input/IME, new pixel/timing/
native-memory bound, final design or production activation is accepted.536open/0097proposed;
retain all unfinished sources/results/output and continue until hide Stop.

## 10:53 JST acceptance prerequisite reconciliation

The [ADR0097 current ledger](../adr/0097-bounded-search-selection-and-preview.md#current-prerequisite-ledger--december31053jst)
now distinguishes established experimental evidence from final product acceptance across
eight boundaries. Historical next-step prose remains historical; no finished native/pure
suite is restarted. Current source remains397, accepted productmain8f1c0f5 and536local93f58ab
before this documentation save. Canvas URL/input/design remain unresolved.

Inspection confirms the neutral picker exposes only result rows, available text and image
attachment. It has no semantic projection for whole-query limit or distinct expected content
states; empty/unsupported/denied/failed can currently appear as blank. This is an unfinished
experimental surface, not a newly claimed production defect. Reader identity remains fresh
at open and cannot certify the historical DirectoryEntry.

Next reproduce those projection gaps and derive one readonly typed view from the existing
current owner/lane, without provider access or a second state owner. Keep final labels,
styling, entry keys and focus choices for the requested design handoff. Numerical defaults,
provider/format APIs and final product migration remain explicit acceptance work. Preserve
all evidence and continue until hide Stop.

## 11:12 JST semantic observation projection

[Semantic observation408](../quality/2026-12-03-search-semantic-observation.md) projects the
existing current Application scope/query/results and content lane into one read-only
view. Empty versus limited ranking, waiting/text/image/refusal and settled worker faults
are distinct diagnostic states. Images expose dimensions, not native/pixel owners; text
remains immutable historical content. No provider/action/new state owner is added.

Original403 reproduces both missing visible states; final selected29groups/82conditions
pass across9 runs. Independent review adds the two fault-projection cases and accepts
their13conditions. Four implementation files remain identical405 through408; prior
successful units are reused.409/410 omission controls detect current-authority/supplied-
snapshot errors.404 preparation alias/newline failure and redundant original build stay.

Readback411 binds7754input observations/9sets, seven selected clean builds plus excluded
404,84consumer pairs,13raw runs including App/Checks/dependency DLL identities, and1787
exact accepted product inputs. No owned process remains; product still equalsmain8f1c0f5.
Review412 records independent acceptance and explicit next-Paint fault scope.

Current immutable source is D:/NeNeCommander/evidence/search-preview-20261203/app-state-source-408.
Diagnostic tags/type names and existing experimental enum/image reason strings are not
accepted production contracts or localization. Actual sharing refusal remains canonical
ProviderUnavailable; no invented changed/denied or historical identity guarantee.
Physical input/IME, final design/Canvas URL, provider/format/numerical/resource policy and
final migration remain open. Next reconcile resource retention/copy bounds and the
read-only observation promise using this now-explicit state projection. Continue until
hide Stop; preserve all unfinished536sources/results/output and original failures.

## 11:22 JST complete-path resource inventory

[Resource ledger415](../quality/2026-12-03-search-resource-ledger.md) inspects frozen semantic408
without implementation changes or new runtime tests. It binds21 source/line/hash records,
all864 experiment inputs and1787 accepted product inputs; product still equals main8f1c0f5.
Candidate/source projection materializes before ranking admission; closed host projection
roots persist separately from preparation retirement. Shared source snapshots, publication/
view copies, read-only observation wrappers, reader/text/image/native copies and deliberate
fixture histories are now distinct. Named image arrays total B+2F+4P across stages, not peak
or complete process allocation. Numeric/native/latency budgets remain unaccepted.

Next selected investigation: bounded admission before candidate/projection materialization,
then retirement of closed projection roots through the existing owner, preserving whole-
source refusal, actual drain and exact authority. Do not mistake test history for a product
leak or treat fresh read-only content as historical listing identity. Canvas/physical input,
provider/API/format/numerical decisions and final atomic migration remain open. Continue
until hide Stop; preserve all unfinished536 source/evidence/output.415 console projection
prints null fields only; complete saved JSON readback succeeds and the original remains.

## 11:37 JST closed projection retirement

[Projection421](../quality/2026-12-03-search-projection-retirement.md) closes the host-field
retention gap in the408 resource ledger. One existing UnifiedHost helper preserves an exact
live source, otherwise clears _projectedOwner/_projected at reconciliation/drain/Stop before
cleanup callbacks. Active request/payload/native owners still drain; old caller snapshots
remain historical. No GC/free-time or whole-process memory bound is claimed.

Original418 reproduces cancellation/Stop retention after clean reader/settings finalization.
Final selected6actual-window processes/80conditions pass: cancel, Stop, submit, external
revocation, passive-pane invalidation and held ranking+native reader. Reentrant painting
cannot reopen pending work, then fresh open obtains a new source.420's dual-held test wrongly
required a retirement notification before any payload published;421 proves no such notice
then explicitly paints. This is a test correction only; original420 failure remains.
419/420/421 implementation is byte-identical; earlier successes are reused.

422b binds4324input observations/5sets, four clean builds,48DLL pairs,9raw runs,1787 accepted
product inputs and0owned processes. Product equals main8f1c0f5.422's originalProduct count
key was misleading: it refers to isolated experimental reproductions, not main defects;
422b corrects metadata only and retains original422 with its hash. No test/proof rerun.

Current source: D:/NeNeCommander/evidence/search-preview-20261203/app-projection-source-421.
Next investigate whole-source count/text admission before candidate/projection allocation.
Do not silently trim results or select final limits/API/design. Resource/provider/identity,
Canvas/physical input and final atomic migration remain open. Keep all unfinished536 data;
continuous work remains active until hide Stop. No new Preview or cleanup acceptance.

## 11:44 JST existing source bounds; no new admission mechanism

[Source reconciliation425](../quality/2026-12-03-search-resource-ledger.md#current-source-bound-reconciliation--1144-jst)
finds that the earlier proposed capture-limit change had not yet accounted for canonical
source bounds: visible items<=10000, bookmarks<=128, history<=100, current catalog33commands.
15frozen421 source files and3existing test sources are inspected, with no execution/change.
Candidate wrappers share visible/bookmark/history strings; current ranking policy10000 is
not smaller than any source bound. Existing total-text/label/query admission already precedes
prepared offsets and ranking arrays. Full snapshot memory and arbitrary localizers remain
outside that reasoning; no process/native/latency cap is inferred.

Keep existing source owners/admission; no duplicate count policy, truncation or early-capture
implementation is selected for these four sources. This supersedes the early-admission
next-step in the11:22/11:37 records. A later lower accepted budget/new provider needs a fresh
concrete decision. The proven closed-host retention fix remains current at immutable421,
6actual-window cases/80conditions, product unchanged. Next work concerns the fresh read-only
observation promise and representative composed measurements. Final numeric/API/provider,
Canvas/physical input and migration remain open. Continuous work remains active; preserve
all unfinished536 artifacts. Current branch saved projection documents at0d4fd53 before
this documentation-only reconciliation; normal hooks follow without product tests or CI.

## 11:56 JST completed-read observation boundary

[Observation429](../quality/2026-12-03-search-observation-time.md) proves2actual-window cases/
44conditions without changing421behavior. Before-open replacement reads the new object;
post-read/pre-publication replacement still publishes the completed original observation.
After-publication replacement leaves read-only facts/repaint historical, with no new reads.
An explicit fresh request reads the latest native object, and old receipts remain invalid.
Native identities differ while original files remain; each successful process drains and
writes settings once with0observed worker faults.428's transitive internal-type comparison
fails at runtime;429 keeps that comparison inside the existing test friend. Original retained.

430binds2599input observations/3sets,2clean builds,24DLL pairs,3raw runs/fixture hashes and
1787exact accepted product inputs;0owned processes and product diff0. Current immutable
source is D:/NeNeCommander/evidence/search-preview-20261203/app-observation-source-429,
with implementation unchanged from421. Root direct review; no independent verdict/mutation.
Proposed content semantics are now explicit completed-read observations, with no listing-time
identity, current-at-paint contents, continuous watcher or atomic filesystem snapshot promise.
Final API/outcomes/wording remain unaccepted. Next representative composed measurement uses
current native producers; numeric/provider/Canvas/physical-input/final migration stay open.
Continue until hide Stop; preserve every unfinished536 artifact and original failure.
## 12:06 JST current composed content costs

[Content cost433](../quality/2026-12-03-search-content-cost.md) measures the current accepted
native producer through actual selection/read/decode/render/managed paint.12fresh sequential
processes retain192samples(144warm), passing828conditions. Warm median ms for28Btext/1MiBtext/
compressible/incompressiblePNG are11.725/26.248/20.870/191.733; allocation medians1419120/
1558008/5511664/7599756B. Incompressible maximum282.3713ms stays. No latency/native/live bound.
Every publication has closed read handles; only current pixel/renderer fields remain, then
cancel/Stop clears them and writes settings once.96native starts/288acquisitions/releases.
434binds1736inputs/12DLL pairs/12runs/1787accepted product inputs;435checks192metric records.
Generic inherited result attachment wording is stale; source/metrics show the attached
neutral panel. No behavioral implementation changes, product delta or owned process.

Current immutable experiment app-contentcost-source-433 adds diagnostics only to429.
Next investigate full1MiB reader allocation for tiny content; any size hint must not decide
EOF/identity or weaken strict decoding/drain. No pool/cache/new default is selected. Final
provider/API/numeric/Canvas/physical-input/migration remain open;0097proposed/536unfinished.
Continue until hide Stop; keep all sources/output/raw records, without repeating unchanged
product suites for this document save.
## 12:26 JST reader storage refinement

[Reader storage441](../quality/2026-12-03-search-reader-storage.md) changes only the existing
experimental reader: held length guides initial storage, real positive-sized reads alone
determine EOF, and bytes read while growing remain payload. Same cap, strict decoding,
full held facts/revalidation, closure and owned-pixel cleanup remain.439/440pass40groups/
166conditions; two targeted omissions are detected.443's earlier no-read assertion remains.

Twelve current actual-window processes/192samples pass828conditions. Tiny28B managed
allocation median falls1419120to370520B(73.89%);1096BPNG5511664to4464120B(19.01%). Full-cap
inputs are effectively unchanged. Tiny178.2569ms and compressible first343.7554ms outliers
remain; no uniform speedup or live/native memory bound. Growth from inaccurate hints can
allocate more cumulatively.96native image starts/288wrapper releases, final fields clear,
settings once per process. No product delta or owned process.

445/446/448bind1816source/dependency observations,30DLL pairs,18raw runs,24metric records and
1787accepted product inputs. Original447subsecond timestamp parsing failure and445script-
preparation error remain explicitly separate; final audits pass without test reruns.
Current immutable experiment: D:/NeNeCommander/evidence/search-preview-20261203/app-storage-source-441.
Next inspect the remaining fixed text-display allocation; preserve strict validation,
character/line semantics and original caps.0097proposed/536unfinished; final provider/API/
numeric/Canvas/physical input/migration remain. Continue until hide Stop and retain all
unfinished sources/output. This is a completed unit for record/save/context maintenance.

## 12:39 JST text display storage refinement

[Text storage452](../quality/2026-12-03-search-text-storage.md) changes one existing allocation
line: min(character cap, post-BOM supplied bytes). Strict UTF8/UTF16 emits no more UTF16 units
than those bytes; display never expands them. Original decoding/EOF/full-prefix validation,
scalar/CRLF and line/character limits remain.451passes16groups/18439conditions;452composes
that exact file and six actual-window processes pass414conditions/96samples(72warm).
Tiny28B managed allocation median falls370520to239416B(35.38%); full1MiB input is effectively
unchanged. Full-cap latency median rises20.236to21.441ms; no uniform speedup/native/live bound.

453/455bind1748source observations,12DLL pairs, six app runs, standalone binary/16groups,
18metric hashes and1787accepted product inputs. No owned worker/productdelta. Original454
process matcher failure remains; a diagnostic reproduces its PowerShell self-match, while
original match identities were not saved.455 narrows the managed-DLL test to dotnet.exe;
no behavioral rerun. Direct root review only, with no new mutation/independent verdict.

Current immutable source D:/NeNeCommander/evidence/search-preview-20261203/app-textstorage-source-452.
Next reconcile concrete numerical/provider/API proposals using current measurements and
source/resource ledger. Canvas/physical-input/IME/final typed states/atomic product migration
remain;0097proposed/536unfinished. Continue until hide Stop and preserve every unfinished
source/output/original failure. No new Preview or cleanup acceptance.
## 12:51 JST reviewable search/content contract

[Contract proposal](../design/2026-12-03-search-contract-proposal.md) reconciles current452
with re-read open Issues533/534/536/538 and the existing source/resource evidence. It proposes
the current bounded search defaults, one declared preview port/shared lane, completed-read
semantics and explicit neutral pixel transfer. No public API, numeric default, provider,
format, final design or production behavior is accepted by the document.

Independent read-only review458 resolves six wording/design risks: share canonical
FileOperationFailureKind/IdentityChanged; refuse successful content but permit current typed
refusal display; distinguish unsupported decode from decoded Binary/arbitrary corruption;
keep incomplete PNG signature format-undetermined; derive closed image refusals from actual
conditions rather than bundled old strings; do not accept blanket COMException as expected
native failure. Final review has no further important contradiction or objection to a pure
signature/prefix experiment. HRESULT/cleanup proof still precedes closed-image integration.

Readback457 binds18 inspected source/rule references,869 unchanged frozen452 inputs and1787
accepted product inputs, plus exact proposal copy/hash. Product diff0. No new build/runtime
suite/benchmark/CI was selected for this documentation unit. Current source remains452.
Next implement a pure same-buffer signature/prefix decision table in isolation, preserving
existing text outcomes and invoking no native decoder. Then resolve detector-derived image
refusals/native expected-fatal policy before actual reader/host composition. Canvas URL and
physical input/IME/final migration remain open. Continue until hide Stop; preserve all
unfinished536 work/output and original failures. No cleanup or new Preview acceptance.
## 13:02 JST pure content interpretation

[Content routing461](../quality/2026-12-03-search-content-routing.md) implements the reviewed
signature precedence in a pure same-span function.9groups/18650conditions pass, including
18360single-byte prefix deviations under EOF/cap. Short nonempty exact PNG prefixes remain
format-undetermined; full signature only selects required validation, never valid image.
Non-PNG data retains exact existing strict text outcomes. Four controls detect intended
mistakes; original462 CS8518 compile failure is retained and excluded from runtime proof.

468binds910source observations/8sets, five clean builds/run binaries and1787accepted product
inputs; product diff0,0owned processes. Decoder451/452 stays byte-identical; no original
suite or benchmark repeats. Direct root review only, no independent verdict/mutation score.
Current pure source is D:/NeNeCommander/evidence/search-preview-20261203/content-route-source-461;
current composed source remains app-textstorage-source-452. No actual reader/native/host
composition or product contract is accepted by the new routing result.

Next derive PNG refusal types at their actual detector conditions and settle expected native
failure versus original fatal exceptions with cleanup proof before composition. Canvas,
physical input/IME, final API/provider/format/numeric policy and atomic migration remain open.
Continuous work remains active until hide Stop; retain all unfinished536 sources/output and
original failures. No cleanup or Preview acceptance.

## 13:11 JST detector-derived PNG refusals

[PNG refusals470](../quality/2026-12-03-search-png-refusals.md) gives the existing narrow
validator typed results at each detector.7groups/280conditions and3classification controls
pass; independent476 has no required correction. Zero dimensions, positive dimension/pixel
limits and individual unadmitted header/chunk fields are distinct. Existing CRC/order/raw/
compressed checks and ExactCompressedInput behavior remain. No broader PNG validity claim.

475binds905source observations/6sets,4clean builds/run binaries and1787accepted productinputs;
productdiff0,0owned processes. Current pure source png-refusal-source-470 is separate from
routing461 and composed app-textstorage-source-452. No native/reader/host composition or
product API/policy is accepted, and unchanged native/text/App/ranking measurements do not rerun.

Review476 also identifies native452's callback-COM conversion and cleanup exception masking.
Next reproduce and correct these in isolation: preserve original body/all cleanup exception
identities, attempt all reverse releases and classify only actual call HRESULTs under a
reviewed narrow rule. Post-FinalRelease diagnostic failures are explicit test seams, not
proof of actual native release failure. Canvas/input/IME, final API/provider/format/numbers
and migration remain open. Continue until hide Stop; retain all unfinished536 sources,
outputs and original failures.0097proposed; no cleanup or Preview acceptance.

## 13:27 JST native image failure ownership

[Native failure ownership485](../quality/2026-12-03-search-native-failures.md) preserves
every body/retirement exception through fixed reference slots and finally. Single faults
keep the original throw stack; multiple faults retain original objects, including nested
aggregates, in body/frame/decoder/stream order.110cases/408conditions pass with253actual
wrapper releases. Two controls detect lost stack/nested identity. Independent491 has no
further required correction within this isolated scope.

Original479/480 callback conversion and cleanup masking, additional482 Refusal conversion,
483 test compilation failure and489 audit parser failure remain. Review corrections remove
pre-retirement List.Add allocation and strengthen the stack oracle. Actual native invalid
frame index yields0x88982F62; all actual HRESULT exceptions now remain faults provisionally.
The post-successful-FinalRelease fault seam is not actual native release failure or
whole-process OOM recovery proof; reporting allocations occur after retirement.

490binds949source observations/11sets, eight clean builds/run binaries and1787accepted
productinputs,0owned processes/productdelta. Final isolated source is
D:/NeNeCommander/evidence/search-preview-20261203/png-failure-source-485.
Current composed source remains app-textstorage-source-452; pure routing461 and refusal470
are still separate. No unrelated text/ranking/reader/App suite or benchmark repeats.

Next select and prove a narrow actual-call HRESULT policy, then compose the closed detector
outcomes and same-buffer routing with the held reader/native path. Canvas/input/IME and
final API/provider/practical-format/numeric decisions remain open.0097proposed/536unfinished;
continue until hide Stop and preserve all unfinished source/output/evidence. No cleanup or
new Preview acceptance.

## 13:36 JST call-site native image failure policy

[Native policy494/495](../quality/2026-12-03-search-native-policy.md) recognizes exactly five
WIC codes on six payload decoder calls, retaining the call/code as native rejection rather
than claiming malformed source. Construction and all other codes stay faults. Matching
callback/cleanup exceptions keep original identity; no broad exception conversion returns.

Pure494 passes191cases/205conditions, including the actual stale-IErrorInfo diagnostic:
the old overload given OOM returns a prior BADIMAGE exception. Explicit IntPtr(-1) fixes
that attribution. Native495 passes264cases/1178conditions with653actual wrapper releases.
Post-success-call return substitutions prove call-stop/retirement, not actual occurrence of
every code on admitted input. Controls496–498 detect stale error information, construction
misclassification and discarded CopyPixels refusal. Independent501 has no required correction.

500binds910source observations/7sets,5clean builds/run binaries and1787accepted productinputs,
0owned workers/productdelta. Final isolated source:
D:/NeNeCommander/evidence/search-preview-20261203/native-policy-source-495.
Current composed452 and separate routing461/typed-detector470 remain unchanged. No unrelated
text/ranking/reader/App suite or benchmark repeats. Actual failed FinalRelease/native memory/
whole-process OOM reporting remain unproved; no product/API/Preview acceptance.

Next compose the reviewed detector/routing/native outcome under one held-reader path.
Final public ownership/types, practical formats/provider/numbers, Canvas/input/IME and
atomic product migration remain open.0097proposed/536unfinished; continue until hide Stop,
retaining all unfinished source/output/evidence and original failures. No cleanup acceptance.

## 13:49 JST single held-reader typed content composition

[Content composition505](../quality/2026-12-03-search-content-composition.md) replaces the
isolated reader's separate text/image entries with same-snapshot classification and typed
PNG/native refusals. Existing reader core, decoder, validator, policy and pixel owner stay
unchanged. Actual .txt/.bin/no-extension PNGs decode; text under .png keeps strict outcomes.
No refused/capped PNG falls back to text.

114cases/957conditions pass with66native starts/179actual wrapper releases. Three controls
detect snapshot order, cap bypass and untransferred pixel leaks. Original504 compile failure
and pre-execution control-script syntax failure remain.510 binds966source observations/
four clean builds/12DLL pairs and1787productinputs,0owned workers/productdelta. Read-only511
finds no mandatory correction; final audit is root-reviewed. Sequential diagnostic counters,
actual native mismatch/release failures and public API acceptance remain explicit limits.

Current isolated source: D:/NeNeCommander/evidence/search-preview-20261203/content-reader-source-505.
Current composed App remains app-textstorage-source-452. New typed composition/copies do not
inherit old allocation/latency numbers. Next connect505 to the existing App content lane and
neutral view, preserving source authority, stale retirement and Stop. Final API/provider/
practical formats/numbers, Canvas/physical input/IME and atomic migration remain open.
Continue until hide Stop; retain all unfinished536 source/output/original failures.
0097 stays proposed; no cleanup or new Preview acceptance.

## 14:02 JST typed actual-window content and scoped filesystem failures

[Typed App516](../quality/2026-12-03-search-typed-window-content.md) connects505 through the
existing shared content lane/renderer/neutral observation, removing filename dispatch.
Six actual-window processes pass37cases/112conditions. Real PNG-in-txt/text-in-png, typed
refusals, Hidden-attribute IdentityChanged, stale image retirement and both-lane Stop pass.
Expected failure normalization now wraps only actual filesystem operations; native/callback
faults keep original identity/category through the owner and Stop.

Original514 proves broad exception conversion; its nominal callback run was a native
duplicate because "-callback-" did not match the filename. Independent review caught this;
corrected514-typed-callback-original and516-typed-callback-current prove the actual callback
boundary. Original513 compile/XAML cascade failure and515 automatic-view failure remain.
515's fault observation succeeds, but the view stays waiting.516 records WorkerFailed/
preview:waiting before explicit Paint; only the next explicit paint is accepted.

518 binds4383source observations/three clean builds/36DLL pairs/10raw process records and
1787productinputs,0workers/productdelta. Independent519 finds no further required correction
within this scope. Current composed source:
D:/NeNeCommander/evidence/search-preview-20261203/app-typedcontent-source-516.
Original505 reader proof stays; older452 measurements do not describe changed copy costs.

Next fix automatic terminal-fault notification through existing owned rendering, preserving
original faults and callback/reentry/Stop ordering. Final API/provider/practical formats/
numbers, Canvas/physical input/IME and atomic migration remain open. Continue until hide
Stop; preserve every unfinished536 source/output/original failure.0097 stays proposed;
no new Preview or cleanup acceptance. Completed-unit records/save precede context maintenance.

## 14:15 JST owned terminal failure notification

[App523](../quality/2026-12-03-search-terminal-notification.md) connects terminal failure
notification through the same existing lane/painter. The terminal fault is authoritative
before awaited notification; original and painting failures survive Stop without detached
work.13actual-window processes/19cases/133conditions pass, including content/rank/native
faults, callback failure/reentry, held content notification and directly affected consumers.
Held proof is content-only; the existing explicit-paint regression cases remain distinct.

Original521 fixture CS0117/XAML cascade and522 notification-wait timeout remain. The latter
is not a direct lost-fault proof.525 binds3507source observations/two clean builds/24DLL pairs/
14process records/1787unchanged productinputs,0workers/productdelta. Independent526 verifies
877current hashes and all13successful branches, with no mandatory correction in this scope;
525 remains root-reviewed. No unchanged decoder/benchmark/product/full gate is repeated.

Current source D:/NeNeCommander/evidence/search-preview-20261203/app-terminal-source-523.
Next reconcile the exact port/outcome/payload ownership proposal with layer/conformance law,
then practical formats and outstanding decisions. Canvas/physical input/IME/final migration
remain open. Continue until hide Stop; preserve all unfinished536 work and original failures.
0097 remains proposed; no new Preview, product integration or cleanup acceptance.

## 14:30 JST concrete preview API and ownership proposal

[API proposal](../design/2026-12-03-preview-api-proposal.md) now defines one Application port,
request/policy, closed observation/content/failure roles and one neutral image lease. Windows
identity/facts/HRESULTs remain Infrastructure-private; session snapshots contain no resource
owners. Record aliases share one lease lifetime, and already copied consumer bytes remain
caller-owned. The same-policy EOF/ByteCap count/extent conditions and failed-factory ownership
are explicit.528 binds26source/rule references to525; no build/runtime/product/CI was selected.

Independent529 identified two contract gaps, both corrected: cancellation must come from
explicit operation boundaries with faults retained even if they carry the active token, and
Observed construction must enforce the cross-field count/content/policy relationships.
Final read-only review finds no further mandatory correction in the proposal, not API or
product acceptance. Source/record-closure/copy-retirement/typed-mapping proof remains pending.

Next reproduce App523's actual broad OCE catch: it treats any OperationCanceledException as
cancellation once its active token is requested. A token-only guard cannot distinguish a
same-token callback fault. Replace that inference with typed completion from the owned
reader/ranking cancellation boundaries, retaining callback/cleanup faults and genuine
cancellation/newest-request behavior. This is a concrete unaccepted migration gap, not a
claim that523's scoped terminal-failure proof failed or the stricter contract already works.

Then complete neutral API boundary proof and practical image/provider/default decisions.
Canvas/physical input/IME/atomic migration remain open. Continuous work stays active until
hide Stop; all unfinished536 source/output/original failures stay. No cleanup or Preview.

## 14:57 JST cancellation origin and owned completion

[App537](../quality/2026-12-03-search-cancellation-origin.md) removes broad OCE inference
from the existing lane. Owned reader/ranking/decoder boundaries report explicit cancellation;
same/foreign/default-token callback faults remain original failures. Filesystem read
normalization now surrounds only the fixed native call.539 separately proves real read,
pre-cancel and write-only-handle AccessDenied. No product or public API is accepted.

Selected84logical cases/302conditions include20App processes and one native-read leaf.
Original532 directly loses content/rank same-token faults;538 restores the old IO-normalizer
scope and fails its callback-identity control. Three535 nominal stale runs were Stop
duplicates; the actual rank-stale attempt then exposed fixture release before queued input
admission.537 uses synchronous actual-runtime replacement and verifies token cancellation.
All original failures/duplicates remain, excluded from the corresponding proof claims.

540binds7059source observations/six cleanApp builds+leaf/72DLL pairs/45rawApprecords and
1787unchanged productinputs,0owned workers/productdelta. Pure/native46cases from534 and
rank-terminal535 are reused by exact relevant source/method correspondence; no benchmark,
full suite or product gate repeats. Independent541 verifies the final inputs/results/reuse with no mandatory correction;540 is
root-reviewed. Real failed native release/in-call cancellation/physical input remain limits.

Current source D:/NeNeCommander/evidence/search-preview-20261203/app-cancellation-source-537.
Next compile the neutral public factories/record closure/image-copy-retirement/typed-mapping
proposal in isolation. Practical format/provider/default decisions, Canvas/physical input/IME
and atomic migration remain open.0097proposed/536unfinished; continuous work remains active
until hide Stop, all unfinished evidence/output retained. No new Preview or cleanup acceptance.

## 15:15 JST partial neutral image contract

[Contract543](../quality/2026-12-03-preview-image-contract.md) adds9public neutral image
limit/extent/lease types to537's experimental Application; all435existing files match.
This is not a copy-equivalence claim against production. The lease copies private pixels,
uses exact destinations and one copy/dispose lock; aliases share one retirement.

Four groups/163conditions pass, including64barrier-release trials(62copies/2refusals) without
claiming guaranteed overlap or all schedules. Three one-file omission controls fail at the
intended assertions. The unchanged canonical record-closure compiler proves18components
before547's wrong private-field diagnostic expectation fails;548 corrects only that same
probe to CS0122. Combined19compiler checks are accepted, never the original547overall result.

549binds483source observations/12DLL pairs/1787unchanged productinputs, productdiff0. Independent
550 finds no mandatory correction or false acceptance in this partial scope. All controls,
original failures and diagnostics remain; no unrelated suite/benchmark/product gate runs.
Current API source D:/NeNeCommander/evidence/search-preview-20261203/preview-image-contract-source-543.
Current composed App remains app-cancellation-source-537 and has not adopted these types.

Next implement/prove the complete neutral port, text/read policy, observation/count/content
cross-validation and producer mapping. Extent stores facts rather than request-policy identity;
the observed factory must recheck the same policy, with provisional resource ownership retained
until successful result construction. Practical format/provider/default decisions, Canvas/
physical input/IME and atomic migration remain open.0097proposed/536unfinished; continue until
hide Stop, preserving all unfinished source/output. No new Preview or cleanup acceptance.

## 15:55 JST neutral port and outcome contract

[Contract574](../quality/2026-12-03-preview-outcome-contract.md) completes53public types/
3internal validators around one preview port. Existing537Application435files remain exact.
Policy/observation retains the same immutable policy and exact EOF/cap counts. Observed binds
text/image facts and refuses inconsistent construction without retiring the caller's lease.
RequireLive is only a momentary precondition; task-return ownership and alias discipline remain.

Policy554passes396conditions; outcome561/568has110selected conditions with unchanged image/
port19reused; compiler558/566adds94external checks. Independent review exposes561's12false
text/count accepts (567) and568's6valid UTF16CR-trigger refusals (570). Both are corrected.
Original failures remain.574onlysplits the validator after573complexity findings;575reports
0findings but14unresolved invocations, not full conformance.

Final575uses byte-identical569/572test DLLs with actual574Application:12/12negatives refused,
2,565actual decoder contents and16tail cases accepted.577binds4027source observations/
21clean builds+2original failures/56consumer comparisons/1787unchanged productinputs.
Independent578finds no further mandatory correction in the scoped source/final-consumer review;
577isroot-reviewed.553/559/560fixture/preparation failures and576audit failure also remain.

Current API source D:/NeNeCommander/evidence/search-preview-20261203/preview-outcome-source-574.
Current composed App remains app-cancellation-source-537; it has not adopted this public API.
Next map real native/text/image/refusal producers and provisional ownership into this one port,
including policy/default correspondence, cancellation origin and unexpected fault identity.
A public factory cannot establish real I/O provenance. Practical formats/providers/defaults,
Canvas/physical input/IME and atomic host/SelectionSession migration stay open.0097proposed/
536unfinished; continue until hide Stop. Preserve all unfinished sources/output; no cleanup.

## 16:25 JST native preview port

[Port593](../quality/2026-12-03-preview-native-port.md) connects the existing native held
reader/text/PNG route to API574. The exact policy flows through interpretation and the
public observation; one PreviewImageLease stays provisional through revalidation and result
construction. All491Application files remain unchanged from574. No product or App migration.

Original585root admission throws ArgumentException;586refuses it before reading. The
candidate still groups roots with ProviderUnavailable, leaving richer target/provider
semantics open. Original587overlapped native reads both falsely fail despite six actual
releases;588moves ownership counts per call and removes the shared release list. The same
controlled two-call witness passes, with independent exact images.

Selected60logical cases reuse completed unchanged text/read units explicitly. Final593has
nine image cases/74conditions;588has24ownership cases/64conditions and one overlap/9conditions.
Three compiling omission controls catch policy, retirement and callback-origin defects.
Original581compile,582empty-compression fixture,583runner,585root and587concurrency failures
remain. No failed overall run is promoted to passed. Readback594checks6156source observations,
11clean builds/one original failed build,44DLL comparisons,884unchanged App537inputs and1787
unchanged productinputs. Independent595accepts the stated source/native-result scope;
594isroot-reviewed. No unrelated suite/window/benchmark/full gate runs.

Current connected source D:/NeNeCommander/evidence/search-preview-20261203/preview-port-source-593.
Current composed App remains app-cancellation-source-537 and has not adopted this API.
Next settle target/provider semantics, practical formats/defaults and atomically compose this
port/lease into the experimental owner/host. Canvas/physical input/IME, final conformance and
ADR0097acceptance remain open.536unfinished; continue until hide Stop and preserve all raw
evidence/output. No cleanup or new Preview acceptance.

## 16:45 JST preview target classification

[Target599](../quality/2026-12-03-preview-target-classification.md) adds the closed
NotApplicable outcome with Root/Directory/ExcludedPath. Root is provider-independent
syntax only. Directory/excluded shape comes from the actual existing held-chain admission;
no extra I/O, link following or metadata inference is introduced. Same-type callback faults
stay original; unsupported providers, generic I/O and other refusals stay canonical failures.

25cases/71conditions pass, including real directories/live and broken symlinks/ancestor link,
pre-read replacement and four callback origins. Three image calls acquire/release9wrappers.
Original598's refusal handlesClosed=true is an empty-list result, not measured handle release.
Compiler601passes16external checks after correcting600's expected constructor diagnostic
from CS1729 to actualCS0122. The original failure remains. Three compiling omission controls
and their positive selectors pass the stated sensitivity checks.

606binds3107source observations/eight clean builds/24DLL pairs,884unchanged App537inputs and
1787unchanged productinputs. Independent607finds no mandatory correction in599; later compiler/
controls/audit are root-reviewed. No unrelated suite, benchmark, App or product gate repeats.

Current connected source: D:/NeNeCommander/evidence/search-preview-20261203/preview-target-source-599.
602is implementation-identical with added proof selection. App537has not adopted the port.
Next atomically connect this neutral port/lease through the experimental owner/renderer.
Practical formats/defaults, Canvas/physical input/IME, final conformance and production
migration remain open. Continue until hide Stop; preserve all unfinished536 artifacts and
original failures.0097stays proposed; no new Preview or cleanup acceptance.

## 17:15 JST neutral preview port in the actual window

[App613](../quality/2026-12-03-preview-port-window.md) adopts the unchanged599port/lease
through the existing content/Payload/renderer owners. Old private PreviewReadState and
PixelLease are absent. View facts contain immutable text/counts/extent and closed refusals,
with no lease/native identity/HRESULT. Source/generation/publication guards stay unchanged.

14actual-window processes pass48cases/211conditions, including target refusal, typed/stale
content, both-lane actions/Stop, cancellation/original faults and two post-read ownership
failures.12processes on610are reused by exact relevant source/test correspondence;613adds
proof hooks only. Native identity receipt correlation is no longer in the public projection
and is not re-claimed from neutral counts/text. RetainedPixels is a momentary friend-only
diagnostic, not a free/heap bound.

Original609reference errors and two compiling ownership omission failures remain.617binds
4726source observations/510exact imported599files/four clean builds/48DLL pairs,884unchanged
App537inputs and1787unchanged productinputs.0owned App workers remain. Independent618accepts
the scoped source/successful-result review; control615/audit617are root-reviewed.

Current App: D:/NeNeCommander/evidence/search-preview-20261203/app-neutralport-source-613.
No product, physical input, design or full-gate acceptance. Next settle practical formats
and default policy against the refreshed533/534/536requirements (readback620; all still open,
0comments). Continue until hide Stop. All unfinished536 sources/output and original failures
remain. The handoff is condensed to current state; this report and per-unit quality records
retain the historical sequence. No cleanup or new Preview acceptance.

## 17:29 JST narrow RGB PNG increment

[Port624](../quality/2026-12-03-preview-rgb-png.md) adds RGB8 to the same PNG reader/decoder.
Validated header width must match native24/32-bit layout; packed RGB expands backward in
oneRGBA buffer with alpha255. Existing RGBA transparency remains exact. No extra codec/read.

Original623fails first1x1RGB acceptance.624passes40cases/167conditions, including17actual
image cases,15pre-native refusals,7checkpoint cancellations and1delivery fault.68actual
native acquisitions/releases match.625forward expansion and626alpha0 controls both compile
and fail intended pixel assertions. All original evidence remains.

627binds2064pre-build source observations/four clean builds/16DLL pairs,493unchanged API files,
946unchanged App613inputs and1787unchanged productinputs. Independent628finds no mandatory
correction; controls/audit are root-reviewed. Native format branches and mid-loop cancellation
are not individually proven; no memory/performance/UI/general-PNG or product acceptance.

Current port is preview-rgb-source-624; App remains app-neutralport-source-613. Next settle
ancillary chunks/defaults, then atomically adopt into the experimental window. Canvas/input/
IME/final migration and0097remain open. Continue until hide Stop; retain unfinished536.

## 17:45 JST bounded PNG metadata

[Port635](../quality/2026-12-03-preview-png-metadata.md) adds small uncompressed PLTE/sRGB/
gAMA/cHRM/sBIT/pHYs, with exact order/size/duplicate checks, standard color values and positive
square pixels. No extra reader/codec/native call or metadata inflation. Native code/API exact624.

Original631refusal remains.632fails when ABCD/abCD fixture filenames collide;633records actual
ProviderUnavailable before decoder admission.634fixes only the name and passes.635then
corrects the unjustified gamma0Invalid expectation to Unadmitted. Final111cases/394conditions
include71new metadata cases and40affected parser cases;119native acquisitions/releases match.
Three compiling duplicate/aspect/gamma controls fail their intended assertions.

639binds4135source observations/eight clean builds/32DLL pairs,493unchangedAPI/946App613/
1787product inputs, productdiff0. Independent640finds no mandatory correction; controls/audit
are root-reviewed. General PNG/color management/native-memory/UI/defaults remain unproven.

Current port preview-png-metadata-source-635 is not adopted by App613. Next measure practical
image limits, then compose the same route in the experimental window. Canvas/input/IME/final
conformance and0097remain pending. Continue until hide Stop; preserve unfinished536/evidence.

## 18:22 JST strict PNG batching and image-limit measurements

[Port649](../quality/2026-12-03-preview-png-input-batching.md) retains the final four IDAT
bytes for single-byte supply while batching earlier bytes. Runtime Finished/exhaustion
argument remains explicit and version-sensitive; no global flag/new decoder/dependency.
Original647CA2022failure remains;648fixes only exception-expectation returns. Exact old/new
Program passes280cases with119native acquisitions/releases. Conditions33584→742 reflect
fewer direct-stream reads, not a coverage score.650/651demonstrate actual false acceptance
without the guard/exhaustion throw;653four direct cases/34conditions log actual read sizes.

Nine original643processes test proposed8MiB/4096/4194304/512limits, including all four overrun
categories. Instrumented paired645/652reads reduce noisyfullHD median1438.64→275.83ms and
pixel-boundary109.40→94.63ms with exact pixels/retirement. Working-set highs include startup
and prior verification; allocation/time exclude consumer copy/hash/retirement. No hard bound.

654binds4653source observations/eight clean builds+original failure/32DLL pairs/13measurement
processes65reads and unchanged493API/946App613/1787product inputs. Independent655accepts the
concept/source/result scope; controls/direct probe/performance/audit are root-reviewed.

Next CRC cancellation/cost (still about206ms for noisyfullHD), then final defaults and App
adoption. Current isolated source649, App613unchanged; all unfinished536 artifacts retained.
Canvas/input/IME/final conformance and0097remain pending. Continue until hide Stop.

## 18:45 JST PNG CRC cancellation and cost

[Port659](../quality/2026-12-03-preview-png-crc.md) replaces eight bit iterations with two
nibble lookups and checks owned cancellation every4096 byte positions. Original657returns
Cancelled but fails responsiveness;658passes21cases/49conditions with actual probe positions.
659reuses649's full280cases/742conditions and exact119native acquisitions/releases. Both
single-change cancellation/constant controls compile and fail intended assertions.

Same-harness662measures noisyfullHD warm275.83→94.78ms and pixel-cap94.63→91.34ms. Nine
processes/45reads preserve exact pixels/retirement/refusal behavior.664binds3102source
observations/six clean builds/24DLL pairs and unchanged493API/946App613/1787productinputs.
Independent review finds no mandatory correction in657–659; controls/performance/audit
are root-reviewed.4096positions is not a time bound; small timing samples are not universal.

Current isolated port659 is not adopted by App613.8MiB input also affects text, so next
measure and prove that shared boundary before choosing defaults and composing the window.
Canvas/input/IME/final migration and0097remain pending; continue until hide Stop and retain
all unfinished536 evidence. No product change, broad gate, CI or cleanup.

## 18:52 JST shared input-limit text proof and experimental selection

[Shared-default proof666](../quality/2026-12-03-preview-shared-defaults.md) keeps659functional
code exact and exercises16large text fixtures through20actual-port processes/100reads.
All1100conditions pass: exact prefix/counts/EOF, independent displayed-text hashes, UTF8/UTF16
invalid tails after truncation, cap-split scalars and line/scalar-safe display boundaries.
No image decoder starts; actual read handles close before every observed outcome.

8MiBcandidate warm medians34.46–97.20ms, allocated16.29–16.42MiB; old1MiBASCII11.56ms/2.32MiB
versus8MiB88.70ms/16.42MiB. Input plus private snapshot costs remain explicit. Cumulative
working peaks include startup/garbage/prior verification; no latency/native/heap bound.
667binds517source inputs/one clean build/four DLLpairs/20pre-run bindings and unchanged946App613/
1787productinputs. Root review only; no unrelated tests or new coverage/mutation claim.

Select experimental8MiBinput/65536text units/4096lines/4096dimension/4194304pixels/512chunks
for the next App composition. App613still uses599/old limits until atomic adoption and its
focused window proof. Canvas/input/IME/final migration/0097remain pending. Continue until
hide Stop; all unfinished evidence and failures remain, with no cleanup or product activation.

## 19:09 JST selected limits in actual window

[App669](../quality/2026-12-03-preview-default-window.md) adopts659's511 API/native files
exactly and changes only two policy expressions outside the imported parser/native files.
Two window processes prove23cases/186conditions:20inputs with actual image/text/refusal
controls plus Stop, stale16MiBimage-to-text rejection and prepared-render Stop drain.

671binds949inputs/511imports/12DLLpairs/0workers and unchanged946App613/1787productinputs.
Original670expected-list omission remains; the actual extra PngInspection delta is metadata
refusal variants, correcting the initially misnamed RGB-width explanation.672saves independent
recomputation of6image/8text expectations; PNG refusal6is input binding only. Independent673
finds no mandatory correction within this scope; no build/test rerun occurred for review.

FullHD/pixel-boundary single selections to managed paint take273.62/195.04ms and allocate
55.69/64.35MiB process-wide, with copies/native preparation included. No warm median/compositor/
latency or native-memory bound. Next phase timing isolates renderer preparation without
behavior change. Current App669/port659; product unchanged. Canvas/input/IME/final migration/
0097remain pending. Continue until hide Stop; all unfinished536 evidence stays retained.

## 19:33 JST renderer private-copy conversion and diagnostic attribution

[Renderer679](../quality/2026-12-03-preview-render-storage.md) removes one pixel-sized array
by converting a private copy in place, capturing RGBA before writes. Alpha0/255 have exact
shortcuts; partial alpha, original lease, native copy/await/retirement stay unchanged.
677baseline and678/679all pass65536component-alpha pair proof per channel, originalRGBA
immutability and actual rendering. Both changed versions pass large-image stale/Stop cases.

674/678/679each retain18selections across3processes. Baseline/final warm managed paint
148.96/138.87ms fullHD and176.65/158.14ms pixel-boundary; allocated medians reduce8,297,500/
16,780,524B, close to the removed8,294,400/16,777,216element bytes. No universal speed/memory bound.
680adds only a phase clock: actual warm conversion7.36–7.80/6.20–6.23ms, proof hash16.48–16.62/
33.85–44.32ms. Earlier combined regions include this diagnostic cost; do not infer product
performance by subtracting it. Strip hashes/clocks/bridges during final production migration.

681binds4749source observations/five clean builds/60DLLpairs/15processes/60timed selections,
83case completions593conditions (repeated cases included),0workers and unchanged1787product
inputs. Root review only for this local loop. CurrentApp679/port659; reconcile final source/
threat/conformance requirements next. Canvas/input/IME/0097remain pending; continue until
hide Stop, preserving all unfinished evidence. No broad gate/CI/product/cleanup acceptance.

## 19:47 JST current proposal and migration reconciliation

The current ADR ledger, contract and API proposal now describe App679/port659 and the selected
8MiB/65,536units/4,096lines/4,096dimension/4,194,304pixels/512chunks policy. Old RGBA-only/no-
metadata and1MiB figures retain historical scope; they no longer describe the current contract.
Closed target/cancellation/native-failure/image-resource semantics are reconciled without
accepting the ADR, product defaults or final design.

[Migration plan](../design/2026-12-03-search-migration-plan.md) records actual layer/file changes,
public shape/closure/XML work, typed ranking models, named adapter/pump/renderer placement and
proof-only removal.685matches950experimental and1,787product inputs, product diff0. File
comparison: Application420exact/8changed/65new; Presentation152/3/1; App181/6/48, plus56Checks
files.155lexical markers are review prompts, not conformance failures. App-to-test/D-path
references and provisional entry/fault bridges cannot migrate as product dependencies.

CommanderRenderWork's Action-to-Func<Task> join is explicitly a changed experimental behavior;
accepted607is not falsely claimed byte-identical there. Final source/test/threat/conformance
and security-sensitive full proof remain. No behavior rerun/build/CI is selected for these
documents.684/685scripts, exact hashes and original records remain in permanent evidence.
Next isolated source-shape preparation can proceed without final styling or shared input.
Canvas destination and physical input remain pending; continue until hide Stop.

Independent plan review identifies a required SEC-014 correction: handwritten unsafe/fixed/
pointer buffers cannot migrate merely by placing them in Infrastructure. The plan/contract/
ADR now require generated byte-buffer marshalling and exact affected native proof, without
a rule exception. First prepare that bounded replacement, then the pure source shapes.
The original proposal wording and review correction remain in684/687/688evidence.

Review688also corrects ambiguous PNG wording: required first IHDR/consecutive IDAT/final
IEND is separate from each metadata chunk appearing at most once before the first IDAT.
Final read-only review verifies both corrections and finds no further mandatory change;
950App679/1,787product/511importedport hashes match. No builds/tests are repeated for review.

## 20:03 JST generated native buffer preparation

[Native marshalling692](../quality/2026-12-03-preview-native-marshalling.md) replaces the two
authored unsafe/fixed buffer calls with source-generated array marshalling, preserving the
same native ABI and explicit owner.690/691/692pass52selected case completions/243conditions;
693binds1,985source observations/20DLLpairs/0workers and unchanged product inputs. Generated
stubs forward existing sizes without adding arbitrary-length validation. Independent694finds
no mandatory correction. CurrentApp692/port690 supersedes679/659only at those two native files;
final product placement/conformance, Canvas/input and ADR acceptance remain pending.

Selected native690/691actual acquisition/retirement count89 includes9direct buffer proof
references separately from80decoder counters. App5cases/13conditions are separate. Three
clean builds and both actual-window processes preserve original sources/failures; no broad
parser/text/performance suite is repeated. Next isolated source-shape preparation.

## 20:35 JST isolated Application model preparation

[Model preparation](../quality/2026-12-03-selection-model-preparation.md) moves the current
Application experiment under actual product compiler/project settings. Original697 reports
602 diagnostic locations.704 builds cleanly after splitting/documenting selection types,
closing the result-status hierarchy, making outcomes explicit, adding required argument guards
and adopting compiler-required expression/lock forms. Main and full App692 remain unchanged.

709 passes237 MSTest cases/0skips (212 existing,25 new).713 passes21 current compatibility
cases/98conditions;711 passes30 external compiler probes for four roots.714 accepts2565
producer model observations, refuses12 bad combinations and passes32 tail cases.715 binds787
current inputs,511 original697,950 unchanged App692 and1787 product inputs;9 consumer DLL
pairs match and0 owned workers remain. The original compiler/format/command-length/test-name/
MSTest/XML-reference/obsolete-cancellation attempts remain, with exact corrections in quality.

Seven measured structural findings remain: CommanderSession365/300 logical lines and13/10
cognitive score; five SelectionSession methods have5/6 parameters against4.91 unresolved
invocation observations are disclosed. Next capture selection context without changing fresh
qualification, then split Commander orchestration. No final conformance, native input, design,
product or ADR0097 acceptance follows. Continue until hide stops; unfinished536 remains.

Root test review strengthens one cancellation/Stop MSTest in717: observe the real scripted
launcher and use a fresh pending action for each branch. One selected case passes;718binds
only that changed input out of787 and nine unchanged consumer pairs.236unchanged709cases plus
this717case support237current cases. Original709/715remain retained with their historical
source scope;713/711/714production evidence stays exact and reusable.

Independent read-only review720 verifies the current/original source and consumer bindings,
713 adaptations and717 test-strength correction, with no additional mandatory correction.
All seven CS-013 findings and91unresolved observations remain explicit. No build/test reruns
occur for review. Normal document save precedes the next context/ownership preparation.

## 21:03 JST current context and publication checkpoint

Candidate723 replaces five oversized argument bundles with one immutable current selection
context, preserving capture after external enumeration and immediate final admission.18owning
MSTests and21compatibility cases/98conditions pass;503-source metrics retain two Commander
findings and91unresolved observations.725binds788inputs, three changed source files, fiveDLL
pairs and unchanged App692/product inputs. See the existing model-preparation quality record.

hide asks about publication and notes that experimentation has delayed usable integration.
Product607/610and closing documents are already on main; this search document branch had
only local commits. Its85Markdown files are now prepared for normal push and a Draft PR.
Experimental source/build artifacts remain explicitly local D evidence, outside this document
PR. Actual publication must be confirmed by the remote ref/PR, not this prospective record.
Prioritize coherent product migration using existing proof, with new tests limited to changed
boundaries. Keep the one-state-owner/action-route invariants and pending Canvas/input work.

At21:04hide clarifies that redundant proof, not quality, is the problem: a successful guarantee
is reused unless a concrete changed input/contract invalidates it. Additional tests/reviews
need that reason. Consolidate implementation and evidence; prioritize usable integration.
No product verification is added for this document publication.

## 21:26 JST published Draft and first product-source migration

The document branch is actually pushed as5323bff and Draft PR613is open on main8f1c0f5.
The connector's PR creation returned API403; the same prepared payload succeeds through the
existing gh CLI. Remote readback confirms Draft/head/base; no approval hold or product rerun.

The next coherent unit moves the proved Application selection/preview models and tests into
the product projects and updates every existing palette/context consumer. Selection preparation
is composed under CommanderSession.Selection; final actions stay on CommanderSession. Actual
App and both affected test projects build cleanly. Existing21compatibility/98conditions and
10menu tests pass;504-source Application metrics now have0findings/91unresolved observations.
No new tests/review or repeated decoder/image/ranking suite. See model-preparation quality for
original compiler failures and exact commands. This foundation is prepared for the same Draft
PR; search input/view, ranking/native/lane composition and final acceptance remain unfinished.

## 22:08 JST product ranking unit

The first foundation is saved42d3f76 and published in DraftPR613. Ranking/cursor/preparation
now live in the real Application Search concept with closed types and named phase methods.
Existing owning ranking/preparation cases pass33/0skip, clean build, CS-013 zero findings in
528sources with94unresolved observations. Original failures are retained741–747; record748
binds source/tests/results/DLLs and the three reverted unrelated formatter simplifications.
No native/image/host/performance rerun or new independent review. Earlier allocation numbers
are not product measurements after the reference-type migration. Save this coherent unit,
then migrate the existing preview reader/native adapter. Search remains inactive and Draft;
Canvas destination, isolated input and ADR0097/final acceptance remain pending.

## 23:13 JST product preview adapter unit

The real Infrastructure.Windows Preview concern now contains bounded held reads, strict text/
PNG/generated native decoding and explicit resource/fault retirement.93current owning cases/
0skips combine58unchanged770successes with35successful772cases.770's17failures were final test
queries on already-disposed COM wrappers; originals remain. Product sources/DLLs are unchanged
between those runs.773finds0CS-013issues in212sources/21unresolved observations;774binds1940inputs
and threeconsumer pairs. See [quality](../quality/2026-12-03-preview-product-migration.md) for
commands, scope, failures and the resolved formatter rollback rejection. Save/publish to Draft613;
no App activation/main/ADR/design/input acceptance. Continue shared lane/host composition using
existing guarantees. No additional review or broad test.

## 23:30 JST preview publication and lane migration

Normal hook776passes112conformance/security24; push777publishes c022166 to Draft613. Its body
and head/base/Draft are read back778/780. No tests/CI repeat for publication.779retains all53
misplaced metric-tool files via3checked same-volume renames into the project evidence root,
without deletion or pending approval. Shared Presentation lane migration starts in the actual
worktree781; seven sources are in progress, with no build/test/acceptance claim yet.

## December4stop

The shared lane/host unit completes selected local proof in794/795/796. hide requests stopping
at00:04JST; no next implementation unit starts. Resume from the
[current December4record](2026-12-04-search-design-daily-report.md) only on instruction; all historical attempts remain.
