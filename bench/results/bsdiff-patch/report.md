```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 3900X 3.79GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 63.92 GB Total, 38.49 GB Available
.NET SDK 11.0.101
  [Host]    : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  baseline  : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  candidate : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3


```
| Method       | Job       | Arguments                                     | Input         | Mean     | Error     | StdDev    | Ratio | MannWhitney(3%) | RatioSD | Gen0     | Code Size | Gen1     | Gen2     | Allocated | Alloc Ratio |
|------------- |---------- |---------------------------------------------- |-------------- |---------:|----------:|----------:|------:|---------------- |--------:|---------:|----------:|---------:|---------:|----------:|------------:|
| **bsdiff_apply** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**     | **random-1M**     | **9.644 ms** | **0.1900 ms** | **0.2188 ms** |  **1.00** | **Baseline**        |    **0.00** | **500.0000** |  **16,797 B** | **484.3750** | **484.3750** |  **13.06 MB** |        **1.00** |
| bsdiff_apply | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/ | random-1M     | 8.985 ms | 0.1766 ms | 0.3185 ms |  0.93 | Faster          |    0.04 | 640.6250 |  15,755 B | 625.0000 | 625.0000 |  13.06 MB |        1.00 |
|              |           |                                               |               |          |           |           |       |                 |         |          |           |          |          |           |             |
| **bsdiff_apply** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**     | **random-256**    | **1.483 ms** | **0.0293 ms** | **0.0359 ms** |  **1.00** | **Baseline**        |    **0.00** | **660.1563** |  **15,915 B** | **644.5313** | **636.7188** |  **13.06 MB** |        **1.00** |
| bsdiff_apply | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/ | random-256    | 1.485 ms | 0.0284 ms | 0.0316 ms |  1.00 | Same            |    0.03 | 716.7969 |  15,823 B | 699.2188 | 693.3594 |  13.06 MB |        1.00 |
|              |           |                                               |               |          |           |           |       |                 |         |          |           |          |          |           |             |
| **bsdiff_apply** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**     | **random-32K**    | **1.734 ms** | **0.0186 ms** | **0.0165 ms** |  **1.00** | **Baseline**        |    **0.00** | **990.2344** |  **15,862 B** | **972.6563** | **966.7969** |  **13.06 MB** |        **1.00** |
| bsdiff_apply | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/ | random-32K    | 1.741 ms | 0.0335 ms | 0.0314 ms |  1.00 | Same            |    0.02 | 761.7188 |  15,849 B | 742.1875 | 738.2813 |  13.06 MB |        1.00 |
|              |           |                                               |               |          |           |           |       |                 |         |          |           |          |          |           |             |
| **bsdiff_apply** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**     | **random-4K**     | **1.514 ms** | **0.0219 ms** | **0.0194 ms** |  **1.00** | **Baseline**        |    **0.00** | **898.4375** |  **15,932 B** | **880.8594** | **875.0000** |  **13.06 MB** |        **1.00** |
| bsdiff_apply | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/ | random-4K     | 1.513 ms | 0.0289 ms | 0.0309 ms |  1.00 | Same            |    0.02 | 878.9063 |  15,902 B | 863.2813 | 855.4688 |  13.06 MB |        1.00 |
|              |           |                                               |               |          |           |           |       |                 |         |          |           |          |          |           |             |
| **bsdiff_apply** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/**     | **repetitive-1M** | **9.535 ms** | **0.1892 ms** | **0.2945 ms** |  **1.00** | **Baseline**        |    **0.00** | **609.3750** |  **16,775 B** | **593.7500** | **593.7500** |  **13.06 MB** |        **1.00** |
| bsdiff_apply | candidate | /p:DeltaQRoot=S:/Work/deltaq-wt/bsdiff-patch/ | repetitive-1M | 8.968 ms | 0.1773 ms | 0.1821 ms |  0.94 | Same            |    0.03 | 492.1875 |  15,756 B | 468.7500 | 468.7500 |  13.06 MB |        1.00 |
