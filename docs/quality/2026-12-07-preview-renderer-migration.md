# App preview renderer and view observation migration — December 7, 2026

Status: selected preparation proof completed locally for Issue #536/#533/#534.
Save this coherent unit to existing Draft PR #613. Main 8f1c0f5 and proposed ADR-0097
remain unchanged. This does not activate search input or the final visual surface.

## Invariant and canonical path

The existing SelectionSession and AsyncWorkOwner remain the state and task owners.
App now supplies PreviewBitmapRenderer through the existing IPreviewImageRenderer boundary.
It copies the neutral straight RGBA lease once, converts that private copy to premultiplied
BGRA, and awaits SoftwareBitmapSource preparation. The borrowed neutral lease remains owned
by SelectionPreviewPublication. The prepared native presentation is owned before attachment
can reenter, and only the exact current request may publish. Retirement clears its own
Image.Source before releasing the native source; retiring an old source leaves a replacement
untouched. Native input disposal follows completion of SetBitmapAsync. There are no clocks,
hashes, held-test seams, experimental DLL references, new packages or new execution routes.

CommanderSelectionHost.Observe now returns immutable query/content facts. Text, count/end,
extent and closed refusal categories cross this view boundary; resource leases, native sources,
exceptions and mutable publication owners do not. Refusal construction explicitly rejects
image/text payloads. A retained image snapshot remains descriptive after its pixel owner retires.
Query identity and current preview authority are still checked by the existing host/session.

The actual change is three App/Preview files, fifteen Presentation observation files, two
observation methods in the existing host, and one owning test file. Existing host operations,
lane mechanics, native read/decoder, Application contracts and command execution do not change.

## Selected verification and reuse

- Normal App build 06 and owning test builds 07/09 pass with zero warnings/errors.
- Seventeen current observation cases pass with zero skips: sixteen unchanged successes from
  07 plus the corrected single case in 09. They cover all twelve interpreter refusals, immutable
  text/image facts, no resource-bearing refusal, target/provider/cancellation distinctions,
  current query/result/content waits, query invalidation, worker-defect display and Stop.
- Actual normal App DLL execution 15 verifies all 65,536 component/alpha pairs against an
  independent rounding oracle and retains the original RGBA bytes. That completed case has
  65,538 conditions; its later independent retirement assertion failed and remains preserved.
- Native run 17 passes five cases/fifteen conditions: awaited preparation and explicit
  attachment, exact old-source retirement, discard before attachment, owning-context and
  retired-input guards, and synchronous native attachment reentry. Three resource observations
  compare the source's bitmap to an independently disposed framework bitmap: live
  1:1:Bgra8:Premultiplied becomes 0:0:Unknown:Ignore. Detachment is observed while it is still live.
  The test replaces the prepared source's native bitmap with its own diagnostic bitmap before
  retirement; it does not add a product hook or claim native memory accounting.
- The unchanged canonical CS-013 engine measures 198 sources in 15. There are no findings in
  the changed code. One existing KeyboardHelpPresenter nesting finding and two unresolved
  invocation observations remain. The inspection exit is 1, not whole-project conformity.

App rendering source/placement and the new view projection invalidate their experimental
source/consumer guarantee, so only these changed boundaries are selected. Existing ranking,
image models, strict text/PNG/native reads, lane/host lifetime and asynchronous render-join
results are reused. The host change only adds observation; original behavior methods are
unchanged. No broad regression, new independent review, coverage, mutation or CI is requested
for this preparation unit. Final substantial shared-contract/security adoption retains its
planned canonical/deep proof and protected thresholds.

## Exact commands and provenance

Permanent evidence: D:/NeNeCommander/evidence/search-preview-20261207.
Product artifacts: D:/NeNeCommander/outputs/search-preview-20261207/product-renderer-05.
Native probe output: D:/NeNeCommander/outputs/search-preview-20261207/native-renderer-15.
Record 18 retains current engineering hashes, accepted source/binaries, seven normal
producer/consumer pairs, exact native 15/17 consumers, the original/corrected TRX files and
correction-only source diff. Its input comparison against 796 has one changed old source
(the host) and nineteen additions. Application/Domain/Infrastructure and their prior tests,
root dependency/compiler settings and lane/render owners remain exact.

~~~powershell
dotnet restore src/NeNeCommander.App/NeNeCommander.App.csproj --locked-mode -p:Configuration=Release -nr:false
dotnet restore tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj --locked-mode -p:Configuration=Release -nr:false
dotnet build src/NeNeCommander.App/NeNeCommander.App.csproj -c Release --no-restore -nr:false
dotnet build tests/NeNeCommander.Presentation.WinUI.Tests/NeNeCommander.Presentation.WinUI.Tests.csproj -c Release --no-restore -nr:false
~~~

