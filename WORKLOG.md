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
| `intrinsic_ilog2` / `simd-experiments` | same tip `34571ea`: `BsDiffSearchBenchmarks` (match-length variants) | superseded | best variant ported as `cand/bsdiff-matchlength`: 1.56× slower than the BCL's `CommonPrefixLength` |
| `perf` | 45-commit perf series (LDSS, Patch vectorization, Diff, AdaptiveSuffixSort) | ported, then deleted | kept parts live on in `cand/ldss-bucket-lifetime`, `cand/ldss-perf`, `cand/bsdiff-patch`, `cand/adaptive-sort`; Diff part ineffective (`cand/bsdiff-diff`); its micro-benchmarks and AFL-era BsDiff fuzzing are replaced by `bench/` A/B and `fuzz/` |
| `perf_breakup_sort_typeBstar` | perf base + `sort_typeBstar` broken into methods | ineffective | `cand/ldss-breakup`: slower, more branches |
| `perf_breakup_sort_typeBstar_construct_SA` | above + `construct_SA` breakup | ineffective | `cand/ldss-breakup`: slower, more branches |

All listed branches above are deleted. `master`, `modern-net` and `bump-deps` are untouched.

### Stashes

| Stash | Content | Verdict | Evidence |
|---|---|---|---|
| `@{0}` dev WIP | BsDiff throw helpers, ROS `ReadPackedLong`, LICENSE year/URL | ported | Patch parts kept in `cand/bsdiff-patch`; Diff parts in `cand/bsdiff-diff` (ineffective); LICENSE in `cand/license-update` |
| `@{1}` zstd | `DeltaQ.Zstd` `PatchFromCompressor`: zstd CLI C code pasted into C#, half-translated | ineffective | does not compile (C syntax, undefined `prefs`/`ress`); no measurable change |
| `@{2}` perf | `.vscode`, launch settings, an AOT exe and sample inputs | ineffective | no library code |
| `@{3}` master | early `CreateCore` extraction in `Diff.cs` + 25 MB of `.tar` bench inputs | superseded | `perf` `2843dee` is the finished form, evaluated in `cand/bsdiff-diff` |
| `@{4}` zero_alloc_sais | untracked early `GoSAIS.cs`; `Ref<T>` unsafe `ReadOnlySpanOffsetAccessor`; commented-out Rust in `Diff.cs`; bench files | ported | GoSAIS copy superseded (committed `GoSAIS.cs` evolved past it); accessor kept as `cand/unsafe-offset-accessor` (branch only) |
| `@{5}` intrinsic_ilog2 | `ILOG_LOOKUP` define toggles; commented-out Rust in `Diff.cs`; bench files | superseded | define split present in current `Utils.cs`/`SsSort.cs`; Rust block is a comment |
| `@{6}` simd-experiments | commented-out Rust in `Diff.cs`; bench files | ineffective | comment only; bench covered by `cand/bsdiff-matchlength` |
| `@{7}` master 2021-02 | bench reports, publish profiles | ineffective | no library code |
| `@{8}` dq2 | `.vscode`, launch settings | ineffective | no library code |
| `@{9}` dq2 | vendored `MemoryOwner`/`ObjectMarshal` in Utility.Memory | superseded | CommunityToolkit.HighPerformance package |
| `@{10}` dq2 | bundled BZip2 rewrite | superseded | SharpZipLib package |
| `@{11}` dq2 | Utility.Memory `Index`/`Range`/nullable polyfills, test reformatting | superseded | Polyfill package; Diff/Patch/SAIS/SpanExtensions lines already present (69/102, 58/69, 116/140, 29/29) |
| `@{12}`, `@{13}` deltanew_netstandard2.0 | early "caller owns A/B" + `CalculateIndex` breakup in `DivSufSort`; SAIS tweaks; `findings.7z` | superseded | finished forms are `perf` `246de40` and the breakup branches |
| `@{14}` bench_perf | 193 AFL findings files | ported | deduplicated with `test/assets` into `fuzz/seeds/suffixsort` (178 files ≤ 64 KiB) |
| `@{15}` bench_perf | LDSS inlining/accessor work (2021-12) | superseded | 78/94 added lines already in current tree; rest replaced by later `TdPAStarAccessor` |
| `@{16}`–`@{18}` deltanew_libdivsufsort | first LibDivSufSort `Utils.cs` port, packaged nupkgs | superseded | full LDSS implementation in current tree |
| `@{19}`–`@{21}` deltanew | 2021-02 SAIS/BsDiff/PackedLong on the old layout | superseded | SAIS and BsDiff rewritten since |
| `@{22}` span-core, `@{23}` master | 2017–2018 `deltaq/` layout BsDiff/SAIS | superseded | pre-rewrite lineage |

