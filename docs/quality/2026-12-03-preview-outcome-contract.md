# Neutral preview outcome contract — December 3, 2026

Issue536/proposed ADR0097. Isolated source574 completes the proposed neutral port and
policy/request/observation/content/read-outcome shapes around the earlier image lease.
The current experimental Application has56Preview files:53public types and3internal
validation responsibilities. All435original537 Application files still match exactly.
Production remains unchanged; composed actual-window App537 has not adopted these types.

## Contract and selected boundary

One IContentPreviewPort.ReadAsync(request, cancellationToken) returns a closed Observed,
Cancelled or Failed outcome. The request contains a validated path and one immutable
policy, with no selection identity, native handle or listing-time identity guarantee.
Numeric factories reject invalid positive limits and leave room for the additional input
probe count. These are structural limits, not final product defaults or allocation promises.

Observation retains the exact immutable policy publicly so later content compatibility
cannot silently substitute another policy. EOF requires0<=payload<=cap and observed=payload.
ByteCap requires payload=cap and observed=cap+1; the extra byte is never interpreted payload.
The factory validates these relationships, not whether a real read actually observed them.

Text encoding, display end and interpretation refusals are closed cases. Input EOF and Full
display remain independent. The fourteen content cases preserve text invalid/binary/unsupported
encoding, incomplete signature, image input limit/invalid/unadmitted/dimension/pixel/chunk
limit/native refusal/mismatch and text/image success. No native HRESULT, GUID, diagnostic
string or resource owner is exposed as session state. Filesystem failures reuse the existing
FileOperationFailureKind. Cancelled construction cannot itself prove cancellation origin;
that still belongs to the owned producer boundaries already investigated in App537.

Observed validates content against its retained policy. Empty EOF requires empty Full UTF8
text. Image success and parser/native interpretation require complete admitted input; image
input limit requires an actual cap observation. Image extent is read from the lease and
rechecked against the same request's dimension/pixel policy. Invalid trusted-producer fact
combinations throw ArgumentException; numeric input factories retain typed rejection.
Null is programmer misuse. These checks never dispose a caller's provisional image.

PreviewImageLease gains only an internal RequireLive check under its existing lock. All
previous public methods retain their original bodies. Image-content creation and Observed
reject a lease already retired at that instant. This is a point-in-time precondition, not
protection against an external alias disposing after validation. The existing exclusive
owner protocol remains required: the adapter retains provisional ownership through
revalidation/cleanup and transfers only on successful task return. Record copies alias the
one lease; already completed consumer copies remain theirs.

## Text/count corrections found by review

Original561 checks display limits and minimum displayed bytes, but accepts12 impossible
text/count/end combinations. The unchanged regression consumer567 reproduces every false
acceptance. Examples include character truncation after consuming all available input,
Full EOF with an unexplained extra byte, odd UTF16 EOF counts, a displayed initial BOM
without the additional source BOM, line truncation winning after the character budget is
already exhausted, and impossible capped tails. Original567 remains failed.

The correction checks EOF exactness, optional/required BOM bytes, the minimum omitted
scalar/separator, the existing character-before-line precedence and capped pending-CR/
incomplete-scalar bounds. It handles the ambiguous UTF16LE-only-BOM capped prefix separately.
The structural upper bound for capped Full text is displayed encoded bytes plus7: this
accounts for the applicable BOM, a withheld CR and up to3incomplete scalar bytes. A displayed
terminal CR needs a later trigger. This is a compatibility contract for the existing strict
text interpretation, not proof of any particular byte stream or native read.

The first correction568 then rejects six valid UTF16 outputs: CR followed by NEL/LS/PS can
flush CR and hit the line limit using one further UTF16 code unit. Original570 reproduces
those six false refusals in16actual decoder cases.571 corrects only that required byte count.
All16cases pass572. The original failure remains.

Canonical CS-013 measurement573 reports cognitive14/11 and nesting4 in the new input
validator.574 separates EOF/capped matching and UTF8 code-unit widths without changing
meaning.575 reuses the exact same measurement executable and reports0findings on57sources
(56Preview files plus the existing failure-kind source for semantic binding). Its14unresolved
invocations remain explicit; this is not whole-repository conformance or complete call binding.

## Accepted units and reuse

