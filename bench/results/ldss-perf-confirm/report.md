```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 3900X 3.79GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 63.92 GB Total, 34.84 GB Available
.NET SDK 11.0.101
  [Host]    : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  baseline  : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  candidate : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3

LaunchCount=3  

```
| Method | Job       | Arguments                                             | Input      | Mean     | Error    | StdDev   | Median   | Ratio | MannWhitney(3%) | RatioSD | Code Size | Allocated | Alloc Ratio |
|------- |---------- |------------------------------------------------------ |----------- |---------:|---------:|---------:|---------:|------:|---------------- |--------:|----------:|----------:|------------:|
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/** | **random-256** | **184.5 μs** | **14.12 μs** | **49.51 μs** | **185.8 μs** |  **1.00** | **Baseline**        |    **0.00** |  **12,910 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-perf/            | random-256 | 130.1 μs |  1.67 μs |  5.61 μs | 131.6 μs |  0.76 | Faster          |    0.21 |  11,807 B |      40 B |        1.00 |
|        |           |                                                       |            |          |          |          |          |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/** | **random-32K** | **823.4 μs** | **10.04 μs** | **34.53 μs** | **826.2 μs** |  **1.00** | **Baseline**        |    **0.00** |  **24,840 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-perf/            | random-32K | 748.0 μs | 11.55 μs | 36.83 μs | 749.0 μs |  0.91 | Faster          |    0.06 |  23,322 B |      40 B |        1.00 |
|        |           |                                                       |            |          |          |          |          |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/** | **random-4K**  | **213.3 μs** |  **7.49 μs** | **33.39 μs** | **200.1 μs** |  **1.00** | **Baseline**        |    **0.00** |  **24,816 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-perf/            | random-4K  | 171.3 μs |  3.75 μs | 17.38 μs | 170.4 μs |  0.82 | Faster          |    0.15 |  20,255 B |      40 B |        1.00 |
