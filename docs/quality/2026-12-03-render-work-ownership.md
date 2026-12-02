# Initial-render work ownership — December 3, 2026

Status: product complete through PR608/main7b2e0fa; raw artifacts preserved. Closing-document integration and clean worktree removal remain. Search536/ADR0097 remain separate/proposed.

## Invariant and canonical mechanism

CommanderWindow.RenderAfterAsync and RenderIntentAsync keep the existing CommanderSession
work and pane AsyncWorkOwner. Their initial RenderSession callback is now joined with the
exact already-started coordinator Task before their owned wrapper can complete. The internal
stateless CommanderRenderWork in Presentation uses Task.WhenAll; it creates no second owner,
dispatcher, command path or settings policy. Final snapshot rendering and pointer handling
still execute only after successful work and initial rendering.

The synchronous rendering adapter is invoked inside an async exception boundary without a
dispatcher turn. The joined await retains the current UI context and observes completion
without prematurely throwing one fault. It then rethrows one original exception through
ExceptionDispatchInfo, or the aggregate retaining all original exception objects. With no
fault, cancellation remains cancellation; when fault and cancellation coexist, the fault wins
as in Task.WhenAll. This is not a new rendering-cancellation or fatal-handler recovery policy.
There is no broad exception catch, suppression, dependency change, gate exception or waiver.

## Original reproduction

During search536's isolated real-window composition, source review identified this boundary.
The prior experimental render wrapper did not prove the original CommanderWindow methods.
Separate source331 copies the original main9ba16ec App and four accepted layer binaries.
The actual original window methods remain byte-identical. A public SettingsSession color
choice followed by a throwing existing ColorSchemeChanged subscriber causes the render error.
A test-only partial bridge starts RenderAfterAsync with a held task, or invokes ordinary
ForwardIntent(Refresh) against the held scripted directory provider.

Four original runs331-after-success/after-fault/intent-success/intent-fault all fail. Both
methods release _paneWork and admit final placement/settings persistence before held work
completes. The two dual-failure runs also omit the later work error from the recording defect
observer. The immediate Stop.IsCompleted field happens to remain false while settings work
runs; it is not independent evidence of early final close. The exact established findings
are premature owner release and settings admission, plus omitted work faults.

Original330 fails before any case because the fixture path strings omitted backslashes.
Source331 changes only those fixture paths; the original failure remains. These are real
WinUI host calls with scripted ordinary providers/settings and a nonthrowing recording
defect observer, not actual filesystem operations, production fatal-handler recovery,
physical keyboard/focus/IME or normal production startup.

## Selected proof and original failures

ADR0061 scope is the new Presentation composition and its two App consumers. No provider,
Application, AsyncWorkOwner, settings, input-map, dependency or search behavior changes.
Eighteen focused deterministic cases cover held/completed success, synchronous rendering,
single and multiple/nested faults, cancellation combinations, absent required arguments,
callback completion reentry, real owner Stop/Escape reentry and controlled UI continuations.

- Selected01: initial14 cases pass,0skips; four owner/context cases are then added.
- Static03: scoped whitespace format, conformance112 and security24 pass. The sole complexity
  finding is the unchanged KeyboardHelpPresenter nesting4/3.
- Coverage04:18cases/0skips, changed composition4/4branches. Source04 preserves this version.
- Complete changed-file mutation06 fails8/12=66.6667% against the unchanged90 threshold.
  Four retained survivors modify already-completed waits or their continuation flags.
  The original result is not reclassified or combined into acceptance.
- Review07 removes two unnecessary continuation arguments after the completed join and
  expresses the effectful synchronous render adapter inside the async exception boundary.
  It adds no scheduling/ownership change. Originalsource04/failed06 remain.
- Finalcoverage09/readback10:18cases/0skips,4/4branches,all1,783inputs matched.
- Final Complete one-file mutation12:9/9killed=100% at90 in44.7922seconds;5compile errors
  and3standard block-filter records stay outside the score. No survivor or timeout.
  Normal Presentation consumers are restored and all frozen inputs remain unchanged.
- Static11: scoped whitespace verification, conformance112 and security24 pass; only the
  same existing Help complexity finding remains.
- NormalApp14: locked Release restore/build passes with0warnings/errors. Allfour layer
  consumer DLLs match their normal outputs; Presentation equals the accepted proof binary.

The initial shell-orchestration parser failure00 occurred before any product mutation/build
and remains recorded. Readback05's first exploratory namespace-free TRX expression returned
an empty value; the saved acceptance record uses explicit local-name XPath and all18counts.
No lost or failed observation is turned into success.

## Commands and artifacts

