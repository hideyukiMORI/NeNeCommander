# Commit and Repository Conventions

Status: normative

NeNe Commander uses the NeNe family lifecycle: Issue → focused branch → coherent
commit → explicit branch push → Draft PR → selected evidence and review → Ready →
guarded squash merge → synchronized clean main → bounded cleanup. GIT-001–004 own
the shapes below; [Development Workflow](DEVELOPMENT_WORKFLOW.md#standard-git-lifecycle)
owns execution, evidence and cleanup. [ADR-0100](adr/0100-guarded-git-lifecycle.md)
records the comparison with NeNe Nib, Folio, Loupe and Replace Card.

### GIT-001 — Every change starts from one Issue

- Status: **active**
- Enforcement: review, PR template and the integration entry's primary-Issue check.

Select or create one focused GitHub Issue before editing code, tooling, policy or
documentation. It states the problem and evidence, intended outcome, affected rules
and modules, acceptance criteria, verification plan and excluded work. Read-only
exploration may precede an Issue. Repository initialization in Issue #1 is the sole
historical exception; it does not authorize later direct main development.

Use exactly one primary `Closes #N` line when the PR completes that Issue's acceptance,
or `Refs #N` for a bounded partial contribution that leaves the Issue open. The primary
Issue, branch number and PR-title suffix agree. Related Issues may be linked as context;
do not add another automatic closing instruction. An Issue number is never replaced
with the PR number. The integration entry confirms it is an actual Issue, not a PR.
Issue content and acceptance remain review responsibilities.

### GIT-002 — Branch names have one form

- Status: **active**
- Enforcement: the integration entry validates the focused head name; GitHub protects main.

```text
<type>/<issue-number>-<short-kebab-summary>
```

Use the GIT-003 types and a lowercase ASCII kebab summary; for example
`feat/12-file-preview`. Start new work from fetched current main in the project's
D-drive worktree area. Continue an existing task on its existing branch after checking
its actual state; a handoff or new session does not create a second branch automatically.
Direct main development/push, force pushes and default-branch deletion are prohibited.
Push the explicit task branch to the verified existing repository. Do not rely on an
uninspected default push target or use hook bypass. Retain branches and commits after
integration; worktree/output cleanup follows the workflow.

### GIT-003 — Commit messages have one form

- Status: **active**
- Enforcement: the local commit-msg hook and integration entry share `eng/git-conventions.ps1`;
  its positive/negative fixtures run in the canonical gate. Review owns prose quality.

```text
<type>(<optional-scope>): <Japanese description> (#<issue-number>)
```

Allowed types are `feat`, `fix`, `docs`, `refactor`, `test`, `build`, `ci` and `chore`.
Type, lowercase scope and Conventional Commit keywords are English; descriptions and
bodies are Japanese. The subject is one logical line, at most 100 characters, with a
positive Issue-number suffix. Describe the concrete change or decision. For an
incompatible public contract, use `!` before the colon and a `BREAKING CHANGE:` footer.

Commit a coherent reviewed unit, including its affected proof and durable decisions.
Do not commit generated output, secrets or unrelated work. The normal pre-commit
`eng/check.ps1 -Mode Commit` and commit-msg checks remain mandatory; their success
does not claim product acceptance. Select and reuse behavior proof through the workflow.

PR titles and squash subjects use this same grammar. The integration entry validates
the fetched title and every candidate commit subject, then sends that title unchanged.
It has no arbitrary subject option and does not append the PR number. Existing history
is not rewritten to repair an old naming error; record its correct Issue/PR relationship.

### GIT-004 — PRs are the integration boundary

- Status: **active**
- Enforcement: review, the integration entry, its canonical positive/negative proof,
  and GitHub's main PR/squash/force-push/deletion protections. Local-tool bypass by a
  direct API/UI caller is not mechanically prevented.

Create/update one Draft PR for one coherent outcome. Keep purpose, canonical path,
rule IDs, verification scope/results/reuse, waivers and remaining acceptance current.
The required fields are owned by `Get-PullRequestEvidenceFields` and mirrored in the
[PR template](../.github/pull_request_template.md); put each concise value on the same
line and link detailed evidence. Use `Integration acceptance: blocked` until the selected
proof and review are complete, then `ready`. Draft-to-Ready does not request full tests.
If relevant edits invalidate review/acceptance after Ready, return to Draft first.

The sole normal integration entry is:

```powershell
pwsh -NoProfile -File ./eng/merge-pr.ps1 -Number <PR> -ExpectedHead <40-character-SHA>
pwsh -NoProfile -File ./eng/merge-pr.ps1 -Number <PR> -ExpectedHead <same-SHA> -Execute
```

Review the read-only plan before Execute. The entry pins the repository, validates
Issue/branch/title/evidence and actual protections/checks/reviews, re-reads before
writing, and submits one expected-head squash. It reads back the same PR/head and
merge commit/subject. A timeout or failed request is not retried into success. Inspect
unconfirmed or conflicting readback before further action; never rewrite main.

Do not call GitHub UI Merge, direct `gh pr merge`, connector merge or another merge
API as a normal alternative. This does not remove those server capabilities. There
is no admin bypass, automatic CI, force push, merge queue, rebase merge or branch
cleanup in this entry. Its failure is a blocker to that integration, not permission
to switch routes. Repair the cause and select only affected proof.

Main retains PR/squash, resolved-thread and force-push/deletion protection without an
unconditional required CI check. ADR-0061/0099 govern impact-scoped proof and reuse;
only an explicitly selected full/deep workflow runs it, and dependency review keeps
its existing readiness path filter. Evidence sufficiency is reviewed, not inferred
from a populated field, a green check, a new SHA or the merge tool's exit code.

After confirmed merge, synchronize clean local main by fast-forward and confirm the
Issue's intended closed/open state. Preserve unfinished work, branches and commits.
Use the workflow's bounded cleanup only after integration, necessary reflection and
permanent evidence retention are confirmed.
