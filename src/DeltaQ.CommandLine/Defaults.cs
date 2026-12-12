using DeltaQ.SuffixSorting;

namespace DeltaQ.CommandLine;

internal static class Defaults
{
    public static ISuffixSort GetDefaultSort() => new AdaptiveSuffixSort();

}
