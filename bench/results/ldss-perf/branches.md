| Method | baseline | candidate |
|---|---|---|
| `DeltaQ.SuffixSorting.LibDivSufSort.DivSufSort.divsufsort(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>)` | 74 jcc / 2280 B | 47 jcc / 1237 B |
| `DeltaQ.SuffixSorting.LibDivSufSort.DivSufSort.sort_typeBstar(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>, System.Span`1<Int32>, System.Span`1<Int32>)` | 128 jcc / 2784 B | 121 jcc / 2608 B |
| `DeltaQ.SuffixSorting.LibDivSufSort.SsSort.ss_mintrosort(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>, Int32, Int32, Int32, Int32)` | 405 jcc / 12200 B | 368 jcc / 11046 B |
| `DeltaQ.SuffixSorting.LibDivSufSort.SsSort.sssort(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>, Int32, Int32, Int32, Int32, Int32, Int32, Int32, Boolean)` | 37 jcc / 1646 B | 35 jcc / 1562 B |
| `DeltaQ.SuffixSorting.LibDivSufSort.TrSort.tr_introsort(Int32, Int32, System.Span`1<Int32>, Int32, Int32, DeltaQ.SuffixSorting.LibDivSufSort.Budget ByRef)` | 430 jcc / 14168 B | 387 jcc / 11804 B |
| `System.Buffers.SharedArrayPool`1[[DeltaQ.SuffixSorting.LibDivSufSort.TrSort+TrStackItem, DeltaQ.SuffixSorting.LibDivSufSort]].Rent(Int32)` | 17 jcc / 706 B | 17 jcc / 703 B |

Total jcc (methods matching 'DeltaQ.SuffixSorting.LibDivSufSort'): baseline 1093, candidate 977
