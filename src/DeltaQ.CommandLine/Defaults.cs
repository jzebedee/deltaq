using DeltaQ.SuffixSorting;

namespace DeltaQ.CommandLine;

internal static class Defaults
{
    public static ISuffixSort GetDefaultSort(int length) => AdaptiveSuffixSort.Shared(length);

}
