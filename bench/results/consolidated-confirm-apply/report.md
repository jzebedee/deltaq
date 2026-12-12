```

BenchmarkDotNet v0.16.0-preview.2, Windows 11 (10.0.26300.10251)
AMD Ryzen 9 3900X 3.79GHz, 1 CPU, 24 logical and 12 physical cores
Memory: 63.92 GB Total, 35.19 GB Available
.NET SDK 11.0.101
  [Host]    : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  baseline  : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3
  candidate : .NET 11.0.1 (11.0.1, 11.0.126.57004), X64 RyuJIT x86-64-v3

LaunchCount=3  

```
| Method       | Job       | Arguments                                 | Input         | Mean     | Error     | StdDev    | Median   | Ratio | MannWhitney(3%) | RatioSD | Gen0     | Code Size | Gen1     | Gen2     | Allocated | Alloc Ratio |
|------------- |---------- |------------------------------------------ |-------------- |---------:|----------:|----------:|---------:|------:|---------------- |--------:|---------:|----------:|---------:|---------:|----------:|------------:|
| **bsdiff_apply** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/** | **random-256**    | **1.275 ms** | **0.0144 ms** | **0.0354 ms** | **1.273 ms** |  **1.00** | **Baseline**        |    **0.00** | **626.9531** |  **11,401 B** | **611.3281** | **603.5156** |  **13.06 MB** |        **1.00** |
| bsdiff_apply | candidate | /p:DeltaQRoot=S:/Work/deltaq/             | random-256    | 1.285 ms | 0.0130 ms | 0.0274 ms | 1.283 ms |  1.01 | Same            |    0.04 | 599.6094 |  11,136 B | 582.0313 | 576.1719 |  13.06 MB |        1.00 |
|              |           |                                           |               |          |           |           |          |       |                 |         |          |           |          |          |           |             |
| **bsdiff_apply** | **baseline**  | **/p:DeltaQRoot=S:/Work/deltaq-wt/baseline/** | **repetitive-1M** | **8.456 ms** | **0.1206 ms** | **0.2266 ms** | **8.353 ms** |  **1.00** | **Baseline**        |    **0.00** | **515.6250** |  **12,360 B** | **500.0000** | **500.0000** |  **13.06 MB** |        **1.00** |
| bsdiff_apply | candidate | /p:DeltaQRoot=S:/Work/deltaq/             | repetitive-1M | 7.845 ms | 0.0345 ms | 0.0614 ms | 7.839 ms |  0.93 | Faster          |    0.03 | 328.1250 |  11,126 B | 312.5000 | 312.5000 |  13.06 MB |        1.00 |
