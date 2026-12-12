| Method | baseline | candidate |
|---|---|---|
| `DeltaQ.SuffixSorting.LibDivSufSort.DivSufSort.divsufsort(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>)` | 88 jcc / 2645 B | 74 jcc / 2314 B |
| `DeltaQ.SuffixSorting.LibDivSufSort.DivSufSort.sort_typeBstar(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>)` | 114 jcc / 2838 B | - |
| `DeltaQ.SuffixSorting.LibDivSufSort.DivSufSort.sort_typeBstar(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>, System.Span`1<Int32>, System.Span`1<Int32>)` | - | 121 jcc / 2653 B |
| `DeltaQ.SuffixSorting.SAIS.GoSAIS.Sort(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>)` | 147 jcc / 5212 B | 147 jcc / 5213 B |
| `DeltaQ.SuffixSorting.SAIS.GoSAIS`1[[System.Byte, System.Private.CoreLib]].unmap_8_32(DeltaQ.SuffixSorting.SAIS.TextAccessor`1<Byte>, System.Span`1<Int32>, Int32)` | 15 jcc / 254 B | 15 jcc / 261 B |
| `DeltaQ.SuffixSorting.SAIS.GoSAIS`1[[System.Int32, System.Private.CoreLib]].length_t_32(DeltaQ.SuffixSorting.SAIS.TextAccessor`1<Int32>, System.Span`1<Int32>)` | 12 jcc / 214 B | 12 jcc / 229 B |
| `DeltaQ.SuffixSorting.SAIS.GoSAIS`1[[System.Int32, System.Private.CoreLib]].recurse_32(System.Span`1<Int32>, System.Span`1<Int32>, Int32, Int32)` | 180 jcc / 4973 B | 180 jcc / 5003 B |
| `DeltaQ.SuffixSorting.SAIS.GoSAIS`1[[System.Int32, System.Private.CoreLib]].sais_32(DeltaQ.SuffixSorting.SAIS.TextAccessor`1<Int32>, Int32, System.Span`1<Int32>, System.Span`1<Int32>)` | 153 jcc / 3683 B | 153 jcc / 3742 B |
| `DeltaQ.SuffixSorting.SAIS.SAIS`1[[System.Byte, System.Private.CoreLib]].sais_main(DeltaQ.SuffixSorting.SAIS.TextAccessor`1<Byte>, System.Span`1<Int32>, Int32, Int32, Int32)` | 314 jcc / 7016 B | 314 jcc / 7325 B |
| `DeltaQ.SuffixSorting.SAIS.SAIS`1[[System.Int32, System.Private.CoreLib]].sais_main(DeltaQ.SuffixSorting.SAIS.TextAccessor`1<Int32>, System.Span`1<Int32>, Int32, Int32, Int32)` | 303 jcc / 6935 B | 303 jcc / 6907 B |
| `System.Buffers.SharedArrayPool`1[[DeltaQ.SuffixSorting.LibDivSufSort.TrSort+TrStackItem, DeltaQ.SuffixSorting.LibDivSufSort]].Rent(Int32)` | 17 jcc / 703 B | 17 jcc / 706 B |

Total jcc (methods matching 'DeltaQ.SuffixSorting'): baseline 2383, candidate 2376
