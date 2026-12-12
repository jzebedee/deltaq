using System;
using System.Runtime.CompilerServices;
using Text = System.ReadOnlySpan<byte>;

namespace DeltaQ.SuffixSorting.LibDivSufSort;

[method: MethodImpl(MethodImplOptions.AggressiveInlining)]
internal readonly ref struct TdPAStarAccessor(Text T, ReadOnlySpan<int> SA, int partitionOffset, int tdOffset)
{
    private readonly ReadOnlySpan<byte> _TO = T;
    private readonly ReadOnlySpan<int> _SA = SA;

    public ref readonly byte this[int index]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref _TO[tdOffset + _SA[partitionOffset + _SA[index]]];
    }

    public ref readonly byte this[int index, int offset]
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref _TO[tdOffset + _SA[partitionOffset + _SA[index]] + offset];
    }
}
