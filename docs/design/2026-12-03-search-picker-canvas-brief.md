# Search picker Canvas consultation brief — December 3, 2026

Status: prepared for the explicitly requested Claude /design Canvas consultation; not sent,
not an accepted design. Issue536 / ADR0097 remain open/proposed. No new dependency or
production behavior is approved by this brief.

NeNe Commander is a keyboard-first Windows dual-pane file manager. Please create an
interactive design Canvas for a Telescope-inspired picker and a shared content preview,
then provide annotated states and a handoff. Preserve the existing semantic design system;
start with its current components/tokens when supplied. Do not create a competing brand.

The first picker source is the active pane's currently visible loaded items. Show that scope
explicitly: filters, hidden-item policy, ordering, partial listing and omitted counts still
apply. This is not all files on disk, recursive search or full-text search. Other sources use
commands, bookmarks and recent locations; keep source identity and label/category/path
clear. Commands retain their existing catalog, availability and execution path.

The query narrows candidates. Highlight matching text without changing spelling or path
identity. Show empty query, no matches, loading and explicit whole-query limit outcomes.
Do not call a bounded/unfinished result a complete global search or silently hide expensive
candidates. Numerical limits and final messages are still under measurement.

Selecting a candidate may preview its text/image through one shared preview lane. Preview
never launches a file. Use distinct states for loading, text/image, truncated/limited,
unsupported, missing/changed, denied, cancelled and failed. A stale image must not remain
labelled as the new selection. Include long paths, Japanese, English and Simplified Chinese.
Private bookmark destinations should not leak into unrelated detail surfaces.

Confirming a candidate enters a waiting state while the old preview actually releases its
resources. It dispatches the existing action only after fresh validation. While waiting,
show honest progress/cancellation; do not invent timeout success or enable duplicate submit.
Cancelling preserves the original pane selection/location. Normal window close drains
owned work and final settings; it can wait for an uninterruptible native call.

Keep existing / pane filter, Ctrl+P command palette and Ctrl+B bookmarks unchanged. The
new entry key is not accepted yet. The query is a native text editor: composition owns its
Enter/Escape/arrow events, clipboard and text navigation remain native. Define a clear focus
cycle among query, source, results and preview; cancellation returns to the owning pane.
Separate query typing from commands; do not introduce Telescope normal/insert modes.

Please show broad and narrow layouts, preview collapse/stacking, empty/error/waiting states,
light/dark/high contrast,100–300%DPI and full keyboard/screen-reader access. Include proposed
focus/selection treatment, status wording, semantic token mappings and responsive behavior.
No fixed final styling or key binding is approved in advance. Present options with reasons
where product semantics need a decision. No code, personal files or repository upload is
included; use synthetic names/paths. Return a reviewable Canvas URL and concrete handoff.
