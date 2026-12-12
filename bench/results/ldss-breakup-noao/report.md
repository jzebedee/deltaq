```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 3900X 3.79GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 63.92 GB Total, 38.99 GB Available
.NET SDK 11.0.101
  [Host]    : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  baseline  : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  candidate : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3


```
| Method | Job       | Arguments                                          | Input         | Mean        | Error     | StdDev      | Ratio | MannWhitney(3%) | RatioSD | Code Size | Allocated | Alloc Ratio |
|------- |---------- |--------------------------------------------------- |-------------- |------------:|----------:|------------:|------:|---------------- |--------:|----------:|----------:|------------:|
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/ldss-perf/**         | **random-1M**     | **31,556.0 μs** | **620.87 μs** | **1,239.95 μs** |  **1.00** | **Baseline**        |    **0.00** |  **34,196 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-breakup-noao/ | random-1M     | 39,970.3 μs | 789.85 μs | 1,700.24 μs |  1.27 | Slower          |    0.07 |  35,500 B |      40 B |        1.00 |
|        |           |                                                    |               |             |           |             |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/ldss-perf/**         | **random-256**    |    **129.2 μs** |   **2.57 μs** |     **4.82 μs** |  **1.00** | **Baseline**        |    **0.00** |   **8,888 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-breakup-noao/ | random-256    |    174.9 μs |   3.47 μs |     3.86 μs |  1.36 | Slower          |    0.06 |   9,000 B |      40 B |        1.00 |
|        |           |                                                    |               |             |           |             |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/ldss-perf/**         | **random-32K**    |    **734.9 μs** |  **14.19 μs** |    **17.42 μs** |  **1.00** | **Baseline**        |    **0.00** |  **23,410 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-breakup-noao/ | random-32K    |    834.8 μs |  16.62 μs |    17.78 μs |  1.14 | Slower          |    0.04 |  23,719 B |      40 B |        1.00 |
|        |           |                                                    |               |             |           |             |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/ldss-perf/**         | **random-4K**     |    **202.1 μs** |   **3.87 μs** |     **4.61 μs** |  **1.00** | **Baseline**        |    **0.00** |  **23,361 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-breakup-noao/ | random-4K     |    217.3 μs |   4.25 μs |     5.67 μs |  1.08 | Slower          |    0.04 |  20,666 B |      40 B |        1.00 |
|        |           |                                                    |               |             |           |             |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/ldss-perf/**         | **repetitive-1M** | **36,480.4 μs** | **728.73 μs** | **1,801.24 μs** |  **1.00** | **Baseline**        |    **0.00** |  **36,327 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-breakup-noao/ | repetitive-1M | 36,298.2 μs | 720.89 μs | 2,009.56 μs |  1.00 | Same            |    0.07 |  36,697 B |      40 B |        1.00 |
