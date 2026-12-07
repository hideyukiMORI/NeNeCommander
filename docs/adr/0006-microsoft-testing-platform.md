# ADR-0006: Use MSTest on Microsoft.Testing.Platform

Status: accepted

Date: 2026-09-02

## Context

The repository requires one test runner, native .NET 10 orchestration, WinUI compatibility, code coverage, deterministic filtering, and no overlapping adapters.

## Decision

Use `MSTest.Sdk` 4.5.3 with the .NET 10 `Microsoft.Testing.Platform` runner selected in `global.json`. Use its Default extension profile for Microsoft code coverage and TRX support. VSTest mode and other test frameworks are prohibited. The pin was upgraded from 4.3.3 to 4.4.0 on 2026-09-05, from 4.4.0 to 4.4.1 on 2026-09-17, from 4.4.1 to 4.5.1 on 2026-10-08, from 4.5.1 to 4.5.2 on 2026-11-09, and from 4.5.2 to 4.5.3 on 2026-11-15, each time after the official stable release review; the runner mechanism and extension profile did not change. ADR-0048 defines the sole exception: the mutation tier drives the same test assemblies through an isolating VSTest host because the pinned Stryker.NET MTP runner cannot isolate static mutants; canonical test execution stays on MTP and is unchanged.

## Rejected alternatives

- Mixing MTP and VSTest: unsupported at solution scope and produces divergent CLI behavior.
- Multiple test frameworks: duplicates analyzers, naming, discovery, and lifecycle conventions.
- A third-party coverage collector: unnecessary while the chosen SDK supplies deterministic Cobertura output.

## Consequences

All test commands use the .NET 10 MTP form and every test project uses the same SDK. WinUI tests use Windows targets; non-UI layers remain portable.

## Migration and removal

None. This is the initial test platform.

## Executable proof

`global.json`, the CFG-002 pin-drift negative proof, test project SDK declarations, canonical test execution, minimum-test enforcement, and coverage verification.

The dated pin reviews below retain their original proof scope. Future pin changes
select affected compiler/runner/coverage/mutation consumers under ADR-0061/0099;
Ready and a new commit alone do not request a full gate.

## Pin review 2026-10-08 (MSTest.Sdk 4.5.1)

Accepted by the NeNe Commander design owner under hide's delegated authority for Issue #165, replacing Dependabot PR #164. This dedicated ADR update also accepts the coverage extension's additional transitive dependencies below. It extends the existing test-platform choice; no direct package reference, production dependency, test runner, or coverage mechanism is added.

