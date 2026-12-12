using DeltaQ.BsDiff;
using DeltaQ.SuffixSorting;
using DeltaQ.SuffixSorting.LibDivSufSort;
using DeltaQ.SuffixSorting.SAIS;
using DeltaQ.Tests;
using System.Buffers.Binary;

namespace DeltaQ.Fuzzing;

internal delegate void Target(ReadOnlySpan<byte> data);

internal static class Targets
{
    // Instrumented code must not run before Fuzzer.LibFuzzer.Run sets up coverage shared memory, so the sorts live in
    // a holder whose static initializer first runs inside a target.
    private static class Sorts
    {
        public static readonly ISuffixSort Sais = new SAIS();
        public static readonly ISuffixSort GoSais = new GoSAIS();
        public static readonly ISuffixSort Ldss = new LibDivSufSort();
    }

    public static IReadOnlyDictionary<string, Target> All { get; } = new Dictionary<string, Target>
    {
        ["sais"] = data => SuffixSort(Sorts.Sais, Sorts.Ldss, data),
        ["gosais"] = data => SuffixSort(Sorts.GoSais, Sorts.Ldss, data),
        ["ldss"] = data => SuffixSort(Sorts.Ldss, Sorts.Sais, data),
        ["bsdiff"] = BsDiffRoundTrip,
        ["bspatch"] = BsPatchMalformed,
    };

    /// <summary>
    /// Sorts <paramref name="text"/> with <paramref name="sort"/> through both ISuffixSort overloads and checks the result
    /// three ways: libdivsufsort's sufcheck, a direct pairwise suffix comparison, and exact agreement with an independent
    /// implementation (a suffix array is unique, so every correct implementation produces the same one).
    /// </summary>
    private static void SuffixSort(ISuffixSort sort, ISuffixSort reference, ReadOnlySpan<byte> text)
    {
        using var owned = sort.Sort(text);
        ReadOnlySpan<int> sa = owned.Memory.Span[..text.Length];

        var result = LDSSChecker.Check(text, sa, verbose: false);
        if (result != LDSSChecker.ResultCode.Done)
        {
            throw new InvalidOperationException($"sufcheck failed: {result}");
        }
        SuffixSortingVerifier.Verify(text, sa);

        var into = new int[text.Length];
        sort.Sort(text, into);
        if (!sa.SequenceEqual(into))
        {
            throw new InvalidOperationException("Sort(text) and Sort(text, suffixes) disagree");
        }

        reference.Sort(text, into);
        if (!sa.SequenceEqual(into))
        {
            throw new InvalidOperationException($"{sort.GetType().Name} and {reference.GetType().Name} disagree");
        }
    }

    /// <summary>
    /// Splits the input into old/new data, creates a patch and applies it through both Patch.Apply overloads; the result
    /// must reproduce the new data exactly. Patches from two different suffix sorts must be byte-identical.
    /// </summary>
    private static void BsDiffRoundTrip(ReadOnlySpan<byte> data)
    {
        if (data.Length < sizeof(ushort))
        {
            return;
        }

        // first two bytes choose where the remainder splits into old and new data
        var split = BinaryPrimitives.ReadUInt16LittleEndian(data) % (data.Length - sizeof(ushort) + 1);
        data = data[sizeof(ushort)..];
        var oldData = data[..split].ToArray();
        var newData = data[split..];

        var patchStream = new MemoryStream();
        Diff.Create(oldData, newData, patchStream, Sorts.Ldss);
        var patch = patchStream.ToArray();

        var other = new MemoryStream();
        Diff.Create(oldData, newData, other, Sorts.Sais);
        if (!patch.AsSpan().SequenceEqual(other.ToArray()))
        {
            throw new InvalidOperationException("Patches from LibDivSufSort and SAIS differ");
        }

        var output = new MemoryStream();
        Patch.Apply(oldData, patch, output);
        if (!output.ToArray().AsSpan().SequenceEqual(newData))
        {
            throw new InvalidOperationException("Round trip (memory) did not reproduce the new data");
        }

        output.SetLength(0);
        Patch.Apply(new MemoryStream(oldData, writable: false), OpenPatch, output);
        if (!output.ToArray().AsSpan().SequenceEqual(newData))
        {
            throw new InvalidOperationException("Round trip (stream) did not reproduce the new data");
        }

        Stream OpenPatch(long offset, long length)
            => new MemoryStream(patch, (int)offset, length > 0 ? (int)length : patch.Length - (int)offset, writable: false);
    }

    /// <summary>
    /// Applies arbitrary bytes as a patch to arbitrary old data. A malformed patch may only be rejected with
    /// <see cref="InvalidOperationException"/> ("Corrupt patch"); any other exception, a hang (libFuzzer -timeout) or
    /// runaway memory (-rss_limit_mb) is a finding. Output can never exceed the size the header declares.
    /// </summary>
    private static void BsPatchMalformed(ReadOnlySpan<byte> data)
    {
        if (data.Length < sizeof(ushort))
        {
            return;
        }

        var split = BinaryPrimitives.ReadUInt16LittleEndian(data) % (data.Length - sizeof(ushort) + 1);
        data = data[sizeof(ushort)..];
        var oldData = data[..split].ToArray();
        var patch = data[split..].ToArray();

        var output = new MemoryStream();
        try
        {
            Patch.Apply(oldData, patch, output);
        }
        catch (InvalidOperationException)
        {
        }

        if (patch.Length >= 32 && output.Length > BinaryPrimitives.ReadInt64LittleEndian(patch.AsSpan(24)) && BinaryPrimitives.ReadInt64LittleEndian(patch.AsSpan(24)) >= 0)
        {
            throw new InvalidOperationException("Output exceeds the size declared in the patch header");
        }
    }
}
