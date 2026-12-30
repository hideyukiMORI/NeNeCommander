# Query status captions — December 7, 2026

Status: the selected eleven-case preparation unit is accepted locally for Issue536.
DraftPR613, normal window/input activation, ADR0097/design and final shared-contract/security
adoption remain unfinished. This changes no ranking policy or final visual specification.

## Invariant and canonical path

The existing CommanderSelectionHost.Observe supplies inactive, waiting, worker-failed or
exact-current ready observations. SelectionQueryPresenter converts only that observation
into localized text. Only SelectionResultStatus.Complete may report a match count; a refused
whole query with an empty candidate collection must not be described as zero matches.

One internal stateless presenter and nine keys in each shipped catalog distinguish waiting,
worker failure, completed empty/nonempty results and all five whole-query limits: work,
source count, label length, total text and query length. Inactive queries resolve no resource.
The result contains only text, no candidate authority, exception, file content or owner.
SelectionSession, ranking, command admission, preview/lifetime and actual App callbacks remain
unchanged. No view or normal key binding uses this preparatory presenter yet.

## Selected proof and limits

Eleven cases pass with zero skips. Three locale cases use the actual host and ranker to
observe initial waiting, two matches, one match, zero matches, the existing long-query refusal
and terminal absence. Every query transition observes waiting before completion, keeps the
original rendered string unchanged and performs no content read or launch. The 129-character
fixture exercises the existing proposal; it neither adopts a new limit nor measures latency.

Three further locale cases publish each of the five canonical refusal outcomes through the
real CommanderSelectionCommands boundary and inspect the actual host observation. All have
zero candidates but preserve distinct translated reasons instead of a no-match or worker-fault
message. These are injected completed outcomes, not new measurements of five ranking limits.
Three cases distinguish waiting/failure text from empty completion. Two cases verify inactive
lookup suppression and immutable prior text across a language change. Worker failure here is
a typed observation fixture; the prior worker-lifetime proof retains its original scope.

Both the owning test build and the actual App resource build pass with zero warnings/errors.
Resource49 verifies nine added keys in each of three catalogs, no duplicate or empty values,
every previous value unchanged and one matching count placeholder per locale. The normal
App resource index is retained; this does not claim an actual localized window or UIA result.

Record53 binds all2017current inputs, exactly three changed resource files and two new C#
files relative to41, and seven identical normal producer/consumer DLL pairs. It retains all
five changed/new source files, five normal DLLs, the App resource index and original TRX in
`D:/NeNeCommander/evidence/search-preview-20261207/query-accepted-source-53`.

The existing unmodified canonical CS-013 engine measures202Presentation/App Preview sources
with0findings and4unresolved invocation observations. Record51 binds engine source hashes,
five actual normal metadata references and metric source hashes. This is the recorded subset,
not a whole-repository gate or resolution of those four observations.

Unchanged callback, ranking, native read/parser, renderer and other caption source guarantees
are reused within their original recorded consumers. The new assemblies do not imply new
native execution or old/new binary identity. No unrelated behavior suite, mutation, coverage,
independent review, full/deep CI or release proof is added for this pure projection unit.

## Exact commands, timing and original attempts

Permanent evidence is `D:/NeNeCommander/evidence/search-preview-20261207`; normal output
remains `D:/NeNeCommander/outputs/search-preview-20261207/product-renderer-05`.
Plan47 selects the scope before execution. Each numbered commands/inputs/stages file retains
the exact expanded arguments, environment, start/end time, duration, exit and raw logs.

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-query-48.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-query-50.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-query-52.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-query-static-51.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/record-query-53.ps1
```

48passes targeted product/test format, then build rejects IDE0046 in the new conditional.
Its source/log are retained; a flat switch fixes that mandatory style without suppressions.
50passes product format, then test compilation rejects assigning the void Assert.IsNotNull
return. Its original test/log are retained; Assert.IsInstanceOfType provides the required
validated value. Neither attempt reached behavior execution. Successful unchanged formatting
is reused rather than repeated for the other file's correction.

52passes changed-test format, owning build, eleven tests and App build; their process times
are5.69/12.10/4.88/50.73seconds. The test runner reports1.969seconds for its eleven cases.
These are engineering execution durations, not product responsiveness measurements. Static51
and binding53pass after the final normal build. No successful behavior test is repeated.

Normal-hook save and publication to the existing Draft follow. Actual window/view composition,
Canvas consultation, isolated physical keyboard/focus/IME and final adoption remain separate.
All unfinished search sources, outputs and original trials remain retained; cleanup is not due.
