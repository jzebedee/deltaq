| Method | baseline | candidate |
|---|---|---|
| `DeltaQ.SuffixSorting.LibDivSufSort.DivSufSort.divsufsort(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>)` | 74 jcc / 2367 B | 47 jcc / 1250 B |
| `DeltaQ.SuffixSorting.LibDivSufSort.DivSufSort.sort_typeBstar(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>, System.Span`1<Int32>, System.Span`1<Int32>)` | 129 jcc / 2988 B | 129 jcc / 2999 B |
| `DeltaQ.SuffixSorting.LibDivSufSort.SsSort.ss_mintrosort(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>, Int32, Int32, Int32, Int32)` | 338 jcc / 10647 B | 319 jcc / 10123 B |

Total jcc (methods matching 'DeltaQ.SuffixSorting.LibDivSufSort'): baseline 578, candidate 532
