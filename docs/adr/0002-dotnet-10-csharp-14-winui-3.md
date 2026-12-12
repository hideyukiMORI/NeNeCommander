# ADR-0002: Use .NET 10, C# 14, and WinUI 3

Status: accepted

Date: 2026-09-02

## Context

The product targets Windows 11 and needs modern desktop UI, asynchronous APIs, analyzers, deterministic builds, and a supported long-term runtime.

## Decision

Use the exact .NET SDK in `global.json`, C# 14, WinUI 3 through the Windows App SDK, and Windows 11 as the supported operating-system family. Upgrade the SDK and packages only through a dedicated ADR update with verification selected under ADR-0061/0099; a shared compiler/runtime change needs full proof when focused evidence cannot establish its consumers. The SDK pin moved from 10.0.400 to 10.0.401 on 2026-09-09 to follow the .NET 10.0.12 security servicing release; the exact-pin mechanism, `rollForward: disable`, the language version, and the UI stack did not change. It moved from 10.0.401 to 10.0.403 on 2026-11-09 to follow the .NET 10.0.13 and 10.0.14 security servicing releases; 10.0.402 was skipped because 10.0.14 re-fixes CVE-2026-70197 and CVE-2026-102870, which 10.0.13 did not fully address. The same elements did not change. It moved from 10.0.403 to 10.0.404 on 2026-11-15 to follow the .NET 10.0.15 security servicing release of 2026-11-10, which includes CVE-2026-105544 in the SDK-bundled test platform; the same elements did not change. It moved from 10.0.404 to 10.0.405 on 2026-12-12 to follow the .NET 10.0.16 security servicing release of 2026-12-08 (23 CVEs in the [official release metadata](https://builds.dotnet.microsoft.com/dotnet/release-metadata/10.0/releases.json)), after the development machine's installed SDK was replaced by 10.0.405 and the exact pin stopped every commit; the same elements did not change. The fixed-source diagnostic for Issue #439 keeps its measured 10.0.404.

## Rejected alternatives

- WPF: mature but not the selected Windows 11 UI stack.
- WinForms: insufficient fit for the intended adaptive, accessible presentation.
- Floating SDK selection: non-reproducible across developers and CI.
- Preview language/runtime features: unstable and unnecessary.

## Consequences

Build and UI integration require Windows tooling. Domain and application tests remain platform-independent by architecture. The exact SDK must be installed before any repository command.

## Migration and removal

None. This is the initial toolchain choice.

## Executable proof

`global.json`, `Directory.Build.props`, the CI setup step, and the SDK check in `eng/check.ps1`.
