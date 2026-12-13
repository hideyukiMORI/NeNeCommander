# ADR-0105: Interpret Explorer Copy plus Link as Copy

Status: accepted by hide on 2026-12-13

Date: 2026-12-13

## Context

Issue #561. FAMICOM Explorer returned Preferred DropEffect 5 for Ctrl+C and
2 for Ctrl+X on the same file. The original decoder rejected the copy.
See the [trial record](../quality/2026-11-30-file-clipboard.md).

## Decision

Supersede only the incoming preference allowlist in [ADR-0104](0104-file-clipboard-lifetime.md).
WindowsFileDrop.Decode accepts absent or exact DWORD 1 as Copy, exact 5
(Copy plus Link) as Copy only, and exact 2 as Move. Reject every other
value and malformed input. No link operation or new deletion authority.

## Rejected alternatives

Masking arbitrary bits could admit Move combinations or unknown flags.
Rejecting 5 prevents the observed Explorer copy.

## Consequences

The mapping applies to all providers of this format. Source validation,
gateway authority, outbound 1/2 values and native activation limits stand.

## Migration and removal

Replace the existing check in place. No fallback or second decoder.

## Executable proof

WindowsFileDropTests cover ordered requests, refusals and encoding.
Repeat the isolated Explorer read with the updated decoder. This does not
prove a transfer or authorize shortcut activation. No checker changes.
