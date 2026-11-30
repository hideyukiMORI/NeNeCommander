# Search design handoff — November 30, 2026

Status: proposed local engineering design; no product activation or accepted ADR.
Continuous milestone work remains active. Directory-merge publication is separately
awaiting hide's explicit answer after automatic review rejected its public push.

## Current work

- Issue536: Telescope-style picker; related content preview533/534 and details538.
- Worktree: D:/NeNeCommander/worktrees/issue-536-search-design.
- Branch: docs/536-search-design; base main75d22c9; previous savef6fcd95.
- Evidence/output: D:/NeNeCommander/{evidence,outputs}/search-design-20261130.
- Read the dated proposal, both quality records and daily report before continuing.

## Completed investigations

Ranking source03/05 passes15,837 checks including7,905 exhaustive short pairs.
Prepared07/09, scalar11/12 and fast-path13/14 comparisons are retained separately.
Latest14passes117,140 checks and improves literal Unicode compatibility and repeated
allocation/contiguous cost; genuine gapped cases retain documented CPU cost. Bounds
4096name/128query UTF-16 units remain provisional. Highlight23/24 now adds synthetic scalar alignment and grapheme ranges (7,905 oracle
pairs,15 cases/two controls); no native highlighting, complete-pipeline latency or
production performance acceptance exists. Ranking quality records the
unchanged source hashes, measurements, all original tradeoffs and failed preparation.

Lifetime18/19 passes248,832 serialized depth-five traces plus seven named scenarios
and four negative controls. It has one active worker and one latest pending request,
post-event owner references to at most two snapshot tokens and one live fake payload.
Independent read-only review21 finds no required correction in that limited scope.
External callback retention, bytes, actual dispatcher/thread/provider scheduling,
arbitrary reentry/cleanup failure and existing AsyncWorkOwner equivalence are not
proved. The forced final Complete/Observe proves a drain postcondition, not delivery
or time-bounded shutdown. Read the lifetime quality record for exact limits.

Scheduling44/45 passes771346assertions:7905oracle pairs at four budgets,132Unicode
pairs,72serialized cancellation points. Review49 finds no correction within scope.
One tick has at most one comparison, with candidate/phase work counted. Observed
slice timing is not a guarantee; preparation/sort/UI/concurrency remain outside.
Job/result allocation is separate from0B Advance allocation. A Complete result still
needs exact generation qualification; token cancellation alone does not revoke it.
Total-work47/48 passes68222assertions, exact completion/one-short and cancellation
precedence. WorkLimitReached exposes no incomplete ranking. All numbers are provisional.
Its strict Unicode refusal is superseded as a product candidate by lossless51/52:
valid scalars remain atomic, each unpaired original UTF16 unit is a literal opaque
token, never replacement U+FFFD.65028assertions include11137raw-token oracle pairs,
old44812direct highlight checks and6existing pure-parser cases. No native filename,
renderer/IME, new product build or revised-policy performance is proved. Readback53
matches five helper files, the normal Domain DLL and inspected/invoked parser sources.
Review54 requires no correction in scope. Admit is independent of SliceJob construction;
source admission/preparation must bind one immutable source. A call ending exactly at
the total cap can remain Pending until the next Advance observes WorkLimitReached.
Candidate UTF16 totals exclude query and are not byte/memory limits.48 and52 remain
separate; their missing lossless/admission/budget/sorting composition is addressed by
subsequent59/60 below within its stated synchronous scope.
Subsequent59/60 now composes the same actual immutable candidate capture through
admission, lossless token preparation, KMP plan, unchanged44cursor, full stable merge
sort and exact QueryRequest installation.409821assertions,430complete runs,110cancel
positions/all17phases,16post-start work-limit phases and27cold measurements pass.
Capture remains preexisting, UI/provider/real concurrent cancellation/peak memory absent.
At2048ticks, representative10kprefix/gapped medians5.5635/49.3911ms; maxgapped100
624.1213ms. Largest observed slice2.5072ms across27; allocation1tick is not time bound.
Initial57/58CS9124buildfailure retained;59one Count property reference correction.
Readback62teninputs/source delta/cursor parity; review63no correction in scope.
No source cache or accepted limits. Reconcile4096helperlabel with32767canonicalhistory
paths before product use. Next meaningful proof is actual AsyncWorkOwner composition,
not another claim that the synchronous helper establishes host behavior.
Read the scheduling and updated highlight records before further changes.

## Next work and invariants

Proposed ADR0097 now selects a single selection owner and two owned ranking/preview
lanes. Review27 exposed an acceptance/drain/dispatch gap; the revision owns the pending
action through ordinary work, quiesces both lanes, revalidates current context and
admits the existing action once. Follow-up review30 finds the proposal gap resolved
with no new required correction. Keep this proposed,
not accepted; actual host/native/limits and design handoff remain prerequisites.
Current CommandPaletteSession owns exact expected-state/catalog/context validation
and close-before-dispatch. Current AsyncWorkOwner rejects ordinary overlapping work
and permits one Escape interrupt. Do not introduce a second command/navigation route,
per-keystroke unobserved tasks or a blanket overlap exception.

Read the ADR source/action table before further decisions. Actual total-work/numerical
preview limits, encoding/format selection and implementation proof remain. Decoder28/29
passes835 checks: completed=true is not proof of actual EOF. The shared-preview API
quality record separates official facts, engineering inference and missing native proof.
Native33/34 now checks tiny authored in-memory PNGs only: three full images match;
of91 prefixes,42reject/28decode different pixels/21decode exact pixels; altered CRC
also decodes. Reject byte-cap-truncated image input. Strict/recovery policy, non-IDisposable
decoder/provider COM lifetime, memory and native stderr/privacy remain acceptance gaps.
Stream97/97 and SoftwareBitmap3/3 disposal do not prove those missing guarantees.
Separate WIC39/40 now passes202 tiny attempts/1174assertions:514 unique wrappers and
514 completed FinalRelease calls, reverse unwind at six managed exception points per
codec. Readback41 matches all six inputs; review42 requires no correction in scope.
These are not native refcounts, leak proof or native-call/cleanup failure injections.
Both fixed PNG codecs recover partial inputs just as before. WIC is only a candidate
for explicit caller lifetime, not an accepted second production route or memory bound.
The entire536 scope still includes picker/sources/content preview; ranking alone
must not silently close the issue. No implicit recursive scan or all-drive index.
Final visual styling needs the established handoff and semantic resources. Claude
returned429weekly100%, resetDecember1,01:00JST; no advice, visual acceptance or usage
overage is authorized by that failure.

## Other work and retention

Directory merge560 is accepted and clean at83eaaab. Do not modify that approval payload
or retry push/draft PR/main integration without the pending answer. Clipboard561 is
separate at a678ce4 with proposal/isolated diagnostics only. Main/Preview and unrelated
unfinished worktrees remain untouched.

Keep source03/07/11/13/18/23/28/33/39/44/47/51/57/59, all original results including failures, and output
ranking-03/07/11/13, lifetime-18, highlight-23, text-decoder-28, image-api-33, wic-owner-39, ranking-slices-44, ranking-budget-47, ranking-utf16-51 and ranking-pipeline-57/59. No cleanup is due while unfinished. At eventual
acceptance/integration, inspect exact paths, ignored/untracked files, unique artifacts,
links and running references before cleanup; preserve branch/commits and other work.
