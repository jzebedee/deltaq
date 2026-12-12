| Method | baseline | candidate |
|---|---|---|
| `DeltaQ.BsDiff.Diff.Create(System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>, System.IO.Stream, DeltaQ.SuffixSorting.ISuffixSort)` | 306 jcc / 13800 B | 241 jcc / 10137 B |
| `DeltaQ.BsDiff.Diff.CreateCore(System.ReadOnlySpan`1<Int32>, System.ReadOnlySpan`1<Byte>, System.ReadOnlySpan`1<Byte>, System.IO.Stream, System.IO.Stream, System.IO.Stream)` | - | 151 jcc / 6207 B |
| `DeltaQ.BsDiff.SpanExtensions.WritePackedLong(System.Span`1<Byte>, Int64)` | 3 jcc / 130 B | - |

Total jcc (methods matching 'DeltaQ.BsDiff'): baseline 309, candidate 392