All 24 stashes are dropped (`git stash clear`).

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
| `cand/ldss-perf` | `perf` `a20fc8c 77fdcba bb6892c d062afa fbce270 06c511c` + SA indexing from `246de40` | `cand/ldss-bucket-lifetime` | **kept** |
| `cand/ldss-breakup` | `perf_breakup_sort_typeBstar[_construct_SA]` refactors | `cand/ldss-perf` | ineffective (slower) |
| `cand/ldss-breakup-noao` | `cand/ldss-breakup` without `AggressiveOptimization` (measurement variant) | `cand/ldss-perf` | ineffective (slower) |
| `cand/unsafe-offset-accessor` | `stash@{4}` `Ref<T>` accessor, applied to `TdPAStarAccessor` | `consolidate-bench` | **kept as branch only** (viable by codegen; unsafe, not integrated) |
| `cand/bsdiff-patch` | `perf` Patch commits + `stash@{0}` Patch parts | `consolidate-bench` | **kept** |
| `cand/bsdiff-diff` | `perf` Diff commits + `stash@{0}` Diff parts | `cand/bsdiff-patch` | ineffective |
| `cand/bsdiff-matchlength` | AVX2 match length from `intrinsic_ilog2` `34571ea` | `consolidate-bench` | superseded (slower than BCL) |
| `cand/adaptive-sort` | `perf` `1e2ba9e 76da094 81d2e57`, cutoffs retuned | `consolidate-bench` | **kept** |
| `cand/license-update` | `stash@{0}` LICENSE.md (copyright years, RPL-1.5 URL) | `consolidate-bench` | **kept** (documentation, not a perf change) |

### `cand/ldss-bucket-lifetime` — kept

Correctness fix (see Findings). On LDSS, Mann-Whitney marks it `Faster` on random-256 (131.5 → 101.0 µs),
random-4K (201.1 → 181.9 µs) and random-32K (770.0 → 676.0 µs); 1M inputs are `Same`, nothing is `Slower`.
SAIS/GoSAIS, unaffected by the change, are `Same` everywhere (a control). Conditional branches in LDSS: 2383 → 2376.

### `cand/ldss-perf` — kept

Against `cand/ldss-bucket-lifetime`, single launch: random-1M `Faster` (32.3 → 27.4 ms, 0.85); random-256,
random-32K and repetitive-1M `Same`; random-4K `Slower` (176.7 → 195.3 µs, 1.11). Re-run with `--launchCount 3`
on the small inputs (`ldss-perf-confirm`): random-256 `Faster` (184.5 → 130.1 µs), random-4K `Faster`
(213.3 → 171.3 µs), random-32K `Faster` (823.4 → 748.0 µs). Conditional branches 1093 → 977 (−116), mostly
`tr_introsort` (430 → 387), `ss_mintrosort` (405 → 368) and `divsufsort` (74 → 47). The port turns `TrStack.Push`'s
`Trace.Assert` into `Debug.Assert`, as in the source.

### `cand/ldss-breakup` and `cand/ldss-breakup-noao` — dropped (ineffective)

`cand/ldss-breakup` against `cand/ldss-perf`: `Slower` on random-256 (1.18), random-4K (1.16) and random-32K (1.09);
1M inputs `Same`; conditional branches 1009 → 1012. It adds `[MethodImpl(AggressiveOptimization)]` to
`sort_typeBstar`, which opts out of tiered compilation and dynamic PGO, so a variant without the attribute was
measured: `Slower` on random-1M (1.27), random-256 (1.36), random-32K (1.14) and random-4K (1.08); branches
1002 → 1030. Breaking `sort_typeBstar`/`construct_SA` into methods costs speed with or without the attribute.

### `cand/unsafe-offset-accessor` — kept as a branch, not integrated

