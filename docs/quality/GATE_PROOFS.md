# Gate Proof Registry

Status: normative

| Gate | Positive proof | Negative proof | Current stage |
|---|---|---|---|
| required policy files | repository foundation passes | missing required document is rejected | active |
| coverage integrity and gap visibility (QLT-008, ADR-0101) | valid raw reports at any percentage retain exact counts, gaps and review-required status; canonical collection/proof/artifact paths are connected | failed tests, missing/current/stale reports, malformed/duplicate/inconsistent measurements and disconnected evidence paths fail | active |
| guarded Git lifecycle (GIT-001–004, ADR-0100) | exact Issue/head/title and reviewed evidence allow a read-only plan and one confirmed squash | malformed metadata, incomplete/refused checks/reviews, final-read races and ambiguous completion refuse or preserve the observed result without another write | active |
| impact-scoped validation | manual-only full workflow, dependency-path filtering and lightweight hook/bootstrap are accepted | automatic full triggers, full pre-commit, skipped full job, lightweight default and document CI are rejected | active |
| explicit deep-review cadence | manual-only security workflow is accepted | schedule and pull-request deep-review triggers are rejected | active |
| proof fixture materialization | current-tree inspection inputs, including an untracked-style source, are copied | nested generated output and reparse-point content are not traversed or copied | active |
| unique normative rule IDs | all declarations are unique and active | duplicate rule declaration is rejected | active |
| protected build settings | root settings match pinned values | warnings-as-errors removal is rejected | active |
| restore/build configuration coherence | locked restore evaluates `Configuration=Release` | default-configuration restore is rejected | active |
| suppression prohibition | clean source is accepted | pragma suppression is rejected | active |
| production stage interlock | foundation contains no `src` implementation | production source during foundation is rejected | active |
| platform API boundary | `System.IO` inside Windows infrastructure and its integration tests is accepted | `System.IO` in any other test or production project is rejected | active |
| environment boundary | direct location access in `WindowsLocalSettingsLocation` is accepted | direct `Environment` access in any other production or test file is rejected | active |
| CS-010 ambient access boundary | the exact named `StopwatchClock` adapter, settings-location API concern, and exact `WindowsIdentifierSource` direct identifier call pass | ambient aliases, static imports, `TimeProvider.System`, environment clocks, `Guid` aliases/static imports, identifier generation outside the exact owner, and every `Stopwatch` type reference outside its adapter are rejected by separate source-form fixtures | active |
| color scheme dictionary parity | every dictionary in the closed catalog has the identical color and brush key set | a renamed key in one scheme dictionary, and a color declared in `DesignTokens.xaml`, are rejected | active |
| presentation semantic resource keys | every colour resource key a presentation record names exists in the scheme dictionaries | a presentation record that names an undeclared brush is rejected | active |
| App literal localization keys (CS-023, #448) | direct simple `GetString("Key")` literals exist in every shipped localization catalog | absent catalogs, an unknown literal, wrong key case, and a missing English translation are rejected by `-Rule CS-023` | active |
| project graph | manifest parses and has unique projects | undeclared/missing reference is rejected | active |
| dependency allowlist | declared packages match the manifest | unlisted/versioned project package is rejected | active |
| C# restricted subset | compliant syntax is accepted | forbidden struct, enum, async blocking, and ambient API fixtures are rejected | active |
| XAML design tokens | semantic-resource markup is accepted | hard-coded color or layout token is rejected | active |
| workflow supply chain | allowlisted actions use immutable SHAs | mutable action tag is rejected | active |
| secret detection | repository patterns are clean | synthetic token is rejected | active |
| script safety | approved PowerShell subset passes | dynamic execution is rejected | active |
| NuGet audit | all transitive advisories at low severity fail | disabled audit is rejected | active |
| workflow privilege | least-privilege PR flow passes | `pull_request_target` is rejected | active |
| mutation strength | complete mutation config and protected thresholds pass | threshold reduction is rejected | active |
| external record-case closure (CS-002/004/008, ADR-0073) | actual public roots reject concrete external ordinary/copy/override derivation while abstract controls and known-case copies compile; valid fixtures preserve copy/equality/payload and friend scope; rejected recompilation removes its stale binary | private-constructor-only, public-abstract and protected-abstract reopened fixtures are detected by the same checker; unrelated compiler errors are refused as proof; disconnecting the canonical call is rejected | active |

The foundation/conformance fixtures in `eng/prove-gates.ps1` are created only under an OS-owned temporary directory, materializes the current working tree through the shared generated-directory pruner, runs the real conformance script against each fixture, asserts the expected exit codes, and removes only the resolved test-owned directory. The materialization proof does not consult Git, so modified and untracked inspection inputs remain in scope.

This registry states which proofs exist. It does not request every fixture for every
task: ADR-0061/0099 select the changed check's existing bounded proof, or the full
entry only when the wider impact requires it. Unchanged policy prose uses text/link/
diff review and the ordinary Commit checks; executable checker changes select their own positive/negative proof.

The compiler-based closure fixtures are generated by `eng/verify-record-closure.ps1`
under the existing ignored `artifacts/record-closure/` boundary. The full proof entry
and focused `eng/prove-gates.ps1 -Rule CS-002` use its `SelfTest` mode. Product mode
runs after the canonical Release build and inventories actual assembly metadata;
sources, diagnostics and results are retained, and no product object is constructed
through reflection or uninitialized storage. The four-assembly scope, pinned SDK,
allowed diagnostics and supported probe shapes fail closed when they change.

The Git lifecycle proof uses fixed in-memory snapshots and callback boundaries, with no
network, remote mutation, repository copy or product test. `eng/prove-gates.ps1 -Rule
GIT-004` runs only `eng/prove-git-lifecycle.ps1`; the full proof entry invokes the same
script. The shared commit-message entry and actual read-only GitHub plan are also
checked in the [Issue #627 record](2026-12-08-git-lifecycle.md).

The coverage proof uses synthetic Cobertura and runner outcomes under the exact
ignored `artifacts/coverage-proof/<attempt>/` root; it does not copy the repository
or execute product tests. `eng/prove-gates.ps1 -Rule QLT-008` invokes the same proof
as the full gate. Successful fixtures are cleaned within that verified root; failed
fixtures remain for diagnosis. CI retention is checked alongside the canonical
measurement/proof calls. Semantic gap acceptance remains a review responsibility,
not a claim made by these fixtures.
