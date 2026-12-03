# Product preview adapter migration — December 3, 2026

Status: selected preparation proof saved/published as c022166 in
Draft PR613 for Issue536/533/534; publication readback780 confirms head/base/Draft. ADR0097 remains proposed; the feature is not activated.

## Invariant and actual change

The real Infrastructure.Windows project now owns49Preview sources. One WindowsContentPreviewPort
implements the Application port. WindowsLocalIoExecutionBoundary and the existing
WindowsTransferPathLease/drive/identity checks remain the sole scheduling and admission route.
No package, project, evidence-path dependency, native diagnostic payload or alternate decoder
is introduced. App692/port690 remain retained comparison sources, not product dependencies.

Strict text/PNG validation, admitted metadata, guarded compressed-input batching, nibble CRC,
RGB/RGBA and generated buffer marshalling move out of experimental Checks. Parser/read refusal
carriers contain canonical preview facts; native HRESULT policy has closed call/status types.
Expected filesystem failures normalize only at actual I/O boundaries. Original callback/native
faults stay outside that normalization. No counters, fault checkpoints or timing/hash probes ship.

WindowsPreviewImageRead owns each acquired wrapper before observing its HRESULT. The existing
async exception-capture/join pattern attempts all retirements and preserves original faults in
order, including unexpected cancellation exceptions. A sole original fault is rethrown unchanged.
The provisional image stays owned through validation, held-path disposal and final cancellation;
failed transfer retires it. Snapshots remain lease-free. Null native stream acquisition is now an
unexpected InvalidOperationException rather than an explicitly constructed OutOfMemoryException,
following the real compiler analyzer. No expected refusal or fallback is invented.

## Selected verification and reuse

Real placement, typed parser outcomes and explicit exception/resource ownership invalidate the
old source/binary guarantee. Existing affected assertions therefore move into the owning test
project. Application ranking, image models, full-window, layout/input and performance are not
repeated for this unit.

Current proof comprises93MSTest cases/zero skips:58unchanged successes from770 plus35successes
in772. Scope: independent RGB/RGBA pixels across all five filters; actual native retirement;
acquisition cancellation; original single/multiple failures; call-qualified HRESULT refusal;
PNG profile/dimension/raw/filter/metadata/CRC/segmentation/compressed-tail boundaries; strict text
beyond display caps and scalar/CRLF limits; actual byte counts versus hints/extra cap byte;
provider/directory/link classification; original read-callback faults and held-handle disposal.
This is a focused matrix, not every former experiment or final security/coverage/mutation proof.

770 builds cleanly and runs78cases:61pass;17image cases fail at the final assertion querying an
already-disposed generated COM interface. Their preceding pixel/count/order assertions passed.
The probe now classifies the frame before disposal and compares retained identities afterward.
Its20dependent image cases rerun in772 with15remaining migrated profile/native-failure cases.
The other58cases stay reused. Product sources and DLLs are unchanged between770 and772.

772 builds with0warnings/errors.773 uses the unchanged canonical CS-013 engine:212Infrastructure
sources,0findings,21unresolved invocation observations.774 binds1940current engineering inputs,
the exact two changed/two added test files since770, three unchanged product DLLs and three
matching test-consumer pairs. Original770 sources/results remain. No extra review, broad gate
or CI is added. Save/push does not cause another product test.

## Commands and retained attempts

Permanent evidence: D:/NeNeCommander/evidence/search-preview-20261203.
Exact arguments/times/exits: preview-migration-stages-755/759/760/761/766/767/768/770/772.json.
Metrics773 and binding/record770/774 retain exact source/result hashes. The owning commands are:

~~~powershell
dotnet restore tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj --locked-mode -nr:false
dotnet build tests/NeNeCommander.Infrastructure.Windows.Tests/NeNeCommander.Infrastructure.Windows.Tests.csproj -c Release --no-restore -nr:false
~~~

UseArtifactsOutput=true, ArtifactsPath=D:/NeNeCommander/outputs/search-preview-20261203/product-migration-733
and UseSharedCompilation=false are recorded. Tests use dedicated D output/temp roots.770/772's
stages contain exact DLL commands, selected filters, TRX names and result directories.

Original754stdin syntax failure,755/759/760analyzer/compiler failures and761metric output-path
error remain.762corrects that destination; misplaced761tool output remains separately retained
pending checked relocation.763/767/768resolve five structural findings and iterative conditional
style diagnostics.766's absolute formatter includes select no sources;772uses project-relative
filenames.768's final test collection diagnostic is fixed before770. No threshold/rule changes.
The first774tool template parse failed before any operation; its corrected saved script follows.

Automatic approval rejects original767's broad HEAD rollback before execution; it is removed.
37incidental formatter changes are individually reviewed, completely backed up and reversed
only as their exact recorded patch after path/content checks (769). All58pending preview inputs
remain hash-identical. No cleanup approval request is pending: this was formatter rollback,
not completed-task deletion.17preparation scripts and all unique failures remain retained.

## Remaining work

Publish this coherent foundation in the existing Draft; do not merge or close the feature.
Shared Presentation lanes/host, async render join, App renderer and search/view/localized entry
composition still follow. Canvas destination and isolated physical keyboard/focus/IME remain
pending as already recorded. Final threat/conformance reconciliation and impact-required
canonical/security proof precede ADR0097/product acceptance. Old experimental performance
figures do not describe this new representation. All unfinished sources/artifacts remain.

Save775 stops at the staging whitespace check before any hook/commit: one redundant terminal
blank line in INativePreviewStream.776 removes only that blank line and records both hashes;
tokens/behavior are identical, so accepted tests and metrics are reused without another build.
774 remains the historical pre-whitespace input binding;776 identifies its sole source delta.

Normal hook776 passes112conformance rules and24security mappings. Push777 publishes c022166;
PR description778 and readback780 confirm the same Draft/head/main8f1c0f5. No test or CI reruns.
779 permanently retains all53misplaced761tool files through3 verified same-volume renames into
D:/NeNeCommander/evidence/search-preview-20261203/misplaced-metrics-761. No file is deleted;
the original D:/bin/Proof, D:/obj/Proof and D:/locks/Proof.json paths are absent.0links/active
references were found. Other unfinished sources/outputs remain retained; no cleanup hold.