Permanent root: D:/NeNeCommander/evidence/render-work-20261203.
Disposable output root: D:/NeNeCommander/outputs/render-work-20261203.
Worktree: D:/NeNeCommander/worktrees/issue-607-render-work, fix/607-render-work-ownership.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/render-work-20261203/run-selected.ps1 -Attempt 01 -Restore
pwsh -NoProfile -File D:/NeNeCommander/evidence/render-work-20261203/run-static-03.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/render-work-20261203/run-coverage-04.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/render-work-20261203/run-mutation-06.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/render-work-20261203/run-coverage-09.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/render-work-20261203/run-mutation-12.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/render-work-20261203/run-static-11.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/render-work-20261203/run-app-14.ps1
~~~

The original App source/build/run records remain at
D:/NeNeCommander/evidence/search-preview-20261203/original-render-source-330 and331,
app-selection-inputs/stages330/331 and app-probe result/stages331-*. The preceding search
evidence and unfinished worktree are retained; no cleanup applies to536.

## Review, publication and limits

Root directly reviews the two consumer deltas, exact-task join, synchronous adapter,
exception identity, fault/cancellation precedence and reentrant owner/context proof.
No independent review verdict is claimed. There is no new trust boundary or destructive
policy, so full/deep/CodeQL or unrelated all-layer tests are not requested. The relevant
unchanged AsyncWorkOwner604 proof remains reusable.

The first detailed Issue creation request is automatically rejected for missing payload/
destination authorization evidence. The existing same-session standing authorization is
then rechecked and the existing public/admin destination verified. A reduced same-tool
request passes review but receives connector API403. The existing authenticated CLI creates
Issue607 with the same bounded public findings. render-publication-check332 and prepared
Issue body332 in search-preview evidence retain this sequence; no unresolved approval hold
or bypass is claimed.

Local normal-hook save, draft PR/review-ready/squash integration and completed-work retention/cleanup remain pending.
Other synchronous Stop-adapter failures, stale supplied snapshot painting, search migration,
numerical/native resource limits, design/input/IME and release proof remain separate.

## 07:12 JST actual App acceptance and final binding

Native source16 copies331's201files:198 stay byte-identical. Only the App project references,
the actual corrected CommanderWindow and the harness scope sentence/trailing newline change.
Four immutable normal layer DLLs are added; the test logic reconstructs exactly. Native App16
builds with0warnings/errors. Runs17-after-success/after-fault/intent-success/intent-fault pass
all4cases/44conditions on the two actual methods. Each records held ownership, deferred
defect delivery and settings admission, eventual owner drain and one final placement save.
Single failures retain their original object; dual failures retain both exact errors.

Readback20 binds all1,783current inputs,607native input observations,198unchanged original
files, actual main/final window bytes,9/9final mutation records and16normal/current native
layer comparisons. Supplemental21 binds8original layer consumer comparisons and the exact
accepted mutation/normal/App Presentation hash. Both original331 and corrected17result sets
remain. No owned task executable is running. Default-sandbox process inventory18 was denied;
no absence was inferred until the elevated bounded readback. Readback19's Count-property
failure is retained;20 fixes only collection counting and reruns no product test.

~~~powershell
pwsh -NoProfile -File D:/NeNeCommander/evidence/render-work-20261203/prepare-native-16.ps1
pwsh -NoProfile -File D:/NeNeCommander/evidence/render-work-20261203/build-native.ps1 -Attempt 16 -Source native-render-source-16
pwsh -NoProfile -File D:/NeNeCommander/evidence/render-work-20261203/run-native.ps1 -BuildAttempt 16 -Attempt 17-after-success
pwsh -NoProfile -File D:/NeNeCommander/evidence/render-work-20261203/run-native.ps1 -BuildAttempt 16 -Attempt 17-after-fault
pwsh -NoProfile -File D:/NeNeCommander/evidence/render-work-20261203/run-native.ps1 -BuildAttempt 16 -Attempt 17-intent-success
pwsh -NoProfile -File D:/NeNeCommander/evidence/render-work-20261203/run-native.ps1 -BuildAttempt 16 -Attempt 17-intent-fault
pwsh -NoProfile -File D:/NeNeCommander/evidence/render-work-20261203/readback-20.ps1
~~~

Root's final direct review finds no additional required correction in this bounded change.
Selected technical acceptance is complete, with all native/recording-observer and external
environment limits retained above. Successful current proof is reusable through unchanged
documentation/commit/push/merge. No full/deep/CodeQL/new Preview or search acceptance follows.

## 07:16 JST final save-input reconciliation

Actual App whitespace verification22 passes. Before local save, one extra final CRLF in
CommanderRenderWork is removed: final-inputs23 binds1,782exact inputs plus this one exact
trailing-CRLF-only change to preserved source09. All preceding bytes and C# tokens are
identical. The accepted normal/native binaries and18/4case evidence remain reused under
ADR0061; no behavior test is repeated for this whitespace-only correction. The historical
all1,783exact readback20 describes the pre-save input, not a false current byte-equality claim.

## 07:19 JST requested stop — resume only on hide instruction

