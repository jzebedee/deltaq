using BenchmarkDotNet.Attributes;
using DeltaQ.BsDiff;
using DeltaQ.SuffixSorting;
using DeltaQ.SuffixSorting.LibDivSufSort;
using DeltaQ.SuffixSorting.SAIS;

namespace DeltaQ.Benchmarks;

/// <summary>
/// Benchmarks run under <see cref="AbConfig"/>. They use only the public ISuffixSort/Diff/Patch surface so the
/// same source compiles against both the baseline and the candidate tree.
/// </summary>
public class AbBenchmarks
{
    private const int Seed = 63 * 13 * 63 * 13;

    [Params("random-256", "random-4K", "random-32K", "random-1M", "repetitive-1M")]
    public string Input { get; set; } = "";

    private byte[] _text = [];
    private byte[] _old = [];
    private byte[] _new = [];
    private byte[] _patch = [];
    private MemoryStream _output = new();

    private readonly ISuffixSort _sais = new SAIS();
    private readonly ISuffixSort _goSais = new GoSAIS();
    private readonly ISuffixSort _ldss = new LibDivSufSort();

    [GlobalSetup]
    public void Setup()
    {
        _text = MakeInput(Input, Seed);
        _old = _text;
        _new = Mutate(_old, Seed + 1);

        var ms = new MemoryStream();
        Diff.Create(_old, _new, ms, _ldss);
        _patch = ms.ToArray();
        _output = new MemoryStream(Math.Max(_new.Length, _patch.Length) * 2);
    }

    [Benchmark] public void sais() => _sais.Sort(_text).Dispose();
    [Benchmark] public void go_sais() => _goSais.Sort(_text).Dispose();
    [Benchmark] public void ldss() => _ldss.Sort(_text).Dispose();

    [Benchmark]
    public void bsdiff_create()
    {
        _output.Position = 0;
        Diff.Create(_old, _new, _output, _ldss);
    }

    [Benchmark]
    public void bsdiff_apply()
    {
        _output.Position = 0;
        Patch.Apply(_old, _patch, _output);
    }

    internal static byte[] MakeInput(string name, int seed)
    {
        var rand = new Random(seed);
        switch (name)
        {
            case "random-256":
                return Random(rand, 256);
            case "random-4K":
                return Random(rand, 4 * 1024);
            case "random-32K":
                return Random(rand, 32 * 1024);
            case "random-1M":
                return Random(rand, 1024 * 1024);
            case "repetitive-1M":
                {
                    // 4 KiB block repeated with ~1% byte mutations: long repeats exercise the deep sort paths
                    var block = Random(rand, 4 * 1024);
                    var buf = new byte[1024 * 1024];
                    for (int i = 0; i < buf.Length; i += block.Length)
                    {
                        block.AsSpan().CopyTo(buf.AsSpan(i));
                    }
                    for (int i = 0; i < buf.Length / 100; i++)
                    {
                        buf[rand.Next(buf.Length)] = (byte)rand.Next(256);
                    }
                    return buf;
                }
            default:
                throw new ArgumentOutOfRangeException(nameof(name), name, null);
        }
    }

    /// <summary>Old-to-new edit: scattered byte changes plus an insertion and a deletion.</summary>
    internal static byte[] Mutate(byte[] old, int seed)
    {
        var rand = new Random(seed);
        var list = new List<byte>(old);
        for (int i = 0; i < old.Length / 200; i++)
        {
            list[rand.Next(list.Count)] = (byte)rand.Next(256);
        }
        var insert = Random(rand, Math.Max(1, old.Length / 50));
        list.InsertRange(rand.Next(list.Count), insert);
        var delAt = rand.Next(list.Count);
        list.RemoveRange(delAt, Math.Min(list.Count - delAt, Math.Max(1, old.Length / 50)));
        return list.ToArray();
    }

    private static byte[] Random(Random rand, int size)
    {
        var buf = new byte[size];
        rand.NextBytes(buf);
        return buf;
    }
}
