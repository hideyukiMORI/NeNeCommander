# ADR-0106: Rehearse Microsoft Store packaging from the existing x64 publish

Status: proposed for Store distribution, local tooling trial only

Date: 2026-12-26

## Context

Issue #640. The current WinUI desktop release is a self-contained ZIP.
hide requires both #536 and #561 in the first Store release. An earlier
main build can exercise packaging but cannot be that release.

## Decision

Keep eng/publish-release.ps1 as the only product publisher. An explicit
local trial can map its existing files and notices into one unsigned x64
MSIX with the installed Windows SDK. Keep the unpackaged ZIP unchanged.
Use a full-trust desktop manifest at medium integrity. Do not request
elevation, file associations, broad filesystem access or virtualization
exceptions. Reconcile package contents before recording trial success.
No change to product startup or provider policy is authorized.

## Rejected alternatives

An external installer needs a separately signed, hosted installer and
update lifecycle. A parallel packaging project or second app build would
separate source, binaries, licenses and proof. Using the ZIP as an MSIX
would omit package identity and activation metadata.

## Consequences

Local packing cannot prove Store acceptance or that the unpackaged WinUI
initialization works with package identity. AppData virtualization could
redirect a file operation or change settings and recovery visibility.
Block submission until isolated observations and a decision on those
semantics. The trial may use the reserved identity with a fixed test
version and temporary artwork. Never promote its files to a submission.

## Migration and removal

Before enabling production, bind the reserved identity and artwork,
the App project version and prior Store version, and accepted source.
Replace the trial option in this publisher when production is approved.
Keep the normal ZIP default. No new dependency or validation gate.

## Executable proof

Exercise the real SDK pack/unpack against the published payload. Check
the manifest, content, invalid metadata and artwork, changed payload,
unexpected entries and existing outputs. Keep signed installation,
upgrade, clean-device and Store certification separate. See the
[release guide](../release/PUBLISHING.md).
