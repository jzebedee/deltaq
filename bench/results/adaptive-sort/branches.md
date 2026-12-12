| Method | baseline | candidate |
|---|---|---|
| `DeltaQ.AdaptiveSuffixSort.For(Int32)` | - | 0 jcc / 34 B |
| `DeltaQ.Benchmarks.AbBenchmarks.cli_default_sort()` | 4 jcc / 307 B | 6 jcc / 391 B |
| `DeltaQ.SuffixSorting.LibDivSufSort.DivSufSort.divsufsort(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>)` | 88 jcc / 2654 B | 88 jcc / 2653 B |
| `DeltaQ.SuffixSorting.LibDivSufSort.DivSufSort.sort_typeBstar(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>)` | 116 jcc / 2870 B | 116 jcc / 2834 B |
| `DeltaQ.SuffixSorting.SAIS.GoSAIS.Sort(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>)` | - | 93 jcc / 2415 B |

Total jcc (methods matching 'DeltaQ'): baseline 208, candidate 303
