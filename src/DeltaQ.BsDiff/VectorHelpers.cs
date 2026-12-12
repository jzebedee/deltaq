using System;
#if NET
using System.Numerics;
#endif

namespace DeltaQ.BsDiff;

internal static class VectorHelpers
{
    public static void AddSpans(Span<byte> a, ReadOnlySpan<byte> b)
    {
        int i = 0;
#if NET
        if (Vector.IsHardwareAccelerated)
        {
            int width = Vector<byte>.Count;
            for (; i <= a.Length - width; i += width)
            {
                (new Vector<byte>(a.Slice(i, width)) + new Vector<byte>(b.Slice(i, width))).CopyTo(a.Slice(i, width));
            }
        }
#endif
        for (; i < a.Length; i++)
        {
            a[i] += b[i];
        }
    }
}
