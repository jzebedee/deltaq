```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 3900X 3.79GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 63.92 GB Total, 38.56 GB Available
.NET SDK 11.0.101
  [Host]    : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  baseline  : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  candidate : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3


```
| Method        | Job       | Arguments                                           | Input         | Mean       | Error     | StdDev    | Median     | Ratio | MannWhitney(3%) | RatioSD | Gen0      | Code Size | Gen1      | Gen2      | Allocated | Alloc Ratio |
|-------------- |---------- |---------------------------------------------------- |-------------- |-----------:|----------:|----------:|-----------:|------:|---------------- |--------:|----------:|----------:|----------:|----------:|----------:|------------:|
| **bsdiff_create** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**           | **random-1M**     |  **84.975 ms** | **1.7795 ms** | **5.2189 ms** |  **84.512 ms** |  **1.00** | **Baseline**        |    **0.00** | **2714.2857** |  **50,175 B** |  **571.4286** |  **428.5714** |  **53.57 MB** |        **1.00** |
| bsdiff_create | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-matchlength/ | random-1M     | 132.025 ms | 2.6222 ms | 7.6492 ms | 131.282 ms |  1.56 | Slower          |    0.13 | 3000.0000 |  50,348 B | 1000.0000 |  750.0000 |  53.57 MB |        1.00 |
|               |           |                                                     |               |            |           |           |            |       |                 |         |           |           |           |           |           |             |
| **bsdiff_create** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**           | **random-256**    |   **4.018 ms** | **0.2651 ms** | **0.7817 ms** |   **4.309 ms** |  **1.00** | **Baseline**        |    **0.00** | **1039.0625** |  **53,089 B** | **1007.8125** |  **992.1875** |  **34.61 MB** |        **1.00** |
| bsdiff_create | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-matchlength/ | random-256    |   3.791 ms | 0.2601 ms | 0.7670 ms |   3.758 ms |  0.98 | Same            |    0.29 | 1046.8750 |  52,987 B | 1015.6250 | 1000.0000 |  34.61 MB |        1.00 |
|               |           |                                                     |               |            |           |           |            |       |                 |         |           |           |           |           |           |             |
| **bsdiff_create** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**           | **random-32K**    |   **5.432 ms** | **0.2435 ms** | **0.7180 ms** |   **5.366 ms** |  **1.00** | **Baseline**        |    **0.00** | **1046.8750** |  **54,175 B** | **1015.6250** |  **992.1875** |  **34.67 MB** |        **1.00** |
| bsdiff_create | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-matchlength/ | random-32K    |   5.460 ms | 0.2590 ms | 0.7637 ms |   5.336 ms |  1.02 | Same            |    0.19 | 1054.6875 |  54,003 B | 1015.6250 | 1000.0000 |  34.67 MB |        1.00 |
|               |           |                                                     |               |            |           |           |            |       |                 |         |           |           |           |           |           |             |
| **bsdiff_create** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**           | **random-4K**     |   **3.590 ms** | **0.2520 ms** | **0.7430 ms** |   **3.396 ms** |  **1.00** | **Baseline**        |    **0.00** | **1046.8750** |  **52,044 B** | **1015.6250** | **1000.0000** |  **34.61 MB** |        **1.00** |
| bsdiff_create | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-matchlength/ | random-4K     |   4.464 ms | 0.3727 ms | 1.0990 ms |   4.506 ms |  1.29 | Slower          |    0.40 |  828.1250 |  53,003 B |  789.0625 |  781.2500 |  34.61 MB |        1.00 |
|               |           |                                                     |               |            |           |           |            |       |                 |         |           |           |           |           |           |             |
| **bsdiff_create** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**           | **repetitive-1M** |  **84.551 ms** | **1.6646 ms** | **3.2858 ms** |  **84.150 ms** |  **1.00** | **Baseline**        |    **0.00** | **2714.2857** |  **50,304 B** |  **571.4286** |  **428.5714** |  **53.25 MB** |        **1.00** |
| bsdiff_create | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-matchlength/ | repetitive-1M |  84.309 ms | 1.6123 ms | 2.9073 ms |  84.362 ms |  1.00 | Same            |    0.05 | 2714.2857 |  50,633 B |  571.4286 |  428.5714 |  53.25 MB |        1.00 |
