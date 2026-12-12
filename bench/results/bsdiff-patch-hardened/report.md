```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 3900X 3.79GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 63.92 GB Total, 26.44 GB Available
.NET SDK 11.0.101
  [Host]    : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  baseline  : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  candidate : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3


```
| Method       | Job       | Arguments                                     | Input         | Mean     | Error     | StdDev    | Ratio | MannWhitney(3%) | RatioSD | Gen0      | Code Size | Gen1     | Gen2     | Allocated | Alloc Ratio |
|------------- |---------- |---------------------------------------------- |-------------- |---------:|----------:|----------:|------:|---------------- |--------:|----------:|----------:|---------:|---------:|----------:|------------:|
| **bsdiff_apply** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**     | **random-1M**     | **9.095 ms** | **0.1567 ms** | **0.2703 ms** |  **1.00** | **Baseline**        |    **0.00** | **1000.0000** |  **16,801 B** | **984.3750** | **984.3750** |  **13.06 MB** |        **1.00** |
| bsdiff_apply | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/ | random-1M     | 8.444 ms | 0.1651 ms | 0.2471 ms |  0.93 | Faster          |    0.04 | 1015.6250 |  15,894 B | 992.1875 | 992.1875 |  13.06 MB |        1.00 |
|              |           |                                               |               |          |           |           |       |                 |         |           |           |          |          |           |             |
| **bsdiff_apply** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**     | **random-256**    | **1.213 ms** | **0.0451 ms** | **0.1329 ms** |  **1.00** | **Baseline**        |    **0.00** |  **468.7500** |  **15,904 B** | **455.0781** | **447.2656** |  **13.06 MB** |        **1.00** |
| bsdiff_apply | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/ | random-256    | 1.142 ms | 0.0488 ms | 0.1432 ms |  0.95 | Same            |    0.16 |  439.4531 |  14,311 B | 427.7344 | 417.9688 |  13.06 MB |        1.00 |
|              |           |                                               |               |          |           |           |       |                 |         |           |           |          |          |           |             |
| **bsdiff_apply** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**     | **random-32K**    | **1.677 ms** | **0.0313 ms** | **0.0278 ms** |  **1.00** | **Baseline**        |    **0.00** |  **746.0938** |  **15,862 B** | **726.5625** | **722.6563** |  **13.06 MB** |        **1.00** |
| bsdiff_apply | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/ | random-32K    | 1.697 ms | 0.0332 ms | 0.0408 ms |  1.01 | Same            |    0.03 |  814.4531 |  16,791 B | 798.8281 | 791.0156 |  13.06 MB |        1.00 |
|              |           |                                               |               |          |           |           |       |                 |         |           |           |          |          |           |             |
| **bsdiff_apply** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**     | **random-4K**     | **1.406 ms** | **0.0263 ms** | **0.0233 ms** |  **1.00** | **Baseline**        |    **0.00** |  **871.0938** |  **15,928 B** | **851.5625** | **847.6563** |  **13.06 MB** |        **1.00** |
| bsdiff_apply | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/ | random-4K     | 1.427 ms | 0.0356 ms | 0.1044 ms |  1.02 | Same            |    0.08 |  505.8594 |  16,021 B | 488.2813 | 482.4219 |  13.06 MB |        1.00 |
|              |           |                                               |               |          |           |           |       |                 |         |           |           |          |          |           |             |
| **bsdiff_apply** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**     | **repetitive-1M** | **9.420 ms** | **0.1868 ms** | **0.2494 ms** |  **1.00** | **Baseline**        |    **0.00** |  **500.0000** |  **16,783 B** | **484.3750** | **484.3750** |  **13.06 MB** |        **1.00** |
| bsdiff_apply | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/ | repetitive-1M | 8.616 ms | 0.1663 ms | 0.1475 ms |  0.92 | Faster          |    0.03 |  523.4375 |  14,344 B | 500.0000 | 500.0000 |  13.06 MB |        1.00 |
