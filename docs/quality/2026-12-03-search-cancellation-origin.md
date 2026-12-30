# Cancellation origin and owned completion — December 3, 2026

Issue536/proposed ADR0097. Isolated App537 replaces exception-based cancellation inference
in the existing search lane with closed producer completions. Production remains unchanged.
The selected proof covers84 logical cases/302 conditions; it is not public API, final search,
new Preview, physical-input or design acceptance.

## Invariant and mechanism

Only an owned operation boundary may report cancellation. PumpLane now consumes
Completion<Payload>.Completed or Cancelled and preserves every exception from work,
callbacks, preparation and retirement as a fault, even an OperationCanceledException(OCE)
carrying its currently requested token. The existing AsyncWorkOwner, one-active/latest-
pending lane, terminal notification and Stop task continue to own drain and reporting.
No detached task, second command route or alternate production controller is introduced.

RankWithPolicyAsync uses the actual pipeline cancellation state/explicit final token
observation. The held content reader returns a typed completion after its resources retire.
Its now single ContentValue decoder core removes an unnecessary generic intermediate
completion allocation; completed result construction precedes the ownership-transfer flag.
The renderer/host pass cancellation through without manufacturing a publishable payload.

Text/interpretation/PNG/native decoding expose their own explicit cancelled results.
The PNG parser's private PngCancellation is only an internal unwind from its fixed parser
and compressed stream, which contain no arbitrary callbacks; Inspect converts it to its
closed result. Native checkpoint callbacks run before cancellation observation, so their
original failures win. Every acquired native wrapper is still attempted in reverse order;
a cancellation result cannot hide a later cleanup fault.

ContentReadIo converts OCE only around the fixed WindowsTransferContentIo.Native call,
and only when the requested token matches. Test hooks run outside that catch. Filesystem
IOException/UnauthorizedAccessException normalization is also moved to that exact native
call, instead of surrounding the injected reader. This additional narrowing keeps a
BeforeNativeRead callback IOException as its original fault. Native filesystem failures
still use the existing canonical normalizer. No new filesystem failure vocabulary appears.

All blocking holds, token observations and fault factories are isolated diagnostics, not
proposed production seams. Replacement-query proof calls the actual window runtime's
s.Query(expected,"beta") synchronously; it does not establish native TextChanged delivery.

## Selected proof

| Evidence | Logical cases | Conditions | What it establishes |
| --- | ---: | ---: | --- |
| App537, 9 cancelorigin stop processes | 9 | 81 | Content post-decode, before-native-read and pre-rank callbacks retain same/foreign/default-token OCE exactly once through Stop. Actual requested/equal-token facts are asserted. |
| App537, 3 corrected stale-current processes | 3 | 25 | Replacement requests cancel the old work before release; its original callback fault remains authoritative. |
| App537, io-iofault-stop | 1 | 9 | A pre-read callback IOException remains the exact original fault. |
| App537, cancelrecovery-current | 2 | 5 | Actual old read/rank tokens are requested before release, resources drain and the newest requests complete without a worker fault. |
| App537, native-chain | 7 | 29 | Directly affected actual-window reader/render/action/Escape/two-lane Stop composition. |
| App537, typed-matrix | 10 | 33 | Typed text/image/refusal/facts-change projection remains connected through the final reader. |
| App537 content terminal/renderfault; unchanged App535 rank-renderfault | 3 | 30 | Automatic terminal painting retains the original fault and any paint fault. |
| Unchanged534 pure/native boundary group | 46 | 85 | Five pre-cancel producers, seven native checkpoints,21 same/foreign/default callback cases,9 post-release cleanup faults,3 snapshot faults and1 snapshot-cancel case;84 boundary assertions plus1 window shutdown assertion. |
| Exact final read helpers539 | 3 | 5 | Actual native read, pre-requested cancellation and reading a write-only handle; the last remains canonical AccessDenied with original HRESULT0x80070005. Fixture bytes remain unchanged. |

The App rows use20 actual-window processes, including the two specifically justified
unchanged-source reuses. Their diagnostic panel/input routes remain synthetic. The leaf539
program is separate and copies the exact final Completion, ContentReadIo and
ContentFileBoundary helpers. It does not simulate native in-call cancellation.

