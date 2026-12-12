using DeltaQ.SuffixSorting;
using DeltaQ.SuffixSorting.LibDivSufSort;
using DeltaQ.SuffixSorting.SAIS;
using System;
using System.Buffers;

namespace DeltaQ;

/// <summary>
/// Suffix sort that picks the faster implementation for the input length: <see cref="GoSAIS"/> for short texts,
/// where LibDivSufSort's fixed cost of clearing its 256x256 bucket table dominates, and
/// <see cref="LibDivSufSort"/> for longer ones.
/// </summary>
public sealed class AdaptiveSuffixSort : ISuffixSort
{
    /// <summary>Longest text sorted with <see cref="GoSAIS"/>; measured crossover on net11.0 is between 8 and 16 KiB.</summary>
    public const int ShortTextMaxLength = 8 * 1024;

    private static readonly ISuffixSort ShortTextSort = new GoSAIS();
    private static readonly ISuffixSort LongTextSort = new LibDivSufSort();

    private static ISuffixSort For(int length) => length <= ShortTextMaxLength ? ShortTextSort : LongTextSort;

    /// <inheritdoc/>
    public IMemoryOwner<int> Sort(ReadOnlySpan<byte> text) => For(text.Length).Sort(text);

    /// <inheritdoc/>
    public void Sort(ReadOnlySpan<byte> text, Span<int> suffixes) => For(text.Length).Sort(text, suffixes);
}
