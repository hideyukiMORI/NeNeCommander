# Bounded held-handle text reader — December 3, 2026

Status: standalone synthetic local-NTFS experiment for Issue536/proposed ADR0097.
Accepted product DLLs are reused without alteration; repository changes remain documents.

## Existing canonical mechanisms

The candidate schedules through WindowsLocalIoExecutionBoundary and awaits its nested Task.
WindowsTransferPathLease.Open(Read) owns the whole ancestry, uses parent-relative no-follow
opens, current WindowsDriveBoundary admission and current exact path/local-NTFS observations.
WindowsTransferContentIo.Native performs the reads through that same held handle. No new
native open, path-based read fallback, mutation gateway or product filesystem route is added.

The isolated executable uses the existing Infrastructure test friend assembly name to call
these internal boundaries in accepted604 binaries. This is test access, not a new production
public API or permission grant. Domain/Application/Infrastructure consumers match the accepted
normal App14 records. Production/test/tooling input differences from604 are empty.

The new loop allocates at most the chosen payload-byte cap, requests at most65,536bytes per
read and continues after a short positive result. Only a real zero-byte result establishes
EOF. At an exact payload cap, a separate1byte read distinguishes EOF from a longer source;
a zero-byte payload cap still uses that positive-sized probe. Native metadata length is not
used to infer EOF. At most cap+1bytes are returned by I/O; only capbytes can enter the decoder.

The [source13 text decoder](2026-12-03-search-text-boundary.md) is unchanged. Its strictness
covers the supplied payload. The additional probe is solely EOF evidence and is excluded
from decoding/validation. Actual bytes41 E3 81 FF at cap3 therefore yield incomplete
Content("A",ByteCap), not a whole-file encoding verdict; the discarded FF is neither decoded
nor certified. ObservedBytes counts payload+probe; PayloadBytes is the strict-decoder scope.

Before reading and after decoding, WindowsFileIdentifier.ReadLocalFacts observes the same
owned handle. Full facts equality includes object, size, link/delete/directory, creation/
last-write/change, attributes and filesystem name. Final lease.Revalidate repeats current
drive/root/ancestor/path and canonical identity checks. A changed observation rejects
publication. Actual returned text is immutable and no payload array is exposed.

The using owner releases all lease entries after awaited I/O/decoding/final checks, including
cancellation or failure. Cancellation checks before open, around each existing I/O call and
before publication do not abandon a held operation. Native synchronous opens/queries and an
already-running read have no new interruption/deadline guarantee. Results still use experiment
exceptions: product typed failure mapping and the shared preview owner remain unimplemented.

## Executed evidence and actual limits

Source19 passes11groups/50conditions on owned local files:

- Empty/below/exact/over-cap files, exact payload versus additional probe counts and one
  handle identity; zero-cap distinguishing empty/nonempty without a zero-size read.
- Actual native short reads restricted to1byte, strict real EOF versus the same partial UTF8
  prefix at a cap, correct text and handle closure.
- Ordinary write/rename attempts receive sharing violation while the read lease is held;
  write access succeeds afterward. A preexisting writer refuses admission before content.
- Pre-cancel has no content handle. A scripted held read remains owned/open after cancellation;
  task completion waits for its release and actual handle closure. Exact read failure survives.
- A scripted network drive refuses before content. Real final and ancestor symbolic links
  are refused before content, while their original owned targets remain.

Source22 adds3groups/43conditions on byte-identical reader/decoder:

- Position-dependent files of65,536/65,537/65,538bytes at65,536/65,537caps validate exact
  returned byte sequence, contiguous offsets, maximum request65,536, distinct1byte probe,
  correct EOF/cap and invalid input in the second chunk despite a full display cap.
- The separate probe/strict-payload scope is verified explicitly.
- A writable memory-mapped view remains writable after stream/mapping-owner disposal, but
  this fixture's read lease fails with Win32 error32 before any content read. After releasing
  the view, fresh read returns BBBB. This is this observed fixture, not a general exclusion
  theorem for all writers, mappings, filesystems or kernel paths.

