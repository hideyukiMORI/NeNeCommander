# Search design daily report — December 3, 2026

Status: continuous work under hide's instruction until Stop. Issue536 remains open and
ADR0097 proposed. See the [December2 report](2026-12-02-search-design-daily-report.md) for
accepted604 integration and prior search host, settings, shared preview and numeric evidence.

## Text boundary increment

The new standalone candidate distinguishes actual EOF from a reader cap, recognizes explicit
UTF8/UTF16 BOM policy, refuses UTF32, limits bytes/UTF16 output/logical lines, and continues
strict validation after display truncation. It preserves scalar/CRLF boundaries and returns
no preview text for invalid or binary-candidate input. These are proposed policies and
synthetic inputs only, not defaults or product activation.

Independent review found that the installed decoder can buffer an impossible UTF16BE odd
prefix at a cap. Original12 reproduces two false Content results. Source13 adds the narrow
continuation guard, and16groups/18,439conditions pass with clean builds. Five exact causal
controls fail as intended. Original01 runner,02/03 fixture and12 candidate failures remain,
with input/source/DLL/readback bindings. Final review finds no further required correction.
See [quality](../quality/2026-12-03-search-text-boundary.md) for commands, outcomes and limits.

No product/full CI/Preview/native-file test is started. The search branch remains documents
only versus accepted main9ba16ec. Search536 and other unfinished worktrees/output remain.
No publication or cleanup approval is pending. Next is the actual bounded reader/identity/
payload ownership boundary, followed by host integration and remaining image/input/design work.
