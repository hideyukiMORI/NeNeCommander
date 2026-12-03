# Search and shared preview handoff — December 3, 2026

Status: active at23:30JST under hide's continue-until-Stop instruction. No Stop has arrived.
Issue536/533/534remain open; ADR0097is proposed. Do not infer production or design acceptance.

## Current location and evidence

- Worktree: D:/NeNeCommander/worktrees/issue-536-search-design; branch docs/536-search-design.
- Main remains8f1c0f5. Draft PR613 publishes foundation/ranking/preview throughc022166; readback780 confirms the exact head/base/Draft. Shared Presentation lane migration is now in progress.
- Current composed experimental App: D:/NeNeCommander/evidence/search-preview-20261203/app-marshalling-source-692.
- Current isolated API/native port: preview-marshalling-source-690 (two generated-buffer call changes from659, adopted exactly by App692) under that same evidence root.
- Generated artifacts and synthetic fixtures: D:/NeNeCommander/outputs/search-preview-20261203.
- All earlier sources, original failures, December2/November30dependencies and unfinished work stay retained.
- The chronological record is [today's report](../reports/2026-12-03-search-design-daily-report.md), with linked per-unit quality records. This handoff contains current state only.

## What is established

The613 descriptions below are historical evidence. Current692 retains690 and the selected
limits as described at the end of this section; no old-only policy claim applies to669.

[App613](../quality/2026-12-03-preview-port-window.md) calls one IContentPreviewPort with
the exact typed selection and policy.599's493Application+17native/check files are exact.
Old PixelLease/PreviewReadState are absent. One PreviewImageLease transfers from the port
to ContentDriver to existing Payload; the same renderer/lane owns preparation and retirement.
View snapshots carry immutable text/read counts/image extent/closed refusals and no lease.

Fourteen actual hidden/offscreen window processes pass48cases/211conditions. Twelve610
processes remain reusable through exact relevant source/test correspondence;613onlyadds two
diagnostic fields/two injection bridges/a new selector and case. Two one-line ownership
omissions fail combined ownership assertions, without separately logged leaked pixel bytes.
Original609compile-reference failures remain. Audit617binds4726source observations,
four clean builds/48DLL consumer pairs and0owned App workers. Independent618finds no mandatory
correction in610/613and the14successful results;615/audit617are root-reviewed.

[Target599](../quality/2026-12-03-preview-target-classification.md) distinguishes syntactic
provider roots from actual directories/excluded path shapes, using the existing held-chain
boundary only. Its25cases/71conditions,16external compiler probes and three controls remain.
Root proves no OS availability; ExcludedPath does not assert a symbolic-link tag or identify
the terminal/ancestor. Remote non-root providers retain canonical ProviderUnavailable.
Actual directory candidates now pass through the port for fresh admission, with0payload reads.

Prior [native mapping](../quality/2026-12-03-preview-native-port.md),
[public contract](../quality/2026-12-03-preview-outcome-contract.md) and
[cancellation](../quality/2026-12-03-search-cancellation-origin.md) evidence remains reusable
only for unchanged relevant inputs. Neutral receipts no longer expose native identity;
earlier537private receipt correlation is separate, not repeated by count/text tests.
RetainedPixels is a momentary friend-only RequireLive observation, not a live/native bound.
Older timing/allocation measurements do not describe this changed composition.

[Port624](../quality/2026-12-03-preview-rgb-png.md) adds RGB8 with exact native channel width,
backward in-place expansion and alpha255;40cases/167conditions and68actual native acquisitions/
releases pass. Two compiling direction/alpha controls fail; original623refusal remains.
627binds2064source observations/16DLL pairs/493unchanged API/946unchangedApp613/1787productinputs.
Independent628finds no mandatory correction. App613still uses599native code. Neither general
PNG nor native-format-branch/mid-loop-cancellation/performance acceptance is implied.

[Port635](../quality/2026-12-03-preview-png-metadata.md) adds six small known metadata chunks,
standard sRGB numeric color values and positive square-pixel pHYs only.111cases/394conditions,
119native acquisitions/releases and three corruption controls establish this profile.
Original fixture-case collision and superseded gamma0classification remain.639binds4135source
observations/32DLL pairs; independent640finds no mandatory correction. App613is still unchanged.

[Port649](../quality/2026-12-03-preview-png-input-batching.md) batches the compressed prefix
but singly supplies the final four bytes and throws on input exhaustion.280old/newcases and
119native acquisitions/releases match; two controls falsely accept tail/cut, caught by tests.
Four direct probes log actual read sizes. Same-harness fullHD warm1438.64→275.83ms; pixel-cap
109.40→94.63ms.654binds4653source observations/32DLL pairs/13measurement processes65reads;
independent655finds no mandatory stream correction. Runtime-sensitive contract remains.

[Port659](../quality/2026-12-03-preview-png-crc.md) checks cancellation every4096CRC positions
and replaces eight bit iterations with two nibble lookups.21CRCcases/49conditions and unchanged
280fullcases/742conditions/119native retirements pass. Original failure and two compiling
controls remain. Same-harness noisyfullHD275.83→94.78ms; pixel-cap94.63→91.34ms.664binds3102
source observations/24DLL pairs/nine processes45reads and unchanged API/App/product inputs.
Independent review finds no mandatory657–659correction; no wall-clock/memory bound follows.

[Shared-default proof666](../quality/2026-12-03-preview-shared-defaults.md) keeps659functional
code exact and passes16text fixtures/20processes/100reads/1100conditions. Late-invalid tails,
byte-cap splits and scalar/line display limits pass.667binds517inputs/fourDLLpairs and unchanged
App/product inputs. Candidate34.46–97.20ms/16.29–16.42MiBallocated is a measured cost, no bound.
Experimental policy is now selected; App613has not yet adopted it.

[App669](../quality/2026-12-03-preview-default-window.md) now adopts511exact659files and selected
limits. Two actual-window processes pass23cases/186conditions:20inputs plus Stop, large-image
stale rejection and prepared-render drain.671binds949inputs/12DLLpairs/0workers;672recomputes
6image/8text oracles, independent673finds no mandatory correction. Original670audit-list
omission/metadata explanation correction remains. Product1787inputs unchanged. Single managed
paint fullHD273.62ms and pixel-boundary195.04ms are observations, not general bounds.

[App679](../quality/2026-12-03-preview-render-storage.md) converts the private renderer copy
in place, with exact alpha0/255 paths; original RGBA remains unchanged across65536component/
alpha pairs per channel. Same-harness large-image timing/allocation improves, with explicit
small-sample limits.681binds4749source observations/60DLLpairs/15processes593conditions and
0workers.680onlysplits conversion from proof hash: that diagnostic hash must be omitted in
production. CurrentApp679; old669statements are historical, not the latest composition.

[Native marshalling692](../quality/2026-12-03-preview-native-marshalling.md) replaces the two
authored unsafe/fixed buffer calls with source-generated array marshalling, preserving the
same native ABI and explicit owner.690/691/692pass52selected case completions/243conditions;
693binds1,985source observations/20DLLpairs/0workers and unchanged product inputs. Generated
stubs forward existing sizes without adding arbitrary-length validation. Independent694finds
no mandatory correction. CurrentApp692/port690 supersedes679/659only at those two native files;
final product placement/conformance, Canvas/input and ADR acceptance remain pending.

[Application704](../quality/2026-12-03-selection-model-preparation.md) is isolated compiler/model
preparation, separate from current fullApp692. Audit715 matches787current/511original inputs,
950unchangedApp692/1787product inputs and9DLLconsumer pairs, with0workers. Selected237MSTest,
21compatibility cases/98conditions,30external compiler probes and714preview-model boundaries
pass. Seven CS-013 findings and91unresolved invocation observations remain; final custom
conformance/source/test/threat/graph migration is still pending. Original failures remain.

## Next work and unresolved decisions

1. Use readback620's current533/534/536requirements (all open,0comments).534asks explicit
   supported formats, sizing/information, invalid/large/failure/cancellation/resource behavior;
   it specifies no mandatory JPEG/PNG/etc list and permits no unsolicited external fetch.
2. Foundation/ranking are saved/published through5b3ad38. The actual Infrastructure preview
   adapter has93current owning cases/0skips and clean build:58unchanged770successes plus35in772.
   773finds0CS-013issues in212sources/21unresolved observations;774binds1940inputs, unchanged
   product DLLs and threeconsumer pairs. See the
   [product-preview record](../quality/2026-12-03-preview-product-migration.md).
   This unit is saved/published asc022166. Continue shared Presentation lane/host and App rendering.
   No search entry is active. Preserve one SelectionSession, one final Commander dispatch,
   resource ownership and both-lane drain; reuse existing affected proof wherever valid.
3. Claude /design Canvas consultation remains pending the already-asked destination.
   Read [access record](../quality/2026-12-03-search-design-access.md) and
   [prepared brief](../design/2026-12-03-search-picker-canvas-brief.md).
   An unrelated browser inspection was automatically rejected; do not retry it through
   another mechanism or ask the same pending question again. CLI/design was not Canvas.
4. Physical keyboard/focus/IME requires an isolated desktop/session/VM; no shared input
   injection. Final scrolling/scaling/accessibility/localization and approved design remain.
5. Final source/test/threat/conformance migration and the impact-required canonical gate
   precede production/ADR acceptance. None is implied by these isolated proofs.

## Continuation and retention

Continue until hide explicitly stops; periodic completed-unit records/save/context maintenance
are requested. Standing normal publication/integration authorization is in DEVELOPMENT_WORKFLOW.
No current cleanup approval hold exists. All536work is unfinished, so preserve every worktree,
source, output, unique failure and fixture/link. Completed task cleanup requires the full
path/retention/integration/active-reference checks first; no cleanup is attempted here.
Use one current agent for implementation and read-only independent review when necessary.

Root test review strengthens one cancellation/Stop MSTest in717: observe the real scripted
launcher and use a fresh pending action for each branch. One selected case passes;718binds
only that changed input out of787 and nine unchanged consumer pairs.236unchanged709cases plus
this717case support237current cases. Original709/715remain retained with their historical
source scope;713/711/714production evidence stays exact and reusable.

Independent read-only review720 verifies the current/original source and consumer bindings,
713 adaptations and717 test-strength correction, with no additional mandatory correction.
All seven CS-013 findings and91unresolved observations remain explicit. No build/test reruns
occur for review. Normal document save precedes the next context/ownership preparation.

## Current execution instruction — 21:04 JST

hide explicitly directs that already-established guarantees must not be proved again without
a changed input or contract that invalidates them. Explain that lost guarantee before any
additional verification; otherwise reuse the accepted result. Do not add tests or independent
reviews when existing affected proof is sufficient. Consolidate implementation, verification
and records into coherent units, prioritizing product integration over fragmented experiments.
This applies to the continuing536work and preserves existing quality thresholds. Publication
starts no product tests.

## 23:13 JST product preview adapter unit

The real Infrastructure.Windows Preview concern now contains bounded held reads, strict text/
PNG/generated native decoding and explicit resource/fault retirement.93current owning cases/
0skips combine58unchanged770successes with35successful772cases.770's17failures were final test
queries on already-disposed COM wrappers; originals remain. Product sources/DLLs are unchanged
between those runs.773finds0CS-013issues in212sources/21unresolved observations;774binds1940inputs
and threeconsumer pairs. See [quality](../quality/2026-12-03-preview-product-migration.md) for
commands, scope, failures and the resolved formatter rollback rejection. Save/publish to Draft613;
no App activation/main/ADR/design/input acceptance. Continue shared lane/host composition using
existing guarantees. No additional review or broad test.

At23:30JST, c022166 is confirmed in Draft613; normal hooks pass and no tests repeat for
publication.779retains53misplaced tool files under the project evidence root without deletion.
Seven new Presentation/Selection lane sources are now being migrated in the actual worktree;
they are not yet built/tested/accepted. The existing AsyncWorkOwner retains pump lifetime;
Application.SelectionSession remains the sole selection authority. Next migrate the real
publication/preview driver and host, then owning controlled cases for changed boundaries.

## December4stop

The shared lane/host unit completes selected local proof in794/795/796. hide requests stopping
at00:04JST; no next implementation unit starts. Resume from the
[current December4record](2026-12-04-search-design-handoff.md) only on instruction; all historical attempts remain.
