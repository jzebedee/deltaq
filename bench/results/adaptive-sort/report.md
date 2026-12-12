```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 3900X 3.79GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 63.92 GB Total, 34.79 GB Available
.NET SDK 11.0.101
  [Host]    : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  baseline  : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  candidate : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3

LaunchCount=3  

```
| Method           | Job       | Arguments                                      | Input      | Mean          | Error       | StdDev        | Median        | Ratio | MannWhitney(3%) | RatioSD | Code Size | Allocated | Alloc Ratio |
|----------------- |---------- |----------------------------------------------- |----------- |--------------:|------------:|--------------:|--------------:|------:|---------------- |--------:|----------:|----------:|------------:|
| **cli_default_sort** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**      | **random-16K** |    **444.182 μs** |   **5.2014 μs** |    **23.3448 μs** |    **443.969 μs** |  **1.00** | **Baseline**        |    **0.00** |   **7,262 B** |      **40 B** |        **1.00** |
| cli_default_sort | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/adaptive-sort/ | random-16K |    449.639 μs |   5.3037 μs |    23.9126 μs |    448.607 μs |  1.02 | Same            |    0.08 |   7,343 B |      40 B |        1.00 |
|                  |           |                                                |            |               |             |               |               |       |                 |         |           |           |             |
| **cli_default_sort** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**      | **random-1M**  | **31,227.170 μs** | **471.2095 μs** | **2,313.9535 μs** | **31,025.300 μs** |  **1.00** | **Baseline**        |    **0.00** |   **7,218 B** |      **40 B** |        **1.00** |
| cli_default_sort | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/adaptive-sort/ | random-1M  | 31,746.280 μs | 391.0412 μs | 1,931.2728 μs | 32,125.500 μs |  1.02 | Same            |    0.10 |   7,312 B |      40 B |        1.00 |
|                  |           |                                                |            |               |             |               |               |       |                 |         |           |           |             |
| **cli_default_sort** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**      | **random-256** |    **153.055 μs** |   **1.8030 μs** |     **8.6826 μs** |    **155.164 μs** |  **1.00** | **Baseline**        |    **0.00** |   **7,588 B** |      **40 B** |        **1.00** |
| cli_default_sort | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/adaptive-sort/ | random-256 |      4.500 μs |   0.0494 μs |     0.1694 μs |      4.526 μs |  0.03 | Faster          |    0.00 |   5,104 B |      40 B |        1.00 |
|                  |           |                                                |            |               |             |               |               |       |                 |         |           |           |             |
| **cli_default_sort** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**      | **random-32K** |    **848.696 μs** |   **9.8854 μs** |    **41.7473 μs** |    **851.855 μs** |  **1.00** | **Baseline**        |    **0.00** |   **5,828 B** |      **40 B** |        **1.00** |
| cli_default_sort | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/adaptive-sort/ | random-32K |    863.912 μs |  10.2636 μs |    35.1676 μs |    862.891 μs |  1.02 | Same            |    0.07 |   7,290 B |      40 B |        1.00 |
|                  |           |                                                |            |               |             |               |               |       |                 |         |           |           |             |
| **cli_default_sort** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**      | **random-4K**  |    **202.968 μs** |   **2.4175 μs** |     **9.6106 μs** |    **203.408 μs** |  **1.00** | **Baseline**        |    **0.00** |   **7,359 B** |      **40 B** |        **1.00** |
| cli_default_sort | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/adaptive-sort/ | random-4K  |     81.486 μs |   0.9910 μs |     5.1294 μs |     81.811 μs |  0.40 | Faster          |    0.03 |   5,126 B |      40 B |        1.00 |
|                  |           |                                                |            |               |             |               |               |       |                 |         |           |           |             |
| **cli_default_sort** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**      | **random-8K**  |    **293.039 μs** |   **3.4096 μs** |    **13.7899 μs** |    **295.715 μs** |  **1.00** | **Baseline**        |    **0.00** |   **7,215 B** |      **40 B** |        **1.00** |
| cli_default_sort | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/adaptive-sort/ | random-8K  |    199.678 μs |   2.5470 μs |    11.4834 μs |    200.659 μs |  0.68 | Faster          |    0.05 |   5,099 B |      40 B |        1.00 |
