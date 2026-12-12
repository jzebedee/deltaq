```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 3900X 3.79GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 63.92 GB Total, 36.95 GB Available
.NET SDK 11.0.101
  [Host]    : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  baseline  : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  candidate : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3


```
| Method | Job       | Arguments                                               | Input         | Mean        | Error     | StdDev      | Median      | Ratio | MannWhitney(3%) | RatioSD | Code Size | Allocated | Alloc Ratio |
|------- |---------- |-------------------------------------------------------- |-------------- |------------:|----------:|------------:|------------:|------:|---------------- |--------:|----------:|----------:|------------:|
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**               | **random-1M**     | **32,455.1 μs** | **931.82 μs** | **2,747.49 μs** | **31,699.5 μs** |  **1.00** | **Baseline**        |    **0.00** |  **38,832 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/unsafe-offset-accessor/ | random-1M     | 30,472.1 μs | 605.97 μs | 1,152.92 μs | 30,484.3 μs |  0.95 | Same            |    0.09 |  41,987 B |      40 B |        1.00 |
|        |           |                                                         |               |             |           |             |             |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**               | **random-256**    |    **148.8 μs** |   **2.97 μs** |     **6.45 μs** |    **147.9 μs** |  **1.00** | **Baseline**        |    **0.00** |  **13,363 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/unsafe-offset-accessor/ | random-256    |    147.9 μs |   2.91 μs |     6.01 μs |    146.5 μs |  1.00 | Same            |    0.06 |  13,342 B |      40 B |        1.00 |
|        |           |                                                         |               |             |           |             |             |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**               | **random-32K**    |    **790.4 μs** |  **15.42 μs** |    **16.50 μs** |    **787.2 μs** |  **1.00** | **Baseline**        |    **0.00** |  **25,336 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/unsafe-offset-accessor/ | random-32K    |    829.1 μs |  16.50 μs |    31.40 μs |    827.4 μs |  1.05 | Same            |    0.04 |  24,776 B |      40 B |        1.00 |
|        |           |                                                         |               |             |           |             |             |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**               | **random-4K**     |    **187.7 μs** |   **3.73 μs** |     **7.27 μs** |    **187.4 μs** |  **1.00** | **Baseline**        |    **0.00** |  **25,281 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/unsafe-offset-accessor/ | random-4K     |    216.4 μs |   4.33 μs |     8.54 μs |    216.2 μs |  1.15 | Slower          |    0.06 |  17,950 B |      40 B |        1.00 |
|        |           |                                                         |               |             |           |             |             |       |                 |         |           |           |             |
| **ldss**   | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**               | **repetitive-1M** | **34,217.0 μs** | **682.16 μs** | **1,809.00 μs** | **34,302.5 μs** |  **1.00** | **Baseline**        |    **0.00** |  **42,763 B** |      **40 B** |        **1.00** |
| ldss   | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/unsafe-offset-accessor/ | repetitive-1M | 34,934.8 μs | 693.93 μs | 1,662.61 μs | 34,600.3 μs |  1.02 | Same            |    0.07 |  41,960 B |      40 B |        1.00 |
