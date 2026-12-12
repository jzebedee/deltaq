| Method | baseline | candidate |
|---|---|---|
| `DeltaQ.BsDiff.Patch+<>c__DisplayClass1_0.<Apply>g__openPatchStream|0(Int64, Int64)` | 9 jcc / 606 B | 13 jcc / 657 B |
| `DeltaQ.BsDiff.Patch.Apply(System.ReadOnlyMemory`1<Byte>, System.ReadOnlyMemory`1<Byte>, System.IO.Stream)` | 13 jcc / 938 B | 13 jcc / 930 B |
| `DeltaQ.BsDiff.Patch.ApplyInternal(Int64, System.IO.Stream, System.IO.Stream, System.IO.Stream, System.IO.Stream, System.IO.Stream)` | - | 139 jcc / 5214 B |
| `DeltaQ.BsDiff.Patch.ApplyInternal(Int64, System.IO.Stream, System.IO.Stream, System.IO.Stream, System.IO.Stream, System.IO.Stream, Int32)` | 153 jcc / 6290 B | - |
| `DeltaQ.BsDiff.Patch.CreatePatchStreams(OpenPatchStream, System.IO.Stream ByRef, System.IO.Stream ByRef, System.IO.Stream ByRef)` | 55 jcc / 4123 B | 71 jcc / 4187 B |

Total jcc (methods matching 'DeltaQ.BsDiff'): baseline 230, candidate 236
