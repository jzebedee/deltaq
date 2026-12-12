| Method | baseline | candidate |
|---|---|---|
| `DeltaQ.BsDiff.Patch.Apply(System.ReadOnlyMemory`1<Byte>, System.ReadOnlyMemory`1<Byte>, System.IO.Stream)` | 13 jcc / 938 B | 13 jcc / 930 B |
| `DeltaQ.BsDiff.Patch.ApplyInternal(Int64, System.IO.Stream, System.IO.Stream, System.IO.Stream, System.IO.Stream, System.IO.Stream)` | - | 124 jcc / 5237 B |
| `DeltaQ.BsDiff.Patch.ApplyInternal(Int64, System.IO.Stream, System.IO.Stream, System.IO.Stream, System.IO.Stream, System.IO.Stream, Int32)` | 127 jcc / 5331 B | - |
| `DeltaQ.BsDiff.Patch.CreatePatchStreams(OpenPatchStream, System.IO.Stream ByRef, System.IO.Stream ByRef, System.IO.Stream ByRef)` | 55 jcc / 4123 B | 55 jcc / 3960 B |

Total jcc (methods matching 'DeltaQ.BsDiff'): baseline 204, candidate 201
