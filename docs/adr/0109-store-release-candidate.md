# ADR-0109: Derive the Store candidate from the accepted x64 release

Status: proposed

Date: 2026-12-30

## Context

Issue [#644](https://github.com/hideyukiMORI/NeNeCommander/issues/644).
The [local packaging trial](https://github.com/hideyukiMORI/NeNeCommander/pull/641)
can put the 0.1.0-beta.6 executable inside a package with a fixed 1.0.0.0
identity version. A matching name, icon and family do not establish a
release. The first submission must include the accepted search and preview
(#536) and file clipboard (#561) behaviors together. A trial assembly of
the Drafts is not an accepted source revision.

## Decision

Keep `eng/publish-release.ps1` as the sole publisher. Preserve its default
ZIP behavior, including prerelease support. For explicit Store output,
use the same locked publish, executable, notices and payload inventory.
Use one x64 desktop package at normal user integrity. Keep the current
provider policy and rights. No elevation or virtualization exclusion.

Read the product version only from `src/NeNeCommander.App/NeNeCommander.App.csproj`.
For Store output require an approved stable version with exactly three
decimal components. Apply the [Windows package version rules](https://learn.microsoft.com/en-us/windows/apps/publish/publish-your-app/package-version-numbering?pivots=store-installer-msix).
Use major 1–65535, minor and build 0–65535 and append revision zero.
These bounds do not override stricter build or assembly constraints.

For our single x64 update path compare the four components numerically
with the highest previous package version for this product. Require
either a verified first submission with no previous packages or a known
prior maximum and a strictly higher candidate. Missing history is unknown.
Never infer version history from a reservation or local trial. Verify
the executable file version and product version including the source
commit separately. Leave the Win32 side-by-side identity unchanged.

| App version | Verified package history | Version decision only |
| --- | --- | --- |
| 0.1.0-beta.6 | No prior package | Reject prerelease |
| 1.0.0 | Unknown | Block until verified |
| 1.0.0 | No prior package | Candidate 1.0.0.0 |
| 1.0.0 | 1.0.0.0 or 1.0.1.0 | Reject equal or lower version |
| 1.0.10 | 1.0.9.0 | Candidate 1.0.10.0 |

The initial 1.0.0 proposal is conditional on history, exact reservation
and publisher approval. No version changes in this decision.

Bind the accepted commit, package identity name and publisher, derived
package family name (PFN), publisher display name, reserved display name and approved
icons to the reviewed package inputs. Reject unresolved or conflicting
inputs before producing a candidate. Unpack the result and compare the
manifest and three assets to reviewed inputs. Match every shared file
byte for byte to the ZIP. Omit only the ZIP extraction README and
account separately for SDK package metadata. Derive the expected file
set from this release, never by a historical file count.
Record package version, source, inventory and checksums in the existing
release evidence. Do not rename, re-sign or promote a trial output.

## Rejected alternatives

A second packaging project would duplicate the publish and license path.
A manually maintained package version can drift from the executable.
A fixed trial version cannot express either release ordering or provenance.

## Consequences

Building a candidate does not authorize installation or publication.
Before submission, require isolated installation, launch, update and
uninstall proof. Compare Explorer and application paths, file identities,
contents, settings and recovery visibility under AppData across those
steps. Check the actual packaged resource lookup, live language switching
(including Simplified Chinese), icons, Shell and provider behavior.
Resolve differences before accepting the build. A change to virtualization
or startup policy requires its own reviewed decision.

Keep release evidence subject to QLT-013 and SEC-008/009, including fresh
applicable review and analysis. Require the certification report, supported
listing claims, screenshots, privacy and support decisions for this build.
Submission and availability remain publisher decisions.

## Migration and removal

After acceptance, coordinate with #640 and replace its trial switch, fixed package
version and trial metadata together in the existing publisher. Migrate
the affected proof and instructions in that change. Retain historical
records with their trial status. Keep ZIP-only publishing available
if Store output is blocked. This proposal activates no production path.

## Executable proof

Under [ADR-0061](0061-impact-scoped-verification.md) and
[ADR-0099](0099-complete-bounded-work-with-impact-scoped-evidence.md) review this proposal by checking text, links
and diff. No executable check or gate changes here. For implementation,
reuse unchanged ZIP checks and exercise the affected publisher with real
SDK pack and unpack. Verify the version, provider rights, reserved family,
logos, exact payload and file metadata. Reject prerelease, malformed or
out-of-range versions, unknown history, equal and decreasing versions,
incorrect source or identity, changed files and existing destinations.
Prove numeric ordering across a digit boundary. Keep isolated device
and certification results separate from packer proof.
