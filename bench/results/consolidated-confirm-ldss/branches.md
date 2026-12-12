| Method | baseline | candidate |
|---|---|---|
| `DeltaQ.SuffixSorting.LibDivSufSort.DivSufSort.divsufsort(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>)` | 88 jcc / 2889 B | 47 jcc / 1250 B |
| `DeltaQ.SuffixSorting.LibDivSufSort.DivSufSort.sort_typeBstar(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>)` | 116 jcc / 2898 B | - |
| `DeltaQ.SuffixSorting.LibDivSufSort.DivSufSort.sort_typeBstar(System.ReadOnlySpan`1<Byte>, System.Span`1<Int32>, System.Span`1<Int32>, System.Span`1<Int32>)` | - | 129 jcc / 2999 B |

Total jcc (methods matching 'DeltaQ'): baseline 208, candidate 180
