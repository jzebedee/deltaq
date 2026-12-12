# Consolidation worklog

Consolidating old branches and stashes onto the modernized tree (`consolidate-bench`), then fuzzing the result.

## Method

- **Baseline:** frozen worktree `../deltaq-wt/baseline` at `consolidate-bench` `214df80` (library sources identical to `bump-deps` `64106f4`).
- **Candidates:** each is ported onto `consolidate-bench` as a local branch `cand/<name>` (worktree `../deltaq-wt/<name>`), then measured.
- **A/B harness:** `bench/scripts/ab.sh <name> <candidate-root> <filter> [disasm-depth] [asm-filter]` runs `AbBenchmarks` on net11.0
  with two BenchmarkDotNet jobs (`baseline`, `candidate`) whose `DeltaQRoot` MSBuild property points at each tree.
  Columns: Mann-Whitney (3%) vs baseline, `MemoryDiagnoser`, `DisassemblyDiagnoser` (conditional branches counted by
  `bench/scripts/asm_branches.py`). Results are saved in `bench/results/<name>/`.
- **Viable** = builds, all tests pass, and on net11.0 at least one of: Mann-Whitney `Faster` with no `Slower`; lower
  Allocated; fewer conditional branches in hot methods' JIT asm. Otherwise dropped as ineffective, or as superseded when
  the current tree already contains the change or an equivalent.
- BenchmarkDotNet 0.15.8 cannot run net11.0 jobs (`GetRuntimeVersion not implemented for NotRecognized`), so the bench
  project uses 0.16.0-preview.2.

## Inventory and verdicts

Verdicts: **kept** (branch retained), **superseded**, **ineffective**, **pending** (being ported/measured).

### Branches

| Branch | Content | Verdict | Evidence |
|---|---|---|---|
| `zstd` | merged into master | superseded | 0 commits not in master |
| `fix_benchmarks` | merged into master | superseded | 0 commits not in master |
| `fuzzing_fixes` | merged into master | superseded | 0 commits not in master |
| `dev` | `c335d9d` brace formatting | superseded | ancestor of `consolidate-bench` |
| `white-icon-bg` | icon contrast (`dq.png`/`dq.svg`) | superseded | `git diff master white-icon-bg -- assets` is empty; master has it as `3ed6dcc` |
| `toolkit` | Utility wrapper project (2021-03) | superseded | replaced by `DeltaQ.Utility.Memory` + CommunityToolkit.HighPerformance |
| `bznew` | bundled BZip2 + CRC rework (2021-02) | superseded | BZip2 comes from the SharpZipLib package |
| `vcdiff` | VCDIFF stubs on the 2017 `deltaq/` layout | ineffective | stubs only, no implementation; layout predates the rewrite |
| `intrinsic_ilog2` / `simd-experiments` | same tip `34571ea`: `BsDiffSearchBenchmarks` (match-length variants) | pending | see `cand/bsdiff-matchlength` |
| `perf` | 45-commit perf series (LDSS, Patch vectorization, Diff, AdaptiveSuffixSort) | pending | split into candidates below |
| `perf_breakup_sort_typeBstar` | perf base + `sort_typeBstar` broken into methods | pending | `cand/ldss-breakup` |
| `perf_breakup_sort_typeBstar_construct_SA` | above + `construct_SA` breakup | pending | `cand/ldss-breakup` |

### Stashes

| Stash | Content | Verdict | Evidence |
|---|---|---|---|
| `@{0}` dev WIP | BsDiff throw helpers, ROS `ReadPackedLong`, LICENSE year/URL | pending | split into `cand/bsdiff-patch`, `cand/bsdiff-diff`, `cand/license` |
| `@{1}` zstd | `DeltaQ.Zstd` `PatchFromCompressor`: zstd CLI C code pasted into C#, half-translated | ineffective | does not compile (C syntax, undefined `prefs`/`ress`); no measurable change |
| `@{2}` perf | `.vscode`, launch settings, an AOT exe and sample inputs | ineffective | no library code |
| `@{3}` master | early `CreateCore` extraction in `Diff.cs` + 25 MB of `.tar` bench inputs | superseded | `perf` `2843dee` is the finished form, evaluated in `cand/bsdiff-diff` |
| `@{4}` zero_alloc_sais | untracked early `GoSAIS.cs`; `Ref<T>` unsafe `ReadOnlySpanOffsetAccessor`; commented-out Rust in `Diff.cs`; bench files | pending | GoSAIS copy superseded (committed `GoSAIS.cs` evolved past it); accessor → `cand/unsafe-offset-accessor` |
| `@{5}` intrinsic_ilog2 | `ILOG_LOOKUP` define toggles; commented-out Rust in `Diff.cs`; bench files | superseded | define split present in current `Utils.cs`/`SsSort.cs`; Rust block is a comment |
| `@{6}` simd-experiments | commented-out Rust in `Diff.cs`; bench files | ineffective | comment only; bench covered by `cand/bsdiff-matchlength` |
| `@{7}` master 2021-02 | bench reports, publish profiles | ineffective | no library code |
| `@{8}` dq2 | `.vscode`, launch settings | ineffective | no library code |
| `@{9}` dq2 | vendored `MemoryOwner`/`ObjectMarshal` in Utility.Memory | superseded | CommunityToolkit.HighPerformance package |
| `@{10}` dq2 | bundled BZip2 rewrite | superseded | SharpZipLib package |
| `@{11}` dq2 | Utility.Memory `Index`/`Range`/nullable polyfills, test reformatting | superseded | Polyfill package; Diff/Patch/SAIS/SpanExtensions lines already present (69/102, 58/69, 116/140, 29/29) |
| `@{12}`, `@{13}` deltanew_netstandard2.0 | early "caller owns A/B" + `CalculateIndex` breakup in `DivSufSort`; SAIS tweaks; `findings.7z` | superseded | finished forms are `perf` `246de40` and the breakup branches |
| `@{14}` bench_perf | 193 AFL findings files | pending | reused as fuzz seed corpus, then dropped |
| `@{15}` bench_perf | LDSS inlining/accessor work (2021-12) | superseded | 78/94 added lines already in current tree; rest replaced by later `TdPAStarAccessor` |
| `@{16}`–`@{18}` deltanew_libdivsufsort | first LibDivSufSort `Utils.cs` port, packaged nupkgs | superseded | full LDSS implementation in current tree |
| `@{19}`–`@{21}` deltanew | 2021-02 SAIS/BsDiff/PackedLong on the old layout | superseded | SAIS and BsDiff rewritten since |
| `@{22}` span-core, `@{23}` master | 2017–2018 `deltaq/` layout BsDiff/SAIS | superseded | pre-rewrite lineage |

