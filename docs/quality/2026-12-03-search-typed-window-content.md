# Typed content in the actual window — December 3, 2026

Issue536/proposed ADR0097. Current isolated App516 composes reader505's typed content through
the existing single content lane, renderer, observation and neutral test view. It replaces
the filename callback and separate image read route in copied App452. Production code,
public API/design acceptance and automatic fault-display notification are not completed.

## Result and failure boundaries

PreviewReadState.Observed now holds one OwnedRead<ContentValue>. RenderDriver prepares a
bitmap only for ContentValue.Image. Payload/driver failure retirement disposes that same
typed value; no compatibility text/image read operation remains. Read-only view observations
carry only text, dimensions or typed refusal facts, without exposing the pixel owner.

The neutral diagnostic view distinguishes incomplete signature, PNG input limit,
detector-derived Invalid/Limited/Unadmitted, recognized native rejection and native
disagreement. Exact native/detector provenance remains in the observation. Diagnostic tags
are not proposed localized product wording. The prior state-matrix fixture changes from
non-PNG bytes1/2/3 to a complete PNG signature without chunks, because content-based
classification must no longer call arbitrary .png-file bytes an invalid PNG signature.

Original adapter catches wrapped the entire reader/decode pipeline in IOException and
UnauthorizedAccessException normalization. An actual native-call diagnostic E_ACCESSDENIED
and a post-decode IOException callback therefore became ordinary filesystem refusals.
514 reproduces both through the actual copied CommanderWindow and owner.

515 scopes expected normalization to actual lease open, held facts, reads and revalidation.
The private ContentFileFailure carrier holds the existing canonical FileOperationFailureKind
and original filesystem exception; it is not a final public API. Decoder, post-decode
callback and native/pixel retirement stay outside those catches. Their original faults
reach the owner and Stop. Actual full held-facts inequality now yields canonical
IdentityChanged before generic lease revalidation. Other lease/path ambiguity exceptions
still use the conservative existing normalizer; no generic IOException is relabelled Changed.

The reader/native interpretation components from505 remain byte-identical in516 apart from
the scoped filesystem wrapper in BoundedContentReader. Existing complete-read, no-follow,
input/format caps and copied-input/pixel ownership limits remain. Input shape does not
select a second reader, reopen the path or retry refused PNG as text.

## Actual process evidence and corrected trial accounting

516 passes six processes,37cases/112conditions:

| Run suffix | Cases | Conditions | Boundary |
| --- | ---: | ---: | --- |
| typed-native-current | 1 | 5 | Native E_ACCESSDENIED stays an owner fault; next explicit Paint and Stop retain it. |
| typed-callback-current | 1 | 5 | Exact post-decode IOException object reaches Stop without normal refusal conversion. |
| typed-matrix | 10 | 33 | PNG in .txt, text in .png, prefix, invalid/unadmitted/limit/native refusal, actual Hidden-attribute change and final retirement. |
| typed-stale | 2 | 6 | Completed old image delivery cannot replace latest text; Stop waits owned renderer preparation before settings. |
| state-matrix | 16 | 34 | Directly affected text/refusal/missing/sharing/cancellation projection and closure. |
| native-chain | 7 | 29 | Existing shared pane/picker actions, stale reconciliation and both-lane window Stop with typed content. |

Every accepted process writes settings once and records no unexpected observed fault.
Native/pixel/handle closure is asserted at the relevant boundaries. The matrix's actual
Hidden-attribute change yields IdentityChanged and retires the decoded pixel owner.
The native failure substitution is after a real successful call, not proof that this PNG
causes that actual codec return. No failing native release or memory bound is claimed.

513 fails compilation because a text replacement inserted the new async test dispatch in
both Cases and ProbeFixture's constructor, causing C# errors and cascading XAML errors.
514 removes only the constructor insertion and builds cleanly. These original logs remain.

Independent review found a second trial error: the selector tests "-callback-", whereas the
original argument514-typed-callback ended in "-callback.json". That nominal callback run
actually repeated the native case and is not distinct callback evidence. Reusing the exact
514 build with514-typed-callback-original reproduces the real callback failure.516's
typed-callback-current matches the selector and its passed-case name confirms the branch.
517 records this correction. No original log is removed or overwritten.

515 passes the first owner-fault assertion but fails the automatic-view assertion. That
failure is preserved and not accepted. The source confirms that publication notifications
exist for successful payloads, while the lane owner's defect observer only records the
fault.516 captures the actual before-paint state: observation WorkerFailed, view
preview:waiting, empty text and detached image, for both native and callback faults.
It then calls the actual view.Paint, as the earlier state-fault experiment did. Only that
explicit next paint is proved to show worker-failed. Automatic fault notification is the
next unresolved work item; these successful112conditions do not resolve it.

518 binds4383source observations across six input sets, three clean builds,36dependency
consumer pairs, all10 accepted/original process records, fixture hashes and1787unchanged
accepted product inputs. No owned worker remains; product diff0.515→516 changes only test
entry/matrix and its diagnostic bridge. Independent read-only519 verifies876final hashes,
scoped catches, typed migration, corrected selector and all six successful process results.
No additional mandatory correction remains within this bounded scope;518 is root-reviewed.

## Commands and continuation

Permanent evidence/source: D:/NeNeCommander/evidence/search-preview-20261203.
Outputs: D:/NeNeCommander/outputs/search-preview-20261203.

- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 513 -Source app-typedcontent-source-513
- The same build command for514,515and516 with matching source directories.
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-app-selection-probe.ps1 -BuildAttempt 514 -Attempt 514-typed-native
- The same514 runner for original nominal514-typed-callback and corrected514-typed-callback-original.
- The same runner with515 /515-typed-native, preserving the automatic-notification failure.
- The same runner with516 and the six suffixes in the table.
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/readback-typedcontent-518.ps1

Exact build/run arguments, times and exits remain in their stage records. No unchanged full
ranking/decoder suite, benchmark, product/full CI or mutation score is added. Old452 timings
do not bind this changed composition. Static diagnostic counters remain sequential.

Next connect terminal lane-fault notification to the existing owned render path, preserving
original failure, callback/reentry/Stop ordering and stale authority. Avoid a detached
notification task or an observer exception that loses the original failure. Final public
ownership/provider/practical-format/numeric decisions, Canvas/physical input/IME and atomic
product migration remain open. All unfinished536 work and original failures are retained;
ADR0097 stays proposed, with no new Preview or cleanup acceptance.