The [official stable release](https://github.com/microsoft/testfx/releases/tag/v4.5.1) was published on 2026-10-07. The [official changelog](https://github.com/microsoft/testfx/blob/main/docs/Changelog.md#4.5.1) explains that 4.5.0 could not ship because of release infrastructure problems. The published 4.5.1 SDK, rather than the unreleased 4.5.0 label or the tag's stale `Unreleased` heading, is the reviewed input. Changes include new analyzer diagnostics and optional testing capabilities; the existing projects keep the Default extension profile and do not opt into UIAutomation, Hosting, or packaged-app test controllers.

The published [MSTest.Sdk package](https://www.nuget.org/packages/MSTest.Sdk/4.5.1) pins MTP 2.5.1, Microsoft code coverage extension 18.12.0, and `Microsoft.NET.Test.Sdk` 18.10.1. The adapter also requires `Microsoft.TestPlatform.ObjectModel` at least 18.10.1. Therefore `Directory.Packages.props` advances the existing test SDK pin from 18.9.0 to 18.10.1 in the same change, preserving ADR-0048's single package graph and isolating VSTest host. Keeping 18.9.0 is rejected because it no longer matches the pinned MSTest SDK. Changing `UseVSTest`, the canonical runner, or the coverage profile to avoid this update is rejected because it would replace established mechanisms without solving a product need.

The [coverage extension package](https://www.nuget.org/packages/Microsoft.Testing.Extensions.CodeCoverage/18.12.0) declares four additional implementation dependencies: `Mono.Cecil` 0.11.6, `System.IO.Pipelines` 10.0.10, `System.Text.Encodings.Web` 10.0.10, and `System.Text.Json` 10.0.10. On the pinned .NET 10 targets, restore prunes the three framework-provided `System.*` packages; the actual addition to each of the five test-project lock files is only `Mono.Cecil` 0.11.6. This graph is accepted only through the existing Microsoft coverage extension, whose branch-coverage output is required by TST-009; no production lock file changes. The exact resolved graph and content hashes belong in the lock files and remain subject to SEC-007 audit. Adding direct references or separate utilities around these packages is outside this decision. Removing the coverage extension or excluding its dependencies would break the selected Default profile; remaining on 4.4.1 is a valid rollback of this entire pin change if the required proof fails, not permission to mix incompatible pins.

Proof for this update consists of a locked Release restore, a warning-free Release build of every test project, CFG-002 success and pin-drift rejection, MTP execution producing both Cobertura and TRX, and the final canonical Ready CI gate over all tests and the four coverage thresholds. Mutation compatibility is checked through Domain and the Presentation `OperationStatus` static-resource mutants using the unchanged Stryker VSTest configuration. Those limited checks do not claim a new all-layer deep review; later all-layer mutation runs only when justified under ADR-0061/0099. Integration results are recorded in the PR closing Issue #165.

At the next MSTest or coverage pin change, review the added dependency graph, its test-only scope, Default-profile behavior, and compatibility with ADR-0048 again. If the upstream extension stops requiring any of these packages, remove that transitive entry through lock regeneration in the same pin update. Removing the coverage mechanism itself requires a new architectural decision. ADR-0048's separate Stryker migration condition remains unchanged.

## Pin review 2026-11-09 (MSTest.Sdk 4.5.2)

Accepted by the NeNe Commander design owner under hide's delegated authority for Issue #353, replacing the MSTest part of Dependabot PR #345. The Windows App SDK part of #345 is reviewed separately.

The [official stable release](https://github.com/microsoft/testfx/releases/tag/v4.5.2) was published on 2026-10-27. The [MSTest changelog](https://github.com/microsoft/testfx/blob/main/docs/Changelog.md#4.5.2) lists analyzer adjustments (MSTEST0025, MSTEST0032), source-generator diagnostic links, Native AOT array `Type` arguments, WinUI timed UI test synchronization-context handling and satellite clean registration. The [platform changelog](https://github.com/microsoft/testfx/blob/main/docs/Changelog-Platform.md#2.5.2) lists Microsoft.Testing.Platform 2.5.2 startup, packaged-app routing, terminal summary verdict, discovery JSON escaping and environment-variable removal fixes, and MessagePack 3.1.11. The existing projects keep the Default extension profile and do not opt into UIAutomation, Hosting, packaged-app controllers, CTRF or JUnit reports.

Comparing the published `Sdk/Sdk.props` of [4.5.1](https://www.nuget.org/packages/MSTest.Sdk/4.5.1) and [4.5.2](https://www.nuget.org/packages/MSTest.Sdk/4.5.2), only MSTest (4.5.2), MTP (2.5.2), the unused UIAutomation version and the unused alpha CTRF/JUnit report versions change. `Microsoft.NET.Test.Sdk` stays 18.10.1 and the coverage extension stays 18.12.0, so `Directory.Packages.props`, ADR-0048's single package graph and the accepted coverage dependency graph above remain unchanged. Any lock-file change is limited to the resolved test-platform packages and is recorded in the PR closing Issue #353.

Proof for this update is a locked Release restore, a warning-free Release build of every test project, CFG-002 success and pin-drift rejection, and the full canonical gate over all tests and the four coverage thresholds. No new all-layer mutation run is claimed; later mutation is explicitly selected under ADR-0061/0099, with no scheduled tier.

## Pin review 2026-11-15 (MSTest.Sdk 4.5.3)

Accepted by the NeNe Commander design owner under hide's delegated authority for Issue #377, replacing the test-platform part of Dependabot PR #376. The `dotnet-stryker` part of #376 is reviewed separately.

The [official stable release](https://github.com/microsoft/testfx/releases/tag/v4.5.3) was published on 2026-11-11 (not a prerelease), and [MSTest.Sdk 4.5.3](https://www.nuget.org/packages/MSTest.Sdk/4.5.3) is listed on NuGet since 2026-11-11. The [MSTest changelog](https://github.com/microsoft/testfx/blob/main/docs/Changelog.md#4.5.3) lists metadata-first assembly-fixture provider discovery, the `Microsoft.NET.Test.Sdk` selection moving to 18.10.2, permission to use `UseVSTest=true` for unpackaged WinUI applications, exclusion of copied adapter satellite assemblies from PRI indexing, preserved global test cleanup after a canceled or timed-out cleanup, readable `TestContext.AddResultFile` attachments after host shutdown, classic UWP payload deduplication and awaiting all parallel workers on cancellation. The [platform changelog](https://github.com/microsoft/testfx/blob/main/docs/Changelog-Platform.md#2.5.3) lists Microsoft.Testing.Platform 2.5.3 HangDump notification coalescing, CI summary and Azure DevOps/GitHub Actions summary changes, OpenCode detection, uncorrelated JSON-RPC error handling, TRX artifact publication with Retry, and CTRF/HTML/JUnit report fixes. The existing projects keep the Default extension profile and do not opt into UIAutomation, Hosting, Retry, HangDump, packaged-app controllers, CTRF, HTML or JUnit reports.

Comparing the published `Sdk/Sdk.props` of [4.5.2](https://www.nuget.org/packages/MSTest.Sdk/4.5.2) and 4.5.3, only MSTest (4.5.3), MTP (2.5.3), `Microsoft.NET.Test.Sdk` (18.10.1 to 18.10.2), the unused UIAutomation version and the unused alpha CTRF/JUnit report versions change; the coverage extension stays 18.12.0, so the accepted coverage dependency graph above remains unchanged. `Sdk/Sdk.targets` drops only the error that rejected `UseVSTest=true` for unpackaged WinUI projects; this repository never sets `UseVSTest` (ADR-0048), so neither the canonical MTP execution nor the mutation tier changes behavior.

Because ADR-0048 pins `Microsoft.NET.Test.Sdk` at the version the pinned MSTest.Sdk itself resolves, `Directory.Packages.props` advances it from 18.10.1 to 18.10.2 in the same change. Dependabot's proposed 18.12.0 is rejected because it does not match the pinned SDK. [VSTest 18.10.2](https://github.com/microsoft/vstest/releases/tag/v18.10.2) was published on 2026-11-12 as a stable release ([`Microsoft.NET.Test.Sdk` 18.10.2](https://www.nuget.org/packages/Microsoft.NET.Test.Sdk/18.10.2) is listed on NuGet since 2026-11-10); its only listed change is the fix for CVE-2026-105544 in the VSTest artifact post-processor of `Microsoft.TestPlatform.CLI`, which the release notes state is not a dependency of `Microsoft.NET.Test.Sdk`. Any lock-file change is limited to the resolved test-platform packages and is recorded in the PR closing Issue #377.

Proof for this update is a locked Release restore, a warning-free Release build of every test project, CFG-002 success and pin-drift rejection, and the full canonical gate over all tests and the four coverage thresholds. No new all-layer mutation run is claimed; later mutation is explicitly selected under ADR-0061/0099, with no scheduled tier.
