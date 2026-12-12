```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 3900X 3.79GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 63.92 GB Total, 37.76 GB Available
.NET SDK 11.0.101
  [Host]    : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  baseline  : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  candidate : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3


```
| Method | Job       | Arguments                                             | Input         | Mean        | Error     | StdDev      | Ratio | MannWhitney(3%) | RatioSD | Code Size | Allocated | Alloc Ratio |
|------- |---------- |------------------------------------------------------ |-------------- |------------:|----------:|------------:|------:|---------------- |--------:|----------:|----------:|------------:|
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/** | **random-1M**     | **32,325.8 μs** | **642.19 μs** | **1,842.56 μs** |  **1.00** | **Baseline**        |    **0.00** |  **38,477 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-perf/            | random-1M     | 27,395.3 μs | 541.77 μs | 1,446.09 μs |  0.85 | Faster          |    0.07 |  33,639 B |      40 B |        1.00 |
|        |           |                                                       |               |             |           |             |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/** | **random-256**    |    **128.3 μs** |   **3.06 μs** |     **9.02 μs** |  **1.00** | **Baseline**        |    **0.00** |  **12,910 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-perf/            | random-256    |    126.0 μs |   3.33 μs |     9.83 μs |  0.99 | Same            |    0.10 |   8,890 B |      40 B |        1.00 |
|        |           |                                                       |               |             |           |             |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/** | **random-32K**    |    **799.5 μs** |  **15.87 μs** |    **36.79 μs** |  **1.00** | **Baseline**        |    **0.00** |  **24,775 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-perf/            | random-32K    |    755.2 μs |  14.98 μs |    29.91 μs |  0.95 | Same            |    0.06 |  20,321 B |      40 B |        1.00 |
|        |           |                                                       |               |             |           |             |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/** | **random-4K**     |    **176.7 μs** |   **4.60 μs** |    **13.57 μs** |  **1.00** | **Baseline**        |    **0.00** |  **21,837 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-perf/            | random-4K     |    195.3 μs |   3.87 μs |     9.72 μs |  1.11 | Slower          |    0.10 |  20,431 B |      40 B |        1.00 |
|        |           |                                                       |               |             |           |             |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/** | **repetitive-1M** | **35,828.3 μs** | **764.34 μs** | **2,217.48 μs** |  **1.00** | **Baseline**        |    **0.00** |  **42,098 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-perf/            | repetitive-1M | 34,142.5 μs | 730.07 μs | 2,152.62 μs |  0.96 | Same            |    0.08 |  36,331 B |      40 B |        1.00 |
