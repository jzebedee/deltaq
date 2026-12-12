using System;
using System.Runtime.CompilerServices;

namespace DeltaQ.SuffixSorting.LibDivSufSort;

internal static class SpanExtensions
{
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0180:Use tuple to swap values",
        Justification = "CQ is still worse for tuple-swap, requires two local inits instead of one")]
    public static void Swap<T>(this Span<T> span, int i, int j)
    {
        T tmp = span[i];
        span[i] = span[j];
        span[j] = tmp;
    }
}
