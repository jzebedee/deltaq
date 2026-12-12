using DeltaQ.SuffixSorting;
using DeltaQ.SuffixSorting.LibDivSufSort;

namespace DeltaQ.CommandLine;

internal static class Defaults
{
    public static ISuffixSort GetDefaultSort() => new LibDivSufSort();

}
