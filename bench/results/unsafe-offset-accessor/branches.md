| Method | baseline | candidate |
|---|---|---|
| `DeltaQ.SuffixSorting.LibDivSufSort.DivSufSort.divsufsort(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>)` | 88 jcc / 2610 B | 88 jcc / 2614 B |
| `DeltaQ.SuffixSorting.LibDivSufSort.DivSufSort.sort_typeBstar(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>)` | 115 jcc / 2859 B | 114 jcc / 2848 B |
| `DeltaQ.SuffixSorting.LibDivSufSort.SsSort.ss_mintrosort(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>, Int32, Int32, Int32, Int32)` | 405 jcc / 12150 B | 340 jcc / 12391 B |
| `System.Buffers.SharedArrayPool`1[[DeltaQ.SuffixSorting.LibDivSufSort.TrSort+TrStackItem, DeltaQ.SuffixSorting.LibDivSufSort]].Rent(Int32)` | 17 jcc / 706 B | 17 jcc / 703 B |

Total jcc (methods matching 'DeltaQ.SuffixSorting.LibDivSufSort'): baseline 1094, candidate 1028
