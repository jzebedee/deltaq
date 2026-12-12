| Method | baseline | candidate |
|---|---|---|
| `DeltaQ.SuffixSorting.LibDivSufSort.DivSufSort.divsufsort(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>)` | 88 jcc / 2639 B | 74 jcc / 2261 B |
| `DeltaQ.SuffixSorting.SAIS.GoSAIS.Sort(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>)` | 92 jcc / 2416 B | 92 jcc / 2405 B |
| `DeltaQ.SuffixSorting.SAIS.SAIS`1[[System.Byte, System.Private.CoreLib]].sais_main(DeltaQ.SuffixSorting.SAIS.TextAccessor`1<Byte>, System.Span`1<Int32>, Int32, Int32, Int32)` | 306 jcc / 7162 B | 306 jcc / 7143 B |

Total jcc (methods matching 'DeltaQ.SuffixSorting'): baseline 486, candidate 472
