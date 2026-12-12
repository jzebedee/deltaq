```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 3900X 3.79GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 63.92 GB Total, 33.6 GB Available
.NET SDK 11.0.101
  [Host]    : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  baseline  : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  candidate : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3


```
| Method  | Job       | Arguments                                             | Input      | Mean        | Error     | StdDev     | Ratio | MannWhitney(3%) | RatioSD | Gen0   | Code Size | Allocated | Alloc Ratio |
|-------- |---------- |------------------------------------------------------ |----------- |------------:|----------:|-----------:|------:|---------------- |--------:|-------:|----------:|----------:|------------:|
| **sais**    | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**             | **random-16K** |   **465.69 μs** |  **9.443 μs** |  **27.844 μs** |  **1.00** | **Baseline**        |    **0.00** |      **-** |   **8,223 B** |    **2136 B** |        **1.00** |
| sais    | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/ | random-16K |   447.43 μs |  8.846 μs |  20.850 μs |  0.96 | Same            |    0.07 |      - |   8,204 B |    2136 B |        1.00 |
|         |           |                                                       |            |             |           |            |       |                 |         |        |           |           |             |
| go_sais | baseline  | /p:DeltaQRoot=S:/Work/deltaq-wt/baseline/             | random-16K |   414.47 μs |  8.186 μs |  20.081 μs |  1.00 | Baseline        |    0.00 |      - |   3,726 B |      40 B |        1.00 |
| go_sais | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/ | random-16K |   398.91 μs |  7.894 μs |  14.631 μs |  0.96 | Same            |    0.06 |      - |   3,713 B |      40 B |        1.00 |
|         |           |                                                       |            |             |           |            |       |                 |         |        |           |           |             |
| ldss    | baseline  | /p:DeltaQRoot=S:/Work/deltaq-wt/baseline/             | random-16K |   451.09 μs |  9.003 μs |  18.990 μs |  1.00 | Baseline        |    0.00 |      - |   3,658 B |      40 B |        1.00 |
| ldss    | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/ | random-16K |   432.82 μs |  8.645 μs |  21.369 μs |  0.96 | Same            |    0.06 |      - |   3,280 B |      40 B |        1.00 |
|         |           |                                                       |            |             |           |            |       |                 |         |        |           |           |             |
| **sais**    | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**             | **random-1K**  |    **14.91 μs** |  **0.295 μs** |   **0.568 μs** |  **1.00** | **Baseline**        |    **0.00** | **0.2441** |   **7,651 B** |    **2136 B** |        **1.00** |
| sais    | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/ | random-1K  |    14.61 μs |  0.288 μs |   0.588 μs |  0.98 | Same            |    0.05 | 0.2441 |   7,638 B |    2136 B |        1.00 |
|         |           |                                                       |            |             |           |            |       |                 |         |        |           |           |             |
| go_sais | baseline  | /p:DeltaQRoot=S:/Work/deltaq-wt/baseline/             | random-1K  |    14.17 μs |  0.281 μs |   0.376 μs |  1.00 | Baseline        |    0.00 |      - |   3,755 B |      40 B |        1.00 |
| go_sais | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/ | random-1K  |    13.83 μs |  0.270 μs |   0.331 μs |  0.98 | Same            |    0.03 |      - |   3,748 B |      40 B |        1.00 |
|         |           |                                                       |            |             |           |            |       |                 |         |        |           |           |             |
| ldss    | baseline  | /p:DeltaQRoot=S:/Work/deltaq-wt/baseline/             | random-1K  |   154.22 μs |  3.058 μs |   7.617 μs |  1.00 | Baseline        |    0.00 |      - |   3,845 B |      40 B |        1.00 |
| ldss    | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/ | random-1K  |   164.91 μs |  3.276 μs |   7.462 μs |  1.07 | Slower          |    0.07 |      - |   3,424 B |      40 B |        1.00 |
|         |           |                                                       |            |             |           |            |       |                 |         |        |           |           |             |
| **sais**    | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**             | **random-2K**  |    **28.98 μs** |  **0.574 μs** |   **0.859 μs** |  **1.00** | **Baseline**        |    **0.00** | **0.2441** |   **7,734 B** |    **2136 B** |        **1.00** |
| sais    | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/ | random-2K  |    30.02 μs |  0.597 μs |   1.206 μs |  1.04 | Same            |    0.05 | 0.2441 |   7,745 B |    2136 B |        1.00 |
|         |           |                                                       |            |             |           |            |       |                 |         |        |           |           |             |
| go_sais | baseline  | /p:DeltaQRoot=S:/Work/deltaq-wt/baseline/             | random-2K  |    25.42 μs |  0.463 μs |   0.495 μs |  1.00 | Baseline        |    0.00 |      - |   3,758 B |      40 B |        1.00 |
| go_sais | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/ | random-2K  |    25.11 μs |  0.486 μs |   0.743 μs |  0.99 | Same            |    0.03 |      - |   3,756 B |      40 B |        1.00 |
|         |           |                                                       |            |             |           |            |       |                 |         |        |           |           |             |
| ldss    | baseline  | /p:DeltaQRoot=S:/Work/deltaq-wt/baseline/             | random-2K  |   160.36 μs |  3.179 μs |   6.911 μs |  1.00 | Baseline        |    0.00 |      - |   3,744 B |      40 B |        1.00 |
| ldss    | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/ | random-2K  |   328.14 μs |  6.487 μs |  11.698 μs |  2.05 | Slower          |    0.11 |      - |   3,314 B |      40 B |        1.00 |
|         |           |                                                       |            |             |           |            |       |                 |         |        |           |           |             |
| **sais**    | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**             | **random-64K** | **3,038.74 μs** | **59.813 μs** | **116.661 μs** |  **1.00** | **Baseline**        |    **0.00** |      **-** |   **8,378 B** |    **3184 B** |        **1.00** |
| sais    | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/ | random-64K | 3,298.47 μs | 65.071 μs | 150.813 μs |  1.09 | Slower          |    0.06 |      - |   8,095 B |    3184 B |        1.00 |
|         |           |                                                       |            |             |           |            |       |                 |         |        |           |           |             |
| go_sais | baseline  | /p:DeltaQRoot=S:/Work/deltaq-wt/baseline/             | random-64K | 2,837.55 μs | 55.844 μs |  96.329 μs |  1.00 | Baseline        |    0.00 |      - |   6,517 B |      40 B |        1.00 |
| go_sais | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/ | random-64K | 2,807.91 μs | 55.671 μs | 105.920 μs |  0.99 | Same            |    0.05 |      - |   6,501 B |      40 B |        1.00 |
|         |           |                                                       |            |             |           |            |       |                 |         |        |           |           |             |
| ldss    | baseline  | /p:DeltaQRoot=S:/Work/deltaq-wt/baseline/             | random-64K | 1,561.54 μs | 31.124 μs |  81.447 μs |  1.00 | Baseline        |    0.00 |      - |   3,776 B |      40 B |        1.00 |
| ldss    | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/ | random-64K | 1,578.81 μs | 31.484 μs |  83.492 μs |  1.01 | Same            |    0.07 |      - |   3,357 B |      40 B |        1.00 |
|         |           |                                                       |            |             |           |            |       |                 |         |        |           |           |             |
| **sais**    | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**             | **random-8K**  |   **213.69 μs** |  **4.252 μs** |   **8.876 μs** |  **1.00** | **Baseline**        |    **0.00** | **0.2441** |   **8,253 B** |    **2136 B** |        **1.00** |
| sais    | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/ | random-8K  |   217.07 μs |  4.324 μs |  11.237 μs |  1.02 | Same            |    0.07 | 0.2441 |   8,070 B |    2136 B |        1.00 |
|         |           |                                                       |            |             |           |            |       |                 |         |        |           |           |             |
| go_sais | baseline  | /p:DeltaQRoot=S:/Work/deltaq-wt/baseline/             | random-8K  |   194.48 μs |  3.878 μs |   8.348 μs |  1.00 | Baseline        |    0.00 |      - |   3,730 B |      40 B |        1.00 |
| go_sais | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/ | random-8K  |   187.34 μs |  3.722 μs |   8.325 μs |  0.97 | Same            |    0.06 |      - |   3,704 B |      40 B |        1.00 |
|         |           |                                                       |            |             |           |            |       |                 |         |        |           |           |             |
| ldss    | baseline  | /p:DeltaQRoot=S:/Work/deltaq-wt/baseline/             | random-8K  |   298.21 μs |  5.890 μs |  14.111 μs |  1.00 | Baseline        |    0.00 |      - |   3,719 B |      40 B |        1.00 |
| ldss    | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/ldss-bucket-lifetime/ | random-8K  |   265.07 μs |  5.283 μs |  14.987 μs |  0.89 | Faster          |    0.07 |      - |   3,326 B |      40 B |        1.00 |
