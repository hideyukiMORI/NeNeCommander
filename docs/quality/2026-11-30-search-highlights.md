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

## Lossless UTF-16 search labels51 /52 — November 30, 11:12 JST

The existing FileSystemPath parser has no blanket surrogate-pair validation. A read-only
call to its existing normal Domain DLL confirms six synthetic paths, including lone
high/low units and valid pairs, are accepted with the same canonical code units. Source
hashes match the inspected search worktree. This is pure-parser behavior, not a native
filesystem test, and no file with such a name was created or read. Microsoft describes
[String](https://learn.microsoft.com/en-us/dotnet/api/system.string?view=net-10.0) as a
sequence of UTF-16 code units; scalar validity must not be assumed merely from its type.

A separate immutable copy of23 changes only its class/Main declarations and tokenizer
fallback: a valid scalar remains one token; an unpaired original UTF-16 unit becomes
one opaque token, preserving its exact source slice. It is never replaced by U+FFFD,
normalized, dropped or re-parsed into a different path. Query units follow the same
rule. An isolated query half does not match within a valid surrogate pair, which is a
deliberate distinction from raw code-unit Contains on malformed queries. Earlier BCL
agreement was limited to its declared well-formed alphabet, not all possible strings.

Original52 passes65,028 assertions: the directly affected original44,812 highlight
checks,11,137 pairs over a six-token alphabet (candidate length up to3 input tokens,
query up to2), nine explicit raw-unit/pair/replacement cases and six pure-parser cases.
The independent oracle tokenizes with char surrogate-pair tests and enumerates all
matches; the implementation uses Rune status and the existing DP/fast paths. Display
ranges remain original BCL grapheme ranges; valid pairs are not split. Different
unpaired units and an actual U+FFFD remain distinct. This is finite synthetic proof,
not universal Unicode, native glyph/IME, on-screen layout or performance acceptance.

Run52 rebuilds only the standalone helper because its tokenizer changed; it reuses
all unchanged product binaries. Restore/build/run exit0, build0warnings/errors.
Readback53 matches all five helper inputs plus the Domain DLL and verifies the exact
three textual edits from23. Exact command:
`pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261130/run-ranking-utf16-52.ps1`.
Original source51/prepared51/stages52/result52 remain; output is ranking-utf16-51.
The inherited runner's short scope label still mentions highlight proof; the original
JSON and this record explicitly include the read-only pure-parser invocation.

Engineering consequence: preserve captured label text for matching instead of adopting
prototype47's whole-source invalid-Unicode rejection. File-content byte decoding is a
separate strict encoding boundary; this label policy does not relax it or authorize
lossy JSON/settings persistence. Product generation/action qualification remains exact
object ownership regardless of how an unrenderable unit appears on screen.

Independent read-only review54 finds no required correction in51/52. It confirms the
three-only source edits and stresses that52 is separate from total-budget48: no
combined pipeline, content provider or WinUI rendering proof is claimed.
