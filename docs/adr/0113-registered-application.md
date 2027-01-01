# ADR-0113: Route a local shortcut to one registered application

Status: accepted by hide on 2027-01-01 for the scope below

Date: 2027-01-01

## Context

[#656](https://github.com/hideyukiMORI/NeNeCommander/issues/656) asks for
per-app reuse, launch and placement. Opening a file by association has no
contract to choose or move a running window. The global toggle in
[ADR-0112](0112-foreground-toggle.md) returns to a previous window, which
can belong to a different application.

## Decision

Use the existing settings document and editor for add, edit and remove.
Each record holds a validated local executable path, a unique chord, optional
placement and three independent booleans. Start with reuse enabled and both
placement switches disabled. Require a placement before enabling either.
Use KeyboardIntentMapper while Commander owns foreground and the file list
owns input. Reject conflicts including the global toggle. Preserve native
editing, composition, dialogs and repeat suppression. No launch on settings
load, change or focus.

One application request owns discovery, at most one explicit launch,
activation and optional placement. Coalesce pending requests for that path.
Identify candidates by exact executable and eligible top-level window
identity on the current user's interactive desktop. Prefer the most recently
active matching window. If identity or ordering is ambiguous, stop. If an
instance exists without an eligible window, wait within a bounded interval
then report unavailable. Never infer absence from a failed query.

| Reuse | Existing window | Request | Placement switch |
|---|---|---|---|
| On | Yes | Activate it | Apply on reuse |
| On | No instance | Start once | Apply on launch |
| Off | Either | Request a new instance | Apply on launch only for a proven new window |

Reuse the single Windows launch boundary. Keep ordinary file association
unchanged. Admit only the registered local executable, with no arguments,
command text, elevation, URI or PATH search. Bind placement to the proven
target. If a single-instance app forwards a new request, do not move an old
window on that basis. Distinguish launch, focus and placement outcomes.
Never retry a launch on timeout or denied activation.

Allow manual edits of monitor, offsets relative to its work area, width and
height in device-independent units. For capture, arm a one-shot countdown
from the selected record, let the user switch to the app and sample only
the foreground at expiry. Require an exact match before and after reading
its normal bounds. Preview the values and save only on explicit confirmation.
On mismatch, cancellation or timeout retain the old values. No window title,
handle or PID is persisted. On apply, resolve current monitor and DPI, check
bounds and arithmetic, and revalidate the live target immediately before
moving it. If the monitor disappeared or the rectangle no longer fits,
skip placement with a visible reason.

## Rejected alternatives

A basename can identify the wrong installation. Moving the next foreground
window can affect a different application. A second settings file would
bypass the existing validated publication and migration rules.

## Consequences

A new instance cannot be guaranteed. Application startup and foreground
restrictions can prevent activation. A stored path does not pin binary
identity across upgrades. Never silently substitute a similar executable.

## Migration and removal

Migrate older settings to an empty list through the existing schema owner.
Validate the entire bounded collection before exposing any mapping. Update
settings, mapper, launch contract and input documentation in one change.
Retire pending operations when their record or host is retired.

## Executable proof

No checker changes. Under ADR-0061/0099, cover all eight switch combinations
with and without a running app, invalid settings, conflict, key repeat,
concurrent startup, forwarded launch and denied activation. Use owned helper
windows to test multi-window choice, capture mismatch, handle reuse, negative
monitor origins, DPI changes, disconnect and unchanged placement when off.
