# Search highlight investigation — November 30, 2026

Issue: #536. Status: isolated synthetic display-alignment experiment, not product UI.

Source23 retains source13's ranking implementation and adds alignment reconstruction
inside its chosen minimum window. It greedily takes the earliest following matching
scalar at each step. A separate exhaustive oracle enumerates all increasing matching
positions, chooses minimum span then earliest start then lexicographically earliest
alignment. All7,905 binary candidate/query pairs (length7/4 maximum) agree. The previous
rank oracle also agrees; unchanged performance measurements are not rerun.

Matched scalar positions are converted to original UTF-16 offsets and expanded using
StringInfo's grapheme boundaries. Adjacent/overlapping ranges merge. Fifteen explicit
examples cover combining-base and combining-mark matches, supplementary emoji, a
joined family emoji, skin tone, flag, keycap, Japanese/Chinese, gapped versus a later
contiguous match, normalization distinction, empty query and no match. Every range is
within the original text, ordered, disjoint and ends on complete grapheme boundaries;
every matched scalar is covered. Deliberately split combining/supplementary ranges
are rejected by the checker. The highlight does not rewrite the text or path.

Run24 passes44,812 assertion evaluations, build0warnings/errors, exit0. This is limited
to the named binary universe and examples, not all Unicode or arbitrary sequences.
The BCL segmentation behavior is that of the pinned local runtime. RTL shaping, fonts,
ligatures, truncation/ellipsis mapping, WinUI rendering, accessibility, layout cost,
full query lifetime and actual provider names remain unproved. No timing/allocation
threshold, decoder, native input or product behavior is claimed.

Exact command:
`pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261130/run-highlight-24.ps1`.
Original prepared23 hashes, source23, expanded arguments/times/exits in stages24 and
result24/stderr remain in that evidence directory. Outputs are retained in
D:/NeNeCommander/outputs/search-design-20261130/highlight-23. Restore used the empty
NuGet source list and pinned SDK; no new dependency or product build/test/CI ran.

The related proposed ADR0097 records source/action/owner decisions while keeping
acceptance contingent on bounded native/provider/host proof and the design handoff.
The existing row-open mechanism was read, not changed or newly tested: it qualifies
the exact PaneSnapshot and VisibleEntries membership before the sole reducer's
selection transition and existing OpenFocused. Its use by a picker needs an explicit
semantic extension and actual integration proof; it is not already an enabled route.