Against `consolidate-bench`, single launch: speed `Same` on 4 of 5 inputs, random-4K `Slower` (1.15). With
`--launchCount 3` on the small inputs: `Same` on all three (0.98, 0.98, 1.01). Conditional branches 579 → 504
(`ss_mintrosort` 338 → 263: bounds checks removed). It uses `MemoryMarshal.GetReference` + `Unsafe.Add` on net*,
which contradicts "100% safe, managed code" in the README and in the `DeltaQ` package description. Decision (user):
keep the branch, leave it out of the consolidated tree and the fuzzing.

### `cand/bsdiff-patch` — kept

Against `consolidate-bench` (`bsdiff_apply`): random-1M `Faster` (9.64 → 8.99 ms, 0.93); other inputs `Same`
(repetitive-1M 0.94, inside the 3% equivalence band at alpha 1e-5). Conditional branches 230 → 202
(`ApplyInternal` 153 → 125). The vectorized add uses safe `System.Numerics.Vector<byte>`; no unsafe code.

### `cand/bsdiff-diff` — dropped (ineffective)

Against `cand/bsdiff-patch` (`bsdiff_create`): `Same` on all inputs, allocations equal. Conditional branches
309 → 392: `Create` drops 306 → 241, but the new non-inlined `CreateCore` adds 151. The `scsc` bound fix from `perf`
`bd2b3cf` is not needed: the current tree already guards that access. Patches are byte-identical to
`consolidate-bench` output (60 input pairs).

### `cand/bsdiff-matchlength` — dropped (superseded)

Against `consolidate-bench` (`bsdiff_create`): random-1M `Slower` (85.0 → 132.0 ms, 1.56), random-4K `Slower`
(1.29), rest `Same`. The branch total in `Create` falls 309 → 291 only because `MatchLength` stops inlining and its
branches move out of the disassembled scope. `MemoryExtensions.CommonPrefixLength` (already used) is vectorized in the
BCL and supersedes the 2022 AVX2 loop.

### `cand/adaptive-sort` — kept

The `perf` version picked SAIS ≤ 256 B, GoSAIS ≤ 32 KiB, LibDivSufSort above. A size sweep
(`suffixsort-size-sweep` plus the `ldss-bucket-lifetime` run; candidate-job means, net11.0) shows those cutoffs
are wrong on both counts:

| Input | SAIS | GoSAIS | LibDivSufSort |
|---|---|---|---|
| random-256 | 4.33 µs | 3.85 µs | 100.95 µs |
| random-1K | 14.61 µs | 13.83 µs | 164.91 µs |
| random-2K | 30.02 µs | 25.11 µs | 328.14 µs |
| random-4K | 103.81 µs | 80.35 µs | 181.89 µs |
| random-8K | 217.07 µs | 187.34 µs | 265.07 µs |
| random-16K | 447.43 µs | 398.91 µs | 432.82 µs |
| random-32K | 1,338.84 µs | 1,259.39 µs | 676.04 µs |
| random-64K | 3,298.47 µs | 2,807.91 µs | 1,578.81 µs |
| random-1M | 49,138.13 µs | 47,085.38 µs | 26,305.08 µs |

GoSAIS beats SAIS at every size, and beats LibDivSufSort up to 8 KiB (crossover 8–16 KiB). The candidate makes
`AdaptiveSuffixSort` an `ISuffixSort` (GoSAIS ≤ 8 KiB, else LibDivSufSort) that the CLI uses by default; the CLI also
gains `--suffix-sort adaptive|gosais` and `--quiet`. A/B of the CLI default sort (`cli_default_sort`: LibDivSufSort
on the baseline, `AdaptiveSuffixSort` on the candidate), `--launchCount 3`: random-256 `Faster` (153.1 → 4.5 µs),
random-4K `Faster` (203.0 → 81.5 µs), random-8K `Faster` (293.0 → 199.7 µs); random-16K, random-32K, random-1M `Same`.

### `cand/license-update` — kept

Copyright years 2014-2021 → 2014-2023 and the RPL-1.5 link moved to opensource.org's current URL, from the 2023
dev WIP. Not a performance change; kept because it is a correct documentation update.

## Consolidated tree

`consolidate-bench` merges `cand/ldss-perf` (which contains `cand/ldss-bucket-lifetime`), `cand/bsdiff-patch`,
`cand/adaptive-sort` and `cand/license-update` without conflicts. `dotnet build -c Release`: 0 errors;
`dotnet test -c Release`: 273 passed, 0 failed. The kept branches stay as separate local branches; none is pushed.

