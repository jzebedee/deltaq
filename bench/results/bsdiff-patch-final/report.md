```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 3900X 3.79GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 63.92 GB Total, 28.42 GB Available
.NET SDK 11.0.101
  [Host]    : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  baseline  : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  candidate : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3


```
| Method       | Job       | Arguments                                     | Input         | Mean     | Error     | StdDev    | Ratio | MannWhitney(3%) | RatioSD | Gen0      | Code Size | Gen1     | Gen2     | Allocated | Alloc Ratio |
|------------- |---------- |---------------------------------------------- |-------------- |---------:|----------:|----------:|------:|---------------- |--------:|----------:|----------:|---------:|---------:|----------:|------------:|
| **bsdiff_apply** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**     | **random-1M**     | **9.581 ms** | **0.1874 ms** | **0.3080 ms** |  **1.00** | **Baseline**        |    **0.00** |  **500.0000** |  **15,295 B** | **484.3750** | **484.3750** |  **13.06 MB** |        **1.00** |
| bsdiff_apply | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/ | random-1M     | 8.865 ms | 0.1630 ms | 0.1525 ms |  0.93 | Faster          |    0.03 |  562.5000 |  14,339 B | 546.8750 | 539.0625 |  13.06 MB |        1.00 |
|              |           |                                               |               |          |           |           |       |                 |         |           |           |          |          |           |             |
| **bsdiff_apply** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**     | **random-256**    | **1.363 ms** | **0.0235 ms** | **0.0196 ms** |  **1.00** | **Baseline**        |    **0.00** |  **718.7500** |  **15,905 B** | **699.2188** | **695.3125** |  **13.06 MB** |        **1.00** |
| bsdiff_apply | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/ | random-256    | 1.267 ms | 0.0546 ms | 0.1611 ms |  0.93 | Same            |    0.12 |  431.6406 |  14,359 B | 417.9688 | 410.1563 |  13.06 MB |        1.00 |
|              |           |                                               |               |          |           |           |       |                 |         |           |           |          |          |           |             |
| **bsdiff_apply** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**     | **random-32K**    | **1.645 ms** | **0.0251 ms** | **0.0222 ms** |  **1.00** | **Baseline**        |    **0.00** |  **910.1563** |  **15,866 B** | **892.5781** | **886.7188** |  **13.06 MB** |        **1.00** |
| bsdiff_apply | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/ | random-32K    | 1.654 ms | 0.0324 ms | 0.0332 ms |  1.01 | Same            |    0.02 |  908.2031 |  14,533 B | 890.6250 | 884.7656 |  13.06 MB |        1.00 |
|              |           |                                               |               |          |           |           |       |                 |         |           |           |          |          |           |             |
| **bsdiff_apply** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**     | **random-4K**     | **1.381 ms** | **0.0255 ms** | **0.0226 ms** |  **1.00** | **Baseline**        |    **0.00** |  **869.1406** |  **15,924 B** | **847.6563** | **845.7031** |  **13.06 MB** |        **1.00** |
| bsdiff_apply | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/ | random-4K     | 1.398 ms | 0.0265 ms | 0.0235 ms |  1.01 | Same            |    0.02 |  835.9375 |  14,355 B | 818.3594 | 812.5000 |  13.06 MB |        1.00 |
|              |           |                                               |               |          |           |           |       |                 |         |           |           |          |          |           |             |
| **bsdiff_apply** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**     | **repetitive-1M** | **9.910 ms** | **0.1977 ms** | **0.3302 ms** |  **1.00** | **Baseline**        |    **0.00** |  **500.0000** |  **16,787 B** | **484.3750** | **484.3750** |  **13.06 MB** |        **1.00** |
| bsdiff_apply | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/ | repetitive-1M | 8.974 ms | 0.1705 ms | 0.2445 ms |  0.91 | Faster          |    0.04 | 1015.6250 |  14,319 B | 992.1875 | 992.1875 |  13.06 MB |        1.00 |
