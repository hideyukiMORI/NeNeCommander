# Bounded text-preview candidate — December 3, 2026

Status: synthetic prerequisite investigation for Issue536 and proposed ADR0097.
No reader, filesystem identity, native renderer, production behavior or accepted defaults.

## Boundary and proposed policy

One synchronous decoder consumes an already supplied ReadOnlySpan of bytes. Its caller
must separately supply actual EOF or reader-cap truncation. Neither Decoder.completed
nor a full output buffer establishes EOF. This extends the
[earlier API probe](2026-11-30-shared-preview-api.md), not the product or shared host109.

The candidate recognizes UTF8 with or without its leading BOM and BOM-qualified UTF16LE/
UTF16BE. UTF32 BOMs are explicitly unsupported before UTF16 recognition. A cap-shortened
possible signature returns IncompleteSignature, including FF FE before a possible UTF32
continuation. At EOF, FF FE alone is an empty UTF16LE file. A leading UTF8 FEFF byte sequence
is the BOM; an interior FEFF is content. No current code-page, UTF7 or heuristic encoding
fallback occurs. ASCII which resembles another encoding is ordinary UTF8 text.

Strict Decoder.Convert validates the entire supplied bounded prefix, even after the display
character/line limit is reached. Invalid encoding returns no partial text and takes precedence
over a decoded binary candidate. C0/C1 controls except TAB/CR/LF/NEL make a binary candidate;
this is a conservative display policy, not a universal binary-file detector. At a reader cap,
only a potentially completable partial scalar may be omitted; unseen data is never certified.

Output limits count UTF16 code units and logical hard lines. Scalar pairs and CRLF are atomic.
CR, LF, CRLF, NEL, LS and PS are hard breaks; a trailing separator creates an additional empty
line, so it is omitted when it would exceed the line limit. Empty content needs no lines.
A pending CR at a reader cap is withheld because the next LF is unknown. Soft wrapping,
grapheme clusters, bidi and rendered line count are not established by these counters; a
combining sequence may be cut after its first scalar. Characters wins when both display
limits first block the same piece. Input-end and display-end remain distinct in the result.

TextLimits rejects configurations outside candidate ceilings of 1,048,576 supplied bytes,
65,536 output UTF16 units and 4,096 logical lines; zero limits are exercised. These are
experimental ceilings, not accepted product defaults. Over-limit input is refused before
decoding or output allocation. The output char array is fixed to the chosen character cap,
the decoded stack buffer is256chars, and the final string contains at most that cap. Input
ownership, object/decoder overhead, retained caller copies, process memory and native buffers
remain outside this element-cap argument. Work continues through all supplied bytes and
checks cancellation between at-most256byte Convert requests; this is no wall-time bound.
Only pre-cancel is executed; concurrent cancellation and real worker scheduling remain open.

## Original failures and correction

Attempt01 restores/builds clean but its PowerShell runner passes a single command argument
incorrectly. Run02 executes the identical saved binary and exposes a fixture expectation
error: initial FEFF was expected as content despite BOM recognition. Diagnostic03 proves
that exact cause. Source04 changes only the fixture to test an interior FEFF and explicitly
tests that a leading UTF8 FEFF is stripped. Original implementation bytes remain identical
through sources01/03/04/11/12.

Source04 passes11groups/1,665conditions. Source11 adds3groups/14,710conditions on identical
implementation, including multiple256byte/character buffer crossings, maximum output/line
caps and the exact positive forms of five causal controls. These were interim evidence,
superseded for current correctness by the final rerun after the next actual change.

Independent review identifies a true candidate defect: flush=false buffers a UTF16BE
odd trailing byte even when no possible continuation can form valid text. Source12 observes
both FE FF 00 41 DC and FE FF 00 41 D8 00 00 returning Content("A",ByteCap), then fails
the explicit Invalid expectation. Original stdout/stderr/source remain.

Source13 adds only a UTF16BE/ByteCap odd-payload completion guard. When the preceding complete
unit is a high surrogate, the last byte must start a low surrogate (DC–DF); otherwise it must
not start one. The canonical strict Decoder still performs the actual decoding. The guard
does not affect UTF8, UTF16LE, EOF or even-length BE payloads. Valid FE FF 00 41 D8 00 DC
remains truncated Content("A"). No additional decoder path or replacement fallback is added.

Final13 passes16groups/18,439conditions with0warnings/errors. It reruns all14existing groups
because decoding implementation changed and adds an independent completion-existence oracle:
four preceding BE states × all256last-byte values × chunk1/256, plus UTF8 prefix comparisons
against Rune.DecodeFromUtf8 and valid LE/BE continuation cases. The oracle enumerates possible
next bytes and uses strict whole-sequence GetString, rather than copying the new guard.

Five clean-build controls05–09 each fail the exact planned assertion: missing EOF flush,
missing UTF32 priority, split scalar, omitted validation after display truncation, and omitted
input-byte guard. Their vectors do not enter the sole later BE odd-cap branch, so original
detections remain applicable; exact positive vectors are repeated in13. This is causal proof
of these five boundaries, not a general mutation score.

Final read-only review15 finds no additional required correction. One inherited intermediate
summary13 still says the original11groups were reused; that old scope string is inaccurate for
13, which calls OriginalMain. The final-passed16/18,439line and actual case list are canonical.
The raw log remains unchanged; no successful executable rerun is needed to correct narration.

## Commands and retained evidence

Permanent evidence: D:/NeNeCommander/evidence/search-preview-20261203.
Generated output: D:/NeNeCommander/outputs/search-preview-20261203.

- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-text.ps1
  — original01, invocation failure retained after clean restore/build.
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-current-02.ps1
  — identical01binary, original fixture failure retained.
- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-text-v2.ps1 -Attempt 13 -Source text-source-13
  — current restore/build/run all exit0. Same runner records03/04/05–09/11/12 under their
  respective text-source or text-control directory; stages preserve every exact argument.

readback14 validates all11five-input source sets,11clean builds, original/final implementation
bindings, final16/18,439 result and all five exact control failures. Original failures,
runners, hashes, binaries, logs and sources remain. No repository product build/test, whole
suite, coverage, CI or Preview is run; the repository delta consists only of documents.
Normal commit-mode conformance/security checks still apply to saving those documents.

API context was rechecked against Microsoft [Decoder.Convert](https://learn.microsoft.com/en-us/dotnet/api/system.text.decoder.convert?view=net-10.0)
and [strict UTF8 construction](https://learn.microsoft.com/en-us/dotnet/api/system.text.utf8encoding.-ctor?view=net-10.0).
Decoder state retention and fallback are API facts; the completion guard and display policy
are this experiment's proposals. Runtime source inspection during review suggested the BE
defect; the actual pinned installed-runtime reproduction12 and passing13 establish it here.

## Remaining acceptance work

The caller-supplied EOF/cap fact is trusted, not measured from a real handle. No file read,
no-follow open, handle identity before/after read, replacement/change race, provider cancellation,
native decode/render, window input or host payload integration is proved. No immutable byte
ownership against concurrent caller mutation is claimed by a synchronous span API. Source13
is not composed into host109 or numeric ranking117. Actual reader/ownership and bounded
payload integration follow; image format/native memory, product migration and design remain.
ADR0097 stays proposed and Issue536 open. All unfinished work/evidence/output is retained.
