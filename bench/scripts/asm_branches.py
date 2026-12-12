"""Count conditional branches per JIT-compiled method in a BenchmarkDotNet A/B disassembly export.

Usage: python asm_branches.py <BenchmarkRun-joined-asm.md> [--filter SUBSTR] [--all]

Reads the *-asm.md produced by DisassemblyDiagnoser under AbConfig (jobs "baseline" and "candidate"),
and prints, per method, the conditional-jump count (jcc, excluding jmp) and code size for each job.
Methods whose counts differ are listed by default; --all lists every method.
"""
import re
import sys
from collections import defaultdict

JOB = re.compile(r"^## .*\(Job: (\w+)\(")
METHOD = re.compile(r"^; (?!Total bytes)(.+)$")
SIZE = re.compile(r"^; Total bytes of code (\d+)")
JCC = re.compile(r"^\s+j(?!mp\b)[a-z]+\s")


def parse(path):
    # job -> method -> (jcc, bytes); a method is recorded once per job (identical across params)
    result = defaultdict(dict)
    job = method = None
    jcc = 0
    with open(path, encoding="utf-8") as f:
        for line in f:
            m = JOB.match(line)
            if m:
                job = m.group(1)
                continue
            m = SIZE.match(line)
            if m and method:
                result[job].setdefault(method, (jcc, int(m.group(1))))
                method = None
                continue
            m = METHOD.match(line)
            if m and method is None and job:
                method, jcc = m.group(1), 0
                continue
            if method and JCC.match(line):
                jcc += 1
    return result


def main():
    args = sys.argv[1:]
    path = args[0]
    flt = args[args.index("--filter") + 1] if "--filter" in args else ""
    show_all = "--all" in args
    data = parse(path)
    base, cand = data.get("baseline", {}), data.get("candidate", {})
    rows = []
    for name in sorted(set(base) | set(cand)):
        if flt and flt not in name:
            continue
        b, c = base.get(name), cand.get(name)
        if show_all or b != c:
            rows.append((name, b, c))
    fmt = lambda v: "-" if v is None else f"{v[0]} jcc / {v[1]} B"
    print(f"| Method | baseline | candidate |")
    print(f"|---|---|---|")
    for name, b, c in rows:
        print(f"| `{name}` | {fmt(b)} | {fmt(c)} |")
    tb = sum(v[0] for k, v in base.items() if flt in k)
    tc = sum(v[0] for k, v in cand.items() if flt in k)
    print(f"\nTotal jcc (methods matching '{flt}'): baseline {tb}, candidate {tc}")


if __name__ == "__main__":
    main()
