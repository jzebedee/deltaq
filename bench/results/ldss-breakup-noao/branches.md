| Method | baseline | candidate |
|---|---|---|
| `DeltaQ.SuffixSorting.LibDivSufSort.DivSufSort.divsufsort(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>)` | 47 jcc / 1225 B | 151 jcc / 3915 B |
| `DeltaQ.SuffixSorting.LibDivSufSort.DivSufSort.sort_typeBstar(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>, System.Span`1<Int32>, System.Span`1<Int32>)` | 121 jcc / 2598 B | - |
| `DeltaQ.SuffixSorting.LibDivSufSort.SsSort.ss_heapsort(System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Int32>, System.Span`1<Int32>, Int32)` | - | 54 jcc / 980 B |
| `DeltaQ.SuffixSorting.LibDivSufSort.SsSort.ss_mintrosort(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>, Int32, Int32, Int32, Int32)` | 391 jcc / 11524 B | 382 jcc / 11258 B |
| `System.Buffers.SharedArrayPool`1[[DeltaQ.SuffixSorting.LibDivSufSort.TrSort+TrStackItem, DeltaQ.SuffixSorting.LibDivSufSort]].Rent(Int32)` | 17 jcc / 706 B | 17 jcc / 703 B |

Total jcc (methods matching 'DeltaQ.SuffixSorting.LibDivSufSort'): baseline 1002, candidate 1030
