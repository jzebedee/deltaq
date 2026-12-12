using DeltaQ.SuffixSorting;
using DeltaQ.SuffixSorting.LibDivSufSort;
using DeltaQ.SuffixSorting.SAIS;

namespace DeltaQ;

public static class AdaptiveSuffixSort
{
    private static readonly ISuffixSort ShortTextSort = new SAIS();
    private static readonly ISuffixSort MediumTextSort = new GoSAIS();
    private static readonly ISuffixSort LongTextSort = new LibDivSufSort();

    public static ISuffixSort Shared(int length) => length switch
    {
        <= 1 << 8 => ShortTextSort,
        <= 1 << 15 => MediumTextSort,
        _ => LongTextSort,
    };
}
