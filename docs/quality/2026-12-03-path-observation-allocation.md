# Held-path observation allocation study — December 3, 2026

Status: isolated Issue536 prerequisite study, not a production implementation or complete
lease acceptance. ADR0097 remains proposed. The exact path, local volume, no-follow handles,
identity observations, complete ancestor chain and drain remain mandatory.

## Finding and candidates

The previous image-depth study measured 4,391,832 to 21,504,768 managed bytes for the
unchanged canonical lease alone at 0 to 32 additional ancestors. Its observation adapter
allocates two 32772-character arrays on every Require. This source attribution prompted
a narrow native experiment; it does not assign every lease byte to these arrays.

Microsoft's [GetFinalPathNameByHandleW contract](https://learn.microsoft.com/en-us/windows/win32/api/fileapi/nf-fileapi-getfinalpathnamebyhandlew)
states that successful length excludes the terminator, insufficient capacity returns the
required size including the terminator, and other failures return zero with a native error.
Both candidates retain the original32772 maximum, at most one bounded retry, final length/
terminator checks and exact ordinal DOS path plus local GUID admission. No pool, cache,
global mutable buffer, unsafe code or production alternative path is introduced.

Baseline389 is the current source with only its namespace renamed to avoid conflicting
with the referenced accepted assembly. Candidate389/390 starts with512 characters. It
reduces allocation but adds native calls for larger paths and increases their latency.
Candidate391 instead computes initial capacity from expected canonical UTF16 length+47,
capped at32772. The47 accounts for the49-character GUID root replacing a3-character drive
root plus termination; the extended DOS form is smaller. A longer actual observation
still receives only one bounded retry. This sizing is preparation, never path authority.

## Native measurement

Each variant runs in a fresh background process with authored files under its own D output.
Actual accepted OpenForAttributes supplies the held handle; its direct fixture call uses
the extended DOS prefix. Each process observes DOS lengths240,468,469,470,510,511,512,513
and2000, with GUID lengths42 greater. Each has one first, three warmup and32 measured
Require calls per length. The scope is one Require on an already held handle; fixture
creation, handle opening, result allocation and later checks stay outside the clock.

Allocation uses GC.GetAllocatedBytesForCurrentThread, timing uses Stopwatch, with no forced
GC or modified runtime tiering. These are allocated managed bytes, not live/native/process
memory, latency guarantees or full-lease improvement. Ordering is baseline390, fixed512
candidate390, baseline390, then two new expected-length391 processes. Baseline proof is
reused; later candidate calls are the newly selected measurement.

| DOS characters | Baseline allocation | Fixed512 allocation | Expected-length allocation |
| --- | ---: | ---: | ---: |
|240 |132736 |3696 |2784 |
|468 |134104 |5064 |5064 |
|470 |134120 |6136 |5096 |
|512 |134368 |7520 |5504 |
|2000 |143296 |22400 |20384 |

Every allocation is the32-sample median; both baseline processes and both391 processes
have identical allocation medians. Baseline240 median times are approximately0.12/0.10ms,
fixed5120.06ms and3910.0605/0.06015ms. At2000, baseline0.21/0.16ms, fixed5120.32ms,
and3910.16625/0.1816ms. Keep the complete distributions and outliers in summary393.
This supports investigating expected-length sizing; it does not establish uniform speedup.

Each successful process also passes58 conditions:18fixture size/length guards,36native
accept/refuse checks across all nine paths, invalid-handle refusal and three GUID syntax
checks. The native checks reject foreign names, alternate case and old names after rename,
then accept the new exact name. Five processes produce1620observations total. This is not
yet deterministic proof of every malformed native return, maximum, retry failure or race.

## Original failures and binding

Attempt389 builds both variants cleanly, then the original direct unextended long-path
fixture opener fails. Its original logs/source remain and no completed389 result is claimed.
390 changes only fixture opening notation and fresh output paths, preserving both adapter
sources exactly. Both builds and all three processes pass.391 changes only candidate
sizing plus fresh fixture paths; its build and two processes pass.

Initial functions template parsing failed before any write. A read-only PowerShell summary
pipeline also failed before any write. Readback392 stops on the accepted CommanderRenderWork
byte hash after Git checkout changes line endings.393 reconstructs the exact saved input
hash83F9C644..., then proves current95580F72... differs only in CR/LF spelling. This file is
not a probe dependency. The failure record remains; no test is repeated for that whitespace.

Readback393 verifies30source input observations,1782exact accepted product/tool inputs plus
that one line-ending equivalent,15non-self DLL consumer pairs, and zero owned executables.
All three baseline files remain exact to current source apart from namespace.391 does not
replace any repository src/tests/eng/.github input; the current product diff to main is empty.

Commands and exact argv/stage times are retained under
D:/NeNeCommander/evidence/search-preview-20261203:

- pwsh -NoProfile -File run-path-buffer-389.ps1 — failed native fixture opening; retained.
- pwsh -NoProfile -File run-path-buffer-390.ps1 — clean builds and3native processes.
- pwsh -NoProfile -File run-path-buffer-391.ps1 — clean candidate build and2native processes.
- pwsh -NoProfile -File readback-path-buffer-392.ps1 — retained byte-hash failure.
- pwsh -NoProfile -File readback-path-buffer-393.ps1 — source/product/consumer/result readback.

Sources path-buffer-source-389/390/391, inputs, reference hashes, five clean build logs,
original failure logs, stage metadata, result JSON, pair mappings and summary393 remain.
Generated builds/fixtures live under outputs/search-preview-20261203/path-buffer-389/390/391.

## Next acceptance boundary

A separate focused product Issue must own any change to this shared native adapter.
Prove native return boundaries, maximum capacity, bounded retry/failure/error propagation,
exact acceptance/refusal, actual held-chain/artifact consumers and measured complete-lease
cost before integration. Use relevant build/coverage/adversarial/mutation units and review
under ADR0061. Native parsing never expands overwrite/delete admission or removes ancestor
checks. Search defaults, final UI/design, physical IME, preview activation and release remain
separate. Retain all unfinished536 artifacts; no cleanup is currently due.
