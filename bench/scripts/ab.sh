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
./DeltaQ.Benchmarks.exe ab "$base" "$cand" --disasm-depth "$depth" --filter "$filter" --artifacts "$art" ${DELTAQ_AB_ARGS:-} | tail -n 60
mkdir -p "$out"
cp "$art/results/BenchmarkRun-joined-report-github.md" "$out/report.md"
python "$repo/bench/scripts/asm_branches.py" "$art/results/BenchmarkRun-joined-asm.md" --filter "$asmfilter" > "$out/branches.md"
cat "$out/branches.md"
rm -rf "$art"
