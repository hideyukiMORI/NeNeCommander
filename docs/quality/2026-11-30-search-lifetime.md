# Search lifetime investigation — November 30, 2026

Issue: [#536](https://github.com/hideyukiMORI/NeNeCommander/issues/536).
Status: synthetic serialized-event design model, not product implementation.

## Experiment and original result

Immutable helper source18 and run19 are retained under
D:/NeNeCommander/evidence/search-design-20261130. The pinned-SDK, BCL-only helper
restores against an empty source list and builds with zero warnings/errors.
Execution exits 0: 248,832 length-five traces over twelve serialized event kinds,
1,244,160 transitions, seven named scenarios and 16,781,856 assertion evaluations.
The count describes checks of this model, not independent product tests or a proof
of every possible event sequence. Sources and build inputs match prepared18 hashes.

The events cover query A/B, pane/source/candidate replacement, close, successful or
expected-failure completion, observation, selection submission, permanent stop and
unexpected worker failure. Opening the initial scope precedes each trace; final
stop/completion/observation drains it. Cancellation completion, A/B/A, duplicate
callbacks, close/reopen, a 10,000-replacement flood, and cancellation-callback reentry
at Stop have separate named cases. Trace depth is five; the flood is one long trace,
not exhaustive arbitrary-depth or real concurrent scheduling proof.

Four deliberate negative controls are detected: query-text equality substituted for
exact request identity; replacement starting before the previous worker is observed;
duplicate submission left open; cancellation disposal moved before observation.
These targeted controls are not a mutation score or acceptance gate.

## Invariant demonstrated in the model

One active worker is retained until its actual completion is observed and its token
is disposed. Replacements retire publication immediately, request cancellation at
most once and replace a single latest pending request. A worker that ignores
cancellation remains owned; it does not cause one extra worker per keystroke.
Only after observation/disposal does the latest pending request start. The model
retains at most two request/snapshot owners: the active old generation and the latest
current generation. At most one live fake payload exists. Request identity, exact
scope and exact candidate govern publication/submission; identical query or candidate
labels do not confer identity. Acceptance closes the scope before the synthetic
intent count increments, preventing repeated submission.

Stop closes admission before its cancellation callback can reenter, removes pending
and visible results, and shares one drain task across repeated calls. Merely marking
the worker task complete does not complete drain: observation and disposal must run.
Expected stale read failure cannot replace current visible state. An unexpected
worker defect remains observed after retirement and permanently closes this owner.

## Limits and integration consequences

The model's entry points execute serially, and its explicit Observe call stands for
a scheduled owner callback. TaskCompletionSource and CancellationTokenSource are
real BCL objects, but there is no dispatcher, competing thread, lock-contention,
provider, stream, image decoder, real preview, native control or actual action.
Cancellation/cleanup callbacks that throw, fault-observer completion, arbitrary
callback reentrancy and failure during resource disposal are not covered. The model
catches its controlled defect type only; it is not a production exception policy.

Bounds count Scope references reachable from this owner after each event, not event-intermediate or external references, bytes or GC retention. A
candidate snapshot is represented by one candidate token. External callbacks can
still retain old request/result objects; no bound on those external references,
whole-list memory or decoded pixels is claimed. The trace driver also retains an external prior result; that reference is deliberately outside the owner count. Finish forcibly supplies completion/observation, so it proves a drain postcondition rather than autonomous callback delivery or eventual completion. Traces include no-op events. Actual pane/source-to-scope mapping, whole-set membership and dispatch remain unimplemented. A blocked provider can postpone the
latest request and final drain indefinitely. Cancellation is not an OS timeout.

Current CommandPaletteSession already provides exact expected-state/catalog/context
admission and close-before-dispatch; retain that canonical validation. Current
CommandPaletteView handles its small query synchronously as presentation filtering.
AsyncWorkOwner rejects overlapping ordinary work and admits only one Escape interrupt.
Putting each search keystroke through its ordinary TryStartIntent would discard
queries; bypassing that owner with unobserved tasks would violate ARC-010. The model
is not authorization to add a second host task owner or broaden ordinary command
admission. The ADR must choose a single integrated lifetime and shutdown contract,
then prove its actual UI/cancellation/fault-observer behavior before enabling search.

Ranking and lifetime are still separate experiments. No bound on total ranking work,
sorting, retained top results, preview reads or end-to-end response time has been
accepted. Shared #533/#534 preview ownership and provider policies remain pending.

## Exact command and retained artifacts

`pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261130/run-lifetime-19.ps1`

lifetime-stages19 records expanded restore/build/dotnet arguments, timestamps and
exits (10:26:51–10:26:56 JST). lifetime-result19.jsonl and stderr retain the original
result. lifetime-prepared18.json records all four source/config hashes; generated
output stays in D:/NeNeCommander/outputs/search-design-20261130/lifetime-18.
No product build/test/coverage/mutation/CI, provider/content/Clipboard access, input
injection, remote publication or cleanup ran. Successful ranking evidence is reused.

Read-only discovery also encountered a misspelled working directory, unsupported
Windows wildcard paths and an incorrect observation filename. Correct paths were
found from directory/file inventories and reopened; no write ran in the failed
locations. These discovery errors do not invalidate helper19 or alter product files.

Independent read-only review21 found no required code correction within this model's
scope. Its limitations are incorporated above. It separately notes that the current
AsyncWorkOwner also owns an Escape interrupt and actual completion/defect observers;
this one-active-worker model does not establish equivalent behavior or justify replacing
that production owner. Query/Close reentry, callback/disposal exceptions and worker
construction failure remain unproved. Review21 reran no helper or product tests.