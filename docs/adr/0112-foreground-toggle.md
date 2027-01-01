# ADR-0112: Register one foreground toggle per Commander host

Status: accepted by hide on 2027-01-01 for the scope below

Date: 2027-01-01

## Context

[#552](https://github.com/hideyukiMORI/NeNeCommander/issues/552) requires
one configurable chord even when another app owns focus. Window-local routing
cannot receive that request. The second press should return focus to the
specific previous window. Hiding Commander can strand pending user input.

## Decision

Persist an optional chord, initially disabled, in the existing settings
document. Offer set, change and clear. Validate through the shared key
declarations and reject reserved keys, bare typing keys and clashes with
existing or configured commands. One Windows adapter owns RegisterHotKey
with repeat suppression and the matching unregister for the host lifetime.
Use a fresh registration ID on replacement. Ignore retired messages.
Reserve the replacement before committing settings, retain the old binding
on conflict and retire the provisional one on save failure. Report a failed
startup registration as inactive. Never steal another process's chord.

Route only the current registration through the host's single activation
owner. Serialize transitions. On an external press, capture the eligible
foreground window before restoring Commander. Confirm foreground ownership
before remembering a return target or restoring existing modal/editor/list
focus. Preserve maximized state, in-progress work and input. Repeated presses
while a transition is pending do nothing.

On a press while Commander owns foreground, consume the return target once.
Recheck its live window instance, process lifetime, desktop and eligibility.
A handle and PID alone cannot prove the same window. Invalidate on destruction,
ambiguous reuse, manual departure or shutdown. With no valid target or on
foreground denial, report the failure and leave the current window usable.
A new external invocation replaces any prior target.

## Rejected alternatives

Global keyboard hooks observe unrelated input. Synthetic keys and permanent
topmost state interfere with other apps. Cycling the Z order can target an
unrelated window.

## Consequences

Windows may refuse activation. No elevation, focus-stealing workaround,
tray or auto-start. External app shortcuts under #656 remain local.

## Migration and removal

Extend the single settings schema with disabled defaults on migration.
Wire host startup, settings commit, keyboard documentation and shutdown
together. Release all registrations before retiring the host.

## Executable proof

No checker changes. Under ADR-0061/0099, cover settings round-trip and
migration, mapper conflicts, registration rollback, stale messages,
repeat, foreground denial and target recreation. Test the native round
trip with two owned windows, including minimization, modal input, DPI
changes, a busy operation and unregister on exit.
