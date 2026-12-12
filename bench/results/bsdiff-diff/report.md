```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 3900X 3.79GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 63.92 GB Total, 37.83 GB Available
.NET SDK 11.0.101
  [Host]    : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  baseline  : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  candidate : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3


```
| Method        | Job       | Arguments                                     | Input         | Mean      | Error     | StdDev    | Median    | Ratio | MannWhitney(3%) | RatioSD | Gen0      | Code Size | Gen1      | Gen2      | Allocated | Alloc Ratio |
|-------------- |---------- |---------------------------------------------- |-------------- |----------:|----------:|----------:|----------:|------:|---------------- |--------:|----------:|----------:|----------:|----------:|----------:|------------:|
| **bsdiff_create** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/** | **random-1M**     | **76.020 ms** | **1.5143 ms** | **3.6861 ms** | **76.299 ms** |  **1.00** | **Baseline**        |    **0.00** | **2714.2857** |  **50,231 B** |  **571.4286** |  **428.5714** |  **53.57 MB** |        **1.00** |
| bsdiff_create | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-diff/  | random-1M     | 76.589 ms | 1.5184 ms | 2.6594 ms | 76.691 ms |  1.01 | Same            |    0.06 | 2857.1429 |  47,469 B |  714.2857 |  571.4286 |  53.57 MB |        1.00 |
|               |           |                                               |               |           |           |           |           |       |                 |         |           |           |           |           |           |             |
| **bsdiff_create** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/** | **random-256**    |  **3.421 ms** | **0.1844 ms** | **0.5436 ms** |  **3.377 ms** |  **1.00** | **Baseline**        |    **0.00** | **1000.0000** |  **53,041 B** |  **972.6563** |  **953.1250** |  **34.61 MB** |        **1.00** |
| bsdiff_create | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-diff/  | random-256    |  3.308 ms | 0.1910 ms | 0.5631 ms |  3.156 ms |  0.99 | Same            |    0.23 |  679.6875 |  49,406 B |  648.4375 |  632.8125 |  34.61 MB |        1.00 |
|               |           |                                               |               |           |           |           |           |       |                 |         |           |           |           |           |           |             |
| **bsdiff_create** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/** | **random-32K**    |  **5.092 ms** | **0.1672 ms** | **0.4930 ms** |  **4.964 ms** |  **1.00** | **Baseline**        |    **0.00** |  **875.0000** |  **54,195 B** |  **835.9375** |  **820.3125** |  **34.67 MB** |        **1.00** |
| bsdiff_create | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-diff/  | random-32K    |  5.039 ms | 0.1502 ms | 0.4430 ms |  4.967 ms |  1.00 | Same            |    0.13 | 1023.4375 |  51,175 B |  984.3750 |  968.7500 |  34.67 MB |        1.00 |
|               |           |                                               |               |           |           |           |           |       |                 |         |           |           |           |           |           |             |
| **bsdiff_create** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/** | **random-4K**     |  **3.613 ms** | **0.1935 ms** | **0.5705 ms** |  **3.759 ms** |  **1.00** | **Baseline**        |    **0.00** |  **914.0625** |  **51,948 B** |  **882.8125** |  **867.1875** |  **34.61 MB** |        **1.00** |
| bsdiff_create | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-diff/  | random-4K     |  3.329 ms | 0.1717 ms | 0.5061 ms |  3.061 ms |  0.95 | Same            |    0.21 | 1046.8750 |  48,839 B | 1015.6250 | 1000.0000 |  34.61 MB |        1.00 |
|               |           |                                               |               |           |           |           |           |       |                 |         |           |           |           |           |           |             |
| **bsdiff_create** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/** | **repetitive-1M** | **83.123 ms** | **1.9579 ms** | **5.6802 ms** | **82.009 ms** |  **1.00** | **Baseline**        |    **0.00** | **2833.3333** |  **50,403 B** |  **666.6667** |  **500.0000** |  **53.25 MB** |        **1.00** |
| bsdiff_create | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-diff/  | repetitive-1M | 79.503 ms | 1.5827 ms | 3.7305 ms | 79.562 ms |  0.96 | Same            |    0.08 | 2857.1429 |  47,332 B |  714.2857 |  571.4286 |  53.25 MB |        1.00 |