| Unit | Selected result and interpretation |
| --- | --- |
| Policy/request/observation554 | Four groups396conditions, including complete small count matrices, Int32 edges and exact retained policy. |
| New structural compiler558 |43external probes against actual554Application: four closed roots, known copies and property-write refusal. |
| Content/read outcome561/568 |Six groups110conditions: reuse561's two unchanged image/port groups19;568reruns the four affected text groups91 with corrected actual-count fixtures. |
| New content compiler566 |51external probes against561Application: four additional roots and23sealed cases, plus8write refusals. All53public type files remain byte-identical in574. |
| Final text facts575 |Exact569test DLL, now consuming574Application:12/12impossible combinations refused;2,565outputs from the unchanged actual537BoundedText accepted. |
| Final text tails575 |Exact572test DLL, now consuming574Application:16/16concrete CR-trigger/max-tail cases accepted;32decoder assertions. |

Final facts/tails are run again because the actual input validator was split. Unchanged
image ownership, policy and external-closure components are reused through source and
consumer correspondence. The earlier image lease's unchanged public methods remain covered
by543; only its added internal liveness precondition is newly exercised here. No all-layer
product suite, native window, benchmark, full CI, coverage or mutation score is rerun.

Seven original omission controls555–557/562–565 compile and fail the intended checks:
probe representability, EOF equality, cap probe, complete image input, same image policy,
displayed minimum bytes and provisional-lease retirement. The minimum-byte guard564 is
historical after the later text correction; final12counterexamples directly exercise that
replacement. The other controls retain evidence for their unchanged local guard/ownership
boundaries under their original fixtures. This is not a full or synthetic mutation score.

## Retained failures and evidence

Original553fails because the proof project omitted its explicit Domain reference;554changes
only that project reference.559is partially prepared/unbuilt after a Python default-encoding
failure.560retains34compiler errors from broken generated character escapes;561repairs those
literals. All are excluded from accepted execution. Original567/570behavior failures and
573complexity findings remain. Audit576's fixed-cp932 log-decoding failure is also retained;
577strictly decodes the actual UTF8/cp932 logs before accepting their results.

577binds4,027source observations,435unchanged original experimental Application files,
21clean build stages and2original failed build stages,94new compiler probes,56consumer
comparisons, final test/metadata binaries and1,787unchanged product inputs. Product diff is0.
The earlier original compiler547failure remains in its own proof; this new94count does not
reinterpret it. The audit is root-reviewed. Independent578identified both text mistakes,
reviewed their corrections and the final575consumer/source relationship, with no additional
mandatory correction in this stated scope.

Roots: D:/NeNeCommander/evidence/search-preview-20261203 and
D:/NeNeCommander/outputs/search-preview-20261203. Current neutral API source:
preview-outcome-source-574. Current composed App source remains app-cancellation-source-537.

Exact commands, arguments, start/end/duration and exits are in the corresponding
preview-observation/preview-outcome/preview-text-facts/preview-text-tail stages553–574 and
preview-outcome-final-stages-575.json. The selected commands are:

- dotnet build Proof.csproj -c Release -p:EvidenceOutput=<per-unit D output> -p:UseSharedCompilation=false -nr:false
- Matching isolated ContractXml.csproj builds for554/561, and Application.csproj-only builds for571/574.
- dotnet <recorded proof DLL> <recorded result path>, with--text-only for568.
- Compiler consumers558/566 with the pinned reference pack and recorded actual Application/Domain DLL paths.
- dotnet <unchanged metrics573 DLL> <source574> <reference pack> <Domain DLL> <metrics575 result>
- dotnet <relocated exact569or572test DLL> <final575 result>, each with574Application and matching runtime/dependency files.
- python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/readback-preview-outcome-577.py

The next unit must map the real reader/decoder producers to this public port and establish
provisional-image retirement/transfer through actual success, refusal, revalidation failure,
cancellation and unexpected exceptions. Existing prototype policies/format constants must
be reconciled with the exact requested policy; a compiled port does not prove arbitrary
structurally valid caps are supported. Keep private native provenance and unexpected fault
identity. Practical formats/defaults/providers, Claude /design Canvas, physical input/IME
and atomic SelectionSession/host migration remain open. ADR0097is still proposed; Issue536
is unfinished. Preserve all unfinished evidence, originals and outputs; no cleanup acceptance.
