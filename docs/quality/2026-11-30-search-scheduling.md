# Search scheduling and work budgets — November 30, 2026

Issue: #536. Status: isolated synthetic experiments, not production or accepted limits.
[Proposed ADR0097](../adr/0097-bounded-search-selection-and-preview.md) remains proposed.
All original sources/results are under D:/NeNeCommander/evidence/search-design-20261130;
outputs remain in the corresponding D:/NeNeCommander/outputs/search-design-20261130 folders.

## Incremental rank cursor44 / run45

A new copy retains baseline13 unchanged apart from a partial declaration and renamed
unused Main. The new cursor pauses KMP fallback, greedy subsequence admission, scratch
initialization and descending minimum-window DP. Each tick performs at most one scalar
span comparison; phase changes, candidate admission, result storage and completion also
consume ticks. Query scratch is reused across candidates and reset before every DP.
This prevents a zero-comparison path from processing unbounded candidates in one slice.

Original45 passes 771,346 assertion evaluations. It compares 7,905 short binary-alphabet
pairs against the independent brute oracle and baseline at four slice sizes (1,2,7,128),
including exact DP/fast-comparison counts. Another132 selected Unicode pairs exercise
scratch reuse. All72 cancellation positions across six match phases are checked in one
two-candidate sequence. Pending work that observes cancellation becomes terminal and
cannot expose Values. This is serialized between-call cancellation, not concurrent
host delivery. Complete jobs do not invalidate their result on a later token change;
the generation owner must still reject stale publication and action admission.

Readback46 matches all six inputs and independently verifies the baseline's two-only
edits and constant work counts across27 measured rounds. Independent read-only review49
finds no required algorithm correction, with the limits above. Restore/build/run exit0,
build0warnings/errors. Exact command:
`pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261130/run-ranking-slices-45.ps1`.
Original stages45 retain expanded arguments, child tiering/PGO controls, times and exits.
Output remains at D:/NeNeCommander/outputs/search-design-20261130/ranking-slices-44.

## Local measurements and their limits

These are three synchronous rounds per dataset/budget on the local machine after
warmup, with tiered compilation/PGO disabled in the child only. Fixed dataset/order,
ordinary machine contention and GC remain. They do not include real scheduling delay.

| Dataset, at 2,048 ticks/slice | Total ticks / comparisons | Total median | Largest observed slice | Job allocation / slice allocation |
| --- | ---: | ---: | ---: | ---: |
|10,000 representative prefix matches |100,001 /70,000 |0.7579ms |0.0201ms |280,320B /0B |
|10,000 representative gapped matches |3,240,001 /3,120,000 |28.7806ms |0.0674ms |280,312B /0B |
|100 maximum-length gapped names |53,274,101 /53,260,700 |441.8070ms |0.1444ms |3,600B /0B |

Budgets256 and8192 are also retained; none is a selected product default. Earlier14
medians were16.7072ms and269.9859ms for the two gapped datasets. Those are different
invocations, not an interleaved paired benchmark. The incremental mechanism has overhead;
these observations do not claim an overall speed improvement or guaranteed time limit.

Job creation includes the result array and query scratch, reported separately from
Advance execution. Candidate/query preparation, UTF-16 admission, sorting/final result
order, top results, highlights, UI and actual concurrency are outside these slices.
Allocated bytes are cumulative on the calling thread, not peak/live/native memory.
At most one comparison per tick is a work bound, never a wall-clock guarantee.

## Total-work admission47 / run48

A separate copy adds an optional positive total-tick budget. Cancellation observed at
entry takes precedence; at exhaustion the job returns terminal WorkLimitReached and
exposes no incomplete result array. An exact sufficient budget finishes; one fewer tick
does not. If Advance returns exactly at the cap, it may still report Pending; the next
Advance observes WorkLimitReached without another tick. This explicitly preserves a
distinction between query incompleteness and no
matches. No candidate is silently skipped to make the query appear complete.

Original48 passes68,222 assertions across465 short binary pairs, with2,790 complete and
2,790 work-limited combinations, three slice sizes and exact/one-short boundaries. A
10,000-candidate batch with a10,000-tick cap stops after1,428 candidates and exposes no
result. Numeric values are experimental inputs, not accepted UX/defaults. Whole-snapshot
admission also checks count, per-name/query UTF-16 length and cumulative units before
preparation, including exact/over boundaries and subtraction-based overflow safety.

This copy retains strict malformed-UTF16 rejection only as an experimental admission
case. It must not become product policy: the existing pure path parser can preserve
unpaired units. The subsequent lossless51/52 investigation in
[highlight evidence](2026-11-30-search-highlights.md) addresses that semantic gap.
No source entry may be silently removed; the final policy must preserve its exact text.

Readback50 matches all six inputs and the original result. Restore/build/run exit0,
build0warnings/errors. Exact command:
`pwsh -NoProfile -File D:/NeNeCommander/evidence/search-design-20261130/run-ranking-budget-48.ps1`.
Original source47/prepared47/stages48/result48 remain; output is ranking-budget-47.
No broad product tests, product build, dependency or remote write were performed.

## Remaining acceptance

Choose complete-query publication with a distinct work-limit outcome for further ADR
work; do not display a partial order as complete, and do not reuse an older query's
results as current. Source admission and preparation bounds remain separate from
per-query work. Numerical limits, preparation scheduling, result selection/sorting,
actual lane scheduling and current-generation integration still require proof. No
product responsiveness, memory or architectural acceptance is inferred from these
isolated models. Preserve all earlier successful and failed evidence without rerunning
unchanged units simply for a later workflow stage.

Independent read-only review54 finds no required correction for47/48 and51/52 within
their declared scope. Admit is a separate pure function and is not enforced by the
SliceJob constructor. Production integration must bind admission and preparation to
the same immutable source; this composition is still unproved. Cumulative text counts
candidate UTF-16 units only, with the query bound separate. Experiments48 and52 are
separate: no combined lossless-tokenizer/budget pipeline or real provider/WinUI proof
is implied. The same review confirms the exact-limit-next-call observation noted above.
