```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 3900X 3.79GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 63.92 GB Total, 36.1 GB Available
.NET SDK 11.0.101
  [Host]    : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  baseline  : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  candidate : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3

LaunchCount=3  

```
| Method | Job       | Arguments                                 | Input         | Mean        | Error     | StdDev      | Ratio | MannWhitney(3%) | RatioSD | Code Size | Allocated | Alloc Ratio |
|------- |---------- |------------------------------------------ |-------------- |------------:|----------:|------------:|------:|---------------- |--------:|----------:|----------:|------------:|
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/** | **random-256**    |    **150.3 μs** |   **1.68 μs** |     **7.61 μs** |  **1.00** | **Baseline**        |    **0.00** |   **7,641 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq/             | random-256    |    123.1 μs |   1.52 μs |     7.88 μs |  0.82 | Faster          |    0.07 |   6,335 B |      40 B |        1.00 |
|        |           |                                           |               |             |           |             |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/** | **repetitive-1M** | **34,379.1 μs** | **502.39 μs** | **2,613.88 μs** |  **1.00** | **Baseline**        |    **0.00** |   **7,103 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq/             | repetitive-1M | 26,965.6 μs | 294.10 μs |   522.76 μs |  0.79 | Faster          |    0.06 |   5,802 B |      40 B |        1.00 |
