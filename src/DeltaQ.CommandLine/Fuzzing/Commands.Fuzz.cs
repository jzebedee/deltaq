using DeltaQ.CommandLine.Fuzzing;
using DeltaQ.SuffixSorting.SAIS;
using SharpFuzz;
using System;
using System.CommandLine;
using System.IO;

namespace DeltaQ.CommandLine;
using static SuffixSortingVerifier;

internal static partial class Commands
{
    public static Command FuzzCommand()
    {
        var command = new Command("fuzz", "Fuzzit");

        command.SetAction(_ =>
        {
            Fuzzer.Run((Stream s) =>
            {
                using var ms = new MemoryStream();
                s.CopyTo(ms);

                if (!ms.TryGetBuffer(out var T))
                {
                    throw new InvalidOperationException();
                }

                var sais = new GoSAIS();
                using var ownedSA = sais.Sort(T);
                var SA = ownedSA.Span;

                Verify(T, SA);
            });
            return 0;
        });

        return command;
    }
}