hide requests stopping and writing the daily report/handoff. No further implementation,
Ready transition, merge, release or cleanup proceeds. Selected technical proof remains
accepted at d773d5c2f8535d1f48d84cf2d8b9990b79be7cd7, published as Draft
[PR608](https://github.com/hideyukiMORI/NeNeCommander/pull/608). The last read confirms
head d773d5c, base/main9ba16ec,10changed files, mergeable/CLEAN and no automatic checks.
Ready/merge has not occurred; Issue607 stays open. Closing documents are saved locally
after this product commit; they are not represented as a new published PR revision.

The final proof is18cases/0skips,4/4changed branches,9/9Complete mutation at90,
normal/native App clean builds and4native cases/44conditions. Final-inputs23 binds1,782exact
inputs plus the one final-CRLF-only difference to preserved09; tests remain reused.
All original failures, normal consumers, raw source/build/test/native records and unrelated
unfinished work remain. No runner is pending; there is no rejected cleanup request.

On explicit resume, first inspect actual PR608/main/head and both worktrees. Review the
published code with these local closing documents, publish the records if appropriate, then
complete ordinary Ready/squash integration using unchanged evidence only when inputs match.
Retain raw output and ignored build artifacts before safe completed607cleanup. Import the
accepted main into unfinished536 and reconcile the exact render adapter/two consumer changes
with its isolated App prototype. Then continue536's documented view/input/design/native/
numeric prerequisites. The stop request overrides every earlier "continue until Stop" line.

Keep D:/NeNeCommander/worktrees/issue-607-render-work and
D:/NeNeCommander/outputs/render-work-20261203 because607is not integrated or cleaned;
keep all permanent evidence and the separate unfinished536worktree/output. No user cleanup
command is due. No new Preview or product search acceptance is claimed.
## Resumed milestone work — December 3, 2026

hide explicitly resumes development until stopped while away for the day. This supersedes
only the earlier 07:19 pause; the same-repository standing publication authorization and
all verification/input-isolation requirements remain. Design consultation must invoke
Claude's /design skill using Canvas, rather than treating access-management output as advice.

Resume-preflight29 confirms all 1,783 final-inputs23 hashes and eight normal/App consumer
hash comparisons unchanged. No product build/test/CI is repeated for this resumption.
PR608 is still Draft at d773d5c against main9ba16ec; local97cf010 adds only four closing
documents. Root reviews source and evidence, with an additional independent read-only
review pending. Normal save/publication, Ready/squash integration, raw retention and safe
607 cleanup follow only after final acceptance. Search536 stays unfinished and separate.
## Resumed source and evidence review

Direct review30 finds no additional required correction in the exact-task join, synchronous
rendering, complete fault observation, cancellation precedence, captured UI context or the
actual two App consumers. The source/test/tool inputs remain unchanged from final-inputs23.
PR608 readback is Draft/d773d5c against main9ba16ec, with no submitted reviews or inline
threads. An additional read-only review was requested; no verdict is claimed before receipt.
No product verification was repeated. Current search closing head is ad6ed2f; earlier
56e40f9 references describe the pre-closing-document state only.

## Independent final review and review readiness

Independent read-only review32 finds no required correction and accepts the selected proof
for ordinary integration. It checks the exact synchronous rendering/task join, exception
identity/aggregation, cancellation precedence, UI context, reentrant Stop/Escape and both
App consumers. It reads the actual mutation records (9 killed, 5 compile errors, 3 standard
block-filter records) and original331 versus corrected17 native outcomes. No test or source
was changed by this review. All physical-input, actual-effect, fatal-recovery, release and
search536 limits remain. Root and independent review both support normal Ready/squash;
actual merge/cleanup are reported only after their observed completion.

## Integrated product and preserved raw artifacts

PR608 is squash-integrated as main7b2e0fae3009317245873fa704f896c3be0b96ca.
Integration34 verifies exact tree equality to accepted6256811 and clean local main.
Issue607 is complete. Same-repository continuing publication authorization remains active;
there is no unresolved publication or cleanup rejection. No successful product proof was rerun.

Retention35 preserves all8,112files/2,532,474,357bytes through14checked same-volume directory
renames under D:/NeNeCommander/evidence/render-work-20261203/completed-raw-35. The original
output root is absent. All13ignored directories were retained; no untracked work, links or
active task process remained. raw-relocation35 maps original logged paths to permanent paths.
Keep source04/source09, native16, original331 evidence, all failures and the accepted branch.

The607worktree is now docs/607-completion for closing records only. After this document PR
is integrated, verify exact final tree equality, clean/untracked/ignored/link/live-reference
state, then remove only D:/NeNeCommander/worktrees/issue-607-render-work. Record confirmed
absence in completion-cleanup38.json outside that target. Branches/commits stay.

Search536 remains unfinished at ad6ed2f. Import the accepted main and reconcile the exact
CommanderRenderWork/two App consumers with source318 before any new composition claim.
Its own source/output and the original330/331 evidence remain untouched. Search/default/
ADR0097, physical input/IME, fatal-handler recovery and release limits remain as stated.