Whole-tree A/B (`bench/results/consolidated`, every benchmark, single launch) against the baseline:

| Benchmark | random-256 | random-4K | random-32K | random-1M | repetitive-1M |
|---|---|---|---|---|---|
| `ldss` | Faster 0.77 | Same 0.95 | Faster 0.88 | Faster 0.88 | Slower 1.13 → **Faster 0.79** (3 launches) |
| `cli_default_sort` | Faster 0.03 | Faster 0.46 | Faster 0.84 | Faster 0.90 | Faster 0.83 |
| `bsdiff_create` | Same | Same | Same | Same 0.96 | Faster 0.89 |
| `bsdiff_apply` | Slower 1.28 → **Same 1.01** (3 launches) | Same | Same | Faster 0.94 | Faster 0.88 |
| `sais`, `go_sais` (unchanged code, control) | Same | Same | Same | Same | Same |

The two single-launch `Slower` cells contradicted other evidence: `cli_default_sort` runs the same LibDivSufSort
code on repetitive-1M and was `Faster`, and the random-256 `bsdiff_apply` baseline (1.06 ± 0.14 ms) disagreed with
earlier runs (1.48 ms). Re-run with `--launchCount 3` (`consolidated-confirm-ldss`, `consolidated-confirm-apply`)
neither regression reproduces. BenchmarkDotNet 0.16.0-preview.2 lost its results directory before export in
this run, so the table was recovered from the console log and no disassembly table exists for it; `ab.sh` now
falls back the same way.

## Fuzzing

### Harness (`fuzz/`, branch `fuzzing`)

The old workload (`src/DeltaQ.CommandLine/Fuzzing`, a `dq fuzz` command compiled only with `-p:DefineConstants=FUZZ`,
AFL via `afl-fuzz` on net6.0) no longer compiled: it used the removed `Microsoft.Toolkit.HighPerformance` namespace.
It is replaced by a standalone project:

- `fuzz/DeltaQ.Fuzzing` (net11.0, SharpFuzz 2.3.0) with libFuzzer as the engine (`libfuzzer-dotnet-windows.exe`
  v2025.05.02.0904); `fuzz/fuzz.ps1` publishes, instruments `DeltaQ.*.dll` with the `sharpfuzz` local tool
  (`.config/dotnet-tools.json`, SharpFuzz.CommandLine 2.3.0) and runs one target. The project is in `DeltaQ.sln`, so CI
  keeps it compiling.
- Targets:
  - `sais`, `gosais`, `ldss`: sort through both `ISuffixSort` overloads, then check with libdivsufsort's `sufcheck`
    (`LDSSChecker`, the crosscheck verifier shared with the LibDivSufSort tests), the pairwise suffix-order verifier
    from the old harness, and exact agreement with an independent implementation (a suffix array is unique).
  - `bsdiff`: old/new split from the input, patch created with LibDivSufSort and with SAIS (must be byte-identical),
    applied through both `Patch.Apply` overloads (must reproduce the new data).
  - `bspatch` (new): arbitrary bytes applied as a patch; the only acceptable failure is
    `InvalidOperationException("Corrupt patch")`; hangs (`-timeout=10`) and runaway memory (`-rss_limit_mb=4096`)
    are findings.
