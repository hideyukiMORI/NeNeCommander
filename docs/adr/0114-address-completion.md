# ADR-0114: Complete an address without navigating

Status: accepted by hide on 2027-01-01 for the scope below

Date: 2027-01-01

## Context

[Issue #673](https://github.com/hideyukiMORI/NeNeCommander/issues/673) calls for
folder suggestions while editing. [ADR-0044](0044-address-input-through-pane-navigation.md)
originally excluded completion. This decision replaces that exclusion and the
Tab and arrow handling in AddressEntry. Submission and cancellation are unchanged.

## Decision

Use both listed panes and existing bookmarks. For a typed absolute parent,
allow one bounded, nonrecursive observation via the existing directory read
port under the address owner. Parse only the parent for suggestions. Admit
Windows local paths on verified fixed disks and reject reparse traversal.
Use the existing drive and directory lease checks. UNC, mapped network drives
and WSL receive no speculative enumeration. No global index or stored history.
Only a submitted address triggers pane navigation.

Keep native text in the single editor. Filter on the final segment, rank prefix
matches above fuzzy matches, and draw only an appendable suffix at an unselected
end caret. Suppress suggestions during composition. Tab and pointer acceptance
fill the path. Unmodified arrows change the candidate. Enter uses an explicitly
chosen candidate or the draft. Escape discards the draft. Native text commands
and other contexts keep their existing routes.

On 2027-01-01 hide requested WSL distributions and drive letters on clearing
the field. Reuse Ctrl+G discovery without opening the Locations scope. List
drives followed by registered WSL names in Ctrl+G order. A short distribution
name filters these cached roots. No WSL directory is read automatically.
Only fixed drives are probed for readiness and labels. Select the first root.
Tab or click fills the root, Enter submits it through the usual address route.

A window-owned work lane coalesces requests, ignores obsolete observations and
drains on shutdown. Candidate reads never replace a pane or change selection.
A failed observation still permits direct text entry.

## Consequences

Reading only an admitted direct parent bounds work and avoids crawling a tree.
Cached remote suggestions can be incomplete. Enumerating every provider on
each keystroke would start unintended remote access. Navigating to preview a
candidate would change pane history and selection before confirmation.
