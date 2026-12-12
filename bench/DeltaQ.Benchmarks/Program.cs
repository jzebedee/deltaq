using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Diagnostics.Windows;
using BenchmarkDotNet.Running;
using DeltaQ.Benchmarks;
using Microsoft.Diagnostics.Tracing;
using Microsoft.Diagnostics.Tracing.Parsers;
using Microsoft.Diagnostics.Tracing.Session;

IConfig? config = null;
if (args.Length > 0 && args[0] == "etl")
{
    args = args[1..];
    var bdnDefaults = (ClrTraceEventParser.Keywords)167993uL;
    var keywords = bdnDefaults | ClrTraceEventParser.Keywords.GCSampledObjectAllocationHigh | ClrTraceEventParser.Keywords.Threading;
    var providers = new (Guid, TraceEventLevel, ulong, TraceEventProviderOptions?)[]
    {
    (ClrTraceEventParser.ProviderGuid, TraceEventLevel.Verbose, (ulong)keywords, new TraceEventProviderOptions
    {
        StacksEnabled = true,
    }),
    (new Guid("0866B2B8-5CEF-5DB9-2612-0C0FFD814A44"), TraceEventLevel.Informational, ulong.MaxValue, new())
    };
    var profilerConfig = new EtwProfilerConfig(providers: providers);
    var profiler = new EtwProfiler(profilerConfig);
    config = DefaultConfig.Instance.AddDiagnoser(profiler);
}
else if (args.Length >= 3 && args[0] == "ab")
{
    // ab <baselineRoot> <candidateRoot> [--disasm-depth N] [BenchmarkDotNet args...]
    int depth = 3;
    var rest = args[3..].ToList();
    var i = rest.IndexOf("--disasm-depth");
    if (i >= 0)
    {
        depth = int.Parse(rest[i + 1]);
        rest.RemoveRange(i, 2);
    }
    config = AbConfig.Create(args[1], args[2], depth);
    args = rest.ToArray();
}

BenchmarkSwitcher.FromAssemblies([typeof(Program).Assembly]).Run(args, config);