- Seeds: `fuzz/seeds/suffixsort` (178 files: `test/assets` plus the AFL findings from `stash@{14}`, deduplicated,
  ≤ 64 KiB), `fuzz/seeds/bsdiff` (41 old/new pairs), `fuzz/seeds/bspatch` (41 valid BSDIFF40 patches built with
  Python's `bz2`). The seeds are marked binary in `.gitattributes`.

### Round 1: suffix sorts and round trip on the consolidated tree (30 min each, parallel)

| Target | Runs | exec/s | Features | Corpus | Findings |
|---|---|---|---|---|---|
| sais | 394,870 | 219 | 8926 | 699 | 0 |
| gosais | 421,032 | 233 | 8759 | 680 | 0 |
| ldss | 413,433 | 229 | 7555 | 484 | 0 |
| bsdiff | 125,685 | 69 | 9276 | 760 | 0 |

### Bugs found in `Patch.Apply` (fixed on `cand/bsdiff-patch`, merged)

1. **Hangs on truncated blocks** (present in the baseline too): when the diff or extra block ends before the control
   data says, `Read` returns 0 and the add/copy loops never terminate. Partial control reads were ignored (CA2022).
2. **Allocation sized by the patch** (introduced by the ported `perf` `1af7099`): each add/copy chunk rented
   `min(run length, int.MaxValue)` bytes, so a 300-byte patch declaring a 1 GiB run rented 2 GiB.
3. **Wrong exception types**: truncated headers, block lengths past the end of the buffer and seeks before the
   old data surfaced as `ArgumentOutOfRangeException`/`IOException` instead of "Corrupt patch".
4. **SharpZipLib decoder crashes** (found by the `bspatch` target in seconds; SharpZipLib 1.4.2, the latest):
   `IndexOutOfRangeException` in `BZip2InputStream.GetAndMoveToFrontDecode` and, via the corruption sweep test,
   `NullReferenceException` in `SetupBlock`.

Fixes: fixed 64 KiB chunk buffers rented once; full reads of the header, control triples and old data; overflow-safe
validation of sizes and seeks against the header and old data; `PatchBlockStream` turns decoder failures into
"Corrupt patch" while letting the caller's stream I/O errors through. Regression tests in
`test/DeltaQ.BsDiff.Tests/BsPatchTests.cs`: eight malformed-patch cases (7 failed before the fix: 4 hung, 3 threw
the wrong type), the fuzz-found patch, and a sweep that flips and truncates every byte of a valid patch. Valid patches
apply byte-identically (existing round-trip tests).

The hardened `cand/bsdiff-patch` stays viable. `bsdiff_apply` against the baseline after the final change
(`bench/results/bsdiff-patch-final`): `Faster` on random-1M (9.58 → 8.87 ms, 0.93) and repetitive-1M
(9.91 → 8.97 ms, 0.91), `Same` elsewhere, nothing `Slower`. Its conditional-branch count is 235 vs 230 (the added
validation), so it qualifies on speed. The CA2022 warnings on `Patch.cs` are gone.

### Round 2: patch targets on the final tree (30 min each, parallel)

The `bspatch` crash artifact from round 1 replays clean after the fixes. The `bspatch` target then accepts only
"Corrupt patch".

| Target | Runs | exec/s | Features | Corpus | Findings |
|---|---|---|---|---|---|
| bspatch | 3,532,005 | 1961 | 361 | 41 | 0 |
| bsdiff | 150,618 | 83 | 9572 | 600 | 0 |

The suffix-sort code did not change after round 1, so the round-1 sort results stand for the final tree.

## Final state

- `consolidate-bench`: the consolidated tree (kept candidates, fuzz harness, A/B harness, this worklog).
  `dotnet build DeltaQ.slnx -c Release`: 0 errors, only the existing CA2265 warnings in `SAISChecker.cs`;
  `dotnet test --solution DeltaQ.slnx -c Release`: 303 passed, 0 failed; `dotnet pack`: 7 packages.
- Kept local branches (not pushed): `cand/ldss-bucket-lifetime`, `cand/ldss-perf`, `cand/bsdiff-patch`,
  `cand/adaptive-sort`, `cand/license-update`, `cand/unsafe-offset-accessor` (branch only), `fuzzing`.
- Untouched: `master`, the `v2.1` tag, `modern-net`, `bump-deps`.
- All worktrees are removed; every branch lives in the root repository.
- `DeltaQ.slnx` was added alongside `DeltaQ.sln` during this work (not by the consolidation). With both in the root,
  a bare `dotnet restore`/`dotnet build` (as in `.github/workflows/ci.yml`) stops with MSB1011; the commands above
  name the solution. The fuzz project is listed in both files.
- To re-run an A/B comparison: `git worktree add --detach ../deltaq-wt/baseline 214df80`, then
  `bench/scripts/ab.sh <name> <candidate-root> '<filter>'`.
- To fuzz: `pwsh fuzz/fuzz.ps1 -Target <sais|gosais|ldss|bsdiff|bspatch> -Seconds 1800`.

### Measurement noise

### Measurement noise

random-4K came out `Slower` for three different candidates while other small inputs did not, and each job runs
in one process (`LaunchCount=1`). With `--launchCount 3` both disputed candidates came out `Faster`/`Same` there, so
small-input verdicts rely on the 3-launch runs.