Source23 adds2groups/4conditions on the same reader. An actual Hidden attribute change can
succeed while the lease is held; the complete before/after facts mismatch rejects publication
and closes the handle. A scripted third drive observation changing to Network rejects after
payload/probe and also closes. Ordinary ShareRead success does not imply metadata immutability.

Current evidence is16distinct groups/97conditions from19+22+23, not a single16group rerun.
No reader/decoder implementation changed across18–23; only fixture/diagnostic/test additions
did. Five clean-build controls24–28 fail their intended assertions for omitted EOF probe,
short-positive-read termination, lost lease disposal, missing final drive revalidation and
missing full facts equality. Their positive behaviors are exercised in the original cases.

Original18 build failure is an incorrect test PathAccepted type name;19 corrects it to the
actual PathParseSuccess. Original20 mapping diagnosis fails in File.ReadAllBytes because
its sharing mode conflicts;21 reaches a clean diagnostic but the intended interleaved write
never runs because lease admission already fails. Those original hypothesis/diagnostic
failures remain; neither reproduces a candidate mixed-content acceptance defect.22 records
the observed mapping behavior with the correct preconditions and release control.

Independent review31 confirms the implementation, bounded-loop cases, scope qualifications
and all five control detections, with no further required correction. It independently
matches the three accepted reference DLLs with19/22/23 execution copies.

## Commands, bindings and retention

Permanent root D:/NeNeCommander/evidence/search-preview-20261203; generated outputs are
D:/NeNeCommander/outputs/search-preview-20261203.

- pwsh -NoProfile -File D:/NeNeCommander/evidence/search-preview-20261203/run-reader.ps1 -Attempt 19 -Source reader-source-19
- The same runner with22/reader-source-22 and23/reader-source-23 executes only additional
  directly relevant cases; restore/build/run all exit0 with0warnings/errors.
- run-reader-v2.ps1 with24–28 and corresponding reader-control directories records the
  intended failures. It additionally hashes the three reference DLLs before execution.
- Original18/20/21 and every exact dotnet argument, timestamp and exit remain in stages/logs.

reader-readback30 matches all11source sets,10clean builds (18 failed), unchanged reader and
source13decoder, current16/97 proof and five exact controls. Initial18–23 manifests contain
six source/config inputs; their actual reference and all successful execution-copy DLLs are
separately bound to accepted App14 hashes.24–28 include nine source/DLL inputs before run.
The current repository product inputs match accepted604, and no product build is repeated.

All generated fixtures, including two symlinks in reader-fixtures19, remain under the
dedicated output root. readback30 inventories links without traversal and hashes owned files;
Hidden fixture attributes and originals remain. No recursive cleanup is due for unfinished
search, and no cleanup approval/rejection is pending.

API context: Microsoft [RandomAccess.ReadAsync](https://learn.microsoft.com/en-us/dotnet/api/system.io.randomaccess.readasync?view=net-10.0)
documents short reads and zero-byte EOF. Existing native sharing comes from
[ZwCreateFile](https://learn.microsoft.com/en-us/windows-hardware/drivers/ddi/wdm/nf-wdm-zwcreatefile).
[FlushViewOfFile](https://learn.microsoft.com/en-us/windows/win32/api/memoryapi/nf-memoryapi-flushviewoffile)
does not promise automatic last-write updates for mapped writes; that motivated the explicit
mapping experiment, not an inference that metadata matching freezes all content.

## What this does not establish

Observations are fresh for the opened file; DirectoryEntry listing metadata contains no OS
file identifier and is not retroactive identity authority. A prior listing-to-open replacement,
concurrent change invisible to these observations, arbitrary mapping/write scenario, atomic
content snapshot, UI responsiveness, process/native memory bound and supported-provider policy
are not proved. The concrete lease is NTFS-only and can refuse busy files or exact-path-case
ambiguity; this experiment does not generalize Windows-local support to every local filesystem.

No real UNC/WSL/mapped-drive remap is attempted. Network/late-drive facts are injected; actual
D volume, no-follow handles, local files and links are exercised. No external user file is read.
Shared host109, selection/native rendering, actual failure-state mapping, product migration,
image policy and input/design remain. The next step is bounded text payload ownership through
the existing shared preview request/drain path. ADR0097 stays proposed and Issue536 stays open.
