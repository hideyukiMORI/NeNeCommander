# Source-generated preview buffer marshalling — December 3, 2026

Issue536 / proposed ADR0097. Current experimental App692 replaces the two authored pointer
buffer calls with generated array marshalling. Port690 retains659's parser, policy, resource
owner and native failure classification. No production source, new native entry, dependency,
codec, alternate reader or rule exception is introduced.

## Why this migration preparation is required

Independent plan review688 identifies handwritten unsafe/fixed/pointers in the otherwise
proved native experiment. SEC-014 prohibits carrying those forms into production even inside
Infrastructure. The original659/679sources remain, and their functional proof is not relabelled
as full repository conformance.690 changes only Native.cs, ImageCandidate.cs and test selection.

NativeStream creation now accepts an In byte array and its original UINT length. NativeFrame
CopyPixels accepts an Out byte array, its original stride and byte count. CountElementName
names that existing count. Both generated interfaces retain PreserveSig, exact ABI slot order,
unique wrappers and reverse retirement. ImageCandidate passes the same owned encoded array
and same RGBA allocation; it removes only the two fixed scopes and unsafe declarations.

Primary documentation for [generated COM array direction](https://learn.microsoft.com/en-us/dotnet/standard/native-interop/comwrappers-source-generation),
[MarshalUsing](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.interopservices.marshalling.marshalusingattribute?view=net-10.0),
[SHCreateMemStream](https://learn.microsoft.com/en-us/windows/win32/api/shlwapi/nf-shlwapi-shcreatememstream)
and [CopyPixels](https://learn.microsoft.com/en-us/windows/win32/api/wincodec/nf-wincodec-iwicbitmapsource-copypixels)
is bound in references690. Actual emitted code pins the supplied arrays only during the call,
passes the same lengths/stride and invokes CopyPixels at vtable slot7. It adds no managed
capacity validation. Safety still requires input length equal to owned.Length and checked
width×height×channels no larger than the allocated width×height×4buffer. Generated pointer
code belongs to ignored generator output; the selected authored native sources contain no
unsafe/fixed forms. Full project placement and remaining source rules are still pending.

## Selected proof

| Unit | Completed cases / conditions | Scope |
| --- | ---: | --- |
|690|40/167|Exact existing Cases body:17actual RGB/RGBA images across five PNG filters and narrow/wide rows,15pre-native refusals,7checkpoint cancellations and1provisional delivery fault.68acquired/released native wrappers. |
|691|7/63|Three direct native buffer cases and four actual CopyPixels-result/fault cases; functional native code is byte-identical690. |
|692|5/13|Two actual hidden-window processes: complete component/alpha render proof plus large RGB stale-result and prepared-render Stop. |

691 checks the stream after overwriting the original managed input, exact RGB/RGBA native
components, and unchanged canaries beyond the declared output count. Its shorter cbBufferSize
negative case still allocates sufficient backing storage, observes a negative native HRESULT
and checks the tail; it never deliberately supplies undersized storage. It adds9direct acquired/
retired wrappers. The other four cases perform a real successful CopyPixels before substituting
recognized/unknown results or throwing original callback/retirement errors. Their12actual
wrappers retire in frame/decoder/stream order and original error identities survive. These
substitutions establish mapping, not actual occurrence of each injected HRESULT/failure.

690/691 together observe89native acquisitions/retirements(68+12+9). App counts are separate.
The52case completions/243conditions are finite selected observations, not coverage/mutation
scores. Unchanged compressed/metadata/text matrices are reused rather than repeated.

692 copies679and imports exactly Native.cs/ImageCandidate.cs from690. Native rendering still
matches every component/alpha pair per channel and retains original neutral RGBA. The same
selected large-image stale/Stop cases pass. No new timing, memory, native in-call cancellation,
actual FinalRelease-failure or allocation-exhaustion guarantee follows.

## Binding and continuation

693 verifies1,985pre-build source observations across three clean builds,20consumer DLL pairs,
generated stubs and four completed child processes.950original679and1,787product inputs remain
exact, product diff0 and0owned workers. Independent read-only review694 finds no mandatory
correction within this replacement; no test/build rerun occurs for review.

Evidence/scripts are under D:/NeNeCommander/evidence/search-preview-20261203; build/generated
output and synthetic fixtures remain in the corresponding outputs root. Exact arguments and
exits are in preview-marshalling-stages-690/691.json and app-selection-stages-692.json:

- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/prepare-run-preview-marshalling-690.py`
- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/run-preview-marshalling.py 691`
- `pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/build-app-selection.ps1 -Attempt 692 -Source app-marshalling-source-692`
- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/run-app-render-pixels-677.py 692`
- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/run-app-defaults-669.py 692 defaults-stale-current`
- `python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/readback-preview-marshalling-693.py`

Current experiment is App692/port690. Experimental test references, callbacks/diagnostics,
model/source organization and final product graph remain migration work; this local replacement
is not a full SEC-014/conformance acceptance. Next prepare pure Application source shapes under
actual repository rules. Canvas/physical input/design/ADR0097 remain pending. Continue until
hide Stop, retaining all unfinished evidence and original sources; no CI/release/cleanup runs.
