#!/usr/bin/env bash
# A/B benchmark a candidate tree against the frozen baseline worktree on net11.0.
# Usage: bench/scripts/ab.sh <name> <candidate-root> <bdn-filter> [disasm-depth] [asm-filter]
# Results land in bench/results/<name>/ (BDN github report + conditional-branch table).
# Env: DELTAQ_BASELINE (baseline tree), DELTAQ_AB_INPUTS (comma-separated inputs), DELTAQ_AB_ARGS (extra BDN args).
set -euo pipefail
name=$1; cand=$2; filter=$3; depth=${4:-3}; asmfilter=${5:-DeltaQ.}
repo=$(cd "$(dirname "$0")/../.." && pwd)
base=${DELTAQ_BASELINE:-$repo/../deltaq-wt/baseline}
art=$(mktemp -d)
export MSBUILDDISABLENODEREUSE=1
out=$repo/bench/results/$name
dotnet build "$repo/bench/DeltaQ.Benchmarks" -c Release -f net11.0 -v q -nologo >/dev/null
cd "$repo/bench/DeltaQ.Benchmarks/bin/Release/net11.0"
mkdir -p "$out"
./DeltaQ.Benchmarks.exe ab "$base" "$cand" --disasm-depth "$depth" --filter "$filter" --artifacts "$art" ${DELTAQ_AB_ARGS:-} > "$art/console.log" 2>&1 || { tail -n 60 "$art/console.log"; exit 1; }
tail -n 60 "$art/console.log"
# BenchmarkDotNet 0.16.0-preview.2 sometimes loses the results directory before exporting; fall back to the console table
if ls "$art"/results/*-report-github.md >/dev/null 2>&1; then
  cp "$art"/results/*-report-github.md "$out/report.md"
else
  awk '/^\| Method /{t=1} t && !/^\|/{exit} t' "$art/console.log" > "$out/report.md"
fi
if ls "$art"/results/*-asm.md >/dev/null 2>&1; then
  python "$repo/bench/scripts/asm_branches.py" "$art"/results/*-asm.md --filter "$asmfilter" > "$out/branches.md"
else
  echo "Disassembly export lost (BenchmarkDotNet results directory missing at export)." > "$out/branches.md"
fi
cat "$out/branches.md"
rm -rf "$art"
