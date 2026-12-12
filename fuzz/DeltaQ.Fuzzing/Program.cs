using DeltaQ.Fuzzing;
using SharpFuzz;

// Usage: DeltaQ.Fuzzing <target> [file...]
//   Under libFuzzer (fuzz/fuzz.ps1) only the target is given. With files, each is run once through the target
//   outside libFuzzer, which reproduces a crash artifact or replays a corpus.
if (args.Length == 0 || !Targets.All.TryGetValue(args[0], out var target))
{
    Console.Error.WriteLine($"usage: DeltaQ.Fuzzing <{string.Join('|', Targets.All.Keys)}> [file...]");
    return 2;
}

if (args.Length > 1)
{
    foreach (var path in args.Skip(1).SelectMany(p => Directory.Exists(p) ? Directory.EnumerateFiles(p) : [p]))
    {
        Console.WriteLine(path);
        target(File.ReadAllBytes(path));
    }
    return 0;
}

Fuzzer.LibFuzzer.Run(span => target(span));
return 0;
