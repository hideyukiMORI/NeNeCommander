# Public neutral image contract proof — December 3, 2026

Issue536/proposed ADR0097. Isolated543 adds nine neutral image policy/extent/lease types to
Application537's experimental copy. All435 existing Application source files match537;
this is not a claim that the experimental Application equals production. The product worktree
separately retains all1787 accepted inputs and has zero production diff. No complete preview
port, adapter mapping, practical format/default, design or product adoption is accepted.

## Contract and placement

The proposed Application/Preview slice contains ImagePreviewLimits and PreviewImageExtent,
their two closed accepted/rejected construction hierarchies, and PreviewImageLease.
Factories validate positive dimensions/pixels/chunks and the Int32 RGBA storage representation.
Extent multiplication uses Int64 before comparing the validated pixel cap; the final byte
length fits Int32. The structural maximum of Int32.MaxValue/4 pixels is not a recommended
product limit, allocation budget or promise that such an allocation succeeds.

Extent does not retain a request-policy identity. The later observed-result factory must
still check it against that request's same policy before acceptance. There is no parallel
read route or new product project/package.543 compiles the existing experimental Application
project with its existing inward Domain reference. ContractXml is only a separate diagnostic
assembly compiling the same nine files to verify their public XML documentation.

PreviewImageLease.Create(extent, ReadOnlySpan<byte>) validates the exact count and copies
once into private storage. Its descriptive public properties are Extent and ByteLength;
width/height are read from the immutable Extent rather than duplicated fields. CopyTo accepts
an exactly sized caller-owned Span. The same private lock covers live-owner validation,
complete copying and Dispose; a retired lease refuses before writing. Dispose is idempotent
and drops the private reference. A record containing the lease aliases one lifetime.

Known immutable records remain copyable with `with { }`; their get-only properties cannot
be replaced by external initializers. The two public abstract result roots use the existing
ADR0073 inaccessible abstract member. The lease is a sealed non-record, has no public
constructor or finalizer and exposes only Create, CopyTo and Dispose as public operations.
There is no public array/Memory view. Existing consumer copies remain caller-owned after
retirement; no zeroization, immediate GC, native lifetime or process-memory bound is promised.

## Selected execution and controls

543 passes four groups/163 runtime conditions: numeric boundaries and overflow refusal,
immutable record copies, caller/destination isolation, exact sizes, alias retirement and
copy-versus-dispose invariants. The64 barrier-released trials observe62 complete copies and
2 refusals, each with either the whole expected buffer or an untouched destination. Both
orders are allowed; scheduling/actual overlap and all possible interleavings are not proved.
The ordinary ordered cases separately prove copy-before-dispose and rejection after dispose.

Three separate omission controls compile and fail the intended assertion with the exact
same behavioral test source and otherwise original Application inputs:

| Control | Only changed behavior | Detected assertion |
| --- | --- | --- |
| 544 | Omit private-reference retirement. | All aliases retire together(condition32). |
| 545 | Permit an oversized destination. | Destination size exact(condition29). |
| 546 | Omit the admitted pixel-count cap. | Invalid/excessive extent refuses(condition18). |

These controls demonstrate selected assertions, not a formal mutation score. Their source,
original results and failed logs remain. Both543 application/proof and XML builds pass with
zero warnings/errors; all three control builds also succeed before their behavioral failure.

547 reuses the unmodified repository RecordClosureCompiler and RecordClosureProbe against
the actual543 Application DLL. For each of two roots, abstract copy derivation, known root
copy and two known sealed-case copies compile; ordinary/copy/override concrete derivation
attempts fail with the expected closure diagnostics. Four external property writes fail
with CS0200. These18 compiler components complete successfully before the final private-field
probe encounters an incorrect diagnostic expectation.

The private-field probe actually rejects access with CS0122;547 expected CS1061 and records
a failed overall result. That original remains failed.548 reuses the same compiler, actual
reference assemblies and byte-identical probe text and verifies only CS0122 for that one
case. The selected combined proof is18 successful547 components plus1 corrected548 component,
not a claim that547 passed or a reason to rerun the unchanged18. The public surface checks
also find no public backing field, setter or finalizer. Trust remains scoped to ordinary
non-friend C# code, as ADR0073 specifies; abstract external derivation is intentionally allowed.

## Evidence binding and scope

549 binds483 source observations, the435 unchanged experimental Application files and9
additions,12 actual Application/Domain consumer pairs, three exact one-file controls and
both canonical compiler helpers. It checks every emitted probe and original diagnostic,
reference equality for547/548, successful build logs and1787 unchanged product inputs.
Independent550 finds no mandatory correction or false acceptance in this limited scope.
The audit is root-reviewed. No source or binary used for accepted execution was overwritten.

Permanent roots are D:/NeNeCommander/evidence/search-preview-20261203 and
D:/NeNeCommander/outputs/search-preview-20261203. Current partial API source is
preview-image-contract-source-543; composed actual-window source remains
app-cancellation-source-537. No runtime adapter or window has adopted the new lease yet.

Exact commands/arguments/times/exits are in preview-contract-stages-543 through546 and
preview-compiler-stages-547/548. They comprise:

- dotnet build Proof.csproj -c Release -p:EvidenceOutput=D:/NeNeCommander/outputs/search-preview-20261203/preview-image-contract-543 -p:UseSharedCompilation=false -nr:false
- The same543 build for ContractXml.csproj, and Proof.csproj builds for controls544–546 with their own outputs.
- dotnet D:/NeNeCommander/outputs/search-preview-20261203/preview-image-contract-543/bin/Proof/Release/net10.0/PreviewContract.ExternalProof.dll D:/NeNeCommander/evidence/search-preview-20261203/preview-contract-result-543.json
- Corresponding isolated DLL executions for controls544–546.
- Proof.csproj builds and compiler-proof DLL executions for547/548, using the pinned reference pack and exact543 Application/canonical Domain paths recorded in their stages.
- python D:/NeNeCommander/evidence/search-preview-20261203/readback-preview-contract-549.py

No unrelated App/native/ranking/decoder suite, benchmark, product gate, full conformance,
coverage or mutation score runs. The complete IContentPreviewPort, text/read policy,
observation/count/content cross-validation and typed producer mapping remain next. Preserve
same-policy extent checks and failed-result ownership when composing them. Final format/
provider/default decisions, Canvas/physical input/IME and atomic product migration remain
open. ADR0097 stays proposed; all unfinished536 evidence/output and original failures remain.