## Findings

- **LDSS bucket use-after-return (bug in current tree):** `DivSufSort.sort_typeBstar` rents `A`/`B` with
  `using var owner = SpanOwner<int>.Allocate(...)` and returns spans over them in `SortTypeBstarResult`; the arrays go
  back to `ArrayPool` before `construct_SA` reads them. Any concurrent rent of the same pool bucket can corrupt the
  suffix array. `perf` `246de40` ("Caller controls lifetime of A,B") fixes it.

## Candidates

Each candidate is a local branch `cand/<name>`. Stacked candidates are measured against their parent branch, so
each row isolates one change. Full reports: `bench/results/<name>/report.md`, branch tables: `branches.md`.

| Candidate | Source | Parent (baseline) | Status |
|---|---|---|---|
| `cand/ldss-bucket-lifetime` | `perf` `246de40` | `consolidate-bench` | **kept** |
| `cand/ldss-perf` | `perf` `a20fc8c 77fdcba bb6892c d062afa fbce270 06c511c` + SA indexing from `246de40` | `cand/ldss-bucket-lifetime` | pending confirmation |
| `cand/ldss-breakup` | `perf_breakup_sort_typeBstar[_construct_SA]` refactors | `cand/ldss-perf` | pending (variant without `AggressiveOptimization` queued) |
| `cand/unsafe-offset-accessor` | `stash@{4}` `Ref<T>` accessor, applied to `TdPAStarAccessor` | `consolidate-bench` | pending confirmation |
| `cand/bsdiff-patch` | `perf` Patch commits + `stash@{0}` Patch parts | `consolidate-bench` | pending |
| `cand/bsdiff-diff` | `perf` Diff commits + `stash@{0}` Diff parts | `cand/bsdiff-patch` | pending |
| `cand/bsdiff-matchlength` | AVX2 match length from `intrinsic_ilog2` `34571ea` | `consolidate-bench` | pending |
| `cand/adaptive-sort` | `perf` `1e2ba9e 76da094 81d2e57` | `consolidate-bench` | pending |

### `cand/ldss-bucket-lifetime` — kept

Correctness fix (see Findings). On LDSS, Mann-Whitney marks it `Faster` on random-256 (131.5 → 101.0 µs),
random-4K (201.1 → 181.9 µs) and random-32K (770.0 → 676.0 µs); 1M inputs are `Same`, nothing is `Slower`.
SAIS/GoSAIS, unaffected by the change, are `Same` everywhere (a control). Conditional branches in LDSS: 2383 → 2376.

### `cand/ldss-perf`

Against `cand/ldss-bucket-lifetime`: random-1M `Faster` (32.3 → 27.4 ms, 0.85); random-256, random-32K and
repetitive-1M `Same`; random-4K `Slower` (176.7 → 195.3 µs, 1.11). Conditional branches: 1093 → 977 (−116), mostly
`tr_introsort` (430 → 387), `ss_mintrosort` (405 → 368) and `divsufsort` (74 → 47). The random-4K result needs a
3-launch confirmation (see below). The port turns `TrStack.Push`'s `Trace.Assert` into `Debug.Assert`, as in the source.

### `cand/ldss-breakup`

Against `cand/ldss-perf`: `Slower` on random-256 (1.18), random-4K (1.16) and random-32K (1.09); 1M inputs `Same`.
Conditional branches 1009 → 1012. The breakup puts `[MethodImpl(AggressiveOptimization)]` on `sort_typeBstar`, which
opts it out of tiered compilation and dynamic PGO; a variant without it is queued to check the refactor on its own.

### `cand/unsafe-offset-accessor`

Against `consolidate-bench`: speed `Same` on 4 of 5 inputs, random-4K `Slower` (1.15). Conditional branches
1094 → 1028 (`ss_mintrosort` 405 → 340: bounds checks removed). Uses `MemoryMarshal.GetReference` + `Unsafe.Add`
on net*, which contradicts the README's "100% safe, managed code".

### Measurement noise

random-4K came out `Slower` for three different candidates while other small inputs did not, and each job runs
in one process (`LaunchCount=1`). Disputed small-input results are re-run with `--launchCount 3`.