The native46-case group uses the unchanged534 decoder/native sources, bound by540 to537.
The reused535 rank terminal case has unchanged lane/ranking/projection/test source and the
same FailRanking method. It never exercises the changed content I/O boundary. Reader-related
cases and the changed common fault factory are verified on537; successful537 cases are not
repeated. Earlier content allocation/latency measurements do not describe this changed code.

## Original failures and controls retained

- Preparation531 omitted UTF-8 on one Python read, leaving an incomplete test interface.
  Its original source and CS0246/CS0535 failed build remain.532 fixes only the diagnostic
  preparation; its PumpLane is byte-identical to523.
- Original532 content/rank same-token Stop cases both fail the exact-original-identity
  assertion after complete drain/settings. These are direct lost-exception reproductions,
  not notification timeouts.533 builds the typed correction;534 adds boundary/recovery
  proof and moves wrapper construction before transfer.
- Three nominal535 suffixes ending in `same-stale` did not match the test's `-stale-`
  selector and repeated Stop. All remain, explicitly excluded from stale proof. Corrected
  `same-stale-current` names are checked against each raw passed-case name.
- Corrected535 rank-stale initially fails the actual-token-requested assertion: queued
  TextChanged had not admitted replacement when the held callback was released. The
  exception was retained. This is a sequencing failure, not proof of a new product loss.
  537 synchronously admits the replacement and checks actual cancellation before release;
  recovery proof is strengthened the same way. Earlier unverified recovery claims are not
  used to establish the final cancellation prerequisite.
- Control538 restores only535's two I/O-boundary files in otherwise537 source. Its
  io-iofault-stop case fails the exact-original-identity assertion, demonstrating why the
  scoped normalizer change is needed. The original log/result/source are retained.

No unrequested-token fault case was executed; same/foreign/default cases here all assert
that the active operation token was requested. Native cleanup exceptions are injected after
successful FinalRelease, not actual native release failures. Sequential counters show wrapper
retirement, not native refcounts/leak bounds, process-wide OOM recovery or immediate GC.
Pure long-running parser cancellation is not a timing or in-call cancellation guarantee.

## Binding, commands and continuation

Permanent evidence/source: D:/NeNeCommander/evidence/search-preview-20261203.
Outputs: D:/NeNeCommander/outputs/search-preview-20261203.
Current composed source: app-cancellation-source-537; all earlier sources remain immutable.

540 verifies7059 source observations, six clean App builds plus the separate539 leaf build,
72 App reference/consumer DLL pairs,45 original/intermediate/current raw App process records,
exact control/source deltas, selected branch names and1787 unchanged accepted product inputs.
Product diff0; no owned probe process remains. Failed531 is not a clean build. Every raw
run binds its executable, consumed assemblies, fixtures, start/end/exit and result hash.
The audit itself is root-reviewed. Independent541 verifies884final inputs,72DLL pairs,
21unchanged reuse files,1787product inputs and the84/302selected aggregate, finding no
important false acceptance, overclaim or mandatory correction within this isolated scope.

Commands executed include:

- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 531 -Source app-cancellation-source-531
- The same build command for532,533,534,535,537 and control538 with their matching source directories.
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 532 -Attempt 532-cancelorigin-content-same-stop
- The same runner for original532-rank, all selected/historical534/535/537 cases and control538;540 retains every exact argument and outcome.
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-cancellation-536.ps1
- dotnet build Probe.csproj -c Release -p:EvidenceOutput=D:/NeNeCommander/outputs/search-preview-20261203/read-boundary-539 -p:UseSharedCompilation=false -nr:false
- The539 dotnet DLL invocation and dedicated fixture paths are recorded in read-boundary-run-539.json.
- python D:/NeNeCommander/evidence/search-preview-20261203/readback-cancellation-540.py

No unchanged benchmark, full decoder/ranking suite, product gate, CI, coverage or mutation
score is added by this isolated unit. Next compile/prove the neutral public contract's
factories, record closure, image-copy/retirement and typed mapping before any atomic migration.
Practical format/provider/default decisions, the requested Canvas handoff and physical
input/IME remain open. ADR0097 stays proposed. Continue until hide stops work; retain all
unfinished536 source/output and original failures. No cleanup or new Preview acceptance.
