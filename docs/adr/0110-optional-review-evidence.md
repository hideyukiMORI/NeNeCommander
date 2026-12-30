# ADR-0110: Retire mandatory supplemental reports and their expiry

Status: accepted by hide on 2026-12-30

Date: 2026-12-30

Issue: [#650](https://github.com/hideyukiMORI/NeNeCommander/issues/650)

## Context

The first Store submission was on hold because neither feature Draft had
a current supplemental review report. Earlier policy also expired a
successful deep review after 96 hours. hide withdrew both requirements.
The decision applies to the repository's integration and release policy.

## Decision

The existing [workflow](../DEVELOPMENT_WORKFLOW.md) owns evidence selection.
For all integrations and releases, including #613, #633, ZIP and Store:

- Deep Review, CodeQL and a separate dependency audit report are optional.
  Missing reports, a zero check count and elapsed time alone do not block
  readiness, merge, packaging or submission. There is no replacement timer.
- Record unperformed work accurately. Reuse evidence only for applicable
  behavior, source, dependencies, tools and environment. A changed input
  requires a review of its actual impact.
- When a report is used, preserve its scope and limitations. ADR-0102 governs
  disposition of actual findings. An unfinished analysis cannot be counted
  as successful. Open defects, unresolved findings and failed applicable
  checks retain their existing treatment.
- Keep the existing build, restore, dependency review, canonical gate,
  protected thresholds, destructive-operation safety and PR process.
  Preserve source and package identity, installed behavior, certification,
  privacy and publisher confirmation requirements.

## Rejected alternatives

Moving the deadline to a different event would retain a time-based gate.
Removing checks or treating missing runs as passes would change the
meaning of existing evidence.

## Consequences

There is no guarantee of a recent independent analysis on every build.
Reviewers must distinguish what was checked from what remains unknown.
This decision grants neither technical acceptance of either Draft nor
permission to substitute a trial package for the accepted product.

## Migration and removal

This decision supersedes mandatory supplemental reports and their age
limit in earlier decisions, including ADR-0061, ADR-0079, ADR-0099,
ADR-0102 and ADR-0109, and their corresponding release instructions.
Existing measurements and historical outcomes remain unchanged.

## Executable proof

This is a documentation-only change. No executable gate, trigger, result
or setting changes. Review the active requirements, links and diff. Check
that missing optional evidence, changed inputs and failed checks are
distinguished. Keep the normal commit hook. No product test or CI run.
