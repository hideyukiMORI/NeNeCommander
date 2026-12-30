# Preview target classification — December 3, 2026

Issue #536 / proposed ADR-0097. Isolated source599 separates target refusal from
provider/filesystem failure through the existing single preview port. No product or
App537 input changes, new probe/open path, filesystem mutation route or decoder is added.

## Contract and actual provenance

ContentPreviewReadNotApplicable is the fourth closed read-outcome case. Its immutable
ContentPreviewTargetReason is Root, Directory or ExcludedPath. It contains no read counts,
content or resource lease. Root follows validated FileSystemPath.Parent absence across
all three provider variants, before provider routing but after pre-cancellation. It is
syntax only: it proves neither existence nor available local storage. Non-root UNC/WSL
requests retain canonical ProviderUnavailable without network/provider access.

Directory means the existing owned terminal file admission actually observed a directory.
ExcludedPath means that same held chain observed an excluded entry or ancestor shape.
The current native producer establishes NTFS plus a ReparsePoint attribute; the neutral
case neither says every such entry is a symbolic link nor identifies which ancestor.
A selected directory/non-file candidate may still avoid the file port at the source owner;
a file replaced before reading is classified from fresh native admission, not stale metadata.

ContentFileBoundary translates only actual WindowsOverwriteRefusalException Folder and
SpecialAttributes reasons at its fixed filesystem operation. The same exception thrown
by a callback remains the original fault. Generic IOException, UnsupportedLocation and
Unconfirmed remain canonical failures; they are not positive target or IdentityChanged
evidence. Existing held-chain admission, reader, decoder, cancellation and provisional
image retirement stay unchanged. A refused public factory cannot take ownership.

This is a concrete proposed target policy for composition, not final provider/format/
numeric acceptance. No API case certifies listing-time identity or current-at-paint bytes.

## Evidence and controls

Original observational598 uses actual NTFS files, directories, live and broken file
symlinks, a directory symlink and its child. The previous port groups all six directory/
excluded/root rows as ProviderUnavailable, with no payload reads. Raw native admission
already supplies Folder or SpecialAttributes; the correction preserves that information.

Current599 passes25cases/71conditions. It covers those actual shapes, four provider-root
syntax cases, two unsupported non-root providers, missing target/parent, actual file-to-
directory and file-to-link replacement before reading, pre-cancel precedence, public
factory/copy/null behavior and original callback exceptions at four stages. Three actual
image decodes acquire/release9wrappers. Read-callback handles in the callback-fault tests
are actually observed and closed; this is distinct from admission refusal.

598's refusal rows contain handlesClosed=true because their read-handle list is empty.
That value is not measured admission-handle retirement. The unchanged Take/Open failure
paths dispose handles by source inspection. Other reparse tags and unsupported filesystems
are not native fixtures here; their bounded mapping is supported by source/private cases.

Compiler600 successfully completes the two roots' derivation/copy checks and rejects
reason replacement, then its constructor probe fails because it expects CS1729. The
actual diagnostic is CS0122, an inaccessible internal constructor.601 changes only that
expectation and passes16external compiler probes against the actual599Application DLL.
Original600 remains failed; no product code changes for this correction.

602 adds only three proof selectors; all599implementation bytes remain identical.
Three positive processes pass. Independently compiling603removes root admission and
reproduces the file-only lease ArgumentException;604omits Folder translation and fails
the exact directory classification;605normalizes the decoded callback and loses its
original exception. All three are detected. These are omission controls, not a mutation
score or a repeated product suite.

## Bindings and validation scope

Readback606 matches all3,107source observations against manifests saved after preparation
and before each build. It verifies eight clean builds, ten process records,24actual DLL
consumer comparisons,490unchanged prior Application files and493final Application files.
All884App537inputs and1787productinputs remain exact; product diff is0. The two public
types and the existing outcome factory are the only Application changes.

Independent read-only review607 finds no mandatory correction in599's source/native
result scope and verifies516source inputs. It explicitly identifies the vacuous refusal-
handle field above. Compiler/controls and audit606 are root-reviewed; the independent
reviewer did not execute them. All original probes, failures, fixtures and symlinks remain.

No unchanged text/PNG/benchmark/window suite, full product gate, coverage or mutation
score runs. This affects isolated target classification and its public closure only.
Exact arguments, start/end/duration and exits are in preview-target-stages-598/599.json,
preview-target-compiler-stages-600/601.json and preview-target-control-stages-602-605.json:

- dotnet build Proof.csproj -c Release -p:EvidenceOutput=<recorded D output> -p:UseSharedCompilation=false -nr:false
- dotnet <recorded proof DLL> <recorded result JSON> <fresh dedicated fixture root> [root|directory|origin]
- dotnet <recorded compiler DLL> <pinned reference directory> <actual599Application DLL> <accepted Domain DLL> <recorded probe output>
- python -X utf8 D:/NeNeCommander/evidence/search-preview-20261203/readback-preview-target-606.py

Evidence/source root: D:/NeNeCommander/evidence/search-preview-20261203.
Generated output/fixtures: D:/NeNeCommander/outputs/search-preview-20261203.
Current connected source: preview-target-source-599 (602implementation is identical).
Current composed App: app-cancellation-source-537, which has not adopted the new port.

Next atomically connect the neutral port/lease and these outcomes through the experimental
single content owner/renderer. Practical image formats/defaults, Canvas handoff, isolated
physical input/IME, final conformance and atomic production migration remain open. ADR0097
stays proposed and536unfinished. Preserve all sources, output and original failures;
no new Preview or cleanup acceptance is implied.
