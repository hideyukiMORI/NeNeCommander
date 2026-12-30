# Actual host shutdown for the typed drain proposal — December 7, 2026

Issue: #536 lifecycle design review.
Status: six isolated candidate host cases verified; no production replacement or ADR acceptance.

## Invariant and mechanism exercised

The actual candidate CommanderWindow.StopAsync drains pane work before session/settings
cleanup. The actual CommanderApplication.ShutdownAsync then drains startup work and releases
its gateway. The existing WindowShutdownOwner consumes the resulting state; the original
AppWindowCloseAdapter cancels system close requests until the App's queued final close.
A worker defect must withhold that normal close without being published as a new outer
worker defect. Independent cancellation failures retain their existing exception path.

This extends the [App compilation trial](2026-12-07-async-drain-app-proposal.md) and supports
[proposed ADR-0098](../adr/0098-terminal-drain-state-and-run-ownership.md). It adds runtime
evidence for the chosen coherent proposal, not another product implementation.

## Host and controlled substitutions

Source141 copies current App inputs, nine current scripted fixtures and the four normal
candidate layer DLLs/PDBs from124. Actual CommanderWindow source is byte-identical to the
candidate. Actual CommanderApplication differs only in OnLaunched entering the fixture;
ShutdownAsync, Dispose and QueueFinalWindowClose remain unchanged.

Two test-only partial bridges add construction/composition and observation. The extra App
constructor supplies recording observers and captures the exact Task returned by the real
ShutdownAsync before passing it to the real shutdown coordinator. The window bridge starts
held tasks on its existing pane owner. The close owner's private work field is read only
for completion observation in refusal cases; no lifecycle behavior is copied into a model.
Normal production startup and its settings location are never entered.

The fixture owns one real window, moves it offscreen and calls Show(false), without
activation. Two WindowsSystemCloseRequest.Post calls target that exact window handle.
They exercise the real system-close event and adapter; they are not keyboard/mouse input.
Directory/settings/file-operation ports are scripted. A recording observer is a deliberate
substitution, so this is not a claim of survival after production fatal reporting.

## Selected cases

Each case holds pane work, the final settings write and startup work separately. It checks
that settings admission follows pane drain, startup cancellation follows the held settings
write, and the window/gateway remain until each barrier releases. Each case receives two
cancelled system-close events, starts one drain and performs one final settings write.

| Scenario | Facts | Observed terminal behavior |
| --- | ---: | --- |
| normal | 21 | Actual queued final close follows all cleanup; application loop returns and retained process handle reports exit0 |
| cooperative | 21 | Both admitted tasks complete cancelled after cancellation requests; no worker defect; same actual final-close/exit0 outcome |
| pane-defect | 20 | Exact pane error notified once; App returns TaskDefectObserved; completed close owner withholds close |
| startup-defect | 20 | Exact startup error notified once; App returns TaskDefectObserved; completed close owner withholds close |
| pane-cancel-fault | 21 | Exact cancellation cause and container reach the shutdown observer once after all cleanup; no normal close |
| startup-cancel-fault | 21 | Same retained cancellation-cause/container boundary at startup; no normal close |

All six cases pass all124 boolean facts. The four refusal cases record zero closes before
the fixture then closes its own window and exits. Their exit0 is successful fixture
termination, not a claim that normal close was allowed. The two positive cases use the
actual queued final close and return the application loop without fixture Exit.

The gateway assertion observes its App field released after the actual unchanged Dispose
call. It does not claim a new provider effect or independent disposal instrumentation.
App's existing nested-finally precedence between separately failing cleanup stages remains
unchanged. These cases do not establish an all-causes aggregate across every such stage.

## Build and input correspondence

142 evaluates every output path under the owned D directory, then uses the archived same-pin
native-host lock with --locked-mode and an empty package-source configuration. Restore
succeeds in1.790s; native-host build succeeds in36.063s, zero warnings/errors. It is separate
from the earlier normal App project build126.

Binding145 verifies all213 final host inputs and64 handwritten source/PDB checksums. Of the
final mapped copies,207 remain identical; the single App startup substitution is verified
exactly. Four normal layer DLLs match the consumers for each of the six actual executions.
The executed App/executable hashes, all run/result/trace files and observed terminal process
states are checked. The21-file accepted snapshot preserves App DLL/PDB/executable and all
six run/result/trace triples; all source141 and normal dependency copies remain permanent.
All2,024 repository engineering inputs are unchanged.

144's first binder failed before snapshot creation because it compared slash-form and
backslash-form App paths without normalization.145 corrects only that recording comparison.
146 corrects a seconds-only derived duration in145 caused by PowerShell JSON date coercion;
the original143 timestamps retain their fractions. No behavior test was repeated for either
recording correction. These timings are observations, not performance claims.

## Caller inventory and reuse

Source review140 enumerates24 production Stop/Drain/Shutdown name hits and13 control-flow
rows against the bound candidate. This is a manual source inventory, not a semantic analyzer.
The three typed-result discards are cancellation completion or immediate return without a
new dispatch. CommanderSession/SettingsSession Stop methods remain separate cleanup contracts.
The App shutdown method group and pane/lane method groups retain typed delegates. The three
remaining selection Fault reads serve live admission/diagnostics, not post-drain control.

Earlier79 owner/shutdown cases,37 distinct selection consumer successes, one architecture
case and the new record closure probes remain separate evidence with unchanged inputs.
They were not rerun or relabelled as a combined native test run. The normal product API
migration, implementation Issue, accepted ADR and final selected integration evidence remain.
No full gate, CI, mutation, coverage, release or physical keyboard/focus/IME proof is claimed.

## Exact commands and records

Evidence root: D:/NeNeCommander/evidence/search-preview-20261207.
Source: lifetime-native-source-141 under that root.
Output: D:/NeNeCommander/outputs/search-preview-20261207/lifetime-native-142.
Accepted native artifacts: lifetime-native-accepted-145 under the evidence root.

```powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/build-lifetime-native-142.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-native-143.ps1 -Scenario normal
foreach ($scenario in @('cooperative','pane-defect','startup-defect','pane-cancel-fault','startup-cancel-fault')) {
    pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/run-lifetime-native-143.ps1 -Scenario $scenario
}
pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261207/record-lifetime-native-145.ps1
```

All commands succeed in their stated scope. Numbered stages, input lists, per-case receipts,
traces, raw verdicts and146 annotation retain exact arguments, hashes, process identities and
timestamps. All six processes were observed exited; none is pending.

Publication question139 remains unanswered for exact11d3397/body139 only. These later native
records are local and excluded from that fixed approval request. No publication retry or
cleanup rejection occurred. Retain unfinished536 sources, outputs and all original attempts.
