using DeltaQ.SuffixSorting;
using DeltaQ.SuffixSorting.LibDivSufSort;
using DeltaQ.SuffixSorting.SAIS;
using Humanizer;
using System;
using System.CommandLine;
using System.Diagnostics;
using System.IO;

namespace DeltaQ.CommandLine;
using static Defaults;

internal static partial class Commands
{
    public static Command BsDiffCommand()
    {
        var oldFileArg = new Argument<string>("oldfile") { Description = "Original file (input)" };
        var newFileArg = new Argument<string>("newfile") { Description = "New file (input)" };
        var deltaFileArg = new Argument<string>("deltafile") { Description = "Delta file (output)" };
        var algoOpt = new Option<string>("--suffix-sort", "-ss")
        {
            Description = "Suffix sort library: [adaptive], [sais], [gosais], [divsufsort]",
            HelpName = "LIB",
        };
        algoOpt.AcceptOnlyFromAmong("adaptive", "sais", "gosais", "divsufsort");
        var quietOpt = new Option<bool>("--quiet", "-q") { Description = "Suppress output" };

        var command = new Command("bsdiff", "Generate a BSDIFF-compatible delta (difference) between two files")
        {
            oldFileArg,
            newFileArg,
            deltaFileArg,
            algoOpt,
            quietOpt,
        };

        command.SetAction(parseResult =>
        {
            var oldFile = parseResult.GetRequiredValue(oldFileArg);
            var newFile = parseResult.GetRequiredValue(newFileArg);
            var deltaFile = parseResult.GetRequiredValue(deltaFileArg);
            var algo = parseResult.GetValue(algoOpt);
            ISuffixSort? sort = algo switch
            {
                "sais" => new SAIS(),
                "gosais" => new GoSAIS(),
                "divsufsort" => new LibDivSufSort(),
                _ => null
            };
            var quiet = parseResult.GetValue(quietOpt);
            void WriteLine(string line = "")
            {
                if (!quiet) Console.WriteLine(line);
            }

            WriteLine("Generating BsDiff delta between");
            WriteLine($@"Old file: ""{oldFile}""");
            WriteLine($@"New file: ""{newFile}""");
            try
            {
                Stopwatch sw;
                {
                    var oldBytes = File.ReadAllBytes(oldFile);
                    sort ??= GetDefaultSort(oldBytes.Length);
                    if (algo is not null) WriteLine($"with suffix sort {sort.GetType().Name}");
                    WriteLine();
                    var newBytes = File.ReadAllBytes(newFile);
                    using var fsDelta = File.Create(deltaFile);
                    sw = Stopwatch.StartNew();
                    BsDiff.Diff.Create(oldBytes, newBytes, fsDelta, sort);
                    sw.Stop();
                }

                WriteLine($"Finished in {sw.Elapsed.Humanize()} [{sw.Elapsed}]");
                WriteLine($@"Delta file: ""{deltaFile}""");
                if (!quiet)
                {
                    var deltaFileInfo = new FileInfo(deltaFile);
                    var deltaFileRatio = (double)deltaFileInfo.Length / (new FileInfo(oldFile).Length + new FileInfo(newFile).Length);
                    WriteLine($@"Delta size: {deltaFileInfo.Length.Bytes()} ({deltaFileRatio:0.00%})");
                }
            }
            catch
            {
                Console.Error.WriteLine("Failed to create delta");
                throw;
            }
            return 0;
        });

        return command;
    }
}