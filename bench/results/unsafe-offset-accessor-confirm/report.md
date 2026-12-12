```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 3900X 3.79GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 63.92 GB Total, 34.99 GB Available
.NET SDK 11.0.101
  [Host]    : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  baseline  : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  candidate : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3

LaunchCount=3  

```
| Method | Job       | Arguments                                               | Input      | Mean     | Error    | StdDev   | Median   | Ratio | MannWhitney(3%) | RatioSD | Code Size | Allocated | Alloc Ratio |
|------- |---------- |-------------------------------------------------------- |----------- |---------:|---------:|---------:|---------:|------:|---------------- |--------:|----------:|----------:|------------:|
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**               | **random-256** | **150.5 μs** |  **1.61 μs** |  **3.88 μs** | **151.0 μs** |  **1.00** | **Baseline**        |    **0.00** |  **13,339 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/unsafe-offset-accessor/ | random-256 | 147.9 μs |  1.82 μs |  6.25 μs | 149.7 μs |  0.98 | Same            |    0.05 |  10,404 B |      40 B |        1.00 |
|        |           |                                                         |            |          |          |          |          |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**               | **random-32K** | **814.1 μs** | **10.64 μs** | **36.04 μs** | **818.0 μs** |  **1.00** | **Baseline**        |    **0.00** |  **22,415 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/unsafe-offset-accessor/ | random-32K | 820.5 μs | 10.17 μs | 24.76 μs | 824.1 μs |  1.01 | Same            |    0.06 |  24,675 B |      40 B |        1.00 |
|        |           |                                                         |            |          |          |          |          |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**               | **random-4K**  | **195.4 μs** |  **2.59 μs** |  **7.61 μs** | **196.7 μs** |  **1.00** | **Baseline**        |    **0.00** |  **18,545 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/unsafe-offset-accessor/ | random-4K  | 192.0 μs |  2.44 μs |  7.64 μs | 193.5 μs |  0.98 | Same            |    0.06 |  21,794 B |      40 B |        1.00 |
