using BenchmarkDotNet.Columns;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnosers;
using BenchmarkDotNet.Jobs;
using Perfolizer.Metrology;

namespace DeltaQ.Benchmarks;

/// <summary>
/// Baseline-vs-candidate configuration: two jobs that build the same benchmarks against different DeltaQ source trees.
/// The baseline job is marked as such, so the Mann-Whitney column reports Faster/Slower/Same for the candidate.
/// </summary>
public static class AbConfig
{
    public static IConfig Create(string baselineRoot, string candidateRoot, int disasmDepth) => DefaultConfig.Instance
        .AddJob(Job.Default
            .WithId("baseline")
            .WithArguments([new MsBuildArgument($"/p:DeltaQRoot={Root(baselineRoot)}")])
            .AsBaseline())
        .AddJob(Job.Default
            .WithId("candidate")
            .WithArguments([new MsBuildArgument($"/p:DeltaQRoot={Root(candidateRoot)}")]))
        .AddDiagnoser(MemoryDiagnoser.Default)
        .AddDiagnoser(new DisassemblyDiagnoser(new DisassemblyDiagnoserConfig(
            maxDepth: disasmDepth,
            exportGithubMarkdown: true,
            exportCombinedDisassemblyReport: false)))
        .AddColumn(new StatisticalTestColumn(Threshold.Parse("3%")))
        .WithOption(ConfigOptions.JoinSummary, true);

    // MSBuild global properties must not end in a backslash (it would escape the closing quote)
    private static string Root(string path) => Path.GetFullPath(path).Replace('\\', '/').TrimEnd('/') + "/";
}
