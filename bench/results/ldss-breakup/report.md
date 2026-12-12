```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 3900X 3.79GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 63.92 GB Total, 37.12 GB Available
.NET SDK 11.0.101
  [Host]    : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  baseline  : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  candidate : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3


```
| Method | Job       | Arguments                                     | Input         | Mean        | Error     | StdDev      | Ratio | MannWhitney(3%) | RatioSD | Code Size | Allocated | Alloc Ratio |
|------- |---------- |---------------------------------------------- |-------------- |------------:|----------:|------------:|------:|---------------- |--------:|----------:|----------:|------------:|
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/ldss-perf/**    | **random-1M**     | **28,135.0 μs** | **561.62 μs** | **1,290.41 μs** |  **1.00** | **Baseline**        |    **0.00** |  **37,445 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-breakup/ | random-1M     | 27,512.4 μs | 545.98 μs | 1,339.29 μs |  0.98 | Same            |    0.06 |  35,157 B |      40 B |        1.00 |
|        |           |                                               |               |             |           |             |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/ldss-perf/**    | **random-256**    |    **124.2 μs** |   **2.58 μs** |     **7.55 μs** |  **1.00** | **Baseline**        |    **0.00** |   **8,874 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-breakup/ | random-256    |    146.2 μs |   2.91 μs |     7.51 μs |  1.18 | Slower          |    0.09 |  11,910 B |      40 B |        1.00 |
|        |           |                                               |               |             |           |             |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/ldss-perf/**    | **random-32K**    |    **744.1 μs** |  **14.82 μs** |    **31.59 μs** |  **1.00** | **Baseline**        |    **0.00** |  **23,193 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-breakup/ | random-32K    |    807.3 μs |  15.98 μs |    30.39 μs |  1.09 | Slower          |    0.06 |  23,697 B |      40 B |        1.00 |
|        |           |                                               |               |             |           |             |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/ldss-perf/**    | **random-4K**     |    **194.2 μs** |   **3.80 μs** |     **8.34 μs** |  **1.00** | **Baseline**        |    **0.00** |  **23,345 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-breakup/ | random-4K     |    224.0 μs |   4.41 μs |     7.13 μs |  1.16 | Slower          |    0.06 |  23,630 B |      40 B |        1.00 |
|        |           |                                               |               |             |           |             |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/ldss-perf/**    | **repetitive-1M** | **32,770.2 μs** | **650.95 μs** | **1,656.86 μs** |  **1.00** | **Baseline**        |    **0.00** |  **39,066 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-breakup/ | repetitive-1M | 32,665.7 μs | 647.16 μs | 1,550.56 μs |  1.00 | Same            |    0.07 |  36,478 B |      40 B |        1.00 |