UseArtifactsOutput=true, ArtifactsPath=the product path above, UseSharedCompilation=false,
and dedicated D TEMP/TMP are recorded in renderer-stages-05/06/07/09.json. Stage 07 executes
only SelectionObservationTests; 09 names only ObserveWhenSelectionChangesProjectsOnlyCurrentAuthorityAsync.
Each contains the exact command, filter, result path, start/end, duration and exit. Formatting
05 names only changed files. Native stage/build/run records 10/11/12/14/15/16/17 and the saved
scripts contain exact commands, package lock, source and direct App-DLL readback. Probe builds
use the same pinned SDK/Windows App SDK and zero-warning settings. No product source is copied
into the native probe. Metrics 13/14/15 preserve the original tool failures and final engine hashes.
Normal save uses the unchanged repository commit hooks; publication starts no additional tests.

## Original failures and their corrections

| Attempt | Observation and treatment |
| --- | --- |
| 05 | App analyzer CA1812 rejects the not-yet-composed renderer. Add one explicit static factory and private constructor; 06 passes. |
| 06 | The new host observation test needs final lease cleanup under CA2000. Add cleanup after all product-retirement assertions; 07 builds. |
| 07 | Sixteen cases pass. One test incorrectly expects Ordinary(MoveNext) while the picker owns input. 09 asserts that refusal and changes the query through the actual selection route, then proves invalidation; that single case passes. Product behavior is unchanged. |
| 08 | Direct compiler probe misses the DispatcherQueue projection and reports framework-unification warnings. Its output-print attempt also encounters a console encoding error. Retain it and build the probe with the normal pinned SDK project instead. |
| 10/11 | Native host exits with 0xC000027B before OnLaunched. 11 adds stage tracing and retains the original binary; no image code ran. Supply standard XAML application initialization. |
| 12/14 | XAML first exposes the probe's accessibility mismatch, then a duplicate Files/App.xbf from an unnecessary static App reference. Match the generated public class and remove that reference; reflection still loads the exact normal App DLL. Locked restore/fresh output 15 builds cleanly. |
| 13/14 metrics | Initial wrapper has two entry points, then a nonexistent unused MVVM reference. Select Program explicitly and use only actual references. Engine code is unchanged; 15 reports the existing finding. |
| 15 | The complete alpha oracle passes. A diagnostic SetBitmapAsync started during detach is aborted when the source closes (E_ABORT). It was test-created work, not a product failure. |
| 16 | The probe incorrectly assumes disposal permanently forbids all SetBitmapAsync calls. Reusing its already-closed diagnostic bitmap yields ArgumentException/E_INVALIDARG. Preserve this result; do not classify any arbitrary failure as proof of closure. |
| 17 | Observe the actual bitmap lifecycle against direct framework disposal, without starting work during retirement. All five native boundary cases pass; successful alpha case 15 is reused. Product sources/binaries remain unchanged through these probe corrections. |

Microsoft's [SetBitmapAsync contract](https://learn.microsoft.com/en-us/windows/windows-app-sdk/api/winrt/microsoft.ui.xaml.media.imaging.softwarebitmapsource.setbitmapasync)
requires premultiplied BGRA. The [published native Close/SetBitmap implementation](https://github.com/microsoft/microsoft-ui-xaml/blob/main/dxaml/xcp/components/imaging/SoftwareBitmapSource.cpp)
explains resource closure and abort of pending operations; it does not establish a terminal
managed-object flag. These sources guide the diagnostic correction; current-runtime evidence
comes from the exact pinned binary observations. The [official frame-processing example](https://learn.microsoft.com/en-us/windows/apps/develop/camera/process-media-frames-with-mediaframereader)
also disposes its input bitmap after awaiting SetBitmapAsync. No device-loss or native-memory
guarantee is inferred from that example or this finite proof.

## Remaining integration and environmental scope

The normal CommanderWindow has not activated the new selection view or input. Next connect
its actual host callbacks and localized lease-free view projection as a coherent unit. Reuse
all unchanged guarantees above and identify a changed input before extra verification.
Claude /design Canvas destination remains unresolved under the prior access record; do not
retry the rejected unrelated-browser route. An identified isolated desktop/session/VM is still
required for physical keyboard/focus/IME. Visual design, layout/scrolling/scaling/accessibility,
full product composition, final threat/conformance adoption and ADR-0097 acceptance remain.
These runs create no visible window or shared input and prove no compositor output, UI feel,
latency/allocation bound, final design or release readiness. All unfinished work and evidence
remain retained. No completed-task cleanup or cleanup approval hold exists.
